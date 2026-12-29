using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Porch.StageMath;

namespace Porch
{
    // One streaming mesh per blend mode. All marks are geometry in world space.
    public sealed class Lumen
    {
        readonly List<Vector3> v=new List<Vector3>(32000);
        readonly List<Color32> c=new List<Color32>(32000);
        readonly List<int> ix=new List<int>(48000);
        readonly Mesh mesh;
        readonly Material mat;
        readonly Camera cam;
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        public Lumen(Camera camera,Transform parent,bool additive)
        {
            cam=camera;
            mat=Material("Lumen");mat.SetFloat("_Dst",additive?1:10);mat.renderQueue=additive?3010:3000;
            var obj=new GameObject(additive?"Filaments":"Contact");obj.transform.SetParent(parent,false);
            mesh=new Mesh{name=obj.name,indexFormat=IndexFormat.UInt32};
            mesh.MarkDynamic();Attach(obj,mesh,mat);
        }
        public void Begin(){v.Clear();c.Clear();ix.Clear();}
        public void End()
        {
            mesh.Clear();mesh.SetVertices(v);mesh.SetColors(c);mesh.SetTriangles(ix,0,false);
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*180);
        }
        public void Dispose(){UnityEngine.Object.Destroy(mesh);UnityEngine.Object.Destroy(mat);}
        void Point(Vector3 p,Color color){v.Add(p);c.Add(color);}
        void Pair(int i){ix.Add(i);ix.Add(i+1);ix.Add(i+2);ix.Add(i+2);ix.Add(i+1);ix.Add(i+3);}
        public void Tri(Vector3 a,Vector3 b,Vector3 d,Color color)
        {
            int i=v.Count;Point(a,color);Point(b,color);Point(d,color);ix.Add(i);ix.Add(i+1);ix.Add(i+2);
        }
        public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,Color start,Color end)
        {
            int i=v.Count;Point(a,start);Point(b,start);Point(d,end);Point(e,end);Pair(i);
        }
        public void Beam(Vector3 a,Vector3 b,float radius,Color color,float taper=1,bool flat=false)
        {
            Vector3 cross=Vector3.Cross(b-a,flat?Y:cam.transform.forward);
            if(cross.sqrMagnitude<.0000001f)return;
            var n=cross.normalized*radius;
            Quad(a-n,a+n,b-n*taper,b+n*taper,color,color);
        }
        public void Glow(Vector3 center,float radius,Color color,int steps=20)
        {
            Vector3 a=cam.transform.right*radius,b=cam.transform.up*radius;
            center-=cam.transform.forward*.036f;
            Disc(center,a,b,Fade(color,.26f),0,steps);
            Disc(center,a*.44f,b*.44f,Fade(color,.38f),0,steps);
            Disc(center,a*.18f,b*.18f,Fade(color,.76f),0,steps);
        }
        public void Dot(Vector3 center,float size,Color color)
        {
            var a=cam.transform.right*size;var b=cam.transform.up*size;
            Quad(center-a,center-b,center+b,center+a,color,color);
        }
        public void Star(Vector3 center,float size,Color color,float angle=0)
        {
            var a=cam.transform.right*size;var b=cam.transform.up*size;
            Vector3 prev=center+b;
            for(int i=0;i<=10;i++){
                float t=angle+i*Geo.Tau/10;
                Vector3 p=center+(a*Geo.Sin(t)+b*Geo.Cos(t))*(i%2==0?1:.442f);
                if(i!=0)Tri(center,prev,p,color);
                prev=p;
            }
        }
        public void Oval(Vector3 pos,float rx,float rz,Color color,float soft=.1f,int steps=26)
            => Disc(pos,X*rx,Z*rz,color,soft,steps);
        public void Disc(Vector3 pos,Vector3 a,Vector3 b,Color color,float soft,int steps)
        {
            int i=v.Count; Point(pos,color);
            Color edge=Fade(color,soft);
            for(int j=0;j<=steps;j++){
                float angle=Geo.Tau*j/steps;Point(pos+a*Geo.Cos(angle)+b*Geo.Sin(angle),edge);
                if(j>0){ix.Add(i);ix.Add(i+j);ix.Add(i+j+1);}
            }
        }
        public void Ring(Vector3 pos,float radius,float w,Color color,float from=0,float length=Geo.Tau,bool vertical=false,int steps=44)
        {
            Vector3 a=vertical?cam.transform.right:X;
            Vector3 b=vertical?cam.transform.up:Z;
            for(int i=0;i<=steps;i++){
                float u=from+i*length/steps;
                var off=a*Geo.Cos(u)+b*Geo.Sin(u);
                Point(pos+off*(radius-w*.5f),color);Point(pos+off*(radius+w*.5f),color);
                if(i>0)Pair(v.Count-4);
            }
        }
        public void Bolt(Vector3 a,Vector3 b,float t,Color col,float w)
        {
            Vector3 right=Vector3.Cross((b-a).normalized,cam.transform.forward);
            var prev=a;int steps=Math.Min(20,4+Mathf.RoundToInt(Vector3.Distance(a,b)*2));
            for(int j=1;j<=steps;j++){
                float q=(float)j/steps;
                Vector3 p=Vector3.Lerp(a,b,q)+right*(.156f*Geo.Sin(t*73+j*61.74f)*Geo.Sin(q*Mathf.PI));
                Beam(prev,p,w,col);Beam(prev,p,w*3,Fade(col,.22f));prev=p;
            }
        }
    }
}
