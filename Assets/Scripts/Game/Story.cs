namespace Porch
{
    // Authored beats, not a wave-count multiplier. A signed branch id means
    // "if lost" (+n) or "if still remembered" (-n). Chapter 8 has no burn.
    public static class Story
    {
        public const string Title = "I'll Remember for You";
        static ScriptLine J(Words t) => new ScriptLine("June",t);
        static ScriptLine H(Words t) => new ScriptLine("Hum",t);
        static ScriptLine N(Words t) => new ScriptLine("",t);
        static ScriptLine R(Words t) => new ScriptLine("Rose",t);
        static ScriptLine W(Words t) => new ScriptLine("Walter",t);
        static ScriptLine A(Words t) => new ScriptLine("June · 27",t);
        static Step Scene(params ScriptLine[] l) => new Step(Act.Talk,lines:l);
        static Step If(int branch,params ScriptLine[] l) => new Step(Act.Talk,lines:l,branch:branch);
        static Step Road(int id,Words title,params ScriptLine[] notes) => new Step(Act.Road,id,title,notes);
        static Step Fight(Words name,int kind,params int[] units) => new Step(Act.Wave,kind,name,pack:units);
        static Step Knot(int id) => new Step(Act.Circle,id);
        static Step Sign(int id) => new Step(Act.Mirror,id);
        static Step Listen(int id) => new Step(Act.Echo,id);
        static Step Light(int id) => new Step(Act.Windows,id);
        static Step Show(Trial t) => new Step(Act.Trial,(int)t);
        static Step Offer(Trial t) => new Step(Act.Decision,(int)t);
        static Step Badge() => new Step(Act.Gift);
        static Step ShowSky() => new Step(Act.Stars);
        public static readonly Chapter[] Chapters={
            new Chapter(1,Place.Porch,"Porch Light|门廊灯","Harlan Creek  /  8:17 PM|哈兰溪镇　晚上八点十七分",
                "The little spring|手电筒里的小弹簧",
                "A full recall will no longer mend your flashlight or restore a heart.|满电收线时，Hum 不再修好手电筒为你回一颗心。",
                "He kept a spare spring inside his cap. One night I found two. He knew I'd lose the first.|帽子里藏着备用弹簧。那天我摸到了两根。他早知道第一根会被我弄丢。",
                Scene(N("The night the power went out, a girl in a yellow coat woke up in the middle of the road.|停电的那晚，一个穿黄雨衣的孩子在马路中央醒来。"),
                      J("Mom? … I can see the house. I just can't see the steps.|妈妈？……我看得见房子。就是看不见台阶。"),
                      N("A pile of downed poles sat up. Something behind the glass of its chest was still on.|倒在路边的电线杆坐起来了。胸前的小窗里，还亮着一盏灯。")),
                Road(0,"Follow the hum|顺着嗡鸣走",J("My flashlight. The spring fell out again.|我的手电筒。弹簧又掉出来了。"),
                     H("Thumb here. Give it a twist.|大拇指按这儿。拧一下。"),J("You hum when you're thinking. I'm gonna call you Hum.|你一想事情就嗡嗡响。我叫你 Hum 吧。")),
                Scene(H("Stay where my shadow can find you.|让我看得见你的影子。"),J("Only till we get to the corner.|就陪我走到拐角。")),
                Fight("Closing time|收灯的时候",0,0,1,0),
                Scene(J("Oh. We're huggers, huh?|噢。咱俩还有这个习惯啊？"),H("We count to three. Then we let go.|数到三，就松手。")),
                Knot(0),
                Fight("The last two bulbs|最后两颗灯泡",1,1,0,2,3,1),
                Badge(),
                Road(1,"House by house|挨家挨户",H("Mrs. Penn likes the blue bulb.|佩恩太太喜欢那颗蓝灯泡。"),J("You just lit her mailbox.|你把她家的信箱点亮了。"),H("Well. Now she can read her mail.|唔。那她就能看信了。")),
                Fight("Keep the porch lit|守着那盏灯",2,0,3,1,0,2,3),
                Show(Trial.Moth),
                Scene(H("One street left. I can light it if I let go of something.|就差最后一条街了。我放下一件事，就能把它点亮。"),
                      J("What happens when you let go?|放下以后呢？"),H("You keep it for me.|你替我收着。")),
                Offer(Trial.Moth),
                Scene(N("Out of habit, I put the broken flashlight in his hand.|我照旧把坏掉的手电筒递给他。"),
                      H("What would you like me to do with this?|你想让我拿它做什么？"),J("… Give it here. Thumb here, right?|……给我吧。大拇指按这里，对吧？"))),
            new Chapter(2,Place.Fair,"County Fair|县集市","July 4  /  Two tickets|七月四日　两张门票",
                "Up you go. Both arms.|伸手，我抱你上来",
                "He'll stop reaching after every wave. No hug shield, no shoulder ride over the sweeps. You'll have to dash.|往后每波结束，他都不再伸手。失去拥抱护盾与骑肩避险，横扫要靠自己闪过。",
                "The man said kids on shoulders rode for free. He paid twice. “She wants one to hold.”|售票员说骑在肩上的孩子免票。他还是付了两份钱。“她想自己攥一张。”",
                Road(2,"Last call at the fair|集市的最后一圈",J("They punch a star out of your ticket. Look!|他们在票上剪了一颗星。看！"),H("Two, please.|麻烦，两张。"),J("I can see all the way home from up here!|在你肩上，我能一直看见咱们家！")),
                Fight("Cotton candy alley|棉花糖小巷",3,1,0,3,2,1,0),
                Sign(0),
                Fight("One child short|少数了一个孩子",1,2,3,1,2,0,3),
                Show(Trial.Keeper),
                Scene(J("He counted our shadows. I think he missed mine the first time.|他数的是影子。头一回，他好像没数到我。"),
                      H("I never do.|我不会漏掉你。")),
                Badge(),
                Road(3,"Find the brass key|找回黄铜钥匙",J("A horse got loose!|一匹木马跑啦！"),N("It ran the length of the midway. The key on its back was still turning.|它跑过整条游乐街，背后的发条还转着。"),J("Hey, Hum? Promise you'll always do the counting thing?|Hum？你以后也会一直抱着我数到三吧？")),
                Fight("Out of winding time|发条快停了",3,10,11,12,13,11,10,12),
                Scene(J("One last ride. Then I promise we'll go.|再坐最后一次。坐完我保证就走。"),H("There's one way to stop it now. It costs me this.|我能让它马上停下来。得把刚才的事给你。")),
                Offer(Trial.King),
                // A full encounter remains before the fireworks. The decision matters immediately.
                Fight("The walk back|散场的路",3,10,11,2,12,3,13),
                If(2,J("One. Two. … You have to do the last one.|一，二……最后一下该你数。"),N("He waited politely for me to get out of his way.|他很客气地等着我让路。")),
                If(-2,H("Two and a half…|二又二分之一……"),J("That's cheating. Do it again.|耍赖。再来一遍。")),
                Sign(4),ShowSky()),
            new Chapter(3,Place.DriveIn,"Drive-In|汽车影院","August 1963  /  Row D|1963 年 8 月　D 排",
                "The song on AM 620|调幅六二〇的那首歌",
                "The radio will go quiet. Without his count, the fourth hit no longer jumps between enemies.|收音机安静下来。少了他的节拍，第四击不再连锁跳电。",
                "Rose wrote her number on his paper cup. He carried it upright all the way home.|萝丝把电话号码写在纸杯上。他一路端着空杯子走回了家。",
                Scene(N("There was a girl behind the next car. Whichever car I picked, she was always one row farther away.|每隔一排车，都有个姑娘。我走到哪一排，她总在下一排。"),J("Is that you on the radio?|收音机里唱歌的是你吗？"),R("Try six-twenty. Just a hair to the left.|调到六二〇。再往左一点点。")),
                Road(4,"Look between the cars|从车缝里找她",J("A paper cup with a phone number.|纸杯上有个电话号码。"),H("I kept it dry in a rainstorm.|下着大雨呢。我没让它沾到一滴水。"),R("The speaker goes on the window, Walter.|把喇叭挂在窗上，沃尔特。")),
                Listen(0),
                Fight("Static between stations|电台之间的杂音",0,3,10,13,6,1,11,7),
                Scene(J("She called you Walter.|她叫你沃尔特。"),H("She called me lots of things.|她可没少给我取外号。")),
                Knot(1),
                Fight("A reel out of order|倒放的胶片",3,7,1,3,13,2,7,10,11),
                Listen(1),
                Road(5,"Find her seat|她坐在哪里",R("Is this your first dance?|第一次跳舞？"),H("With somebody watching, yes.|有人看着，倒是头一回。"),N("Hum knew all the words. I knew the space where she would laugh.|Hum 记得每一个词。我记得她在哪儿会笑。")),
                Offer(Trial.Projector),
                If(3,J("I held the speaker to his ear. He handed it back, cord neatly wound.|我把喇叭凑近他的耳朵。他把线绕得整整齐齐，还给我。")),
                If(-3,H("One dance before we go?|走之前，再跳一支？"),J("No one's watching.|没人看着。"))),
            new Chapter(4,Place.Wind,"Tornado Season|龙卷风季","May 1974  /  A green sky|1974 年 5 月　绿色的天空",
                "I have you|我接着你",
                "The wind can knock you down. Dash through each blue gust. He won't catch you again.|蓝色阵风会把你掀倒。迎风冲刺吧，往后他不会再接住你。",
                "I asked what would happen if I jumped before three. He was already underneath me.|我问还没数到三就跳会怎么样。他早已经站在下面了。",
                Road(6,"Race the storm|和风赛跑",J("The sky's the color of the inside of a pickle.|天绿得像腌黄瓜的瓤。"),H("Down here, June. I have you.|往下跳，June。我接着你。"),J("Again!|再来一次！")),
                Fight("Tin roof|掀起的屋顶",4,11,8,15,2,17,8,13),
                Light(0),
                Fight("Crawlspace|地窖入口",4,8,15,6,18,11,17,8,7),
                Badge(),
                Knot(2),
                Scene(J("How do you know where I'm going to land?|你怎么知道我会落在哪儿？"),H("I don't. I just start running.|我不知道。先跑起来再说。")),
                Offer(Trial.Funnel),
                Road(7,"Cross the fallen fence|越过倒下的围栏",N("One more fence.|还剩一道栏杆。"),J("Count it out. Wait for the blue. Now.|数拍子。等蓝色过来。就是现在。"),J("I made it. Look, I made it.|我过来了。你看，我过来了。"))),
            new Chapter(5,Place.Station,"The Last Train|末班车","Christmas Eve 1978  /  Track 2|1978 年平安夜　二号站台",
                "Wait for me|原地等我",
                "If the wire breaks, he keeps walking. Get close and take his hand to reconnect before you can anchor again.|断线后他会继续往前走。追到身边牵手，才能重新定桩。",
                "Ellen stitched her scarf to his coat. If she fell asleep, she'd feel him get up.|艾伦把围巾的一头缝在爸爸的工装上。哪怕睡着了，也能知道他什么时候起身。",
                Scene(J("There's a dry spot on the bench.|长椅上有一小块地方是干的。"),H("She was the first one here. Every Friday.|每个星期五，她都是头一个来。")),
                Road(8,"Read the arrivals board|看进站时刻",N("Six o'clock. Delayed.|六点，晚点。"),J("Whose mittens are these?|这是谁的手套？"),H("Ellen's. She used to clap when the doors opened.|艾伦的。一开车门，她就拍手。")),
                Fight("Mind the gap|小心站台间隙",1,5,6,7,8,5,6),
                Sign(1),
                Fight("Borrowed sleeves|借来的袖子",5,6,8,5,7,6,8,5,7),
                Road(9,"Walk the platform|沿站台走到底",J("My mom's name is Ellen.|我妈妈也叫艾伦。"),H("I know.|我知道。"),N("The train came in empty. His hand was still holding mine.|一列空车进了站。他还牵着我的手。")),
                Fight("The whistle blows twice|汽笛响了两次",4,5,7,8,6,7,11,8),
                Offer(Trial.Coat),
                Road(10,"Catch the connection|赶上换乘",J("Wait. I dropped my ticket.|等一下。我的票掉了。"),N("A footprint. Then another.|一个脚印。又一个脚印。"),J("I'll hold on this time.|这回换我拉住你。"))),
            new Chapter(6,Place.Table,"Thanksgiving|感恩节","November 1991  /  Place settings|1991 年 11 月　多摆一副碗筷",
                "You eat yet, kiddo?|吃过了没，小家伙？",
                "No more packed lunches. Your last heart slot and emergency snack disappear.|不会再有装好的午饭。失去一格生命上限和危急时的点心。",
                "He cut my pie into two pieces so I'd think I'd gotten seconds. It worked every time.|他把我的南瓜派切成两块，让我觉得自己又添了一份。每回都管用。",
                Scene(H("You eat yet, kiddo?|吃过了没，小家伙？"),J("You asked me that at the station.|在车站你就问过了。"),H("That was thirteen years ago.|那是十三年前了。")),
                Road(11,"Set the table|摆好餐桌",J("Rose. Ellen. Walter.|萝丝。艾伦。沃尔特。"),N("One place card was blank.|有一张座位卡没有写名字。"),H("I always make one extra.|我向来多摆一副。")),
                Light(1),
                Fight("Second helpings|再添一份",2,7,12,6,7,10,13,12),
                Knot(3),
                Fight("Somebody's chair|谁的椅子",1,12,7,16,6,13,7,0,12),
                Light(2),
                Scene(J("You saved me the corner.|你给我留了角上那块。"),H("More crust.|那儿的酥皮多。")),
                Offer(Trial.Chairs),
                If(6,N("He folded the napkin. Then folded it again, until there was nothing left to do.|他把餐巾折了一次。又折了一次。直到手上没事可做。")),
                If(-6,H("You eat yet, kiddo?|吃过了没，小家伙？"),J("Ask me again tomorrow.|明天再问我一遍吧。"))),
            new Chapter(7,Place.Grid,"Ice Storm|冰暴","February 2007  /  County dispatch|2007 年 2 月　县调度站",
                "The last call from Ellen|艾伦最后一通电话",
                "He wants to let this one go. He'll lose the reflex that intercepts a shot for you. The wire can still reflect it.|这次是他想忘记。以后他不会主动替你挡弹，仍可自己拉线反弹。",
                "She called to say the porch light was back on. For years he thought she'd called to ask why he wasn't there.|她来电是想告诉他，门廊灯亮了。他却一直以为她想问，爸爸为什么没有来。",
                Scene(N("That winter the lines came down across the whole county.|那年冬天，全县的电线都断了。"),H("Keep clear of the wire. Stay behind me.|离断线远点。到我身后来。")),
                Road(12,"Clock in|打卡上班",H("West feeder first.|先修西线。"),J("There's a second pair of gloves in here.|这里还有一副手套。"),H("She used to come with me.|她以前跟着我出工。")),
                Fight("Downed lines|断线",2,15,16,17,18,15,16,18),
                Sign(3),
                Fight("Three counties dark|三县停电",1,18,16,17,15,16,18,15,17),
                Listen(2),
                Scene(N("The ice took Ellen's car off the road. Walter was still out with the crew.|艾伦的车在冰面上滑出了公路。沃尔特还在抢修。"),
                      J("Ellen was my mom.|艾伦是我妈妈。"),H("I got every house but one.|我赶到了每一户。只差自己家。")),
                Fight("Keep the phones alive|别让电话停掉",2,16,17,7,18,15,17,18,16),
                Scene(H("June. Would you take this one? Please.|June。这一段，能替我收着吗？求你了。"),J("It's the last time you heard her voice.|可那是你最后一次听见她的声音。")),
                Offer(Trial.Foreman),
                If(7,H("Was I supposed to call somebody?|我是不是该给谁打个电话？"),J("I'll make the call.|我来打。")),
                If(-7,H("She said the light came on. That's all she said.|她说灯亮了。就这一句。"),J("Then you got our house, too.|那咱们家，你也修到了。"))),
            new Chapter(8,Place.Miles,"Eleven Miles|十一英里","Route 11  /  Mile zero|十一号公路　零英里",
                "The night I led|那夜我走在前面","June writes this page herself. No memory can be burned here.|这一页由 June 自己写。这里没有可以燃烧的记忆。",
                "I walked half a step ahead. It was the first thing he'd ever let me do for him.|我走在他前面半步。这是他头一回准我为他做的一件事。",
                Road(13,"Read the mileposts|辨认里程碑",H("The creek should be on our left.|小溪应该在左边。"),J("We already passed this truck.|我们已经路过这辆卡车了。"),H("You. Back away from that light.|你。离那盏灯远一点。")),
                Scene(N("He looked straight through me. There was no one else on the road.|他看着我，像在看我身后的什么人。整条路上只有我们。"),J("I won't fight you. I'll go first.|我不会打你的。换我走前面吧。")),
                new Step(Act.Trial,(int)Trial.Lost,"The first four miles|头四英里",pack:new[]{0}),
                Scene(J("One light. Now the next. Don't try to remember all of it.|先看这一盏。再看下一盏。不必一下都记起来。")),
                new Step(Act.Trial,(int)Trial.Lost,"The creek bridge|溪上的桥",pack:new[]{1}),
                Scene(H("I know that coat.|我认得那件外套。"),J("Good. Keep looking at it.|好。就看着它。")),
                new Step(Act.Trial,(int)Trial.Lost,"Mile eleven|第十一英里",pack:new[]{2}),
                Scene(J("There's the bend. Now it's my turn to leave the light on.|前面就是拐弯的地方。这回该我给你留灯了。"))),
            new Chapter(9,Place.Ward,"Room 9|九号病房","Harlan County  /  Visiting hours|哈兰县　探视时间",
                "The way home|回家的路",
                "The next light won't call to you. Remember the order of the doors and find the porch on your own.|下一盏灯不再指路。记住门的顺序，自己找回门廊。",
                "I drew the turn by the creek on his palm. When I got home I found he had drawn it on mine.|我把溪边的拐弯画在他手上。到家才发现，他也在我手心画了一遍。",
                Road(14,"Follow the linen cart|跟着送床单的车",J("No more street signs.|怎么没有路牌了？"),N("Room seven. Room eight.|七号。八号。"),J("The light's on in nine.|九号房亮着灯。")),
                Fight("Visiting hours|探视时间",5,6,3,8,7,2,11,13),
                Light(3),
                Scene(N("Walter Hale. Eighty-one. Retired lineman. Alzheimer's disease.|沃尔特·黑尔。八十一岁。退休线路工。阿尔茨海默病。"),
                      A("I'm June. I'm twenty-seven. I'm sitting in the chair by his bed.|我是 June。二十七岁。现在就坐在他床边的椅子上。"),
                      A("The girl in the street is ten. That's how old I am when he remembers me best.|街上那个孩子才十岁。那是他记得最清楚的我。")),
                Road(15,"A promise in pencil|铅笔写下的约定",A("He raised me after Mom died.|妈妈去世后，是外公养大了我。"),H("If you ever get lost, you look for the porch light.|你要是哪天迷路了，就找门廊灯。"),H("I'll leave it on.|我会给你留着。")),
                Fight("A little longer|再多一会儿",4,10,16,7,18,3,17,6,5),
                Listen(3),
                Offer(Trial.Corridor),
                Scene(A("I used to think I was taking things away from him. Then I found my notebook.|我一直以为是我带走了他的记忆。直到我翻开笔记本。"))),
            new Chapter(10,Place.Porch,"June|六月","One lamp left|还剩一盏灯",
                "Her name|她的名字","He will not know who you are.|他会忘记你是谁。",
                "He said my name slowly, twice, while I wrote it down. The second time was for me.|他慢慢念了两次我的名字。我把它写下来。第二次，是念给我听的。",
                Road(16,"The way back|走回去的路",J("The mailbox. The crooked gate.|信箱。歪了的院门。"),N("The house had been there all along.|房子一直在原来的地方。"),H("I know I left it on for somebody.|我记得这盏灯是为谁留的。")),
                Fight("The long night|长夜",3,1,8,16,3,12,18,11,7),
                Knot(4),
                Fight("One more minute|再等一分钟",4,10,15,17,6,13,18,8,2,16),
                Show(Trial.Last),
                Scene(H("There's only one thing left. Please don't ask me for it.|只剩一件事了。别让我把它交出去。"),J("It's okay, Grandpa.|没关系的，外公。")),
                new Step(Act.Name),
                new Step(Act.Stars,1),
                Scene(A("Every flash of light was an afternoon he had a story to tell. I wrote down every word he gave me.|每一道光，都是一个他能讲起往事的下午。他交给我的每个字，我都记下了。"),
                      W("Hey there. You lost?|你好。你迷路了吗？"),A("No, sir. I'm just visiting.|没有，先生。我来看看您。"),
                      N("He turned the bedside lamp toward my chair.|他把床头灯转向我这边。"),W("You eat yet, kiddo?|吃过了没，小家伙？")),
                new Step(Act.Curtain))
        };

        public static Step[] Side(Mode mode,int index,int round=0)
        {
            int family=index/5;
            Trial[] bosses={Trial.Keeper,Trial.Coat,Trial.King,Trial.Foreman};
            if(mode==Mode.Mirrors)return new[]{Sign(0),Sign(1),Sign(2),Sign(3),Sign(4),Sign(5)};
            if(mode==Mode.Circuits)return new[]{Knot(0),Knot(1),Knot(2),Knot(3),Knot(4)};
            if(mode==Mode.Study)return index%5==4?new[]{Show(bosses[family])}:
                new[]{Fight(Cast.All[index].Name,0,index,index,index)};
            if(mode==Mode.Duet)return new[]{Fight("Before the fireworks|烟花之前",3,10,11,12,10),Offer(Trial.King),
                Fight("After the fireworks|烟花之后",3,10,11,12,10),Sign(4),ShowSky()};
            int k=family*5;
            var a=Fight("First shift|上半夜",0,k,k+1,k+2,k+3,k+1,k);
            var b=Fight("Second shift|下半夜",1,k+2,k+3,k,k+1,k+2,k+3,k);
            if(mode==Mode.Watch)return new[]{a,Badge(),b,Show(bosses[family])};
            return new[]{a,Badge(),b,Sign(family),Show(bosses[family])};
        }
        public static int FamilyChapter(int family) => new[]{2,5,2,7}[family];
    }
}
