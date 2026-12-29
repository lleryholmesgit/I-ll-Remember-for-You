using System;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Journey
    {
        public Trial Trial;
        public V Boss,Target,Dock,Focus,RoadAim;
        public float Progress,Goal,DistanceCovered,BeatTime,Open,Alarm,TrialAge,Rotation,HoldPoint,BossFlash,Lock;
        public int Count,MaxCount,Cycle,Flung,Part;
        public bool Linked,Delivered,Missed,LostLight;
        public float Fraction => Clamp((Count+Progress/Math.Max(Goal,.01f))/Math.Max(1,MaxCount));
        public bool InPool => V.Distance(June,Target)<1.22f;
        public bool IsPursuit => Trial==Trial.Lost;
        public int BossId => Trial==Trial.Keeper?4:Trial==Trial.King?14:Trial==Trial.Coat?9:Trial==Trial.Foreman?19:-1;
        public bool Vulnerable => Trial==Trial.Moth||Trial==Trial.Projector&&Open>0;
        public float HorseAngle => TrialAge*.91f;
        public static readonly Words[] BossNames={
            "The Porch Moth|门廊黑蛾","The Last Keeper|最后的管理员","The Carousel King|木马国王",
            "The Projectionist|无脸放映员","The Eye|风眼","The Waiting Coat|最后一件工装",
            "Empty Chairs|空椅子","The Man Still on Shift|永不下班的人","Eleven Miles|十一英里",
            "The Hallway|长廊尽头","The Hush|静默"
        };
        void ResetTrial()
        {
            Progress=Rotation=HoldPoint=TrialAge=Open=Alarm=DistanceCovered=Lock=BossFlash=0;
            Goal=MaxCount=1;BeatTime=1.47f;
            Count=Cycle=Part=Flung=0;Linked=Delivered=Missed=LostLight=false;
            Boss=new V(0,-1.66f);Target=new V(4.31f,.5f);Dock=new V(-4.36f,.71f);
            Focus=RoadAim=V.Zero;Trial=Trial.Moth;
        }
        void StartTrial()
        {
            Trial=(Trial)Step.Variant;
            switch(Trial){
                case Trial.Moth:
                    Goal=Easy?30:43;Lamps.Add(new LightPost(Dock));Lamps.Add(new LightPost(Target));break;
                case Trial.Keeper:
                    Goal=2.57f;MaxCount=2;Dock=new V(-4.04f,.32f);break;
                case Trial.King:
                    Boss=V.Zero;Target=new V(4.37f,0);Dock=-Target;Goal=Tau*1.15f;break;
                case Trial.Projector:
                    MaxCount=3;Goal=11; Target=new V(4.22f,-1.12f); break;
                case Trial.Funnel:
                    MaxCount=4;Goal=1.37f;Target=StormMark(0);break;
                case Trial.Coat:
                    MaxCount=3;Goal=.64f;Dock=new V(-3.71f,-.55f);Target=Platform(0);break;
                case Trial.Chairs:
                    MaxCount=5;Goal=.74f;Target=Seat(0);break;
                case Trial.Foreman:
                    MaxCount=3;Goal=.74f;Dock=new V(0,3.45f);
                    foreach(var v in Banks)Lamps.Add(new LightPost(v,false));
                    Target=Banks[0];break;
                case Trial.Lost:
                    Part=Step.Pack[0];MaxCount=Part==2?3:4;Goal=.68f;
                    Hum=Boss=new V(1.28f,-2.93f);June=new V(-1.41f,3.19f);
                    for(int n=0;n<MaxCount;n++)Lamps.Add(new LightPost(Mile(Part,n),false));
                    Target=Lamps[0].P;
                    break;
                case Trial.Corridor:
                    MaxCount=5;Goal=.51f;Target=Door(0);break;
                case Trial.Last:
                    MaxCount=4;Goal=2.28f;Boss=new V(0,-3.21f);
                    Target=Last(0);
                    for(int n=0;n<4;n++)Lamps.Add(new LightPost(Last(n),false));
                    break;
            }
        }
        static readonly V[] Banks={new V(-5.02f,-.62f),new V(4.89f,-.53f),new V(-1.24f,-3.56f)};
        static readonly int[] Seats={3,0,4,1,2},Doors={2,0,4,1,3};
        public static V SeatPos(int i) => new V(-5.62f+2.81f*i,1.49f+1.164f*Cos(i*1.6f));
        public static V DoorPos(int i) => new V(-5.8f+2.9f*i,-.29f+i%2*2.74f);
        static V Seat(int i) => SeatPos(Seats[i]);
        static V Door(int i) => DoorPos(Doors[i]);
        static V StormMark(int i) => Polar(-1.16f+i*1.77f)*new V(5.18f,3.46f);
        static V Last(int i) => new V(i==0||i==3?-4.26f:4.26f,i<2?-1.31f:2.19f);
        static V Platform(int i) => new V(i==0?-4.18f:i==1?3.94f:0,i==1?-.615f:2.172f);
        static V Mile(int part,int i) => new V((i+part)%2==0?-4.35f:4.35f,3.02f*Cos(.53f+i*1.88f+part*.84f));
        void SnapAnchor()
        {
            if((Trial==Trial.Keeper||Trial==Trial.King)&&V.Distance(June,Dock)<1.87f)Hum=Dock;
        }
        void DamageBoss(float force)
        {
            if(!Vulnerable)return;
            BossFlash=.144f;Progress=Math.Min(Goal,Progress+force);
        }
        void BossWire()
        {
            if(Vulnerable&&Line(Boss,Hum,June)<1.94f)DamageBoss(7);
        }
        void Challenge(float dt,Pad p)
        {
            TrialAge+=dt;BeatTime-=dt;Open=Math.Max(0,Open-dt);
            BossFlash=Math.Max(0,BossFlash-dt);Alarm=Math.Max(0,Alarm-dt);
            switch(Trial){
                case Trial.Moth:
                    Boss=new V(3.51f*Sin(TrialAge*.67f),-1.53f+1.68f*Sin(TrialAge*1.16f));
                    if(BeatTime<=0){
                        if(Cycle%3==1)Hazard(Danger.Ring,Boss,V.Zero,8.64f,1.02f,2.09f);
                        else Fan(3,.37f,4.65f);
                        Cycle++;BeatTime=2.54f;
                    }
                    break;
                case Trial.Keeper:
                    bool anchored=Wired&&V.Distance(Hum,Dock)<1.32f;
                    Target=new V(4.32f+.71f*Sin(TrialAge*1.38f),1.83f*Sin(TrialAge*(Count==0?.56f:1.27f)));
                    if(anchored&&InPool)Progress+=dt;
                    else if(Progress>0){LostLight=true;Progress=Math.Max(0,Progress-dt*.21f);}
                    if(BeatTime<=0){
                        Hazard(Danger.Curtain,new V(Target.X*.68f,-5.42f),V.UnitY,2.49f,1.36f,2.69f,4.28f);
                        BeatTime=4.14f;
                    }
                    break;
                case Trial.King:
                    if(!Wired||V.Distance(Hum,Dock)>1.42f){ Linked=false;Rotation=0; }
                    if(!Linked&&Wired&&V.Distance(Hum,Dock)<1.42f&&June.X>1.84f&&Line(V.Zero,June,Hum)<1.18f){
                        Linked=true;Rotation=Angle(June);Fx(Beat.Latch,V.Zero);
                    }
                    if(Linked){
                        float a=Angle(June),step=Wrap(a-Rotation);Rotation=a;
                        if(June.Length()>2.91f&&Math.Abs(step)<.37f) {
                            DistanceCovered+=step;
                            Progress=Math.Max(Progress,Math.Abs(DistanceCovered)+Flung*.79f);
                        }
                    }
                    if(BeatTime<=0){
                        for(int i=0;i<3;i++)Hazard(Danger.Horse,V.Zero,Polar(i*Tau/3+HorseAngle),4.09f,.95f,5.34f,1.07f);
                        BeatTime=6.41f;
                    }
                    break;
                case Trial.Projector:
                    if(Open<=0){
                        if(InPool)HoldPoint+=dt;
                        else HoldPoint=Math.Max(0,HoldPoint-dt);
                        if(HoldPoint>.76f){Open=5;HoldPoint=0;Fx(Beat.Glass,Boss,2);Cue(Hint.Open);}
                    }
                    Boss=new V(2.03f*Sin(TrialAge*.5f),-1.281f);
                    if(BeatTime<=0){
                        V track=Norm(June-Boss);
                        Hazard(Danger.Cut,Boss,track,10,1.13f,.38f);
                        Fan(3,.49f,4.53f);BeatTime=Open>0?3.71f:2.4f;
                    }
                    break;
                case Trial.Funnel:
                    Boss=new V(2.71f*Sin(TrialAge*.83f),1.53f*Sin(TrialAge*1.2f));
                    if(InPool)Progress+=dt;
                    if(V.Distance(June,Boss)<1.34f&&Dash<=0)Damage(Boss);
                    if(BeatTime<=0){Sweep(false);weatherCycle++;BeatTime=4.39f;}
                    break;
                case Trial.Coat:
                    float arrival=TrialAge%4.23f;
                    Open=arrival>=1.12f&&arrival<3.72f?1:0;
                    if(InPool&&Open>0)Progress+=dt;
                    if(BeatTime<=0){
                        Hazard(Danger.Ring,Boss,V.Zero,8.74f,.8f,2.71f);BeatTime=4.23f;
                        if(Cycle++>Count)Missed=true;
                        Emit(Beat.Wind);
                    }
                    break;
                case Trial.Chairs:
                    if(InPool)Progress+=dt;
                    if(BeatTime<=0) {
                        Hazard(Danger.Plate,Boss,Norm(June-Boss),.53f,.31f,3.36f,5.74f);
                        Hazard(Danger.Drop,June,V.Zero,1.27f,1.64f,.48f);BeatTime=2.56f;
                    }
                    break;
                case Trial.Foreman:
                    if(!Linked&&Wired&&Line(Banks[Count],Hum,June)<.93f){
                        Linked=true;Lamps[Count].Lit=true;Target=Dock;Emit(Beat.Phone);Cue(Hint.Light);
                    }
                    if(Linked&&InPool)Progress+=dt;
                    if(Linked&&Flinch>.42f)Missed=true;
                    if(BeatTime<=0){
                        Hazard(Danger.Drop,June,V.Zero,1.55f,1.49f,.32f);
                        Fan(2,.4f,4.37f);BeatTime=3.12f;
                    }
                    break;
                case Trial.Lost: LeadHome(dt);break;
                case Trial.Corridor:
                    if(InPool)Progress+=dt;
                    if(BeatTime<=0){
                        Hazard(Danger.Curtain,new V(Target.X,-5.67f),V.UnitY,2.19f,1.06f,3.05f,3.75f);
                        BeatTime=3.54f;
                    }
                    break;
                case Trial.Last:
                    if(InPool||Wired&&Line(Target,Hum,June)<.72f)Progress+=dt;
                    if(BeatTime<=0){
                        if(Cycle%2==0)Fan(5,.33f,4.18f);
                        else if(Cycle%4==1)Sweep(true);
                        else {Sweep(false);weatherCycle++;}
                        Cycle++;BeatTime=2.95f;
                    }
                    break;
            }
            if(Progress<Goal||Moment!=Moment.Play)return;
            if(Trial==Trial.Last)Lamps[Count].Lit=true;
            Count++;Progress=0;Open=0;Score+=250;Gain();Fx(Beat.Chime,Target,1.9f);
            if(Count>=MaxCount) {
                bool earned=Trial==Trial.Keeper&&!LostLight||Trial==Trial.King&&Flung>0||
                    Trial==Trial.Foreman&&!Missed||Trial==Trial.Coat&&!Missed&&Cycle<=3;
                if(earned)Book.found|=1<<(Ch-1);
                if(Trial==Trial.Lost){Threats.Clear();Concern=0;}
                if(Trial==Trial.Lost&&Part==2)FinishWave();
                else {Threats.Clear();SetMoment(Moment.Reveal);Emit(Beat.Heart);}
                return;
            }
            switch(Trial){
                case Trial.Keeper:HoldPoint=0;break;
                case Trial.Projector:Target=Count==1?new V(-4.87f,1.63f):new V(4.62f,2.63f);break;
                case Trial.Funnel:Target=StormMark(Count);break;
                case Trial.Coat:Target=Platform(Count);break;
                case Trial.Chairs:Target=Seat(Count);break;
                case Trial.Foreman:Linked=false;Target=Banks[Count];break;
                case Trial.Lost:Linked=false;Target=Lamps[Count].P;Alarm=1.18f;break;
                case Trial.Corridor:Target=Door(Count);break;
                case Trial.Last:Target=Last(Count);break;
            }
        }
        void Fan(int n,float spread,float speed)
        {
            float a=Angle(June-Boss);
            for(int i=0;i<n;i++)Hazard(Danger.Bolt,Boss,Polar(a+(i-(n-1)*.5f)*spread),.284f,.613f,3.36f,speed);
            Emit(Beat.Spark);
        }
        void LeadHome(float dt)
        {
            var old=Hum;
            Gaze=Linked?Target:June;
            if(!Linked){
                if(InPool)HoldPoint+=dt;else HoldPoint=0;
                if(HoldPoint>.53f){
                    Linked=true;Lamps[Count].Lit=true;HoldPoint=0;
                    Fx(Beat.Latch,Target,1.24f);Alarm=.2f;
                }else if(Alarm<=0) {
                    Hum=Towards(Hum,June,dt*(1.3f+.23f*Part));
                    if(V.Distance(Hum,June)<1.07f&&Dash<=0)Damage(Hum);
                    if(BeatTime<=0){
                        Focus=June;RoadAim=Norm(Focus-Hum);
                        Hazard(Danger.Cut,Hum,RoadAim,8.4f,1.2f,.39f);
                        BeatTime=3.11f;
                        if(Part>0)Hazard(Danger.Drop,June,V.Zero,1.41f,1.85f,.36f);
                    }
                }
            }else{
                Hum=Towards(Hum,Target,dt*(3.71f+.52f*Part));
                if(V.Distance(Hum,Target)<1.06f)Progress+=dt;
            }
            HumSpeed=Clamp(V.Distance(Hum,old)/(dt*3.76f));HumWalk+=V.Distance(Hum,old)*2.23f;
            Boss=Hum;
        }
    }
}
