using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;
using D=System.Numerics.Vector2;

namespace Porch
{
    public sealed partial class Theatre
    {
        public const float ChildSize=.823f, KeeperSize=1.045f;
        public Vector3 Palm,Tip,Heart,ChildHead,KeeperHead;
        public bool IsHug,IsWaiting;
        public float HugWeight,Reached,HeadTurn;
        Quaternion bodyFacing=Quaternion.identity,childFacing=Quaternion.identity;
        Vector3 watching;
        float liftBlend,repairBlend,lookTilt,remember;
        float Approach(float from,float to,float rate) => Mathf.MoveTowards(from,to,dt*rate);
        static float Bell(float age,float span) => Sin(Mathf.PI*Clamp(age/span));
        static float Ease(float x,float a,float b) => Smooth((x-a)/(b-a));
        Vector3 ApplyArm(Puppet hum,int side,Vector3 target,float weight)
        {
            var upper=hum[side<0?"armL":"armR"];
            var lower=hum[side<0?"elbowL":"elbowR"];
            Vector3 shoulder=upper.position;
            var vector=target-shoulder;float dist=vector.magnitude;
            float a=.56f*KeeperSize,b=.619f*KeeperSize;
            float stretch=Mathf.Clamp(dist/(a+b),1,1.21f);
            a*=stretch;b*=stretch;
            upper.localScale=Vector3.one*Mathf.Lerp(1,stretch,weight);
            Vector3 axis=vector.normalized;
            float reach=Mathf.Clamp(dist,.15f,a+b-.002f);
            Vector3 bend=hum.Root.rotation*V(side*.8f,-.98f,.21f);
            Vector3 tangent=Vector3.ProjectOnPlane(bend,axis).normalized;
            float l=(a*a-b*b+reach*reach)/(2*reach);
            Vector3 joint=shoulder+axis*l+tangent*Mathf.Sqrt(Mathf.Max(0,a*a-l*l));
            Quaternion q1=Quaternion.FromToRotation(Vector3.down,(joint-shoulder).normalized);
            upper.rotation=Quaternion.Slerp(upper.rotation,q1,weight);
            Vector3 goal=shoulder+axis*reach;
            Quaternion q2=Quaternion.FromToRotation(Vector3.down,(goal-joint).normalized);
            lower.rotation=Quaternion.Slerp(lower.rotation,q2,weight);
            return lower.TransformPoint(0,-.62f,0);
        }
        void Partners(Journey g,bool cover,bool board,bool choice,bool stars,bool cut,bool road,bool hug,bool duelEnd)
        {
            var h=shop.Prop("Hum");var j=shop.Prop("June");float local=g?.Local??0,phase=g?.Phase??0;
            bool scene=cover||board||choice||stars||cut||hug||duelEnd;
            bool lost=g!=null&&g.LostTrial&&!hug;
            float now=g?.Time??t;
            bool burn=g?.Moment==Moment.Ignite;
            bool missed=hug&&!g.HasHug;
            bool echo=choice&&g.Ch==2&&!burn;
            remember=echo?Approach(remember,g.Hold,g.Hold>0?2.14f:5.35f):0;
            if(echo&&remember>.01f){hug=true;phase=remember;}
            IsHug=hug&&!missed;IsWaiting=missed;
            float closeness=IsHug?Ease(phase,.36f,1.31f)*(1-Ease(phase,2.55f,3.38f)):0;
            float open=IsHug?Ease(phase,.045f,.54f)*(1-Ease(phase,.83f,1.52f)):0;
            float reach=hug?Ease(phase,.041f,.73f)*(1-Ease(phase,missed?1.43f:2.44f,missed?2.8f:3.18f)):0;
            HugWeight=closeness; Reached=reach;
            bool kneelRoad=road&&g.Reading>0&&g.Route==0&&g.Book.cursor==1;
            bool rideBoard=board&&g.Kind==Act.Mirror&&g.Lifted;
            bool litStage=board&&g.Kind==Act.Mirror;
            bool shoulder=g!=null&&(g.OnShoulders||g.RidingHome||g.Ride>0||rideBoard);
            float desired=g!=null&&g.OnShoulders?Ease(g.ErrandTime,0,.59f):shoulder?(rideBoard?Ease(local,.23f,1.42f):g.RidingHome?Ease(g.Reading,.13f,1.08f):Bell(g.Ride,1.45f)*1.52f):0;
            float lift=liftBlend=scene||snap?Clamp(desired):Approach(liftBlend,Clamp(desired),7);
            float catchH=scene||cover?0:Bell(g.Caught,1.04f);
            float repair=repairBlend=Approach(repairBlend,!scene&&g.Repair>=0&&g.RepairTime>.03f?1:0,4.8f);
            if(scene)repair=repairBlend=0;
            bool mixed=!scene&&g.RepairWrong;
            float wrong=mixed?Bell(Mathf.Max(0,g.RepairTime-1.08f),1.51f):0;
            float recoil=!scene?Clamp(g.Concern*.83f):0;
            float doubt=missed?Ease(phase,.8f,2.18f):0;
            float knee=Clamp(closeness*.93f+open*.72f+repair*.96f+catchH*.72f+(kneelRoad?.77f:0)+recoil*.23f+Bell(lift,1)*.58f);
            var hp=V(1.03f,0,-.13f);var jp=V(-.667f,0,.23f);
            Quaternion yaw=Euler(0,-32),jyaw=Euler(0,48);
            Vector3 watch=jp+Vector3.up*1.64f;
            if(cover){
                hp=V(1.11f,0,-.2f);jp=V(-.31f,0,.705f);watch=jp+Vector3.up*1.38f;
                yaw=Euler(0,-19);jyaw=Euler(0,26);
            }else if(hug){
                hp=V(.57f,0,-.242f);
                var to=V(-.78f,0,.66f).normalized;
                jp=hp+to*Mathf.Lerp(2.25f,missed?1.49f:1.13f,missed?Ease(phase,.2f,1.13f):Ease(phase,.29f,1.28f));
                jp.y=closeness*.045f;
                yaw=Euler(0,-47+28*doubt);jyaw=Euler(0,129-28*doubt);
                watch=Vector3.Lerp(jp+Vector3.up*1.26f,hp+V(1.38f,1.68f,1.66f),doubt);
            }else if(board) {
                hp=V(2.77f,0,.16f);jp=hp+V(-1.24f,0,.42f);
                yaw=Euler(0,-29);jyaw=Euler(0,-41);
                watch=V(-1.21f,1.99f,.6f);
                if(g.Suggestion>=0&&litStage){
                    var n=g.Cabinet.Cells[g.Suggestion];watch=V(-4.1f+n.X,3.58f-n.Y,1);
                }
            }else if(choice||cut||stars||duelEnd){
                float w=burn?Ease(phase,.18f,1.12f):0;
                if(stars) {hp=V(1.01f,0,1.12f);jp=V(-.62f,0,1.19f);yaw=Euler(0,-156);jyaw=Euler(0,157);}
                if(choice){hp=V(.51f,0,.01f);jp=V(-1.23f,0,.61f);}
                watch=stars?V(0,9,-12):jp+Vector3.up*(1.42f-w);
            }else {
                hp=At(g.Hum);jp=At(g.June);
                float height=g.Alert?1.34f:1.26f;
                watch=At(g.Gaze,height);
                D delta=g.Gaze-g.Hum;
                D follow=road&&g.HumSpeed>.1f&&!g.Alert?new D(0,-1):delta;
                if(g.Repair>=0)follow=g.Lamps[g.Repair].P-g.Hum;
                if(g.OnShoulders)follow=g.Heading;
                if(road&&g.Reading>0){follow=g.June-g.Hum;watch=jp+Vector3.up*1.3f;}
                yaw=follow.LengthSquared()>.0001f?Facing(follow):bodyFacing;
                jyaw=road&&g.Reading>0?Facing(g.Hum-g.June):Facing(g.Heading);
                if(g.Wired&&!snap)yaw=bodyFacing;
                if(road&&g.Route==0&&g.Book.cursor==0&&g.Reading>0)watch=jp+Vector3.up*.72f;
                if(shoulder)yaw=jyaw;
            }
            if(!scene){
                float factor=1-Mathf.Exp(-dt*(g.Alert?5.4f:4.82f));
                yaw=snap?yaw:Quaternion.Slerp(bodyFacing,yaw,factor);
                jyaw=snap?jyaw:Quaternion.Slerp(childFacing,jyaw,1-Mathf.Exp(-dt*15.3f));
            }
            bodyFacing=yaw;childFacing=jyaw;
            h.Set(hp,yaw,KeeperSize);
            float hw=scene?0:g.HumWalk,hv=scene?0:g.HumSpeed;
            float walk=scene?0:g.Walk,jv=scene?0:g.JuneSpeed;
            float breath=Sin(t*1.83f);
            h["body"].localPosition=V(0,1.12f-.48f*knee+.017f*breath+.047f*hv*Mathf.Abs(Sin(hw)),.083f*knee);
            h["body"].localRotation=Euler(1.77f+breath*1.63f+knee*16.7f+hv*8.6f+recoil*4.3f-3*wrong,0,Cos(hw)*2.76f*hv);
            // Head gaze is faster than the hips. June can see the danger before Hum takes a step.
            watching=scene||snap?watch:Vector3.Lerp(watching,watch,1-Mathf.Exp(-dt*16));
            var direction=h["body"].InverseTransformDirection(watching-h["head"].position);
            float dx=Clamp(Mathf.Atan2(direction.x,-direction.z)*Mathf.Rad2Deg,-65,65);
            float dy=Clamp(-Mathf.Atan2(direction.y,Mathf.Sqrt(direction.x*direction.x+direction.z*direction.z))*Mathf.Rad2Deg,-23,24);
            float tilt=cover?-7.23f:missed?8*doubt:mixed?-18*wrong:closeness*10-recoil*9;
            lookTilt=scene||snap?tilt:Mathf.Lerp(lookTilt,tilt,1-Mathf.Exp(-dt*7));
            HeadTurn=dx;
            h["head"].localRotation=Euler(dy+breath*1.12f,dx,lookTilt);
            float blink=Sin(t*1.95f)>.991f?.12f:1;
            h["eyes"].localScale=new Vector3(1,(lost?.67f:blink)*(1-.58f*closeness),1);
            Heart=h["lamp"].TransformPoint(V(0,0,.12f));KeeperHead=h["eyes"].position;
            h.Tint(0,lost?.57f:0,lost?0x7ea3cf:0xffffff);
            float dash=!scene&&g.Dash>0?Bell(g.Dash,.2f):0;
            float strike=!scene&&g.Strike>0?Bell(g.Strike,.259f):0;
            float fall=!scene?Bell(g.Airborne,.68f):0;
            var seat=h["body"].TransformPoint(V(-.731f,1.144f,.322f))-Vector3.up*.315f;
            jp=Vector3.Lerp(jp,seat,lift);
            jp=Vector3.Lerp(jp,h.Root.TransformPoint(V(0,.701f,1.18f)),catchH);
            jp.y+=fall*.91f;
            if(lift>0)jyaw=Quaternion.Slerp(jyaw,yaw,lift);
            j.Set(jp,jyaw,ChildSize);
            float jlean=cover||scene?-18:0;
            if(missed)jlean+=doubt*33;
            j["head"].localRotation=Euler(jlean+Cos(t*2.1f)*2.36f+(litStage?14:0),cover?9*Sin(t*.671f):0,missed?-6.3f:0);
            float stagger=!scene?Clamp(g.Flinch/.43f):0;
            j["body"].localRotation=Euler(7.7f*jv+dash*32-11*stagger+fall*21f+8*doubt,0,stagger*14+strike*(g!=null&&g.Combo%2==1?9:-8));
            j["body"].localPosition=V(0,.485f+.011f*Sin(t*3.2f)+.035f*jv*Mathf.Abs(Cos(walk)),0);
            j["scarf"].localRotation=Euler(Sin(t*4)*5+22*jv,0,0);
            j["eyes"].localScale=new Vector3(1,Mathf.Max(.09f,(Sin(t*2.55f+.75f)>.989f?.087f:1)*(1-closeness)),1);
            ChildHead=j["eyes"].position;
            for(int s=-1;s<=1;s+=2){
                string arm=s<0?"armL":"armR",elbow=s<0?"elbowL":"elbowR",thigh=s<0?"thighL":"thighR",shin=s<0?"shinL":"shinR";
                float gait=Sin(walk)*s*jv,hgait=Sin(hw)*s*hv;
                j[thigh].localRotation=Euler(46*gait*(1-lift)-64*lift-18*closeness+dash*s*37-fall*38,0,s*lift*8);
                j[shin].localRotation=Euler(Mathf.Max(0,-gait)*41+63*lift+closeness*28+fall*51);
                float kneeAngle=Mathf.Acos(1-.488f*knee)*Mathf.Rad2Deg;
                h[thigh].localPosition=V(.301f*s,1.124f-.453f*knee,0);
                float upper=hgait*32-kneeAngle*.953f;
                float lower=Mathf.Max(0,-hgait)*34+2*kneeAngle;
                h[thigh].localRotation=Euler(upper,0,s*(1.15f+5.73f*knee));
                h[shin].localRotation=Euler(lower);
                h[s<0?"toeL":"toeR"].rotation=h.Root.rotation*Euler(hgait*8);
                var armT=j[arm];
                float angle=s<0?-57+gait*9-strike*55:-12+28*gait;
                float side=s<0?-13-strike*31:15;
                if(cover&&s<0)angle=-75;
                if(hug) {angle=Mathf.Lerp(s<0?-28:-9,-122+closeness*16,reach);side=s*(11+reach*24);}
                if(kneelRoad&&s<0)angle=-91;
                if(stars)angle=-35;
                if(board&&s<0)angle=-93;
                if(rideBoard&&s>0)angle=-46;
                if(litStage&&!g.HasHug&&s>0)side=76;
                armT.localRotation=Euler(angle+breath*3,0,side);
                float planted=!scene&&g.Wired?1:0;
                h[arm].localScale=Vector3.one;
                h[arm].localRotation=Euler(4+32*hgait-planted*18-(cover&&s<0?16:0),0,s*(12+4*breath+planted*18+wrong*11));
                h[elbow].localRotation=Euler(-23-19*hv-planted*31-(cover&&s<0?23:0)-wrong*31+3*breath);
                Vector3 point=h.Root.TransformPoint(V(.677f*s,1.31f,1.098f));
                float weight=0;
                if(hug&&!missed){
                    point=Vector3.Lerp(h.Root.TransformPoint(V(.961f*s,1.436f,1.144f)),j.Root.position+h.Root.rotation*V(.156f*s,s>0?.652f:.732f,.107f),closeness);
                    weight=Clamp(open+closeness);
                }
                if(lift>0){
                    if(s<0){point=jp+Vector3.up*.55f+j.Root.rotation*V(-.238f,0,.191f);weight=lift;}
                    else {point=h.Root.TransformPoint(V(.456f,1.52f,.965f));weight=lift*.65f;}
                }
                if(catchH>0){point=jp+V(.22f*s,.691f,.13f);weight=catchH;}
                if(!scene&&g.Repair>=0&&s<0){
                    point=At(g.Lamps[g.Repair].P,1.18f+Sin(g.RepairTime*16)*.106f);
                    weight=repair*(1-wrong*.61f);
                }
                if(kneelRoad&&s<0){point=j["tip"].position;weight=.93f;}
                if(!scene&&g.ShieldPulse>0&&s<0){point=At(g.Gaze,1.032f);weight=Bell(g.ShieldPulse,.48f);}
                if(!scene&&g.Meet>0&&s<0&&g.HasHug){point=jp+Vector3.up*.751f;weight=Bell(g.Meet,1.12f);}
                if(weight>.001f)ApplyArm(h,s,point,weight);
            }
            Palm=h["tip"].position;Tip=j["tip"].position;
            j.Tint(stagger*.69f);
            Shadow(hp,1.36f,.846f,.81f);Shadow(jp,.634f,.392f,(1-lift)*.91f);
            fire.Glow(Heart,1.52f,Hex(lost?0x5cb3ff:0xff8b23,.79f+.119f*breath));
            fire.Glow(Tip,.625f,Hex(0xffd563,.741f));
            for(int s=-1;s<=1;s+=2)fire.Glow(h["eyes"].TransformPoint(V(.178f*s,0,.054f)),.241f,Hex(0xffbb48,.56f*blink));
            Shader.SetGlobalVector("_HumLight",LampVector(Heart,1.77f));
            Shader.SetGlobalVector("_GirlLight",LampVector(Tip,1.41f));
        }
    }
}
