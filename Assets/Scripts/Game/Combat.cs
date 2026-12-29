using System;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Journey
    {
        int serial,reinforcements,weatherCycle;
        float spawnClock,weatherClock,blackout;
        public int Sent,Kills,Perfects,Reflections,Trips;
        public float Defense;
        public int PackSize => Step.Pack?.Length??0;
        public int LitCount {get {int n=0;foreach(var b in Lamps)if(b.Lit)n++;return n;}}
        public int RequiredLights => Step.Variant==1||Step.Variant==2?2:0;
        public float DefenseGoal => Step.Variant==2?17:0;
        public bool Endangered => Kind==Act.Wave&&LitCount<RequiredLights;
        void ResetEncounter()
        {
            // Identical inputs on a retry must reproduce the same opening arrangement.
            serial=Sent=Kills=reinforcements=weatherCycle=0;
            blackout=Defense=0;spawnClock=.66f;weatherClock=2.86f;
        }
        void StartWave()
        {
            int j=Step.Variant;
            Lamps.Add(new LightPost(new V(-3.94f,j%2==0?-1.24f:.93f)));
            Lamps.Add(new LightPost(new V(3.88f,j%2==0?1.07f:-1.12f),false,true));
            if(j==2||j==1)Lamps.Add(new LightPost(new V(.03f,-3.56f)));
            if(j==3&&!HasHug)Cue(Hint.NoHug,2.8f);
            if(j==4&&!HasCatch)Cue(Hint.NoCatch,2.8f);
        }
        void Spawn(int id)
        {
            if(id<0||id>19||id%5==4)return;
            int seed=serial+Ch*3+(Mode==Mode.Duet?0:Book.step);
            float x=(seed%2==0?1:-1)*(6.25f+.26f*(seed%5));
            V pos=new V(x,-3.72f+(seed*31%9)*.826f);
            if(V.Distance(June,pos)<3)pos.X*=-1;
            int hp=(id==0||id==5||id==11?4:id==2||id==8||id==15?7:5)+Math.Min(5,Round/2);
            if(Campaign&&Ch>5)hp++;
            if(Easy)hp=Math.Max(2,hp-1);
            var e=new Foe(++serial,id,pos,hp);Foes.Add(e);
            Fx(Beat.Wind,pos,1.25f,.61f);
        }
        void Wave(float dt)
        {
            spawnClock-=dt;
            int max=Easy?3:(Step.Pack.Length>6?5:4);
            if(Sent<PackSize&&Foes.Count<max&&(spawnClock<=0||Sent>0&&Foes.Count==0)){
                Spawn(Step.Pack[Sent++]);spawnClock=Sent%3==0?3.28f:1.51f;
            }
            if(Step.Variant==2&&LitCount>=2)Defense=Math.Min(DefenseGoal,Defense+dt);
            if(Endangered)blackout+=dt;else blackout=0;
            if(blackout>5.8f) {blackout=0;Hazard(Danger.Drop,June,V.Zero,1.74f,1.47f,.33f);Cue(Hint.Light);}
            weatherClock-=dt;
            if(weatherClock<=0){
                bool sweep=Step.Variant==3;
                bool gale=Step.Variant==4||Ch>=5&&weatherCycle%3==1;
                if(sweep||gale)Sweep(sweep);
                if(Step.Variant==5 && !HasWait && weatherCycle==0)Disconnect();
                if(Step.Variant==2) {
                    var l=Lamps[(weatherCycle+1)%Lamps.Count];
                    Hazard(Danger.Circle,l.P,V.Zero,1.61f,1.46f,.31f);
                }
                weatherClock=sweep?6.41f:7.25f;weatherCycle++;
            }
            for(int j=Foes.Count-1;j>=0;j--){
                if(j>=Foes.Count)continue;
                UpdateFoe(Foes[j],dt);
                if(Moment!=Moment.Play)return;
            }
            if(Foes.Count==0&&Sent==PackSize) {
                if(Defense<DefenseGoal&&spawnClock<0&&reinforcements<3) {
                    Spawn(Step.Pack[reinforcements++]);spawnClock=3.76f;
                } else if(LitCount>=RequiredLights&&Defense>=DefenseGoal)FinishWave();
            }
        }
        void Sweep(bool high)
        {
            float side=weatherCycle%2==0?-1:1;
            Hazard(high?Danger.Surge:Danger.Gale,new V(side*9.5f,0),new V(-side,0),.4f,1.11f,2.75f,7.1f);
            Emit(Beat.Wind);
        }
        void Hit(Foe e,int amount,bool breakArmor,float stun=0)
        {
            if(e.Hp<=0||e.Age<.14f)return;
            if(e.Guarded&&!breakArmor) { e.Flash=.11f; Cue(Hint.Interrupt,1.09f);return; }
            if(e.Guarded) {e.Armor=0;Fx(Beat.Glass,e.Pos,1.31f);}
            e.Hp-=amount; e.Flash=.155f;
            if(stun>0){
                e.Stun=Math.Max(e.Stun,stun);e.Stage=0;e.Time=0;
                e.Delay=.52f;e.Target=-1;e.Away=false;
            }
            if(e.Hp<=0) {
                Score+=100+Combo*5; Kills++;Gain();
                Fx(Beat.Shatter,e.Pos,1.33f,.55f);
                Foes.Remove(e);
                if(Kills%4==0 && Book.health<Book.Hearts){ Book.health++; Fx(Beat.Heal,June); }
            }
        }
        int ClosestLit(V pos)
        {
            int result=-1;float best=float.MaxValue;
            for(int i=0;i<Lamps.Count;i++) {
                var l=Lamps[i]; if(!l.Lit)continue;
                var d=V.Distance(pos,l.P); if(d<best){best=d;result=i;}
            }
            return result;
        }
        public float Warning(Foe e) => (e.Keeper&&e.Target>=0?2.27f:e.Shooter?1.31f:e.Type==11&&e.Away?.53f:.97f)*(Easy?1.27f:1);
        public float Lane(Foe e) => e.Type==2?1.21f:e.Type==8?.92f:e.Type==12?.81f:.57f;
        void Recover(Foe e,float delay)
        {
            e.Stage=0;e.Delay=delay;e.Time=0;e.Armor=0;e.Away=false;e.Target=-1;e.Hit=e.Snapped=false;e.Round++;
        }
        void UpdateFoe(Foe e,float dt)
        {
            e.Flash=Math.Max(0,e.Flash-dt);e.Stun=Math.Max(0,e.Stun-dt);e.Age+=dt;
            if(e.Stun>0||e.Age<.59f)return;
            e.Time+=dt;
            float distance=V.Distance(e.Pos,June);
            if(e.Stage==0){
                e.Target=e.Keeper?ClosestLit(e.Pos):-1;
                V target=e.Target>=0?Lamps[e.Target].P:June;
                V dir=Norm(target-e.Pos);
                float d=V.Distance(e.Pos,target);
                float desired=e.Target>=0?.68f:e.Shooter?(e.Type==17?3.8f:6.63f):4.38f;
                float speed=(e.Keeper?1.42f:e.Type==11?2.22f:1.73f)+Math.Min(.74f,.052f*Round);
                V steer=dir*(d>desired?1:e.Shooter&&d<desired*.55f?-.72f:.04f);
                foreach(var ally in Foes)if(ally!=e){
                    var w=e.Pos-ally.Pos;
                    if(w.LengthSquared()<1.3f)steer+=Norm(w)*.55f;
                }
                e.Pos=Bound(e.Pos+steer*(speed*dt));e.Face=dir;
                if(e.Time<e.Delay||d>desired+.25f)return;
                e.Stage=1;e.Time=0;e.From=e.Pos;e.Aim=target;
                e.Armor=e.Target>=0?1:0;e.Hit=false;e.Snapped=false;
                if(e.Type==6&&e.Target>=0)Cue(Hint.Interrupt,1.3f);
            }else if(e.Stage==1){
                float warn=Warning(e);
                if(e.Target>=0){
                    var l=Lamps[e.Target];
                    if(!l.Lit){Recover(e,.73f);return;}
                    if(Wired&&Line(l.P,June,Hum)<.86f||Dash>0&&distance<1.52f){
                        bool bowl=e.Type==12;
                        Hit(e,4,true,1.61f);Gain();Fx(Beat.Glass,l.P);
                        if(bowl)for(int i=Foes.Count-1;i>=0;i--){
                            var a=Foes[i];if(a!=e&&V.Distance(a.Pos,l.P)<4.6f)Hit(a,4,true,1.15f);
                        }
                        return;
                    }
                    if(e.Type==6&&distance>1.55f)June=Bound(Towards(June,e.Pos,dt*1.62f));
                    if(e.Time>=warn){
                        l.Broken=true;l.Lit=false;l.Glow=.67f;
                        if(e.Type==16)Hazard(Danger.Ring,l.P,V.Zero,4.83f,.45f,1.51f);
                        if(e.Type==12)Hazard(Danger.Bolt,l.P,Norm(June-l.P),.39f,.31f,2.27f,5.67f);
                        if(Loop==e.Target)Loop=-1;
                        Fx(Beat.Break,l.P);Recover(e,1.06f);
                    }
                    return;
                }
                if(e.Time<warn*.595f) {
                    var aim=Norm(June-e.Pos);
                    if(aim.LengthSquared()>.5f)e.Face=aim;
                    e.Aim=e.Shooter?June:Bound(e.Pos+e.Face*(e.Type==11?6.9f:10.85f));
                }
                if(e.Time<warn)return;
                if(e.Shooter) {Shoot(e);Recover(e,1.674f);return;}
                e.Stage=2;e.Time=0;e.From=e.Pos;e.Previous=0;Emit(Beat.Dash);
            }else {
                V prev=e.Pos;
                float speed=e.Type==2?8.55f:e.Type==11?12.2f:10.72f;
                e.Pos=Towards(e.Pos,e.Aim,speed*dt);
                if(Wired&&!e.Snapped&&Line(e.Pos,Hum,June)<.59f&&V.Distance(Hum,June)>1.86f){
                    e.Snapped=true;
                    if(e.Type==1)Snip();
                    else {Trips++;Gain();Hit(e,4,true,1.02f);Fx(Beat.Slam,e.Pos,1.38f);return;}
                }
                if(!e.Hit && Line(June,prev,e.Pos)<Lane(e)+.27f){
                    e.Hit=true;
                    if(Dash>0){Perfect(e.Pos);Hit(e,4,true,.91f);return;}
                    Damage(e.Pos);
                }
                if(e.Type==2&&e.Time>e.Previous+.18f){
                    Hazard(Danger.Track,prev,V.Zero,.712f,.25f,2.491f);e.Previous=e.Time;
                }
                if(V.Distance(e.Pos,e.Aim)>.035f&&e.Time<1.36f)return;
                if(e.Type==5)Hazard(Danger.Ice,e.Pos,V.Zero,1.32f,.23f,3.26f);
                if(e.Type==8||e.Type==15)Hazard(Danger.Ring,e.Pos,V.Zero,e.Type==8?3.46f:5.1f,.31f,1.31f);
                if(e.Type==11&&!e.Away){
                    e.Away=true;e.Hit=e.Snapped=false;e.Time=0;e.Stage=1;e.Face=Norm(June-e.Pos);e.Aim=Bound(e.Pos+e.Face*6.83f);
                } else Recover(e,1.4f);
            }
        }
        void Shoot(Foe e)
        {
            V d=Norm(e.Aim-e.Pos);if(d==V.Zero)d=e.Face;
            switch(e.Type){
                case 3:
                    float gap=Clamp(e.Aim.X+2.04f*(e.Id%2==0?1:-1),-5,5);
                    Hazard(Danger.Curtain,new V(gap,-5.68f),V.UnitY,2.12f,1.44f,2.6f,4.56f);
                    Hazard(Danger.Bolt,e.Pos,d,.29f,.19f,3.8f,5.22f);break;
                case 7:Hazard(Danger.Plate,e.Pos,d,.47f,.08f,3.64f,6.11f);break;
                case 10:
                    for(int j=0;j<2;j++)Hazard(Danger.Ring,e.Pos,V.Zero,6.9f,.16f+j*.78f,1.82f);break;
                case 13:
                    for(int j=0;j<3;j++)Hazard(Danger.Drop,Bound(e.Aim+Left(d)*((j-1)*2.16f)),V.Zero,1.36f,.85f+j*.37f,.33f);
                    break;
                case 17:Hazard(Danger.Whip,e.Pos,d,4.45f,.63f,2.93f,1.82f);break;
                case 18:
                    for(int j=0;j<4;j++)Hazard(Danger.Drop,Bound(e.Aim+d*((j-1)*1.768f)),V.Zero,1.12f,.96f+j*.32f,.29f);break;
            }
            Emit(Beat.Spark);
        }
        void Perfect(V at)
        {
            if(Slow<=0){Perfects++;Slow=.197f;Gain();Fx(Beat.Perfect,at,1.59f);Cue(Hint.Dodge,.84f);}
        }
    }
}
