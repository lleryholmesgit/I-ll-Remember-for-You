using System;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Journey
    {
        Threat Hazard(Danger kind,V pos,V dir,float extent,float delay,float life,float speed=0)
        {
            var h=new Threat{Kind=kind,P=pos,Origin=pos,Dir=dir,Size=extent,
                Delay=delay*(Easy?1.27f:1),Life=life,Speed=speed,Angle=Angle(dir)};
            Threats.Add(h);return h;
        }
        void Hazards(float dt)
        {
            for(int i=Threats.Count-1;i>=0;i--){
                if(i>=Threats.Count)continue;
                var h=Threats[i];
                h.Age+=dt;
                if(h.Defused||h.Age>=h.Delay+h.Life){Threats.RemoveAt(i);continue;}
                if(!h.Live)continue;
                if(h.Remaining> -dt&&(h.Kind==Danger.Drop||h.Kind==Danger.Ring))Fx(Beat.Slam,h.P,.75f,.32f);
                V previous=h.P;
                float t=h.Age-h.Delay;
                if(h.Kind==Danger.Whip)h.Dir=Polar(h.Angle+t*h.Speed);
                else if(h.Kind==Danger.Horse)h.P=h.Origin+Polar(h.Angle+t*h.Speed)*h.Size;
                else if(h.Kind==Danger.Plate&&!h.Reflected)h.P=h.Origin+h.Dir*(h.Speed*Math.Min(t,h.Life-t));
                else h.P+=h.Dir*(dt*h.Speed);
                bool hit=false;
                float d=V.Distance(June,h.P);
                if(h.Missile){
                    if(h.Reflected){
                        for(int j=Foes.Count-1;j>=0;j--){
                            var e=Foes[j]; if(V.Distance(e.Pos,h.P)>1)continue;
                            Hit(e,6,true,.6f);h.Defused=true;break;
                        }
                        if(Kind==Act.Trial&&V.Distance(h.P,Boss)<1.28f) {
                            DamageBoss(4);h.Defused=true;
                        }
                        continue;
                    }
                    if(Wired&&Line(h.P,Hum,June)<h.Size+.19f){
                        h.Reflected=true;h.Kind=Danger.Bolt;h.Speed=9.04f;Reflections++;
                        h.Dir=Norm(h.Origin-h.P);
                        if(h.Dir==V.Zero)h.Dir=Norm(June-h.P);
                        h.Life+=1.02f;Gain();Fx(Beat.Perfect,h.P,.67f);
                        continue;
                    }
                    if(HasGuard&&!LostTrial&&!Disconnected&&!Pinned&&GuardCD<=0&&d<1.54f&&V.Distance(Hum,June)<3.29f&&V.Dot(h.Dir,June-h.P)>0){
                        GuardCD=5.37f;ShieldPulse=.48f;HitsBlocked++;Gaze=h.P;
                        h.Defused=true;Fx(Beat.Glass,h.P,1.13f,.38f,Hum);Cue(Hint.Block,1.12f);continue;
                    }
                    hit=Line(June,h.P,previous)<h.Size+.274f;
                }else switch(h.Kind){
                    case Danger.Ice:case Danger.Track:case Danger.Drop:case Danger.Circle:
                        hit=d<h.Size+.11f;break;
                    case Danger.Ring:hit=Math.Abs(d-h.Size*h.Progress)<.315f;break;
                    case Danger.Whip:hit=Line(June,h.P-h.Dir*h.Size,h.P+h.Dir*h.Size)<.39f;break;
                    case Danger.Curtain:hit=Math.Abs(June.Y-h.P.Y)<.456f&&Math.Abs(June.X-h.P.X)>h.Size;break;
                    case Danger.Cut:hit=Line(June,h.P,h.P+h.Dir*h.Size)<.67f;break;
                    case Danger.Horse:hit=d<.827f;break;
                    case Danger.Gale:case Danger.Surge:
                        float distance=(June.X-h.P.X)*h.Dir.X;
                        if(distance>0&&distance<1.97f&&Dash<=0&&!h.Hit){
                            bool sky=h.Kind==Danger.Surge;
                            if(sky&&CanCarry || !sky&&HasCatch&&!Disconnected&&!Pinned&&!LostTrial&&CatchCD<=0&&V.Distance(Hum,June)<3.51f){
                                h.Hit=true;Invincible=1.07f;CatchCD=2.22f;
                                if(sky){ Ride=1.45f;Rides++;Cue(Hint.High,1.68f); }
                                else {Caught=1.04f;Catches++;Cue(Hint.Catch,1.3f);}
                                CancelRepair();Fx(Beat.Catch,June,.99f,.62f,Hum);break;
                            }
                        }
                        hit=Math.Abs(distance)<h.Size+.188f;break;
                }
                if(!hit||h.Hit)continue;
                if(Dash>0){
                    Perfect(h.P);h.Hit=true;
                    if(h.Kind==Danger.Horse&&Trial==Trial.King&&Linked){Progress+=.79f;h.Defused=true;Flung++;}
                    if(h.Missile)h.Defused=true;
                } else if(Invincible<=0){
                    bool absorbed=Book.warmth>0;
                    h.Hit=true;Damage(h.P);
                    if(!absorbed&&(h.Kind==Danger.Gale||h.Kind==Danger.Surge)) {
                        Airborne=.68f;Cue(Hint.Fall,1.71f);
                    }
                    if(h.Missile)h.Defused=true;
                }
                if(Moment!=Moment.Play)return;
            }
        }
    }
}
