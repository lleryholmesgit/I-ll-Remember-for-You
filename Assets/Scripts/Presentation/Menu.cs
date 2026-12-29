using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class PorchGame
    {
        void Home()
        {
            float x=L+Mathf.Min(66,.039f*W),w=Mathf.Min(W*.454f,559);
            Tile(Box(0,0,W*.728f,H),leftVeil,Navy);
            Tile(Box(0,H-166,W,166),dawn,Fade(Black,.63f));
            Button(Box(R-189,Top,85,56),zh?"EN":"中文",Key.Lang,false,0,20);
            Button(Box(R-93,Top,93,56),muted?S("Muted","静音"):S("Sound","声音"),Key.Mute,false,0,18);
            Logo(x,86,w*.846f,"H A R L A N    C R E E K");
            if(!zh){
                Print(Box(x-4,143,w,92),"I'll Remember",76,Paper,true,TextAnchor.MiddleLeft,true);
                Print(Box(x-4,221,w,106),"for You",89,Amber,true,TextAnchor.MiddleLeft,true);
            }else{
                Print(Box(x-4,143,w,106),"替你记得",86,Paper,true);
                Print(Box(x,253,w,54),Story.Title,34,Amber,false,TextAnchor.MiddleLeft,true);
            }
            float bw=Mathf.Min(395,w-6);
            string start=saved==null?S("Begin","开始故事"):saved.done?S("Open my notebook","翻开手记"):S("Continue","继续故事");
            var primary=Box(x,367,bw,79);
            Paint(primary,Amber,14);
            Glint(x+37,406,30,Navy,0);
            Print(Box(x+71,373,bw-127,67),start,27,Navy,true);
            Rod(new Vector2(primary.xMax-43,398),new Vector2(primary.xMax-34,407),3,Navy);
            Rod(new Vector2(primary.xMax-43,416),new Vector2(primary.xMax-34,407),3,Navy);
            Touch(primary,Key.Start);
            if(saved!=null)Print(Box(x+2,318,w,40),saved.done?S("All ten chapters complete","十章故事已完成"):
                saved.chapter.ToString("00")+"   "+Story.Chapters[saved.chapter-1].Name.In(zh),21,Aqua,true);
            Button(Box(x,461,bw,65),S("One more hug","再抱一次"),Key.Duet,false,0,23);
            Button(Box(x,541,bw*.484f,61),S("Playground","自由试玩"),Key.Practice,false,0,20);
            Button(Box(x+bw*.516f,541,bw*.484f,61),S("Notebook","我的手记"),Key.Book,false,0,20);
            var rules=Box(x,Bottom-62,bw*.57f,61);
            Print(rules,S("Controls & settings","操作和设置"),19,Fog,true);Touch(rules,Key.How);
            if(saved!=null){
                var again=Box(x+bw*.615f,Bottom-62,bw*.385f,61);
                Right(again,S("New game","重新开始"),19,Fog);Touch(again,Key.New);
            }
        }
        void Heading(string title,string note)
        {
            Paint(Box(0,0,W,H),Hex(0x071220,.87f));Back();
            Center(Box(L+142,30,R-L-284,59),title,39,Paper,true,true);
            Center(Box(L,89,R-L,46),note,20,Fog);
        }
        void Practice()
        {
            Heading(S("Playground","自由试玩"),S("Your story and notebook stay as you left them.","这些试玩不会覆盖故事进度或手记。"));
            float width=Mathf.Min(1010,R-L-35),x=(W-width)*.5f;
            void Row(int n,Key key,string title,string about){
                float y=155+n*97;
                Rect row=Box(x,y,width,84);
                bool hover=!mobile&&row.Contains(pointer);
                Paint(row,hover?Hex(0x294156):Hex(0x172939,.97f),12);
                Frame(row,Fade(hover?Amber:Fog,.28f),1.3f,12);
                Glint(x+37,y+42,24,n==0?Amber:Aqua);
                Print(Box(x+72,y+6,width*.28f,72),title,25,Paper,true);
                Print(Box(x+width*.38f,y+8,width*.565f,67),about,20,Fog,false,TextAnchor.MiddleLeft,false,true);
                Touch(row,key);
            }
            Row(0,Key.Duet,S("One more hug","再抱一次"),S("Face the same wave twice. Decide what Hum gets to keep.","挑战同一组敌人两次，中间由你决定要不要烧掉拥抱。"));
            Row(1,Key.Gallery,S("Four nights","四夜图鉴"),S("Meet 20 night workers. Practice a move or play a full night.","查看 20 位守夜人，单独试招或挑战整夜。"));
            Row(2,Key.Mirrors,S("Star mirrors","转镜点星"),S("Four cabinets and both routes to the fireworks.","四块灯牌，外加两条通往烟花的光路。"));
            Row(3,Key.Circuits,S("Wire puzzles","修灯谜题"),S("Five challenges. Learn to catch stars inside a live wire.","五道接线题。用三角形圈住星星，别碰故障点。"));
            Row(4,Key.Watch,S("Night watch","守夜挑战"),S("Keep your badges and face a harder crew each night.","保留徽章，连续迎战越来越强的守夜人。"));
        }
        void How()
        {
            Heading(S("Controls & settings","操作和设置"),S("Pause whenever you like. The story saves at each checkpoint.","每个小节都会自动存档，战斗中退出可从当波重打。"));
            float width=Mathf.Min(1090,R-L-28),x=(W-width)*.5f;
            float a=width*.48f,b=x+width*.54f;
            Logo(x,153,a,S("JUNE","朱恩  /  JUNE"));
            Pair(Box(x,210,a,45),S("Walk","移动"),mobile?S("Left thumb","左侧拖动"):"W A S D");
            Pair(Box(x,260,a,45),S("Hold for a combo","按住连续攻击"),mobile?S("Strike","攻击"):"J");
            Pair(Box(x,310,a,45),S("Dash through a hit","迎击闪避"),mobile?S("Dash","冲刺"):"K   /   Space");
            Pair(Box(x,360,a,45),S("Anchor or recall","定桩或收线"),mobile?S("Wire","金线"):"E");
            Pair(Box(x,410,a,45),S("Give up a memory","燃烧记忆"),mobile?S("Hold 2 sec","按住两秒"):"F   ·   2 s");
            Print(Box(x,488,a,154),S("Anchor Hum. Step past a lamp so the wire touches it, then turn. Recall him while the enemy is inside the triangle. Dash into a charge for a perfect dodge.","让 Hum 定桩，跑过一盏灯，让金线扫到灯座。转弯把敌人圈进三角形，收线放电。迎着冲锋闪避可以反击。"),21,Paper,false,TextAnchor.MiddleLeft,false,true);
            Logo(b,153,width*.46f,S("PLAY YOUR WAY","辅助与显示"));
            float w=width*.46f;
            Button(Box(b,210,w,60),easy?S("Gentle combat on","已开启轻松战斗"):S("Standard combat","标准战斗"),Key.Easy,easy);
            Button(Box(b,285,w,60),reduced?S("Reduced motion","减少动态效果"):S("Full motion","完整动态效果"),Key.Reduce,reduced);
            Button(Box(b,360,w,60),muted?S("Sound off","声音已关闭"):S("Sound on","声音已开启"),Key.Mute);
            Button(Box(b,435,w,60),S("Language    /    中文","语言    /    English"),Key.Lang);
            if(!Application.isMobilePlatform)Button(Box(b,510,w,60),mobile?S("Show keys","显示键位"):S("Show touch controls","显示触屏操作"),Key.Touch);
            Print(Box(b,579,w,78),S("Gentle combat extends warnings and gives June more time to recover.","轻松战斗会延长预警和受伤后无敌时间，降低敌人生命值。"),18,Fog,false,TextAnchor.MiddleLeft,false,true);
        }
        void Gallery()
        {
            Tile(Box(0,0,W*.681f,H),leftVeil,Navy);
            Tile(Box(0,572,W,148),dawn,Fade(Black,.82f));
            Back();int family=exhibit/5;
            float x=L+Mathf.Min(W*.043f,58),w=Mathf.Min(483,W*.431f);
            string[] names=zh?new[]{"打烊人","空衣裳","发条游行","夜班工人"}:new[]{"The Closing Crew","Nobody Inside","The Windups","The Last Shift"};
            for(int k=0;k<4;k++)Button(Box(x+k*75,110,63,54),"ACEF"[k].ToString(),Key.Family,k==family,k);
            var cast=Cast.All[exhibit];
            Print(Box(x,190,w,34),names[family]+"     /     "+(exhibit%5+1)+"   ·   5",20,Amber,true);
            Print(Box(x,234,w,79),cast.Name.In(zh),49,Paper,true,TextAnchor.MiddleLeft,true);
            Print(Box(x,319,w,45),cast.Move.In(zh),26,Aqua,true);
            Print(Box(x,376,w,115),cast.Counter.In(zh),22,Fog,false,TextAnchor.UpperLeft,false,true);
            Button(Box(x,529,w,65),exhibit%5==4?S("Face the boss","直面首领"):S("Try this move","单独试招"),Key.Study,true);
            Button(Box(x,606,w,62),S("Play this night","挑战本夜"),Key.Night);
            Button(Box(R-241,Bottom-69,113,63),S("Prev","上一个"),Key.Prev,false,0,20);
            Button(Box(R-113,Bottom-69,113,63),S("Next","下一个"),Key.Next,false,0,20);
        }
        void Chapters()
        {
            Heading(S("Revisit a chapter","回到某一章"),S("Replays start with the flashlight memory gone. Your story is safe.","试演从本章开始，除第一章的手电筒外，其余记忆保留。不会覆盖故事。"));
            float width=Mathf.Min(971,R-L-10),x=W*.5f-width*.5f;
            for(int i=0;i<10;i++){
                var c=Story.Chapters[i];bool unlocked=saved!=null&&saved.chapter>=i+1||i==0;
                Button(Box(x+(i/5)*(width*.5f+8),153+(i%5)*98,width*.5f-16,84),
                    c.Id.ToString("00")+"    "+(unlocked?c.Name.In(zh):S("Unwritten","还没写下")),unlocked?Key.Replay:Key.Empty,unlocked,c.Id);
            }
        }
        void Notebook()
        {
            Paint(Box(0,0,W,H),Hex(0x091522,.893f));
            Back();Center(Box(L+140,24,R-L-280,58),S("June's notebook","June 的手记"),37,Paper,true,true);
            float width=Mathf.Min(1024,R-L),x=(W-width)*.5f,y=126;
            var c=Story.Chapters[page];int id=page+1;
            bool read=saved!=null&&((saved.finished&(1<<page))!=0||saved.Lost(id));
            bool old=saved!=null&&(saved.found&(1<<page))!=0;
            bool ink=read&&saved.Told(id);
            Paint(Box(x,y+9,width,416),Hex(0x8c4e37),15);
            Paint(Box(x,y,width,416),Hex(0xf5e4be),13);
            Paint(Box(W*.5f-4,y+5,8,409),Hex(0x906440,.24f));
            float half=width*.5f-76;
            Print(Box(x+35,y+24,half,45),id.ToString("00")+"     /     "+(id==8?"JUNE":"HUM"),18,Hex(0x864735),true);
            Print(Box(x+35,y+83,half,63),read?c.Memory.In(zh):S("An empty page","还未写下"),34,Ink,true,TextAnchor.MiddleLeft,true);
            for(int k=0;k<6;k++)Paint(Box(x+35,y+183+34*k,half,1),Hex(0x667b74,.25f));
            if(read)Print(Box(x+35,y+155,half,222),ink?c.Page.In(zh):S("He never got to tell me this one.","这一段，他始终没来得及告诉我。"),23,Ink,false,TextAnchor.UpperLeft,true,true);
            float right=W*.5f+37;
            Print(Box(right,y+24,half,45),S("WHAT I FOUND","路边拾到的"),19,Hex(0x864735),true);
            Glint(right+31,y+118,52,old?Hex(0xc36a27):Hex(0xaf9171,.4f),0);
            Print(Box(right,y+166,half,197),old?Journey.Clues[page].In(zh):S("Look for the little blue star by the road.","留意路边那颗小小的蓝星。"),23,Ink,false,TextAnchor.UpperLeft,true,true);
            if(saved!=null&&saved.Full&&page==9)Print(Box(right,y+336,half,48),S("Every page is filled.","没有一页空白。"),22,Hex(0x844632),true);
            for(int i=0;i<10;i++)Button(Box(x+i*width/10,575,width/10-6,54),(i+1).ToString(),Key.Page,i==page,i,19);
            if(returnTo==ScreenId.Home)Button(Around(W*.5f,668,310,52),S("Revisit a chapter","章节试演"),Key.Chapters,false,0,20);
        }
        void Confirm()
        {
            Heading(S("A new notebook","重新写一本手记"),"");
            Center(Around(W*.5f,279,621,175),S("Starting over replaces your current story and notebook. You can also revisit unlocked chapters without changing them.","重新开始会替换这一轮的故事和手记。也可以从章节试演进入，不改动现在的进度。"),26,Paper,false,true,true);
            Button(Around(W*.5f,438,405,71),S("Revisit a chapter","去章节试演"),Key.Chapters,true);
            Button(Around(W*.5f,530,405,68),S("Replace this story","覆盖并开始新故事"),Key.New);
        }
        void PausePanel()
        {
            var g=game;Paint(Box(0,0,W,H),Fade(Black,.794f));
            Center(Around(W*.5f,91,703,65),g.Chapter.Name.In(zh),45,Paper,true,true);
            Center(Around(W*.5f,158,777,41),g.Mode==Mode.Story?S("Your current checkpoint is saved.","已记录当前小节。"):S("Practice leaves your story untouched.","练习不会改动故事。"),21,Fog);
            float mid=W*.5f;
            Button(Around(mid,238,406,68),S("Resume","继续"),Key.Pause,true);
            if(g.Moment!=Moment.Ignite&&g.Moment!=Moment.Embrace&&g.Moment!=Moment.Reveal)
                Button(Around(mid,322,406,64),S("Restart checkpoint","重试当前小节"),Key.Retry);
            Button(Around(mid,405,406,64),S("Controls & settings","操作和设置"),Key.How);
            Button(Around(mid,488,406,64),S("Notebook","我的手记"),Key.Book);
            Button(Around(mid,584,406,64),S("Title screen","回到标题"),Key.Home);
        }
    }
}
