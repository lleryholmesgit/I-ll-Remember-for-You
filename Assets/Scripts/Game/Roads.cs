using System;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Journey
    {
        public float Reading,RoadLength,RoadPulse;
        public int Route => Step.Variant;
        public int Milestone => Math.Min(Book.cursor,Math.Max(0,Lamps.Count-1));
        public V Destination => Lamps.Count>0?Lamps[Milestone].P:V.Zero;
        public bool AtPost => V.Distance(June,Destination)<1.95f;
        public bool NeedRepair => Kind==Act.Road && Lamps.Count>0&&Lamps[Milestone].Broken;
        public bool AtHand => V.Distance(Hum,June)<2.25f;
        public bool RidingHome => Kind==Act.Road&&Route==2&&Book.cursor==2&&Reading>0;
        public bool PushingWind => Kind==Act.Road&&(Route==6||Route==7);
        public bool NearClue => V.Distance(June,Clue)<1.26f;
        public V Clue;
        public bool HasClue => Kind==Act.Road&&(Book.found&(1<<(Ch-1)))==0;
        public bool ShowingClue;
        public static readonly Words[] Clues={
            "His work gloves. A little thumbprint in a big one.|工装手套。大拇指上印着一枚小小的指印。",
            "Two tickets. One star punched through both.|两张门票。一颗星星，穿纸而过。",
            "A paper cup. There is no last digit. She made him come back.|一只纸杯。号码少写了一位，她想让他回来。",
            "A green marble. He called it pocket weather.|绿色弹珠。他说，这是装在口袋里的天气。",
            "Red yarn sewn into the cuff of an old gray coat.|红围巾的一缕毛线，缝在灰大衣袖口。",
            "A recipe card. Under 'serves six' he wrote 'or just us two.'|食谱。六人份下面，写着“或者就咱俩”。",
            "A shift slip. The way home is drawn on the back.|交班单。背面画着回家的路。",
            "A note in my handwriting. Left at the creek, right at the sycamore.|我写的便条。小溪左转，悬铃木右转。",
            "Visiting pass. The date's gone soft under my thumb.|探视证。日期已经被我摸花了。",
            "A spare bulb in an egg carton. Just in case.|鸡蛋盒里的一颗备用灯泡。以防万一。"
        };
        void StartRoad()
        {
            int n=Step.Lines.Length;
            RoadLength=6.8f+(n-1)*8.75f;
            Reading=0;ShowingClue=false;RoadPulse=0;ResetLeg();
            weatherClock=3.22f;
            for(int i=0;i<n;i++){
                float side=(Route+i)%2==0?-1:1;
                float x=i==n-1?side*1.06f:side*(2.2f+1.33f*Math.Abs(Sin(Route*13.4f+i*2.76f)));
                var point=new V(x,-RoadLength+(n-1-i)*8.75f);
                bool broken=(Route==1||Route%3==0&&i==1||i==0&&Route%2==0)&&Route!=0&&Ch<8;
                Lamps.Add(new LightPost(point,i<Book.cursor,broken&&i>=Book.cursor));
            }
            Clue=new V(Lamps[0].P.X>0?-4.62f:4.62f,n>=3&&Route!=0?-18.72f:-9.2f);
            June=Book.cursor<=0?new V(-1.32f,2.61f):Lamps[Math.Min(n-1,Book.cursor-1)].P+new V(.79f,-.72f);
            Hum=Bound(June+new V(1.41f,Leads?.866f:-.711f));Gaze=June;
            if(!HasWait&&Route==10&&Book.cursor==0)Disconnect();
            if(!HasMap&&Ch==10&&Book.cursor==0)Cue(Hint.NoWay,3.12f);
            if(!HasGuard&&Ch==8&&Book.cursor==0)Cue(Hint.NoShield,3.12f);
        }
        void Travel(float dt,Pad p)
        {
            if(Reading>0){
                Reading+=dt;
                if(Reading<.54f||(!p.Next&&!p.Wire))return;
                Reading=0;Emit(Beat.Tap);
                if(ShowingClue){ShowingClue=false;return;}
                Book.cursor++;
                Book.moves=Book.assist=Book.words=Book.extra=0;ResetLeg();
                if(Book.cursor>=Step.Lines.Length){Advance();return;}
                Bookmark();return;
            }
            if(HasClue&&NearClue){
                Book.found|=1<<(Ch-1);ShowingClue=true;Reading=.001f;
                Fx(Beat.Heart,Clue);Bookmark();return;
            }
            if(PushingWind||Route==15||Route==16){
                weatherClock-=dt;
                if(weatherClock<=0){
                    if(PushingWind)Sweep(false);
                    else Hazard(Danger.Bolt,June+new V(0,-5.95f),V.UnitY,.371f,.52f,2.33f,4.59f);
                    weatherClock=5.28f;weatherCycle++;
                }
            }
            if(OnJob){Work(dt,p);return;}
            if(!AtPost||Disconnected){
                RoadPulse=0;
                if(!HasWait&&AtPost&&Disconnected)Cue(Hint.Hand,.7f);
                return;
            }
            if(NeedRepair) {
                if(p.Wire&&Lamps[Milestone].Shorted)Fix(Milestone,false);
                if(NeedRepair)return;
            }
            RoadPulse+=dt;
            if(RoadPulse<.4f&& !p.Wire&&!p.Next)return;
            if(V.Distance(Hum,June)>3.76f&&!Leads)return;
            var l=Lamps[Milestone];l.Lit=true;l.Glow=1;
            RoadPulse=0;Reading=.001f;Threats.Clear();
            Fx(Beat.Chime,l.P,1.45f);
        }
    }
}
