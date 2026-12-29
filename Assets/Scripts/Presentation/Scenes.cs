using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class PorchGame
    {
        void Playing(Journey g)
        {
            if(g==null)return;
            switch(g.Moment) {
                case Moment.Fall:Downed(g);return;
                case Moment.Complete:Ending(g);return;
                case Moment.Embrace:Embrace(g);return;
                case Moment.Ignite:Burning(g);return;
                case Moment.Reveal:
                    if(g.IsBoard)Panel(g);
                    Celebrate(g);return;
            }
            if(g.Kind==Act.Name){Decide(g);return;}
            if(g.Kind!=Act.Stars) {
                Rect pause=Box(R-61,Top,61,56);
                Paint(pause,Fade(Navy,.853f),14);Frame(pause,Fade(Paper,.31f),1.1f,14);
                for(int i=-1;i<=1;i+=2)Paint(Around(pause.center.x+6*i,pause.center.y,4.71f,21),Paper,2);
                Touch(Grow(pause,4),Key.Pause);
            }
            switch(g.Kind){
                case Act.Talk:Dialogue(g,g.Line);break;
                case Act.Curtain:Curtain(g);break;
                case Act.Decision:Decide(g);break;
                case Act.Stars:Sky(g);break;
                case Act.Gift:Gifts(g);break;
                case Act.Echo:case Act.Windows:case Act.Mirror:Panel(g);break;
                default:
                    if(g.Kind==Act.Road&&g.Reading>0) {
                        var line=g.ShowingClue?new ScriptLine("June",Journey.Clues[g.Ch-1]):g.Line;
                        Dialogue(g,line);
                    }else HUD(g);
                    break;
            }
        }
        void SmallTitle(Journey g)
        {
            float x=L+6;
            string title=g.Mode==Mode.Duet?S("One more hug","再抱一次"):g.Chapter.Name.In(zh);
            string entry=g.Campaign?g.Ch.ToString("00")+"    /    ":g.Mode==Mode.Watch?(g.Round+1).ToString("00")+"    /    ":"";
            Tile(Box(0,0,W,126),shade,Fade(Black,.86f));
            Print(Box(x,Top,490,41),entry+title,27,Paper,true,TextAnchor.MiddleLeft,true);
            if(g.Campaign)Print(Box(x,Top+46,540,31),g.Chapter.Year.In(zh),17,Amber,true);
        }
        void AdvanceArea(float x,float y,float w,float h)
        {
            Touch(Box(x,y,w,h),Key.Step);
        }
        void Dialogue(Journey g,ScriptLine line)
        {
            SmallTitle(g);
            bool found=g.Kind==Act.Road&&g.ShowingClue;
            Tile(Box(0,389,W,331),dawn,Black);
            float width=Mathf.Min(944,R-L-44),x=(W-width)/2;
            string who=found?S("Found by the road","路边拾到的"):line.Speaker;
            if(!string.IsNullOrEmpty(who)){
                Glint(x+13,517,22,Amber);
                Print(Box(x+37,495,width-64,43),who,22,Amber,true);
            }
            Print(Box(x,541,width-80,108),line.Text.In(zh),zh?31:29,White,false,TextAnchor.UpperLeft,!zh,true);
            string label=mobile?S("Tap to continue","轻触继续"):S("Continue   Enter","继续   Enter");
            Right(Box(x+width-291,Bottom-51,291,45),label,19,Amber,true);
            AdvanceArea(0,Top+73,W,H-Top-73);
        }
        void Embrace(Journey g)
        {
            float u=g.Phase;
            if(g.HasHug){
                if(u>.79f){
                    float a=Clamp((u-.79f)*3)*Clamp((3.42f-u)*2.6f);
                    Tile(Box(0,552,W,168),dawn,Fade(Black,.77f*a));
                    string subtitle=u<1.53f?S("One…","一……"):u<2.18f?S("Two…","二……"):S("Three.","三。");
                    Center(Around(W*.5f,H-78,600,53),subtitle,32,Fade(Paper,a),false,true);
                    if(u>1.6f){
                        for(int n=-1;n<=1;n+=2)Glint(W*.5f+n*91,H-75,17,Fade(Amber,a));
                    }
                }
            } else if(g.Book.missed==1&&u>1.33f){
                Tile(Box(0,532,W,188),dawn,Fade(Black,.82f));
                Center(Around(W*.5f,H-76,730,54),S("One…","一……"),29,Paper,false,true);
            }
            if(u>=1.64f)AdvanceArea(0,0,W,H);
        }
        static readonly Words[] Echoes={
            "Thumb here. Give it a twist.|大拇指按这儿。拧一下。",
            "Two and a half…|二又二分之一……",
            "Is this your first dance?|第一次跳舞？",
            "Down here, June. I have you.|往下跳，June。我接着你。",
            "Every Friday. Right here.|每个星期五，就在这里。",
            "You eat yet, kiddo?|吃过了没，小家伙？",
            "Dad? The light’s back on.|爸？灯亮了。",
            "",
            "I’ll leave it on.|我会给你留着。",
            "June.|June。"
        };
        void Decide(Journey g)
        {
            bool final=g.Kind==Act.Name;
            float w=Mathf.Min(489,W*.442f),x=R-w-16;
            if(!final) {
                Tile(Box(W*.354f,0,W*.646f,H),rightVeil,Navy);
                Logo(x,109,w-10,S("A MEMORY","这段记忆"));
                Print(Box(x,171,w,133),g.Chapter.Memory.In(zh),42,White,true,TextAnchor.MiddleLeft,true,true);
                Print(Box(x,309,w,136),g.Chapter.Cost.In(zh),24,Paper,false,TextAnchor.UpperLeft,false,true);
                if(g.Optional) Button(Box(x,459,w,72),mobile?S("Keep it and face the boss","留下记忆，迎战首领"):S("Keep it and fight   ·   J","保留，继续战斗   J"),Key.Keep);
            }
            var hold=Box(x,553,w,87);
            if(final)hold=Around(R-109,Bottom-104,138,138);
            if(final){
                Spot(hold.center.x,hold.center.y,136,Hex(0x182636,.84f));
                Frame(hold,Fade(Amber,.85f),2,79);
                DrawFlame(hold.center.x,hold.center.y,1.28f,Amber);
                if(g.Hold>0)Frame(Grow(hold,6),Fade(Amber,.69f+g.Hold*.137f),3+4*g.Hold,84);
                // Same long-press control, no compulsory final confirmation text.
                if(!mobile&&!Down(KeyCode.F)&&g.Local>12)Center(Box(hold.x,hold.yMax+4,hold.width,34),"F",21,Amber,true);
            }else{
                Paint(hold,Hex(0x522e31,.99f),13);
                Frame(hold,Fade(Coral,.78f),1.61f,13);
                DrawFlame(hold.x+47,hold.center.y,.91f,Coral);
                Center(Box(hold.x+81,hold.y+3,w-97,54),mobile?S("Hold to burn","长按燃忆"):S("Hold F to burn","按住 F 燃忆"),25,Paper,true);
                Center(Box(hold.x+81,hold.y+50,w-97,30),g.Hold>0?S("Release to stop","松手取消"):S("2 seconds","持续两秒"),16,Coral,true);
            }
            Touch(Grow(hold,5),Key.Fire);
            if(g.Hold>.01f) {
                if(!final){
                    float a=Smooth(g.Hold*3);
                    float w2=x-L-32;
                    Paint(Box(L,550,w2,77),Fade(Navy,.79f*a),12);
                    Center(Box(L+8,554,w2-16,68),Echoes[g.Ch-1].In(zh),25,Fade(Paper,a),false,true,true);
                }
                Tile(Box(0,0,W,H),vignette,Fade(Coral,Clamp(g.Hold*.41f)));
                Track(Box(hold.x+10,hold.yMax-7,hold.width-20,6),g.Hold*.5f,Amber);
            }
        }
        void DrawFlame(float x,float y,float s,Color c)
        {
            Vector2 tip=new Vector2(x-4*s,y-22*s),tail=new Vector2(x,y+6*s);
            Spot(tail.x,tail.y,31*s,c);
            Rod(tip,new Vector2(x+7*s,y+2*s),9*s,c);
            Rod(new Vector2(x-13*s,y-3*s),tail,7*s,c);
            Spot(x+1*s,y+11*s,14*s,Navy);
            Rod(new Vector2(x,y-2*s),new Vector2(x+4*s,y+9*s),4*s,Navy);
        }
        void Burning(Journey g)
        {
            if(g.Phase<1.15f){
                Paint(Box(0,0,W,H),Fade(Black,.42f));
                Center(Around(W*.5f,553,W*.9f,75),g.Chapter.Memory.In(zh),43,Paper,true,true);
            } else if(!reduced){
                float k=Clamp(1-(g.Phase-1.15f)*1.723f);
                Paint(Box(0,0,W,H),Fade(Paper,k*k*.74f));
            }
            if(g.Phase>1.67f&&g.Ch==10) {
                Tile(Box(0,443,W,277),dawn,Black);
                Center(Around(W*.5f,606,W*.82f,93),S("You can forget. I'll remember for you.","你可以忘记。我会替你记得。"),31,Paper,false,true,true);
            }
        }
        void Sky(Journey g)
        {
            if(g.Local<2.52f&&g.Step.Variant==0){
                int n=3-(int)(g.Local/.84f);
                Center(Around(W*.5f,202,171,113),n.ToString(),83,Paper,true,true);
            }
            if(g.Step.Variant==1&&g.Local>2.52f){
                Tile(Box(0,511,W,209),dawn,Fade(Black,.95f));
                Center(Around(W*.5f,624,W*.88f,69),S("I'll remember for you.","我会替你记得。"),34,Paper,false,true);
            }
            AdvanceArea(0,0,W,H);
        }
        void Curtain(Journey g)
        {
            Paint(Box(0,0,W,H),Fade(Black,.695f));
            Center(Around(W*.5f,238,W-96,89),Story.Title,65,Paper,true,true);
            int pages=Mirrors.Count(g.Book.burnt)+1;
            string note=g.Book.Full?S("Not a single blank page.","这一回，没有一页空白。"):
                S($"I wrote down {pages} stories. The others stayed with him.",$"我写下了 {pages} 段故事。其余的，还留在他那里。");
            Center(Around(W*.5f,361,W*.8f,100),note,28,Amber,false,true,true);
            Button(Around(W*.5f,537,362,73),S("Turn the page","翻到下一页"),Key.Step,true);
        }
        void Celebrate(Journey g)
        {
            Tile(Box(0,430,W,290),dawn,Black);
            string s=g.IsBoard||g.Kind==Act.Circle?(g.Auto?S("We did it together.","一起点亮了。"):S("The light is on.","灯亮了。")):
                g.Trial==Trial.Coat?S("A dry spot on the bench.","长椅上，有一小块地方是干的。"):
                g.Trial==Trial.Foreman?S("The phone finally stops ringing.","电话终于不响了。"):
                g.Trial==Trial.Lost?S("He followed the light.","他跟上来了。"):
                g.Trial==Trial.Keeper?S("Two shadows. Both of us.","两道影子。我们两个。"):
                g.Trial==Trial.King?S("The last horse comes to rest.","最后一匹木马也停下了。"):S("A moment of quiet.","街上安静下来了。");
            Center(Around(W*.5f,619,W-84,86),s,31,Paper,true,true,true);
            AdvanceArea(0,0,W,H);
        }
        void Gifts(Journey g)
        {
            Paint(Box(0,0,W,H),Fade(Black,.61f));
            Center(Around(W*.5f,139,W-68,85),S("A little help for the road","带一枚徽章上路"),39,Paper,true,true);
            float area=Mathf.Min(1080,R-L-8),w=area/3-16,x=(W-area)*.5f;
            string[] names=zh?new[]{"合奏","继电器","轻靴"}:new[]{"Duet","Relay","Light feet"};
            string[] desc=zh?new[]{"第三击命中近敌时，定桩的 Hum 会跟上一击。","接通路灯后，围捕时间从六秒延长到八秒。","冲刺后更快恢复，可以连躲两次攻击。"}:
                new[]{"Anchor Hum. He follows your third hit with a blow of his own.","A lamp holds your circuit for eight seconds instead of six.","Recover faster after a dash. Slip between two attacks."};
            for(int i=0;i<3;i++){
                var r=Box(x+i*(w+16)+8,221,w,331);
                bool own=g.HasGift((Power)(i+1));
                Paint(r,Fade(Navy,.965f),17);Frame(r,Fade(own?Aqua:Amber,.73f),1.82f,17);
                int n=i+1;
                Glint(r.center.x,277,49,own?Aqua:Amber);
                Center(Box(r.x+15,311,r.width-30,49),names[i],30,Paper,true,true);
                Center(Box(r.x+24,358,r.width-48,119),own?S("Already yours. Refill hearts and charge instead.","已有此徽章，选取可恢复全部生命与充能。"):desc[i],21,Fog,false,false,true);
                Center(Box(r.x+15,486,r.width-30,43),mobile?S("Take","选择"):n.ToString(),22,Amber,true);
                Touch(r,Key.Select,n);
            }
        }
        void Downed(Journey g)
        {
            Paint(Box(0,0,W,H),Fade(Black,.728f));
            Center(Around(W*.5f,182,W*.89f,87),S("The light's still on.","灯还亮着。"),51,Paper,true,true);
            Center(Around(W*.5f,274,W*.84f,73),S("Retry this encounter at full health. Your choices stay with you.","补满生命，从本场重试。已交出的记忆不会回来。"),23,Fog,false,false,true);
            Button(Around(W*.5f,374,416,73),S("Try again","再来一次"),Key.Retry,true);
            Button(Around(W*.5f,467,416,65),easy?S("Gentle combat on","已开启轻松战斗"):S("Turn on gentle combat","开启轻松战斗"),Key.Easy);
            Button(Around(W*.5f,558,416,65),S("Title screen","回到标题"),Key.Home);
        }
        void Ending(Journey g)
        {
            if(g.Campaign&&g.Ch==10){
                Tile(Box(0,358,W,362),dawn,Black);
                string line=g.Book.Full?S("When it gets dark, I leave it on.","现在天一黑，我也把灯留着。"):S("He turned the light toward me.","他把灯转向了我。");
                Center(Around(W*.5f,497,W*.88f,95),line,34,Paper,true,true,true);
                if(g.Mode==Mode.Story)Button(Around(W*.5f-159,618,280,69),S("My notebook","我的手记"),Key.Book,true);
                Button(Around(W*.5f+(g.Mode==Mode.Story?159:0),618,280,69),S("Title screen","回到标题"),Key.Home);
                return;
            }
            bool sample=g.Mode==Mode.Duet;
            string title=sample?(g.HasHug?S("Three.","三。"):S("He never reached back.","他没有再伸手。")):S("Lights on","灯火重明");
            Paint(Box(0,0,W,H),Fade(Black,.708f));
            Center(Around(W*.5f,193,W*.9f,98),title,48,Paper,true,true);
            var text=sample?S($"{g.Book.hugs} hugs   ·   {g.Rides} shoulder rescues   ·   {g.Book.missed} unanswered", $"拥抱 {g.Book.hugs} 次　骑肩避险 {g.Rides} 次　落空 {g.Book.missed} 次"):
                S("Practice complete. Your story is unchanged.","本次练习完成，故事进度没有改变。");
            Center(Around(W*.5f,298,W*.9f,77),text,24,Amber,false,false,true);
            Button(Around(W*.5f,419,411,73),sample?S("Try the other choice","试试另一种选择"):S("Playground","自由试玩"),sample?Key.Duet:Key.Practice,true);
            Button(Around(W*.5f,514,411,68),S("Title screen","回到标题"),Key.Home);
        }
    }
}
