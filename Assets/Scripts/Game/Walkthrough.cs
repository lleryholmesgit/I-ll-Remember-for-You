#if UNITY_EDITOR || DEVELOPMENT_BUILD || PORCH_CHECKS
using System;
using V=System.Numerics.Vector2;
using static Porch.Geo;
namespace Porch
{
    // Characterization tests and development-only recordings feed the same Pad as the user.
    public static class Walkthrough
    {
        public static V Go(V from,V target,float tolerance=.12f)
        {
            var d=target-from;
            if(d.Length()<tolerance)return V.Zero;
            return Norm(d)*Clamp(d.Length()*2);
        }
        public static Pad Input(Journey g,int lost=895,bool fast=true,bool solve=true)
        {
            float t=g.Local;
            Pad p=new Pad();
            if(g.Moment!=Moment.Play) {
                p.Next=g.Moment==Moment.Fall&&g.Phase>.6f||fast&&g.Phase>1.98f;
                return p;
            }
            switch(g.Kind){
                case Act.Talk:case Act.Curtain:
                    p.Next=t>(fast?.32f:3.6f);break;
                case Act.Gift:p.Pick=t>(fast?.25f:1.4f)?1+g.Ch%3:0;break;
                case Act.Decision:case Act.Name:
                    if(t>(fast?.32f:1.88f)){
                        if((lost&(1<<(g.Ch-1)))!=0||!g.Optional)p.Burn=true;
                        else p.Next=true;
                    }
                    break;
                case Act.Road:
                    var target=g.NeedHand?g.Hum:g.OnJob?g.Fixture(g.StepGoal):g.Destination;
                    if(g.NeedHand&&g.AtHand)p.Wire=true;
                    else if(g.Reading>0)p.Next=g.Reading>(fast?.67f:2.73f);
                    else {
                        p.Move=Go(g.June,target,.65f);
                        if(!g.NeedHand&&g.OnJob){
                            p.Wire=!g.ByFoot&&g.NearestFixture==g.StepGoal&&g.JobGlow;
                            p.Help=!solve;
                        }
                    }
                    break;
                case Act.Echo:case Act.Windows:case Act.Mirror:
                    if(g.TapTime<=.02f&&g.PuzzleDelay<=0&&t>.89f&&!g.Solved)p.Pick=g.NextMove()+1;
                    if(!solve)p.Auto=true;
                    break;
                case Act.Circle:
                    if(!solve){p.Auto=true;break;}
                    p.Move=Go(g.June,g.CircuitGuide,.09f);
                    if(!g.Wired&&V.Distance(g.Hum,g.Anchor)<.16f&&p.Move==V.Zero)p.Wire=true;
                    if(g.ValidCircle&&g.Looping&&V.Distance(g.June,g.CircuitEnd)<.41f)p.Wire=true;
                    break;
                case Act.Wave:Fight(g,ref p);break;
                case Act.Trial:
                    V aim=g.Target;
                    if(g.Trial==Trial.Moth||g.Trial==Trial.Projector&&g.Open>0) {
                        aim=g.Boss+new V(0,1.15f);p.Attack=true;
                    }
                    if(g.Trial==Trial.Keeper||g.Trial==Trial.King){
                        if(!g.Wired) {
                            aim=g.Dock;
                            if(V.Distance(g.June,aim)<.58f)p.Wire=true;
                        } else if(g.Trial==Trial.King&&g.Linked){
                            aim=Polar(Angle(g.June)+.43f)*4.04f;
                        }
                    }
                    if(g.Trial==Trial.Foreman&&!g.Linked&&!g.Wired)p.Wire=true;
                    if(g.Trial==Trial.Lost&&g.Linked) {
                        if(g.Count+1<g.MaxCount)aim=g.Lamps[g.Count+1].P;
                        else aim=g.Target+new V(0,1);
                    }
                    p.Move=Go(g.June,aim,.14f);
                    if(g.Trial==Trial.King&&g.Linked&&!g.HasHug)p.Dash=g.DashCD<=0&&g.June.Length()<4;
                    break;
            }
            if(g.NeedHand&&g.Kind!=Act.Road) {
                p.Move=Go(g.June,g.Hum,.7f);p.Wire=g.AtHand;
            }
            if(g.Combat||g.Kind==Act.Road){
                foreach(var h in g.Threats){
                    if(h.Defused||h.Hit||h.Reflected||g.DashCD>0)continue;
                    float r=V.Distance(g.June,h.P);
                    if(h.Live){
                        if(h.Kind==Danger.Gale&&!g.HasCatch||h.Kind==Danger.Surge&&!g.HasHug){
                            if(Math.Abs(g.June.X-h.P.X)<1.18f){p.Move=-h.Dir;p.Dash=true;}
                        }
                        if(h.Kind==Danger.Ring&&Math.Abs(h.Size*h.Progress-r)<.65f ||
                           h.Missile&&r<.84f||h.Kind==Danger.Horse&&r<1.12f)p.Dash=true;
                    }else if(h.Remaining<.099f&&(h.Kind==Danger.Drop&&r<h.Size||
                        h.Kind==Danger.Cut&&Line(g.June,h.P,h.P+h.Dir*h.Size)<.83f))p.Dash=true;
                }
            }
            return p;
        }
        static void Fight(Journey g,ref Pad p)
        {
            p.Attack=true;
            Foe closest=null;float best=float.MaxValue;
            foreach(var e in g.Foes){
                float d=V.Distance(e.Pos,g.June)-(e.Guarded?2.1f:0);
                if(d<best){best=d;closest=e;}
                if(e.Charging&&V.Distance(e.Pos,g.June)<2.22f&&g.DashCD<=0){
                    p.Dash=true;p.Move=Norm(e.Pos-g.June);
                }
            }
            V aim=closest?.Pos??V.Zero;
            if(g.Endangered&&closest==null)foreach(var b in g.Lamps)if(!b.Lit){aim=b.P;break;}
            if(!p.Dash)p.Move=Go(g.June,aim,closest==null?.35f:1.06f);
            if(!g.Wired)p.Wire=closest!=null&&V.Distance(closest.Pos,g.Hum)<2.19f||g.Endangered&&closest!=null;
            else p.Wire=g.PinAge>.63f||g.Looping&&g.PinAge>.38f;
        }
    }
}
#endif
