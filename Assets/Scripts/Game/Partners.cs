using System;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Journey
    {
        public int Repair=-1,Loop=-1;
        public float RepairTime,RepairWait,LoopTime,Recall,PinAge,Meet,ShieldPulse,Harmony;
        public bool RepairWrong,Alert;
        public V RepairSpot,RecallFrom,RecallTo;
        public V ArcTip;
        public int HitsBlocked,Catches,Rides,Chains,SafeHands;
        float sinceHit,detachedTime;
        bool strong;
        public bool Wired => Pinned&&Recall<=0&&!Disconnected;
        public bool Looping => Wired&&Loop>=0&&Loop<Lamps.Count&&LoopTime>0;
        public V Corner => Looping?Lamps[Loop].P:Hum;
        public bool InLoop(V pos) => Looping&&Inside(pos,Hum,Corner,June);
        public float DashCost => HasGift(Power.Boots)?.65f:.92f;
        public bool NeedHand => Disconnected&&!LostTrial;
        public bool CanPin => PinCD<=0&&Recall<=0&&!LostTrial;
        public bool CanCarry => HasHug&&!Pinned&&!Disconnected&&!LostTrial&&V.Distance(June,Hum)<3.1f;
        public V Bound(V value)
        {
            bool road=Kind==Act.Road;
            if(OnJob)return new V(Clamp(value.X,-5.65f,5.65f),Clamp(value.Y,-15.433f,-6.12f));
            return new V(Clamp(value.X,road?-6.85f:-8,road?6.85f:8),Clamp(value.Y,road?-RoadLength-1:-4.7f,4.85f));
        }
        void ResetWire()
        {
            Repair=Loop=-1;RepairTime=RepairWait=LoopTime=Recall=PinAge=Meet=ShieldPulse=Harmony=0;
            sinceHit=detachedTime=0;strong=Alert=RepairWrong=false;ArcTip=June;
        }
        void Move(float dt,Pad p)
        {
            Invincible=Math.Max(0,Invincible-dt);Flinch=Math.Max(0,Flinch-dt);
            Concern=Math.Max(0,Concern-dt);Strike=Math.Max(0,Strike-dt);sinceHit+=dt;
            SwingCD=Math.Max(0,SwingCD-dt);ComboCD=Math.Max(0,ComboCD-dt);PinCD=Math.Max(0,PinCD-dt);
            ShieldPulse=Math.Max(0,ShieldPulse-dt);WarmPulse=Math.Max(0,WarmPulse-dt);
            GuardCD=Math.Max(0,GuardCD-dt);CatchCD=Math.Max(0,CatchCD-dt);
            DashCD=Math.Max(0,DashCD-dt);Ride=Math.Max(0,Ride-dt);
            Caught=Math.Max(0,Caught-dt);Airborne=Math.Max(0,Airborne-dt);
            Harmony=Math.Max(0,Harmony-dt);Meet=Math.Max(0,Meet-dt);
            RepairWait=Math.Max(0,RepairWait-dt);
            if(LoopTime>0){LoopTime-=dt;if(LoopTime<=0)Loop=-1;}
            foreach(var light in Lamps)light.Glow=Math.Max(0,light.Glow-dt);
            var input=p.Move;if(input.LengthSquared()>1)input=Norm(input);
            if(input.LengthSquared()>.01f)Heading=Norm(input);
            if(p.Dash&&DashCD<=0&&Ride<=0&&Caught<=0&&!OnShoulders){
                Dash=.2f;DashHeading=Heading;DashCD=DashCost;Invincible=Math.Max(Invincible,.285f);
                Fx(Beat.Dash,June,1,.37f,Bound(June+DashHeading*2.98f));
            }
            var oldJune=June;
            bool locked=Kind==Act.Road&&Reading>0;
            var delta=Dash>0?DashHeading*15.5f:input*(Kind==Act.Road?4.72f:5.08f);
            if(Ride>0||Caught>0)delta*=.42f;
            if(Airborne>0)delta*=.18f;
            if(!locked)June=Bound(June+delta*dt);
            JuneSpeed=Clamp(V.Distance(June,oldJune)/(dt*4.76f));
            Walk+=V.Distance(June,oldJune)*2.69f;
            Dash=Math.Max(0,Dash-dt);
            if(Kind==Act.Road||LostTrial){
                if(NeedHand&&p.Wire)TakeHand();
                return;
            }
            if(p.Wire&&CanPin){
                if(NeedHand)TakeHand();
                else if(Wired)Pull();
                else Plant();
            }
            if(Recall>0){
                Recall=Math.Max(0,Recall-dt);
                Hum=V.Lerp(RecallFrom,RecallTo,Smooth(1-Recall/.286f));
                Gaze=June;
                if(Recall<=0)LandRecall();
            }
            if(Wired){
                PinAge+=dt;
                for(int i=0;i<Lamps.Count;i++){
                    var l=Lamps[i];
                    if(Line(l.P,Hum,June)>.7f||V.Distance(l.P,Hum)<.91f)continue;
                    if(!l.Lit||l.Broken||l.Shorted) {
                        Fix(i,false); Cue(Hint.Light);
                    }
                    if(Loop!=i) { Loop=i;LoopTime=HasGift(Power.Circuit)?8:6;Fx(Beat.Latch,l.P); }
                    else LoopTime=HasGift(Power.Circuit)?8:6;
                }
            }
            if(Kind==Act.Circle)return;
            if(p.Attack&&SwingCD<=0&&Dash<=0&&Ride<=0&&Caught<=0)Attack();
        }
        void Plant()
        {
            CancelRepair();Pinned=true; PinAge=0;PinCD=.23f;Loop=-1;LoopTime=0;
            if(Kind==Act.Circle){Fx(Beat.Slam,Hum,1.8f);return;}
            if(Kind==Act.Trial)SnapAnchor();
            Fx(Beat.Slam,Hum,2.32f);
            for(int j=Foes.Count-1;j>=0;j--){
                var e=Foes[j];
                if(V.Distance(e.Pos,Hum)<2.39f)Hit(e,2,true,.71f);
            }
        }
        void Pull()
        {
            if(Kind==Act.Circle){CheckCircuit();return;}
            var target=June;
            int loops=0;
            for(int i=Foes.Count-1;i>=0;i--){
                var e=Foes[i];
                bool inLoop=InLoop(e.Pos);
                if(inLoop)loops++;
                if(inLoop||Line(e.Pos,Hum,June)<1.08f)Hit(e,inLoop?8:3,true,.65f);
            }
            if(loops>0) {
                Gain();Fx(Beat.Arc,Hum,1,.51f,Corner);
                Fx(Beat.Arc,Corner,1,.51f,June,false);Cue(Hint.Matched);
            }
            if(Kind==Act.Trial)BossWire();
            strong=Book.charge==3;
            if(strong)Book.charge=0;
            Pinned=false;Loop=-1;CancelRepair();PinCD=.55f;
            RecallFrom=Hum;
            RecallTo=Bound(target+Norm(Hum-target)*.98f);Recall=.286f;
            Fx(Beat.Call,Hum,1,.286f,June);
        }
        void LandRecall()
        {
            float radius=strong?3.91f:2.24f;
            Fx(Beat.Slam,Hum,radius);
            if(strong&&!Book.Lost(1)&&Book.health<Book.Hearts) {
                Book.health++;Fx(Beat.Heal,June);Cue(Hint.Fix);
            }
            if(strong&&Book.Lost(1)&&StreakNotice==0) { Cue(Hint.NoTorch);StreakNotice=1; }
            for(int i=Foes.Count-1;i>=0;i--)if(V.Distance(Foes[i].Pos,Hum)<=radius)Hit(Foes[i],strong?5:2,true,.44f);
            foreach(var h in Threats)if(h.Missile && V.Distance(h.P,Hum)<=radius)h.Defused=true;
            if(Kind==Act.Trial&&V.Distance(Boss,Hum)<radius+1)DamageBoss(strong?6:3);
        }
        void Disconnect()
        {
            if(Pinned||Disconnected||Recall>0||LostTrial)return;
            CancelRepair();Disconnected=true;detachedTime=0;Loop=-1;
            Fx(Beat.Break,Hum,1,.35f,June);Cue(Hint.LostWire,2.5f);
        }
        void TakeHand()
        {
            if(!Disconnected)return;
            if(V.Distance(Hum,June)>2.25f){ Cue(Hint.Hand);return; }
            Disconnected=false;Meet=1.12f;PinCD=.2f;SafeHands++;
            Fx(Beat.Latch,June,1.68f,.68f,Hum);Cue(Hint.Reconnect);
        }
        void Snip()
        {
            Pinned=false;Loop=-1;PinCD=.68f;
            if(!HasWait)Disconnect();
            else {Fx(Beat.Break,Hum,1,.35f,June);Cue(Hint.Snipped);}
        }
        void Gain() { Book.charge=Math.Min(3,Book.charge+1); }
        public int StreakNotice;
        void Attack()
        {
            Foe next=null;float range=float.MaxValue;
            foreach(var e in Foes){
                float d=V.Distance(e.Pos,June);
                float score=d+(e.Winding?-.28f:0);
                if(score<range&&e.Age>.29f){next=e;range=score;}
            }
            Combo=ComboCD>0?Combo%4+1:1; Strikes++;
            ComboCD=.91f;SwingCD=Combo==4?.475f:.298f;Strike=.259f;
            bool last=Combo==4,arc=last&&HasSong;
            float reach=last?3.44f:2.76f;
            V spot=next!=null?next.Pos:Kind==Act.Trial?Boss:June+Heading*reach;
            var facing=Norm(spot-June);
            if(facing.LengthSquared()>.01f)Heading=facing;
            ArcTip=Towards(June,spot,reach);
            Fx(last?Beat.Arc:Beat.Hit,June,reach,.224f,ArcTip);
            if(next!=null&&V.Distance(next.Pos,June)<reach+.32f) {
                bool duet=Combo==3&&HasGift(Power.Duet)&&Pinned&&V.Distance(Hum,next.Pos)<4.7f;
                if(duet)Fx(Beat.Arc,Hum,2,.31f,next.Pos);
                Hit(next,(last?3:1)+(duet?3:0),false,last?.33f:0);
                if(arc){
                    Harmony=.47f;
                    for(int i=Foes.Count-1;i>=0;i--){
                        var e=Foes[i];
                        if(e==next||V.Distance(e.Pos,spot)>4.35f)continue;
                        Chains++;Fx(Beat.Arc,spot,.83f,.34f,e.Pos,false);
                        Hit(e,2,false,.18f);
                    }
                }
                if(last)Gain();
            }
            if(Kind==Act.Trial&&V.Distance(Boss,June)<reach+1.05f) {
                DamageBoss(last?4:1);
                if(last)Gain();
            }
        }
        void Damage(V source)
        {
            if(Invincible>0||Moment!=Moment.Play||Kind==Act.Circle||Ride>0||Caught>0)return;
            if(Book.warmth>0) {
                Book.warmth=0;WarmPulse=.55f;Invincible=1.18f;Fx(Beat.Heart,June,1.8f);Cue(Hint.Warm);return;
            }
            if(Book.snack&&Book.health<=1 && !Book.Lost(6)){
                Book.snack=false;Book.health=Math.Min(Book.Hearts,Book.health+2);
                Fx(Beat.Heal,June);Cue(Hint.Ration);
            }
            if(LastResort&&Hold>0){Hold=0;released=false;}
            Book.health--;Flinch=.43f;Invincible=Easy?2.25f:1.28f;Concern=1.37f;sinceHit=0;
            CancelRepair(); Gaze=June;
            if(!LostTrial&&!Pinned&&!Disconnected&&Recall<=0)
                Hum=Bound(Towards(Hum,June,Clamp(V.Distance(Hum,June)-.96f,0,.22f)));
            Fx(Beat.Hurt,June,1.38f);
            if(Book.health<=0){ SetMoment(Moment.Fall);Threats.Clear(); }
        }
        void Think(float dt)
        {
            // An anchor belongs to the player. Reactions turn the head and lean the
            // torso without silently moving a working circuit or stealing controls.
            if(LostTrial || Recall>0)return;
            V old=Hum;
            float danger=float.MaxValue;V look=June;
            foreach(var e in Foes){
                float d=V.Distance(e.Pos,June)+(e.Charging?-7:e.Winding?-5:0);
                if(d<danger){danger=d;look=e.Pos;}
            }
            foreach(var h in Threats){
                if(h.Hit||h.Reflected||h.Defused)continue;
                float d=V.Distance(h.P,June)-(h.Missile?4.4f:Math.Abs(h.Remaining)<.74f?6:2);
                if(d<danger){danger=d;look=h.P;}
            }
            if(Kind==Act.Trial&&danger>4.5f){look=Boss;danger=3;}
            Alert=danger<6.42f;
            Gaze=Concern>0||Meet>0?June:Alert?look:Repair>=0?Lamps[Repair].P:June;
            if(Pinned) {HumSpeed=0;return;}
            float gap=V.Distance(Hum,June);
            if(!HasWait&&!Disconnected&&gap>6.72f&&Kind!=Act.Circle)Disconnect();
            if(Disconnected){
                detachedTime+=dt;
                V ahead=Kind==Act.Road?new V(1.37f,-RoadLength):new V(3.97f*Sin(Time*.53f),-2.8f);
                Hum=Towards(Hum,Concern>0?June:ahead,dt*(Concern>0?4.51f:1.49f));
                if(Concern<=0)Gaze=ahead;
            } else if(Concern>0 || Meet>0){
                CancelRepair();
                Hum=Towards(Hum,June,Math.Min(Math.Max(0,gap-.94f),dt*7.56f));Gaze=June;
            } else if(OnShoulders){
                CancelRepair();Hum=Towards(Hum,June,dt*6.31f);Gaze=Fixture(StepGoal);
            } else if(Kind!=Act.Circle && !OnJob && StepRepair(dt,gap)){
                if(!Alert&&Repair>=0)Gaze=Lamps[Repair].P;
            } else {
                bool road=Kind==Act.Road;
                var offset=road?new V(1.28f,Leads?.9f:-.76f):new V(1.51f,-.39f);
                if(June.X>5.41f)offset.X=-offset.X;
                var goal=Bound(June+offset);
                if(Kind==Act.Circle)goal=Bound(June+new V(1.15f,.13f));
                Hum=Towards(Hum,goal,dt*(gap>3?6.66f:4.51f));
            }
            Hum=Bound(Hum);
            float dist=V.Distance(Hum,old);HumSpeed=Clamp(dist/(dt*4.32f));HumWalk+=dist*2.38f;
        }
        void CancelRepair()
        {
            if(Repair>=0&&Repair<Lamps.Count)Lamps[Repair].Busy=false;
            Repair=-1;RepairTime=0;RepairWrong=false;
        }
        bool StepRepair(float dt,float gap)
        {
            if(Repair>=0&&(!Lamps[Repair].Broken&&Lamps[Repair].Lit||gap>7.1f))CancelRepair();
            if(Repair<0&&RepairWait<=0&&gap<5.8f&&Ride<=0){
                float closest=2.94f;
                for(int i=0;i<Lamps.Count;i++){
                    var l=Lamps[i]; if(!l.Broken||l.Busy)continue;
                    float d=Math.Min(V.Distance(l.P,Hum),V.Distance(l.P,June)*1.12f);
                    if(d>=closest)continue;
                    closest=d;Repair=i;
                }
                if(Repair>=0) {
                    var l=Lamps[Repair];l.Busy=true;
                    var side=Hum.X<l.P.X?-1:1;
                    RepairSpot=Bound(l.P+new V(side*1.075f,-.59f));
                    RepairTime=0;
                }
            }
            if(Repair<0)return false;
            var post=Lamps[Repair]; Hum=Towards(Hum,RepairSpot,dt*4.28f);
            if(V.Distance(Hum,RepairSpot)>.035f)return true;
            RepairTime+=dt;
            if(RepairTime>=.64f && RepairTime-dt<.64f)Emit(Beat.Click);
            // Every fifth service visit, starting with the second. Reproducible on
            // retry. A crossed lead is temporary and never injures the child.
            if(RepairTime>=1.08f&&!post.Shorted&&(Book.repairs%5==1||Kind==Act.Road&&Step.Variant==1&&Book.cursor==1&&Book.badRepairs==0)){
                post.Shorted=true;RepairWrong=true;Book.badRepairs++;post.Glow=1;
                Fx(Beat.Wrong,post.P,1.46f);Cue(Hint.Short,1.48f);
            }
            if(RepairTime>=(post.Shorted?2.64f:1.22f)){
                int id=Repair;Fix(id,true);RepairWait=.53f;CancelRepair();
            }
            return true;
        }
        void Fix(int i,bool byHum)
        {
            var l=Lamps[i];
            if(!l.Broken&&l.Lit&&!l.Shorted)return;
            l.Lit=true;l.Broken=l.Shorted=l.Busy=false;l.Glow=1.09f;
            if(byHum)Book.repairs++;
            if(Combat)Gain();
            Fx(Beat.Chime,l.P,1.16f);
            if(byHum)Cue(Hint.Mended,1.12f);
        }
    }
}
