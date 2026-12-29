using System;
using UnityEngine.Rendering;
using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;
using D=System.Numerics.Vector2;

namespace Porch
{
    public enum ScreenId { Home, Play, Book, Pause, How, Gallery, Practice, Confirm, Chapters, End }
    public sealed partial class Theatre
    {
        public readonly Camera Camera;
        readonly Workshop shop;
        readonly Lumen ink,fire;
        readonly Puppet giant,girl;
        readonly Material skyMaterial,groundMaterial;
        readonly Transform sky;
        readonly Material cutout=Material("Behind");
        readonly CommandBuffer silhouette=new CommandBuffer {name="June through cover"};
        bool outlined;
        readonly Mesh groundMesh,skyMesh;
        readonly Transform root;
        float dt,t,aspect;
        bool snap=true;
        Place lastPlace;
        int lastShot=-1;
        public bool Reduced;
        public Vector3 BeamOrigin => Tip;
        public static readonly string[] Places={"Porch","Fair","Carousel","DriveIn","Wind","Station","Table","Grid","Miles","Ward","Bed"};
        static readonly int[] Air={0x473959,0x663449,0x5e304b,0x303960,0x245956,0x2d4569,0x562e32,0x19465b,0x352e52,0x293f50,0x473441};
        static readonly int[] Streets={0x202b42,0x2e2538,0x402337,0x202339,0x26373b,0x344464,0x4b2d32,0x19323f,0x242b40,0x294050,0x392833};
        public Theatre(Transform stage,Camera camera)
        {
            root=stage;Camera=camera;
            shop=new Workshop(stage);
            camera.nearClipPlane=.09f;camera.farClipPlane=147;camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Hex(0x111a30);camera.allowHDR=false;
            groundMesh=new Mesh{name="Rain on the road"};
            groundMesh.vertices=new[]{V(-65,-.016f,-84),V(65,-.016f,-84),V(-65,-.016f,55),V(65,-.016f,55)};
            groundMesh.triangles=new[]{0,2,1,2,3,1};
            groundMaterial=Material("Rain");
            var road=new GameObject("Porch street");road.transform.SetParent(stage,false);
            Attach(road,groundMesh,groundMaterial);
            skyMaterial=Material("Night");skyMesh=new Mesh{name="Midnight"};
            skyMesh.vertices=new[]{V(-120,-100,-65),V(120,-100,-65),V(-120,100,-65),V(120,100,-65)};
            skyMesh.triangles=new[]{0,1,2,2,1,3};
            sky=new GameObject("Sky").transform;sky.SetParent(stage,false);
            Attach(sky.gameObject,skyMesh,skyMaterial);
            ink=new Lumen(camera,stage,false);fire=new Lumen(camera,stage,true);
            giant=shop.Prop("Hum");girl=shop.Prop("June");
            var surfaces=girl.Root.GetComponentsInChildren<MeshRenderer>();
            for(int pass=0;pass<2;pass++)foreach(var piece in surfaces)silhouette.DrawRenderer(piece,cutout,0,pass);
        }
        public void Dispose()
        {
            if(outlined)Camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque,silhouette);
            silhouette.Dispose();
            UnityEngine.Object.Destroy(cutout);
            shop.Dispose();ink.Dispose();fire.Dispose();
            UnityEngine.Object.Destroy(skyMaterial);UnityEngine.Object.Destroy(groundMaterial);
            UnityEngine.Object.Destroy(groundMesh);UnityEngine.Object.Destroy(skyMesh);
        }
        static Vector4 LampVector(Vector3 pos,float strength)=>new Vector4(pos.x,pos.y,pos.z,strength);
        void Shadow(Vector3 p,float w,float d,float a)
        {
            p.y=.018f;
            ink.Oval(p,w,d,Hex(0x030519,a),0);
            ink.Oval(p,w*.6f,d*.69f,Hex(0x060716,a),0);
        }
        public void Render(Journey g,ScreenId screen,float elapsed,float delta,int exhibit=0,float orbit=0)
        {
            dt=Mathf.Max(0,delta);t=elapsed;aspect=Camera.aspect;
            shop.Clear();ink.Begin();fire.Begin();
            bool gallery=screen==ScreenId.Gallery;
            bool cover=g==null||gallery;
            bool fall=g?.Moment==Moment.Fall;
            bool hug=g?.Moment==Moment.Embrace;
            bool show=g?.Moment==Moment.Ignite;
            bool board=!cover&&g.IsBoard;
            bool road=g?.Kind==Act.Road;
            bool choice=!cover&&(g.Kind==Act.Decision||g.Kind==Act.Name||show);
            bool stars=g?.Kind==Act.Stars;
            bool duelEnd=!cover&&g.Moment==Moment.Complete;
            bool scene=!cover&&(g.Kind==Act.Talk||g.Kind==Act.Gift||g.Kind==Act.Curtain||duelEnd);
            bool field=!cover&&!board&&!scene&&!hug&&!choice&&!stars;
            Place where=gallery?new[]{Place.Fair,Place.Station,Place.Carousel,Place.Grid}[exhibit/5]:cover?Place.Porch:g.Place;
            if(duelEnd&&g.Ch==10&&g.Book.Full)where=Place.Porch;
            bool bedside=where==Place.Bed;
            int shot=gallery?10:cover?0:hug?4:choice?3:board?2:stars?5:bedside?6:scene?1:road?7:8;
            snap=lastShot!=shot||lastPlace!=where||lastShot<0;
            lastPlace=where;lastShot=shot;
            CameraShot(g,shot,screen);
            bool outline=field&&!g.OnShoulders&&g.Ride<=0&&g.Caught<=0&&!g.RidingHome;
            if(outline!=outlined) {
                if(outline)Camera.AddCommandBuffer(CameraEvent.AfterForwardOpaque,silhouette);
                else Camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque,silhouette);
                outlined=outline;
            }
            sky.position=Camera.transform.position;
            Shader.SetGlobalColor("_Air",Hex(Air[(int)where]));
            Shader.SetGlobalColor("_Road",Hex(Streets[(int)where]));
            Shader.SetGlobalColor("_Moonlight",Hex(where==Place.Table?0xff925a:0x699fd8));
            Shader.SetGlobalFloat("_Mist",field?(road?11:24):9.6f);
            Shader.SetGlobalFloat("_Exposure",show?.81f+.57f*Bell(g.Phase,3.15f):stars?.79f:1f);
            Shader.SetGlobalFloat("_Walkway",road?1:0);Shader.SetGlobalFloat("_Set",(int)where);
            Shader.SetGlobalFloat("_Deck",field&&!road?1:0);
            Shader.SetGlobalFloat("_PorchTime",t);
            Shader.SetGlobalVector("_HumLight",Vector4.zero);Shader.SetGlobalVector("_GirlLight",Vector4.zero);
            Shader.SetGlobalVector("_LampA",Vector4.zero);Shader.SetGlobalVector("_LampB",Vector4.zero);Shader.SetGlobalVector("_LampC",Vector4.zero);
            Scenery(where,g,road,gallery);
            bool leave=duelEnd&&where==Place.Porch&&g.Ch==10;
            if(gallery)Exhibit(exhibit,orbit);
            else if(!bedside&&!leave)Partners(g,cover,board,choice,stars,scene,road,hug,duelEnd);
            if(field){
                Posts(g);
                if(road)Travel(g);
                else Field(g);
                if(g.Kind==Act.Wave)EnemyCast(g);
                if(g.Kind==Act.Trial)Watchman(g);
                Hazards(g);
                Effects(g);
            }
            if(hug&&g.HasHug&&g.Phase>=1.39f){
                float f=Ease(g.Phase,1.39f,2.39f);
                fire.Ring(Heart,.33f+f*2.45f,.028f,Hex(0xffc962,1-f),0,Tau,true);
                for(int i=0;i<9;i++)fire.Star(Heart+V(Sin(i*25.8f)*(.41f+f),.27f*f+Cos(i*25.8f)*(.42f+f*1.46f),.36f),.08f*Bell(f,1),Hex(0xffc577),f);
            }
            if(stars||show)SkyShow(g,show);
            if(!Reduced)Atmosphere(where,road?g.June.Y:0);
            ink.End();fire.End();shop.Finish();
        }
        void CameraShot(Journey g,int shot,ScreenId screen)
        {
            float wave=Reduced?0:Sin(t*.552f);
            Vector3 eye,look;float fov=38;
            float fit=Mathf.Max(1,1.62f/aspect);
            float dist=8.28f*fit;
            switch(shot){
                case 0:
                    eye=V(-.94f+wave*.13f,2.08f,dist+.18f*wave);
                    look=V(-1.16f*aspect,1.85f,0);
                    if(screen==ScreenId.Book){eye=V(.2f,2.02f,dist);look=V(0,1.73f,0);}
                    break;
                case 1:case 3:
                    float offset=shot==3&&g.Kind!=Act.Name&&g.Moment!=Moment.Ignite?1.68f:0;
                    eye=V(-.47f+.139f*wave,2.17f,7.93f*fit);
                    look=V(offset,shot==3&&offset>0?1.74f:1.28f,.082f);fov=37.12f;break;
                case 2:
                    eye=V(0,1.918f,9.75f*fit);look=V(0,1.918f,0);break;
                case 4:
                    float pull=Ease(g.Phase,.23f,1.725f)*(1-Ease(g.Phase,2.56f,3.48f));
                    if(!g.HasHug)pull*=.093f;
                    eye=V(-.774f+pull*.47f,1.812f-pull*.41f,(7.699f-pull*1.77f)*Mathf.Max(1,1.36f/aspect));
                    look=V(-.093f,1.788f-.448f*pull,.097f);fov=36.3f;break;
                case 5:eye=V(.19f,1.84f,8.55f*fit);look=V(.17f,3.34f,0);fov=43;break;
                case 6:eye=V(-2.39f+wave*.17f,3.28f,7.423f*fit);look=V(.46f,1.4f,.627f);fov=34.31f;break;
                case 7:
                    if(g.OnJob) {
                        float farSide=15.24f*Mathf.Max(1,1.425f/aspect);
                        float keepClear=Ease(g.June.Y,-11,-7)*Mathf.InverseLerp(1.95f,1.31f,aspect);
                        eye=V(.071f*g.June.X,farSide*.754f,-11.23f+farSide*.682f+keepClear);
                        look=V(0,g.OnShoulders?1.78f:.92f,-11.25f+keepClear);
                        fov=45;break;
                    }
                    if(g.Repair>=0&&g.AtPost&&g.RepairTime>0&&!Reduced) {
                        D bulb=g.Lamps[g.Repair].P;
                        float side=g.Hum.X>bulb.X?-1:1;
                        eye=V(bulb.X+side*2.41f,3.18f,bulb.Y+5.51f);
                        look=V(bulb.X-side*.29f,1.25f,bulb.Y-.21f);fov=42;
                        break;
                    }
                    float x=g.June.X*.598f,z=g.June.Y;
                    float focus=g.Reading>0?Ease(g.Reading,0,.8f):0;
                    float zoom=Mathf.Max(1,1.38f/aspect);
                    eye=V(x-1.16f*focus,(9.98f-5.18f*focus)*zoom,z+(10.38f-2.29f*focus)*zoom);
                    look=V(x+.467f,focus*1.21f,z-2.47f+2.06f*focus);fov=45;
                    break;
                case 10:eye=V(-.94f,2.142f,7.91f*fit);look=V(-1.19f*aspect,1.81f,0);fov=39;break;
                default:
                    float far=21.24f*Mathf.Max(1,1.53f/aspect);
                    float pan=Ease(g.June.Y,.8f,4.6f)*Mathf.InverseLerp(1.96f,1.33f,aspect);
                    eye=V((.14f+pan*.134f)*g.June.X,far*.765f,far*.644f+pan*.974f);
                    look=V((.118f+pan*.134f)*g.June.X,.164f,.16f+g.June.Y*.025f+pan*.974f); fov=39.45f;
                    if(g.Flinch>0&&!Reduced)eye.x+=.079f*Sin(t*65);
                    break;
            }
            if(snap||shot!=7){
                Camera.transform.position=eye;Camera.transform.LookAt(look);Camera.fieldOfView=fov;
            } else {
                float amount=1-Mathf.Exp(-dt*7.36f);
                Camera.transform.position=Vector3.Lerp(Camera.transform.position,eye,amount);
                Camera.transform.rotation=Quaternion.Slerp(Camera.transform.rotation,Quaternion.LookRotation(look-eye),amount);
                Camera.fieldOfView=Mathf.Lerp(Camera.fieldOfView,fov,amount);
            }
        }
        void Scenery(Place set,Journey g,bool road,bool gallery)
        {
            float offset=road?-g.RoadLength-.21f:0;
            var stage=shop.Prop(Places[(int)set]);
            stage.Set(V(0,0,offset),Quaternion.identity);
            if(set==Place.Carousel){
                var fair=shop.Prop("Fair");
                fair.Set(V(0,0,offset-4.13f),Quaternion.identity);MoveWheel(fair);
            }
            if(set==Place.Fair)MoveWheel(stage);
            if(set==Place.Wind)stage["wheel"].localRotation=Euler(0,0,t*42);
            if(set==Place.Station&&stage.Has("train")){
                var q=stage["train"];var n=q.localPosition;
                n.x=Mathf.Repeat(t*8f,56)-28;q.localPosition=n;
            }
            if(set==Place.Porch||set==Place.Bed) {
                bool bed=set==Place.Bed;
                float intensity=bed?(g?.Line.Speaker=="Walter"||g?.Book.cursor>=3?1.86f:.29f):1.25f;
                Vector3 flame=bed?V(2.82f,2.116f,2.01f):V(1.032f,2.326f,offset-9.257f);
                fire.Glow(flame,bed?2.14f:3.56f,Hex(0xff9427,intensity*.71f));
                Shader.SetGlobalVector("_LampC",LampVector(flame,intensity*1.64f));
                if(bed)stage["arm"].localRotation=Euler(0,0,-4-13*Ease(g?.Local??0,0,1)*Mathf.Max(0,intensity-.7f));
            }
            if(road)Street(set,g);
        }
        void MoveWheel(Puppet fair)
        {
            if(!fair.Has("wheel"))return;
            float a=(Reduced?0:t)*3.68f;
            fair["wheel"].localRotation=Euler(0,9.16f,a);
            for(int i=0;i<16;i++)fair["pod"+i].localRotation=Euler(0,0,-a+2*Sin(t+i));
            fire.Glow(fair["wheel"].position+V(0,0,1),4,Hex(0xff9934,.46f));
        }
        void Atmosphere(Place set,float z)
        {
            bool snow=set==Place.Station||set==Place.Grid;
            bool storm=set==Place.Wind||set==Place.Miles;
            for(int j=0;j<(snow?220:99);j++){
                float seed=j*5.29f;
                float x=Mathf.Repeat(j*15.711f+(storm?t*5:.38f*Sin(t+seed)),28)-14;
                float y=Mathf.Repeat(j*7.784f+t*(snow?-1.787f:.21f+.07f*Cos(seed)),10);
                float depth=z+Mathf.Repeat(j*1.462f,24)-16.911f;
                float brightness=.33f+.26f*Cos(2.24f*t+seed);
                Vector3 p=V(x,y,depth);
                if(storm)fire.Beam(p,p+V(.281f,.084f,0),.013f,Hex(0x92dbce,brightness));
                else if(snow)fire.Dot(p,.026f,Hex(0xcde6ff,.68f));
                else {
                    fire.Dot(p,.021f,Hex(0xffcd77,brightness));
                    if(j%3==0)fire.Glow(p,.188f,Hex(0xff9841,brightness),7);
                }
            }
        }
    }
}
