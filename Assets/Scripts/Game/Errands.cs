using System;
using V=System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    // These actions take place halfway down a street, in direct control of June.
    // Their progress is part of the same checkpoint as the conversations on the road.
    public enum Errand { None, Post, Stars, Key, Drive, Shelter, Train, Table, Grid, Rooms }
    public sealed partial class Journey
    {
        public Errand Job {
            get {
                if(Kind!=Act.Road||Book.cursor!=1)return Errand.None;
                switch(Route){
                    case 1:return Errand.Post;
                    case 2:return Errand.Stars;
                    case 3:return Errand.Key;
                    case 4:return Errand.Drive;
                    case 6:return Errand.Shelter;
                    case 8:return Errand.Train;
                    case 11:return Errand.Table;
                    case 12:return Errand.Grid;
                    case 14:return Errand.Rooms;
                    default:return Errand.None;
                }
            }
        }
        static readonly int[][] Path={
            Array.Empty<int>(),new[]{0,3,0,1},new[]{0,1,2,3,4,5},new[]{0,1,2},
            new[]{1,3,2,0,3},new[]{0,2,1,3},new[]{2,0,3,1},new[]{2,0,3,1},
            new[]{1,2,0,3},new[]{0,2,3,1}
        };
        static readonly Words[][] Directions={
            Array.Empty<Words>(),
            new Words[]{
                "Pick up the letters by the yellow mailbag.|在黄色邮袋旁取信。",
                "For Mrs. Penn. Look for a blue mailbox.|佩恩太太的信。找蓝色信箱。",
                "One letter left in the bag.|邮袋里还有一封信。",
                "Return to sender. Find the box with the raised flag.|原址退回。找那只升起小旗的信箱。"},
            new Words[]{"Steer Hum under the six hanging stars.|坐稳了！带 Hum 摘下六颗高处的星星。"},
            new Words[]{"Run alongside the horse with the gold key and wind it down.|追上戴着金钥匙的木马，替它松开发条。"},
            new Words[]{"Find Rose in the headlights while the light is on.|车灯里闪过一个女孩。趁灯亮，去她身边。"},
            new Words[]{"Reach the blue shelter before the next gust. Stay close to Hum.|趁下一阵风来前进入蓝色避风圈，别离 Hum 太远。"},
            new Words[]{
                "Ellen arrived at half past five. Find her train.|艾伦五点半到站。找她那班车。",
                "Her father's train was due half an hour later.|父亲的车本该半小时后进站。",
                "Delayed 45 minutes. Which train did she check next?|晚点四十五分钟。她又等到几点？",
                "The station closed at eight. Ellen was still here.|八点，车站关门。她还在这里。"},
            new Words[]{
                "Walter gets the left window seat. Look for the moon.|沃尔特坐左边的窗边座。找左边的月亮。",
                "Rose sits directly across from Walter.|萝丝坐在沃尔特正对面。",
                "Ellen sits next to Walter, on the side by the window.|艾伦挨着沃尔特，也靠着窗。",
                "June saves the last seat. A plate for her, too.|最后一个座位，留给 June。也给她一只盘子。"},
            new Words[]{
                "First, answer the call at the telephone.|先去接响铃的电话。",
                "The hospital needs power. Find the white cross.|医院急需送电。找白色十字。",
                "Then reconnect the railway at the clock.|再到时钟旁，接通铁路的电。",
                "One light left. The little house on the right.|就剩一盏灯了。右边那栋小房子。"},
            new Words[]{
                "Start at room 3. His old work shirt is still there.|从三号房找起。他的旧工装还在。",
                "Add the two buttons sewn on the cuff.|往前数。袖口有两颗新缝上的纽扣。",
                "Two more. There's a child's drawing on the door.|再加二。门上有幅孩子画的画。",
                "Follow the drawing. Two little stars, two doors farther.|顺着画走。两颗星星，再往前数两间。"}
        };
        public int JobCount => Path[(int)Job].Length;
        public int Fixtures => Job==Errand.Stars?6:Job==Errand.Key?3:4;
        public bool OnJob => Job!=Errand.None&&Book.extra<JobCount&&Reading<=0;
        public bool OnShoulders => OnJob&&Job==Errand.Stars&&HasHug;
        public bool ByFoot => Job==Errand.Stars||Job==Errand.Shelter;
        public Words Instruction => Directions[(int)Job][Math.Min(Book.extra,Directions[(int)Job].Length-1)];
        public int StepGoal {
            get {
                if(!OnJob)return -1;
                if(Job!=Errand.Stars)return Path[(int)Job][Book.extra];
                int target=-1;
                float best=float.MaxValue;
                for(int i=0;i<6;i++){
                    if((Book.words&(1<<i))!=0)continue;
                    float d=V.DistanceSquared(June,Fixture(i));
                    if(d<best){target=i;best=d;}
                }
                return target;
            }
        }
        public float ErrandTime,LastTouch,MissedTouch,JobDelay,CarouselAngle;
        public bool JobHint;
        public bool JobGlow => Job!=Errand.Drive||ErrandTime%4.7f<3.29f||JobHint||Easy;
        public bool ShowAnswer => JobHint||Easy||Job==Errand.Key||Job==Errand.Shelter||Job==Errand.Drive&&JobGlow;
        public bool Used(int id) => (Book.words&(1<<id))!=0;
        public V Fixture(int i)
        {
            var center=new V(0,-11.25f);
            if(Job==Errand.Key){
                float a=Tau*i/3+CarouselAngle;
                return center+new V(3.98f*Sin(a),2.64f*Cos(a));
            }
            if(Job==Errand.Stars) {
                return center+new V((i%3-1)*4.26f+.38f*Sin(ErrandTime+i*2.73f),
                    (i<3?2.68f:-2.71f)+.31f*Cos(ErrandTime*.92f+i));
            }
            if(Job==Errand.Table)return center+new V(i%2==0?-2.1f:2.1f,i<2?1.83f:-1.83f);
            return center+new V(i%2==0?-3.67f:3.67f,i<2?2.1f:-2.12f);
        }
        public int NearestFixture {
            get {
                int id=-1;
                float r=Job==Errand.Key?1.89f:Job==Errand.Shelter?1.64f:1.42f;
                for(int i=0;i<Fixtures;i++) {
                    float d=V.Distance(Fixture(i),June);
                    if(d>=r)continue;
                    r=d;id=i;
                }
                return id;
            }
        }
        void ResetLeg()
        {
            CarouselAngle=ErrandTime=LastTouch=MissedTouch=JobDelay=0;
            JobHint=Book.assist!=0;
        }
        void Work(float dt,Pad p)
        {
            ErrandTime+=dt;
            CarouselAngle+=dt*(JobHint||Easy?.31f:.62f);
            LastTouch+=dt;
            MissedTouch=Math.Max(0,MissedTouch-dt);
            JobDelay=Math.Max(0,JobDelay-dt);
            if(p.Help||p.Auto||LastTouch>21||Book.moves>=3)JobHint=true;
            if(p.Auto)Book.assist=1;
            if(Job==Errand.Grid&&Book.extra==0&&ErrandTime%3.25f<dt)Emit(Beat.Phone);
            if(NeedHand||JobDelay>0)return;
            int id=NearestFixture;
            if(id<0||(!ByFoot&&!p.Wire&&!p.Next&&!p.Attack&&Book.assist==0))return;
            if(Job==Errand.Stars&&Used(id))return;
            if(Job==Errand.Shelter&&id!=StepGoal)return;
            if((id!=StepGoal&&Job!=Errand.Stars)||!JobGlow) {
                if(Book.assist!=0)return;
                Book.moves++;MissedTouch=1.44f;JobDelay=.34f;
                Fx(Beat.Tap,Fixture(id),.54f);return;
            }
            var point=Fixture(id);
            Book.extra++;Book.words|=1<<id;
            LastTouch=MissedTouch=0;JobDelay=.26f;
            Fx(Job==Errand.Key?Beat.Click:Beat.Chime,point,1.38f);
            if(Book.extra==JobCount){
                Book.health=Math.Min(Book.Hearts,Book.health+1);
                Gain();Fx(Beat.Heart,June,1.52f);
            }
            Bookmark();
        }
    }
}
