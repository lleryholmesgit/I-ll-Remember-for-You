using System;
using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;
using D=System.Numerics.Vector2;

namespace Porch
{
    public sealed partial class Theatre
    {
        static readonly Color Mint=Hex(0x63f9ea),Gold=Hex(0xffb349),Red=Hex(0xff473e),Hot=Hex(0xfff2b0),Blue=Hex(0x7acaff);
        void Marker(D mid,float r,Color color,bool star=false)
        {
            Vector3 c=At(mid,.061f);
            fire.Oval(c,r*1.22f,r*1.22f,Fade(color,.37f),0);
            fire.Ring(c,r,.052f,color);fire.Ring(c,r+.11f,.021f,Fade(color,.46f));
            if(star)fire.Star(c+Vector3.up*(.27f+.074f*Sin(t*3.19f)),.29f,color,t*.35f);
        }
        void Posts(Journey g)
        {
            for(int i=0;i<g.Lamps.Count;i++){
                var l=g.Lamps[i];
                var p=At(l.P);
                var a=shop.Prop("Lamp","lamp"+i);
                a.Set(p,Quaternion.identity,g.Kind==Act.Trial&&g.Trial==Trial.Foreman?.66f:1);
                a.Tint(l.Glow*.5f,l.Lit||l.Shorted?0:1,l.Shorted?0x65b8ff:0xffe3a4,"glass");
                Vector3 center=a["glass"].position;
                var c=l.Shorted?Blue:l.Lit?Gold:l.Broken?Hex(0xfc6249):Mint;
                float r=l.Lit?1.09f:l.Shorted?.82f:l.Broken?.32f+.14f*Cos(t*11):.26f;
                Shadow(p,.774f,.53f,.93f);
                fire.Glow(center+V(0,0,.18f),1.91f*r,c);
                fire.Oval(At(l.P,.04f),2.14f,2.17f,Fade(c,.317f*r),0);
                if(l.Broken){
                    fire.Ring(At(l.P,.059f),.64f,.055f,c);
                    if(l.Shorted||l.Busy)fire.Bolt(center+V(.24f,0,0),l.Busy?Palm:center+V(.11f,.68f,0),t,c,.024f);
                    if(l.Busy)fire.Ring(At(l.P,.063f),.714f,.096f,Mint,0,Clamp(g.RepairTime/(l.Shorted?2.64f:1.22f))*Tau);
                }
                if(i<3)Shader.SetGlobalVector(i==0?"_LampA":i==1?"_LampB":"_LampC",LampVector(center,r));
            }
        }
        void Travel(Journey g)
        {
            if(g.OnJob)Errands(g);
            else if(g.HasMap)Marker(g.Destination,1.41f,Gold);
            else if(g.AtPost)Marker(g.Destination,.84f,Mint);
            if(g.HasClue){
                var b=shop.Prop("Book");
                b.Set(At(g.Clue,.174f+.067f*Sin(t*2.7f)),Euler(12,t*18));
                fire.Star(At(g.Clue,1.211f),.26f,Mint);
                fire.Glow(At(g.Clue,.48f),1.17f,Fade(Mint,.61f));
            }
        }
        void Field(Journey g)
        {
            if(g.Kind==Act.Circle) {
                foreach(var p in g.Targets)Marker(p,.372f,g.InLoop(p)?Mint:Gold,true);
                if(g.HasFault){
                    var p=At(g.Fault,.124f);Vector3 k=V(.25f,0,.25f),l=V(-.25f,0,.25f);
                    fire.Beam(p-k,p+k,.071f,Red);fire.Beam(p-l,p+l,.071f,Red);
                    Marker(g.Fault,.568f,Red);
                }
                if(g.ShowTarget)Marker(g.CircuitGuide,.703f,Mint,true);
            }
            if(g.NeedHand) {
                Marker(g.Hum,1.34f,Gold);
                fire.Star(Heart+Vector3.up*1.82f,.266f,Hot,t*.31f);
            }
            if(g.Book.warmth>0||g.WarmPulse>0) {
                float rad=.57f+g.WarmPulse;
                fire.Ring(At(g.June,.047f),rad,.045f,Fade(Gold,.75f));
                if(g.WarmPulse>0)fire.Glow(ChildHead,2.51f,Fade(Gold,.97f));
            }
            if(g.ShieldPulse>0) {
                Vector3 p=At(g.Gaze,1.03f);fire.Ring(p,.983f,.081f,Mint,0,Tau,true);fire.Glow(p,1.56f,Mint);
            }
            if(g.Wired){
                Color c=g.Book.charge>=3?Hot:Gold;
                var hand=Palm;var point=Tip;
                var first=At(g.Hum,.066f);var last=At(g.June,.066f);
                fire.Ring(first,1.061f,.054f,c);
                fire.Beam(hand,point,.081f,Fade(c,.36f));
                fire.Beam(hand,point,.032f,Hot);
                fire.Glow(Vector3.Lerp(hand,point,Mathf.Repeat(t*1.31f,1)),.29f,c);
                if(g.Looping){
                    var b=At(g.Corner,.061f);bool hit=false;
                    foreach(var e in g.Foes)if(g.InLoop(e.Pos)){hit=true;break;}
                    if(g.Kind==Act.Circle)hit=g.ValidCircle;
                    fire.Tri(first,b,last,Fade(Mint,hit?.315f:.104f));
                    fire.Beam(first,b,.037f,Fade(Mint,.73f));fire.Beam(b,last,.037f,Fade(Mint,.73f));
                    fire.Ring(b,.88f,.052f,Mint,0,Tau*Clamp(g.LoopTime/6));
                }
            }
            if(g.Strike>0) {
                float k=g.Strike/.259f;
                float angle=Angle(g.Heading)-Mathf.PI*.43f+.67f*(1-k);
                var p=At(g.June,.336f);
                fire.Ring(p,1.682f+.616f*(1-k),.141f,Fade(g.Combo==4?Mint:Gold,k),angle,1.936f);
            }
            if(g.Dash>0)fire.Beam(At(g.June,.56f),At(g.June-g.DashHeading*1.91f,.31f),.24f,Fade(Mint,.48f),.022f);
        }
        void Exhibit(int i,float angle)
        {
            var model=Cast.All[i];var a=shop.Prop(model.Key);
            float size=Mathf.Min(3.97f/model.Height,5.21f/model.Width);
            a.Set(V(.56f,.041f,0),Euler(0,-16+angle+8*Sin(t*.51f)),size);
            a.Sample(t,(int)(t/2.7f)%3);
            a.Tint(0);
            Shadow(V(.56f,0,0),2.83f,1.71f,.92f);
            fire.Ring(V(.56f,.036f,0),2.731f,.051f,Gold);
            fire.Ring(V(.56f,.036f,0),2.597f,.022f,Mint);
            fire.Glow(V(.54f,2.27f,-1),3.266f,Hex(0xf28b38,.228f));
        }
        void EnemyCast(Journey g)
        {
            int[] tally=instances;Array.Clear(tally,0,tally.Length);
            foreach(var e in g.Foes){
                var role=Cast.All[e.Type];int index=tally[e.Type]++;
                var a=shop.Prop(role.Key,enemySlots[e.Type,index]);
                float size=Mathf.Min(1.796f/role.Height,2.271f/role.Width)*Ease(e.Age,0,.47f);
                float y=e.Type==18?.646f+.18f*Sin(t*2.23f):0;
                if(e.Type==11&&e.Charging)y+=.481f*Sin(Clamp(e.Time/.537f)*Mathf.PI);
                var pos=At(e.Pos,y+.01f);
                var rot=Facing(e.Face)*Euler(e.Charging?16:0,0,e.Stun>0?-19:0);
                a.Set(pos,rot,Mathf.Max(.0001f,size));
                a.Sample(e.Age+.157f*e.Id,e.Charging?2:e.Winding?1:0);a.Tint(e.Flash*4);
                Shadow(pos,role.Width*.641f*size,.84f*size,.84f);
                Color col=e.Stun>0?Mint:Red;
                if(e.Guarded){
                    Marker(e.Pos,.94f,Gold);
                    var lamp=At(g.Lamps[e.Target].P,1);
                    fire.Bolt(pos+Vector3.up,lamp,t,Red,.022f);
                    fire.Ring(At(e.Pos,.07f),1.16f,.111f,Gold,0,Tau*Clamp(e.Time/g.Warning(e)));
                }else if(e.Winding){
                    float f=Clamp(e.Time/g.Warning(e));
                    col=f>.595f?Red:Gold;
                    var from=At(e.Pos,.054f);
                    if(!e.Shooter){
                        var to=At(e.Aim,.051f);
                        float lane=g.Lane(e);
                        ink.Beam(from,to,lane,Fade(col,.195f+f*.133f),1,true);
                        fire.Beam(from,to,.043f,Fade(col,.44f),1,true);
                        Vector3 tip=Vector3.Lerp(from,to,f),axis=At(e.Face);
                        var edge=At(Left(e.Face))*lane*.71f;
                        fire.Tri(tip+axis*.164f,tip-axis*.296f+edge,tip-axis*.296f-edge,Fade(col,.91f));
                    }else if(e.Type!=10)Marker(e.Aim,.741f,col);
                    fire.Ring(from,.984f,.077f,col,0,Tau*f);
                }
                fire.Oval(At(e.Pos,.048f),1.245f,.956f,Fade(col,e.Winding?.38f:.15f),0);
                if(e.Stun>0)fire.Star(pos+Vector3.up*(size*role.Height+.161f),.137f,Mint,t*8);
            }
        }
        readonly int[] instances=new int[20];
        readonly string[,] enemySlots=Slots();
        static string[,] Slots(){var q=new string[20,8];for(int i=0;i<20;i++)for(int j=0;j<8;j++)q[i,j]="worker"+i+"_"+j;return q;}
        void Watchman(Journey g)
        {
            Trial trial=g.Trial;
            bool resolved=g.Moment==Moment.Reveal;
            if(g.BossId>=0){
                var p=shop.Prop(Cast.All[g.BossId].Key);
                float scale=(trial==Trial.King?.639f:.694f)*(resolved?1-Ease(g.Phase,.61f,1.75f):1);
                p.Set(At(g.Boss,.024f),Euler(0,trial==Trial.King?g.TrialAge*41:0),Mathf.Max(.001f,scale));p.Sample(g.TrialAge,g.Open>0?1:0);
                p.Tint(g.BossFlash*4);
                Shadow(p.Root.position,2.137f,1.451f,.96f);
            }
            if(trial==Trial.Moth){
                var m=shop.Prop("Moth");
                m.Set(At(g.Boss,2.05f+.369f*Sin(g.TrialAge*2.19f)),Facing(g.June-g.Boss),.91f);
                m["L"].localRotation=Euler(0,Sin(t*13)*39);m["R"].localRotation=Euler(0,-Sin(t*13)*39);m.Tint(g.BossFlash*5);
                Shadow(m.Root.position,2.48f,1.01f,.81f);
            }
            if(trial==Trial.Projector||trial==Trial.Last||trial==Trial.Corridor){
                var model=shop.Prop(trial==Trial.Projector?"Projector":"Hush");
                model.Set(At(g.Boss,.091f+.087f*Sin(t*2)),Euler(0,9*Sin(t)),trial==Trial.Last?1.27f:.897f);
                model.Tint(g.BossFlash*4);Shadow(model.Root.position,2.07f,1.37f,.95f);
            }
            if(trial==Trial.Funnel){
                for(int i=0;i<49;i++){
                    float u=i/49f;
                    Vector3 pos=At(g.Boss,.133f+4.777f*u)+V(.51f*u*Sin(t*3+u*4),0,.43f*u*Cos(t*2+u*5));
                    float size=.49f+1.77f*u*u;
                    ink.Ring(pos,size,.311f,Hex(0x549589,.41f),u*5+t*5,Tau*.86f);
                    fire.Ring(pos,size+.137f,.028f,Hex(0x8bf1d7,.56f),u*7+t*11,2.18f);
                }
            }
            if(trial==Trial.Foreman)shop.Prop("Phone").Set(At(g.Dock),Euler(0,-12),.91f);
            if(trial==Trial.Chairs||trial==Trial.Corridor)
                for(int i=0;i<5;i++){
                    D seat=trial==Trial.Chairs?Journey.SeatPos(i):Journey.DoorPos(i);
                    shop.Prop(trial==Trial.Chairs?"Chair":"Bulb","stage"+(int)trial+"_"+i).Set(At(seat),Euler(0,16*Sin(t+i)),.97f);
                }
            if(resolved)return;
            if(trial==Trial.King||trial==Trial.Keeper)Marker(g.Dock,1.16f,Gold,true);
            if(trial==Trial.King&&g.Linked){
                fire.Ring(At(D.Zero,.07f),4.09f,.043f,Fade(Mint,.46f));
                fire.Ring(At(D.Zero,.08f),4.09f,.155f,Mint,.12f,Tau*g.Fraction);
                fire.Beam(At(g.Boss,1.1f),Tip,.041f,Mint);
            }else if(trial!=Trial.Moth&&!(trial==Trial.Projector&&g.Open>0)){
                Marker(g.Target,1.204f,g.InPool?Hot:Mint,true);
                if(g.Progress>0)fire.Ring(At(g.Target,.09f),1.436f,.119f,Hot,0,Tau*g.Progress/g.Goal);
            }
            if(g.LostTrial&&g.Linked)fire.Beam(At(g.Target,1),Heart,.043f,Gold);
        }
    }
}
