using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Porch
{
    // Convert the right-handed workshop geometry to Unity once, then instance its
    // joints. No web runtime, downloads or third-party asset importer are needed.
    public static class StageMath
    {
        public static Vector3 At(System.Numerics.Vector2 p,float y=0) => new Vector3(p.X,y,-p.Y);
        public static Vector3 V(float x,float y,float z) => new Vector3(x,y,-z);
        public static Color Hex(int c,float a=1) => new Color((c>>16&255)/255f,(c>>8&255)/255f,(c&255)/255f,a);
        public static Color Fade(Color c,float alpha){c.a*=alpha;return c;}
        public static Quaternion Facing(System.Numerics.Vector2 diff) => Quaternion.Euler(0,-Geo.Angle(diff)*Mathf.Rad2Deg,0);
        public static Quaternion Euler(float x=0,float y=0,float z=0) => Quaternion.AngleAxis(-x,Vector3.right)*Quaternion.AngleAxis(-y,Vector3.up)*Quaternion.AngleAxis(z,Vector3.forward);
        public static MeshRenderer Attach(GameObject go,Mesh mesh,Material mat)
        {
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return r;
        }
        public static Material Material(string name)
        {
            Shader shader=Resources.Load<Shader>("Shaders/"+name);
            if(shader==null)throw new InvalidDataException("Missing shader "+name);
            return new Material(shader){name=name,hideFlags=HideFlags.DontSave};
        }
    }
    internal readonly struct Joint
    {
        public readonly Vector3 Pos,Scale;
        public readonly Quaternion Rot;
        public Joint(BinaryReader r)
        {
            Pos=StageMath.V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            Rot=new Quaternion(-r.ReadSingle(),-r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            Scale=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        }
        public void Apply(Transform t,Joint target,float f)
        {
            t.localPosition=Vector3.LerpUnclamped(Pos,target.Pos,f);
            t.localRotation=Quaternion.SlerpUnclamped(Rot,target.Rot,f);
            t.localScale=Vector3.LerpUnclamped(Scale,target.Scale,f);
        }
    }
    internal sealed class Asset
    {
        public string[] Names;
        public int[] Parent;
        public Joint[][] Keys;
        public Mesh[] Parts;
        public Asset(string name)
        {
            var data=Resources.Load<TextAsset>("Art/"+name);
            if(data==null)throw new FileNotFoundException("Missing model "+name);
            using(var raw=new MemoryStream(data.bytes,false))
            using(var zip=new GZipStream(raw,CompressionMode.Decompress))
            using(var r=new BinaryReader(zip)){
                if(r.ReadInt32()!=0x334c5250)throw new InvalidDataException(name);
                int count=r.ReadInt32(),frames=r.ReadInt32();
                if(count<1||count>128||frames<1||frames>120)throw new InvalidDataException(name);
                Parent=new int[count]; Names=new string[count]; Keys=new Joint[count][];Parts=new Mesh[count];
                for(int i=0;i<count;i++){
                    Names[i]=r.ReadString(); Parent[i]=r.ReadInt32();
                    if(Parent[i]>=i)throw new InvalidDataException("Joint cycle in "+name);
                    Keys[i]=new Joint[frames];
                    for(int j=0;j<frames;j++)Keys[i][j]=new Joint(r);
                    int n=r.ReadInt32();if(n==0)continue;
                    if(n<0||n>1200000||n%3!=0)throw new InvalidDataException(name);
                    var pos=new Vector3[n];var col=new Color32[n];var norm=new Vector3[n];var idx=new int[n];
                    // Read a whole part at a time to avoid per-component gzip calls on phones.
                    var packed=r.ReadBytes(n*10);
                    for(int j=0;j<n;j++){
                        int p=j*10;
                        pos[j]=StageMath.V(BitConverter.ToInt16(packed,p),BitConverter.ToInt16(packed,p+2),BitConverter.ToInt16(packed,p+4))/512;
                        col[j]=new Color32(packed[p+6],packed[p+7],packed[p+8],packed[p+9]);
                    }
                    for(int j=0;j<n;j+=3){
                        idx[j]=j;idx[j+1]=j+2;idx[j+2]=j+1;
                        norm[j]=norm[j+1]=norm[j+2]=Vector3.Cross(pos[j+2]-pos[j],pos[j+1]-pos[j]).normalized;
                    }
                    Mesh mesh=new Mesh{name=name+"."+Names[i],indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                    mesh.vertices=pos;mesh.normals=norm;mesh.colors32=col;mesh.triangles=idx;mesh.UploadMeshData(true);
                    Parts[i]=mesh;
                }
            }
            Resources.UnloadAsset(data);
        }
    }
    public sealed class Puppet
    {
        readonly Asset data;
        readonly Dictionary<string,Transform> bones=new Dictionary<string,Transform>();
        public readonly Transform[] Joints;
        public readonly Transform Root;
        readonly MeshRenderer[] renderers;
        readonly MaterialPropertyBlock tint=new MaterialPropertyBlock();
        public Transform this[string bone] => bones[bone];
        public bool Visible {get=>Root.gameObject.activeSelf;set{if(value!=Visible)Root.gameObject.SetActive(value);}}
        internal Puppet(string name,Asset source,Material mat,Transform parent)
        {
            data=source;
            Joints=new Transform[data.Names.Length];renderers=new MeshRenderer[Joints.Length];
            for(int i=0;i<Joints.Length;i++){
                var ob=new GameObject(i==0?name:data.Names[i]);var b=Joints[i]=ob.transform;
                bones[data.Names[i]]=b;
                b.SetParent(data.Parent[i]<0?parent:Joints[data.Parent[i]],false);
                var pose=data.Keys[i][0];pose.Apply(b,pose,0);
                if(data.Parts[i]!=null)renderers[i]=StageMath.Attach(ob,data.Parts[i],mat);
            }
            Root=Joints[0];
        }
        public bool Has(string key)=>bones.ContainsKey(key);
        public void Tint(float pulse,float dim=0,int color=0xffffff,string part=null)
        {
            tint.SetFloat("_Pulse",pulse);tint.SetFloat("_Dim",dim);tint.SetColor("_Tint",StageMath.Hex(color));
            for(int i=0;i<renderers.Length;i++)if(renderers[i]!=null&&(part==null||part==data.Names[i]))renderers[i].SetPropertyBlock(tint);
        }
        public void Set(Vector3 position,Quaternion orientation,float scale=1)
        {
            Visible=true;Root.SetPositionAndRotation(position,orientation);Root.localScale=Vector3.one*scale;
        }
        public void Sample(float time,int state=0)
        {
            if(data.Keys[0].Length<12)return;
            float k=Mathf.Repeat(time*8.7f,12);int a=(int)k,b=(a+1)%12,offset=12*state;
            for(int i=1;i<Joints.Length;i++)data.Keys[i][a+offset].Apply(Joints[i],data.Keys[i][b+offset],k-a);
        }
    }
    public sealed class Workshop
    {
        readonly Material cedar=StageMath.Material("Cedar");
        readonly Dictionary<string,Asset> lib=new Dictionary<string,Asset>();
        readonly Dictionary<string,Puppet> puppets=new Dictionary<string,Puppet>();
        readonly Transform parent;
        readonly HashSet<Puppet> live=new HashSet<Puppet>();
        public Workshop(Transform parent){this.parent=parent;}
        public Puppet Prop(string key,string slot=null)
        {
            slot=slot??key;
            if(!puppets.TryGetValue(slot,out var p)){
                if(!lib.TryGetValue(key,out var src))lib.Add(key,src=new Asset(key));
                puppets.Add(slot,p=new Puppet(key,src,cedar,parent));
            }
            p.Visible=true;live.Add(p);return p;
        }
        public void Clear()=>live.Clear();
        public void Finish(){foreach(var kv in puppets)if(!live.Contains(kv.Value))kv.Value.Visible=false;}
        public void Dispose()
        {
            foreach(var a in lib.Values)foreach(var m in a.Parts)if(m)UnityEngine.Object.Destroy(m);
            UnityEngine.Object.Destroy(cedar);
        }
    }
}
