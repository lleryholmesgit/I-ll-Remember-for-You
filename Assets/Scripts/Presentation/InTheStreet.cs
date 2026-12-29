using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class PorchGame
    {
        string TrialTip(Journey g)
        {
            switch(g.Trial){
                case Trial.Moth:return S("Strike the moth. Dash through the light rings.","靠近黑蛾攻击，迎着光环冲刺。");
                case Trial.Keeper:return g.Wired&&System.Numerics.Vector2.Distance(g.Hum,g.Dock)<1.32f?
                    S("Follow the moving blue pool.","让 June 跟住移动的蓝圈。"):S("Stand in gold and anchor Hum.","走进金圈，让 Hum 定桩。");
                case Trial.King:return g.Linked?S("Run a full circle outside the hub.","围着转轴，沿外圈朝同一方向跑。"):
                    g.Wired?S("Cross the axle to hook the wire.","往右穿过转轴，让金线挂上去。"):S("Anchor at the gold star on the left.","去左侧金星处定桩。");
                case Trial.Projector:return g.Open>0?S("The lens is open. Strike!","镜头打开了，快攻击！"):S("Hold the star to open the lens.","站进星圈，让镜头打开。");
                case Trial.Coat:return g.Open>0?S("Arms open! Stand on the star.","大衣张开双臂了！站进星圈。"):S("Wait on the star for the next train.","走进星圈，等下一班车。");
                case Trial.Foreman:return g.Linked?S("Carry the light back to the red phone.","把电带回红电话。"):S("Sweep the star with your wire.","让金线扫过有星星的保险丝盒。");
                case Trial.Lost:return g.Linked?S("Give him room. Let him come to the light.","让开一点，等他走到灯旁。"):S("Don't fight him. Light the next star.","别攻击他。去点亮下一盏星灯。");
                case Trial.Last:return S("Hold the light. Protect all four lamps.","站进光里，守住最后四盏灯。");
                case Trial.Chairs:return S("Take a seat where the star falls.","走到星星选中的座位。");
                case Trial.Corridor:return S("Step into each pool of light.","跟着亮起来的门，一扇一扇找回去。");
                default:return S("Reach each star. Stay clear of the eye.","依次踏进星圈，绕开风眼。");
            }
        }
        string Objective(Journey g)
        {
            if(g.NeedHand)return g.AtHand?S("Take his hand to reconnect.","到他身边了，牵住他的手。"):S("Catch up and take his hand.","他不再等你了，追上去牵手。");
            if(g.Kind==Act.Trial)return TrialTip(g);
            if(g.Mode==Mode.Duet&&g.Book.step==0&&g.Local<3.57f)
                return mobile?S("Drag to move. Hold Strike close to an enemy.","左侧拖动，靠近敌人，按住攻击。"):
                    S("Move with WASD. Hold J when close.","WASD 移动。靠近敌人后按住 J。");
            if(g.Kind==Act.Road){
                if(g.OnJob)return g.Instruction.In(zh);
                if(g.RepairWrong)return S("Crossed wires! Help or let him try again.","接错线了！帮他一下，或等他改好。");
                if(g.NeedRepair&&g.AtPost)return S("Give Hum a moment to fix the lamp.","停一下，让 Hum 修好它。");
                if(!g.HasMap)return S("Mailbox. Gate. Porch. Find the lamps.","信箱。院门。门廊。自己找回那条路。");
                if(g.PushingWind)return S("Cross on blue. Dash if he can't catch you.","蓝风吹来时，没人接就冲刺。");
                return g.Ch==1&&g.Book.step==1?
                    (mobile?S("Drag on the left. Walk into the gold ring.","左侧拖动，走进金圈。"):S("Use WASD or arrows. Reach the gold ring.","用 WASD 或方向键走进金圈。")):
                    S("Walk into the gold ring.","走进金圈，看看那里留下了什么。");
            }
            if(g.Kind==Act.Circle){
                if(!g.Wired)return S("Stand in blue and anchor.","走到蓝色光圈，定住 Hum。");
                if(!g.Looping)return S("Walk past the lamp. Touch it with the wire.","沿着灯座向前走，让金线接通它。");
                if(g.ValidCircle)return S("Stars inside. Recall now.","星星圈齐了，现在收线。");
                return S("Turn. Enclose both stars, avoid the red cross.","转弯，圈住所有星星，避开红叉。");
            }
            if(g.Endangered)return S("Get Hum near a dark lamp or sweep it with the wire.","靠近坏灯让 Hum 修，或自己拉线扫灯。");
            if(g.Ch==1&&g.Step.Pack.Length<=3)return mobile?
                S("Hold Strike. Dash toward a charge.","按住攻击，迎着冲锋闪避。"):
                S("Hold J to strike. Dash with K.","按住 J 连击，用 K 冲刺。");
            if(g.Step.Variant==3&&g.HasHug&&g.Wired)return S("Recall Hum to be lifted, or dash through the sweep.","收线让 Hum 抱你躲避，或自己冲刺穿过横扫。");
            if(g.Step.Variant==3)return g.HasHug?S("Stay close. He'll lift you over a sweep.","横扫来了。别定桩，靠近他，他会抱你躲开。"):
                S("He won't lift you. Dash through the sweep.","他不会再托起你。迎着横扫冲刺。");
            if(g.Step.Variant==4&&!g.HasCatch)return S("Dash into the blue gust. No catch this time.","迎着蓝色阵风冲刺。这次没人接你。");
            if(g.Step.Variant==2)return S("Keep two lamps on.","让两盏灯保持点亮。");
            if(g.Ch>3&&!g.HasSong)return S("No chain on hit four. Recall inside a loop.","第四击失去跳电。围住敌人后收线。");
            if(g.Wired)return g.Looping?S("Recall to discharge the triangle.","收线，让三角形中的敌人触电。"):S("Pull the wire across a lamp.","跑过灯座，让金线扫到它。");
            return S("Anchor to break armor. Dash to dodge.","定桩击破护甲，冲刺躲开攻击。");
        }
        string Feedback(Journey g)
        {
            switch(g.Toast){
                case Hint.Snipped:return S("Wire cut","金线被剪断");
                case Hint.LostWire:return S("Find his hand","去拉他的手");
                case Hint.Mended:return S("Hum fixed it","Hum 修好灯了");
                case Hint.Short:return S("Oops. Wrong socket.","糟糕，接错了。");
                case Hint.Ration:return S("A snack from his coat","他口袋里的点心");
                case Hint.High:return S("Up you go!","抱紧啦！");
                case Hint.Light:return S("Circuit live","电路接通");
                case Hint.Wrong:return S("Keep the red mark outside","把红叉留在圈外");
                case Hint.Catch:return S("I've got you.","我接住你了。");
                case Hint.Fall:return S("No arms to catch you","没人接住你");
                case Hint.Dodge:return S("Perfect dodge","完美闪避");
                case Hint.Reconnect:return S("Together again","重新牵住了手");
                case Hint.Open:return S("Strike the lens","攻击镜头");
                case Hint.Interrupt:return S("Break armor with the wire","用金线破甲");
                case Hint.Matched:return S("Closed circuit","围捕放电");
                case Hint.Block:return S("Hum blocked a shot","Hum 替你挡了一发");
                case Hint.Fix:return S("He fixed your flashlight","他替你修好了手电筒");
                case Hint.Warm:return S("The hug took the hit","拥抱替你挡了一击");
                case Hint.NoTorch:return S("He can't fix it anymore","他忘了怎么修手电筒");
                case Hint.NoShield:return S("No one to block the shot","这回没人替你挡弹");
                case Hint.Hand:return S("Move closer","再靠近一点");
                default:return "";
            }
        }
        string GoalTitle(Journey g)
        {
            if(g.Kind==Act.Trial)return g.Step.Name.Empty?Journey.BossNames[(int)g.Trial].In(zh):g.Step.Name.In(zh);
            if(g.Kind==Act.Circle)return S("Close the circuit","接通电路")+"   "+g.Connected+"/"+g.Targets.Count;
            return g.Step.Name.In(zh);
        }
        void HUD(Journey g)
        {
            bool road=g.Kind==Act.Road;
            float w=W<1100?W*.441f:Mathf.Min(656,W*.506f);
            float side=R-L-w-78;
            float left=Mathf.Min(309,side*.69f);
            float mid=Mathf.Max(W*.5f,L+left+w*.5f+5);
            Tile(Box(0,0,W,157),shade,Fade(Black,.9f));
            if(g.Kind!=Act.Circle){
                Print(Box(L,Top-1,left,30),g.Mode==Mode.Duet?S("One more hug","再抱一次"):
                    g.Ch.ToString("00")+"   "+g.Chapter.Name.In(zh),18,Paper,true);
                for(int i=0;i<g.Book.Hearts;i++)
                    Tile(Box(L+i*28,Top+33,26,26),heart,i<g.Book.health?Hex(0xff805e):Hex(0x4c4854));
                if(g.Book.warmth>0) {
                    Frame(Box(L+173,Top+30,32,32),Amber,2,16);
                    Tile(Box(L+180,Top+37,18,18),heart,Amber);
                }
                for(int i=0;i<3;i++)Paint(Box(L+3+i*53,Top+67,47,6),i<g.Book.charge?Aqua:Hex(0x465a67),3);
            }
            string title=GoalTitle(g);
            if(g.OnJob)title+="    "+g.Book.extra+"/"+g.JobCount;
            else if(g.Kind==Act.Road)title+="    "+(g.Milestone+1)+"/"+g.Lamps.Count;
            if(g.Kind==Act.Wave)title+="    "+g.Kills+"/"+Mathf.Max(g.Kills,g.PackSize);
            Center(Around(mid,Top+11,w,34),title,23,Amber,true);
            Center(Around(mid,Top+52,w,51),Objective(g),20,White,true,false,true);
            if(g.Kind==Act.Trial||g.DefenseGoal>0)Track(Around(mid,Top+90,w*.73f,6),
                g.Kind==Act.Trial?g.Fraction:g.Defense/g.DefenseGoal,Aqua);
            if(g.Kind==Act.Wave)foreach(var e in g.Foes){
                if(e.Hp>=e.MaxHp&&e.Armor<=0)continue;
                var wp=Project(At(e.Pos,1.976f));
                Track(Around(wp.x,wp.y,51,5.45f),e.Hp/(float)e.MaxHp,e.Guarded?Amber:Coral);
            }
            if(g.OnJob)TaskLabels(g);
            else if(road&&g.HasMap&&!g.AtPost){
                var dest=Project(At(g.Destination,1.95f));
                float dx=Clamp(dest.x,L+40,R-40),dy=Clamp(dest.y,149,473);
                Glint(dx,dy,25,Amber);
                if(g.Destination.Y-g.June.Y>3)Center(Around(dx,dy-32,169,42),S("Behind you","回头看看"),19,White,true);
            }
            if(g.ToastTime>0){
                string text=Feedback(g);
                if(text.Length>0) {
                    float a=Smooth(g.ToastTime*3),b=Mathf.Min(367,W*.361f);
                    Paint(Around(W*.5f,579,b,49),Fade(Navy,.86f*a),24);
                    Center(Around(W*.5f,579,b-23,45),text,19,Fade(Aqua,a),true);
                }
            }
            if(g.Kind==Act.Circle){
                Button(Box(L,Top,102,55),S("Hint","提示"),Key.Help,false,0,19);
                Button(Box(L+111,Top,115,55),S("Together","一起做"),Key.Auto,false,0,17);
            }
            if(g.LastResort)Emergency(g);
            if(g.Invincible>.82f&&g.Flinch>.11f)Tile(Box(0,0,W,H),vignette,Fade(Coral,g.Flinch*.95f));
            MoveButtons(g);
        }
        void Emergency(Journey g)
        {
            float x=R-56,y=Top+142;
            Rect key=Around(x,y,103,103);
            Spot(x,y,103,Hex(0x351f2a,.88f));
            Frame(key,Fade(Coral,.81f),2,54);
            DrawFlame(x,y-13,.77f,Coral);
            Center(Around(x,y+21,89,34),mobile?S("Burn","燃忆"):S("F · Burn","F · 燃忆"),17,Paper,true);
            Touch(key,Key.Fire,0,true);
            if(g.Hold<=0)return;
            Tile(Box(0,0,W,H),vignette,Fade(Coral,Clamp(g.Hold*.433f)));
            var text=Around(W*.5f,189,Mathf.Min(671,W*.59f),112);
            Paint(text,Fade(Navy,.959f),14);
            Center(Box(text.x+16,text.y+4,text.width-32,47),g.Chapter.Memory.In(zh),24,Paper,true,true);
            Center(Box(text.x+16,text.y+46,text.width-32,42),
                S("Release to keep this memory","松开即可保留这段记忆"),18,Coral,true);
            Track(Box(text.x+24,text.yMax-19,text.width-48,7),g.Hold*.5f,Amber);
        }
        void Command(float x,float y,float d,string name,string key,Key action,int glyph,bool bright=false,float cd=0)
        {
            var r=Around(x,y,d,d);var c=bright?Aqua:Paper;
            Paint(r,Fade(Navy,.792f),d*.5f);Frame(r,Fade(bright?Aqua:Amber,.81f),2.44f,d*.5f);
            if(glyph==0){
                Rod(new Vector2(x-4,y-33),new Vector2(x-12,y-11),4.6f,c);
                Rod(new Vector2(x-12,y-11),new Vector2(x+10,y-16),4.6f,c);
                Rod(new Vector2(x+10,y-16),new Vector2(x+3,y+8),4.6f,c);
            }else if(glyph==1){
                for(int a=-1;a<=1;a+=2){
                    Rod(new Vector2(x-8+8*a,y-24),new Vector2(x+6+8*a,y-11),3.4f,c);
                    Rod(new Vector2(x-8+8*a,y+3),new Vector2(x+6+8*a,y-11),3.4f,c);
                }
            }else{
                for(int s=-1;s<=1;s+=2)Frame(Around(x+11*s,y-14,19,19),c,2.73f,9.5f);
                Rod(new Vector2(x-6,y-14),new Vector2(x+6,y-14),3,c);
            }
            Center(Around(x,y+17,d*.88f,31),name,18,c,true);
            if(cd>0)Frame(Grow(r,-6),Fade(Navy,.71f),d*Clamp(cd)*.325f,d*.5f);
            if(!mobile)Center(Box(r.x,r.y-34,r.width,31),key,18,Paper,true);
            Touch(Grow(r,5),action,0,true);
        }
        void MoveButtons(Journey g)
        {
            bool walk=g.Kind==Act.Road;
            bool task=g.OnJob&&!g.ByFoot;
            bool cable=!g.LostTrial&&(!walk||g.NeedHand||g.RepairWrong||task);
            bool strike=g.Kind==Act.Wave||g.Kind==Act.Trial&&!g.LostTrial&&(g.Trial==Trial.Moth||g.Trial==Trial.Projector);
            bool dash=g.Kind!=Act.Circle&&!g.OnShoulders;
            if(mobile||joystick!=-1){
                var home=joystick==-1?new Vector2(L+116,Bottom-96):stickHome;
                var grip=joystick==-1?home:home+Vector2.ClampMagnitude(stickPoint-home,64);
                Spot(home.x,home.y,169,Fade(Navy,.457f));
                Frame(Around(home.x,home.y,165,165),Fade(Paper,.44f),2,83);
                Spot(grip.x,grip.y,66,Fade(Paper,.36f));Spot(grip.x,grip.y,43,Fade(Amber,.86f));
            }else{
                float x=L,y=Bottom-48;
                Paint(Box(x,y,216,46),Fade(Navy,.76f),10);Center(Box(x,y,216,46),S("W A S D   ·   Move","W A S D   ·   移动"),18,Fog,true);
            }
            float big=mobile?124:96,sm=mobile?103:86,baseY=Bottom-(mobile?86:60);
            float hit=R-big*.61f;
            if(strike)Command(hit,baseY,big,S("Strike","攻击"),"J",Key.Attack,0);
            float off=big*.55f+sm*.72f;
            if(dash)Command(hit-(strike?off:0),baseY,sm,S("Dash","冲刺"),"K",Key.Dash,1,false,g.DashCD/g.DashCost);
            if(cable){
                float cx=hit-(strike&&dash?off*.623f:dash?off:0),cy=baseY-(strike&&dash?big*1.122f:0);
                string label=g.NeedHand?S("Hand","牵手"):task?TaskButton(g):walk?S("Fix","帮忙"):g.Wired?S("Recall","收线"):S("Anchor","定桩");
                Command(cx,cy,sm,label,"E",Key.Wire,2,g.Looping||g.NeedHand||task&&g.NearestFixture>=0,g.PinCD/.7f);
            }
        }
    }
}
