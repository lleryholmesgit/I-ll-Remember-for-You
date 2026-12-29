using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    // One fixed-step simulation for phone, desktop, chapter replays and the playthrough checks.
    public sealed partial class Journey
    {
        public const float Tick = 1f/60;
        public Book Book {get;private set;}
        public readonly Mode Mode;
        public int Selection {get;private set;}
        public bool Easy;
        public int Round,Losses;
        public Action<Book> Save;
        public Action<Beat> Sound;
        public Chapter Chapter => Story.Chapters[Book.chapter-1];
        public int Ch => Book.chapter;
        public bool Campaign => Mode==Mode.Story||Mode==Mode.Replay;
        public Step Step => steps[Book.step];
        public int Total => steps.Length;
        public Act Kind {get;private set;}
        public Moment Moment {get;private set;}
        public Place Place
        {
            get {
                if(Kind==Act.Curtain||Kind==Act.Talk&&Ch==10&&Book.Lost(10))return Place.Bed;
                if(Mode==Mode.Mirrors)return new[]{Place.Fair,Place.Station,Place.Carousel,Place.Grid,Place.Fair,Place.Fair}[Step.Variant];
                if(!Campaign)return Mode==Mode.Circuits?Place.Porch:new[]{Place.Fair,Place.Station,Place.Carousel,Place.Grid}[Selection/5];
                if(Ch==2 && Book.step>=7 && Kind!=Act.Stars)return Place.Carousel;
                return Chapter.Set;
            }
        }
        public bool Combat => Kind==Act.Wave||Kind==Act.Trial;
        public bool Control => Combat||Kind==Act.Road||Kind==Act.Circle;
        public bool IsBoard => Kind==Act.Echo||Kind==Act.Windows||Kind==Act.Mirror;
        public bool Optional => Ch!=1 && Ch!=10;
        public bool LastResort => Kind==Act.Trial && Step.Kind==Act.Decision && Optional &&
            Moment==Moment.Play && !Book.Lost(Ch);
        public bool HasHug => !Book.Lost(2);
        public bool HasSong => !Book.Lost(3);
        public bool HasCatch => !Book.Lost(4);
        public bool HasWait => !Book.Lost(5);
        public bool HasGuard => !Book.Lost(7);
        public bool HasMap => !Book.Lost(9);
        public bool Leads => Ch>=8 && Campaign;
        public bool LostTrial => Kind==Act.Trial && Trial==Trial.Lost;
        public bool Lifted => Ride>0 || (Kind==Act.Mirror && BoardIndex!=5 && HasHug);
        public bool HasGift(Power gift) => Book.Has(gift);
        public ScriptLine Line => Step.Lines==null?default:Step.Lines[Math.Min(Book.cursor,Step.Lines.Length-1)];
        public V June,Hum,Heading,Gaze,DashHeading,WireEnd,StartJ,StartH;
        public float Time,Local,Phase,Walk,HumWalk,Invincible,Flinch,Concern,Dash,DashCD,Strike,SwingCD,ComboCD,Slow,PinCD;
        public int Combo,Strikes,Score;
        public float HumSpeed,JuneSpeed,GuardCD,CatchCD,Ride,Caught,Airborne,WarmPulse,Hold,Quiet;
        public bool Pinned,Disconnected,HighSafe;
        public readonly List<LightPost> Lamps = new List<LightPost>();
        public readonly List<Foe> Foes = new List<Foe>();
        public readonly List<Threat> Threats = new List<Threat>();
        public readonly List<Flash> Sparks = new List<Flash>();
        public Hint Toast;
        public float ToastTime;
        public int Changed,EffectSeed;
        Step[] steps;
        Book checkpoint;
        float clock;
        int frame;
        bool released;
        public Journey(Mode mode=Mode.Story,int index=0,Book from=null,bool easy=false,Action<Book> save=null)
        {
            Mode=mode; Selection=Math.Max(0,Math.Min(index,19)); Easy=easy; Save=save;
            Book=from?.Copy()??new Book();
            if(mode==Mode.Replay&&from==null)Book.chapter=Math.Max(1,Math.Min(10,index));
            if(mode==Mode.Replay&&Ch>1)Book.burnt|=1;
            if(Campaign)steps=Chapter.Steps;
            else {
                if(mode==Mode.Duet)Selection=14;
                Book.chapter=Story.FamilyChapter(Selection/5);
                steps=Story.Side(mode,Selection);
            }
            if(Book.done){Kind=Act.Curtain;Moment=Moment.Complete;return;}
            Enter();
        }
        void Emit(Beat kind) { Sound?.Invoke(kind); }
        void Cue(Hint text,float span=1.65f) { Toast=text; ToastTime=span; }
        void Fx(Beat kind,V a,float radius=1,float duration=.46f,V? end=null,bool sound=true)
        {
            Sparks.Add(new Flash{Kind=kind,A=a,B=end??a,Size=radius,Span=duration,Seed=++EffectSeed});
            if(sound)Emit(kind);
        }
        void Commit()
        {
            if(Mode==Mode.Story)Save?.Invoke(Book.Copy());
        }
        void Bookmark() { checkpoint=Book.Copy(); Commit(); }
        void SetMoment(Moment value)
        {
            Moment=value; Phase=0; Changed++;
            StartJ=June; StartH=Hum;
            if(value!=Moment.Play) { Pinned=false;Repair=-1;Recall=0;Loop=-1;Hold=0; }
        }
        void Enter()
        {
            Kind=Step.Kind;
            if(Kind==Act.Decision&&(Book.chosen&(1<<(Ch-1)))!=0) Kind=Act.Trial;
            Local=0; Hold=0; released=false; Changed++; frame=0;
            Lamps.Clear(); Foes.Clear(); Threats.Clear(); Sparks.Clear();
            Toast=Hint.None; ToastTime=0; Flinch=Concern=Invincible=Ride=Caught=Airborne=Strike=Dash=DashCD=PinCD=0;
            GuardCD=SwingCD=ComboCD=CatchCD=Slow=WarmPulse=Quiet=0;
            Pinned=Disconnected=HighSafe=false; Combo=Strikes=0; JuneSpeed=HumSpeed=0;
            June=new V(-1.4f,2.8f); Hum=new V(.35f,2.46f); Heading=new V(0,-1); Gaze=June;
            ResetWire(); ResetEncounter(); ResetPuzzle(); ResetTrial();
            Book.health=Math.Min(Book.Hearts,Math.Max(1,Book.health));
            if(Kind==Act.Road)StartRoad();
            if(Kind==Act.Wave)StartWave();
            if(Kind==Act.Circle)StartCircle();
            if(Kind==Act.Trial)StartTrial();
            if(IsBoard)StartPuzzle();
            if(Kind==Act.Stars)Emit(Beat.Bell);
            SetMoment(Book.afterWave?Moment.Embrace:Moment.Play);
            Bookmark();
        }
        public void Retry()
        {
            if(checkpoint==null||Moment==Moment.Ignite||Moment==Moment.Embrace||Moment==Moment.Complete||Moment==Moment.Reveal)return;
            Book=checkpoint.Copy();
            if(Moment==Moment.Fall) {
                Losses++; Book.health=Book.Hearts; Book.charge=Math.Max(1,Book.charge);
            }
            Enter();
        }
        void Advance()
        {
            Book.afterWave=false;
            Book.cursor=Book.moves=Book.assist=Book.extra=Book.words=0;
            Book.mask=-1;
            do {
                Book.step++;
                if(Book.step>=steps.Length){
                    if(Campaign) Book.finished|=1<<(Ch-1);
                    if(Mode==Mode.Watch) {
                        Round++;Selection=(Selection+5)%20;
                        Book.chapter=Story.FamilyChapter(Selection/5);
                        steps=Story.Side(Mode,Selection,Round);Book.step=0;
                        Book.health=Math.Min(Book.Hearts,Book.health+1);
                        break;
                    }
                    if(Mode!=Mode.Story||Ch==10) {
                        Book.step=steps.Length-1;
                        Book.done=Mode==Mode.Story;
                        SetMoment(Moment.Complete);Commit();return;
                    }
                    Book.step=0;Book.chapter++;steps=Chapter.Steps;
                    Book.health=Book.Hearts; Book.snack=!Book.Lost(6); Book.charge=Math.Min(Book.charge,2);
                    Losses=0;Emit(Beat.Chime);
                }
            }while(Step.Branch!=0&&Book.Lost(Math.Abs(Step.Branch))!=(Step.Branch>0));
            Enter();
        }
        void FinishWave()
        {
            Foes.Clear();Threats.Clear();Invincible=2;Flinch=Dash=Strike=Ride=Caught=Airborne=0;
            SetMoment(Moment.Embrace);
            if(HasHug)Book.hugs++;
            else Book.missed++;
            // An incoming call during the embrace must not replay a won fight.
            Book.afterWave=true;Bookmark();Emit(Beat.Wave);
        }
        void Embrace(float dt,Pad pad)
        {
            if(HasHug&&Phase>=1.51f&&Phase-dt<1.51f){
                Book.warmth=1;Emit(Beat.Heart);
            }
            if(Phase>(HasHug?3.42f:3.24f)||pad.Next&&Phase>1.62f)Advance();
        }
        void Decide(float dt,Pad p)
        {
            if(!p.Burn)released=true;
            if(Local<.26f)return;
            if(Optional&&(p.Next||p.Pick==1)&&!p.Burn){
                Book.chosen|=1<<(Ch-1); Emit(Beat.Latch); Enter(); return;
            }
            HoldFlame(dt,p);
        }
        void HoldFlame(float dt,Pad p)
        {
            if(!p.Burn)released=true;
            if(!p.Burn||!released) {Hold=0;return;}
            if(Hold<=0)Emit(Beat.Hold);
            Hold+=dt;
            if(Hold<1.9999f)return;
            int bit=1<<(Ch-1);
            Book.burnt|=bit; Book.health=Math.Min(Book.health,Book.Hearts);
            if(Ch==6)Book.snack=false;
            if(Ch==2)Book.warmth=0;
            Book.chosen&=~bit;
            // The decision is durable before the cinematic. Resume cannot buy back a memory.
            if(Kind==Act.Trial)Kind=Act.Decision;
            Threats.Clear();Sparks.Clear();Foes.Clear();Ride=Caught=Airborne=Flinch=Slow=0;
            SetMoment(Moment.Ignite);Bookmark();
        }
        void Ignition(float dt)
        {
            if(Phase>=1.15f&&Phase-dt<1.15f)Emit(Beat.Boom);
            if(Phase>3.15f)Advance();
        }
        public void Update(Pad p,float real=Tick)
        {
            if(Moment==Moment.Complete)return;
            clock+=real;
            if(clock>=1) { Book.seconds++;clock-=1; }
            Slow=Math.Max(0,Slow-real);
            if(LastResort) {
                // A player may try to spare the memory, then change their mind.
                // Hold time is real time. The fight continues in slow motion.
                HoldFlame(real,p);
                if(Moment==Moment.Ignite)return;
            }
            float dt=LastResort&&Hold>0?real*.26f:Slow>0?real*.35f:real;
            frame++;Time+=dt;Local+=dt;Phase+=dt;
            ToastTime=Math.Max(0,ToastTime-dt);Quiet=Math.Max(0,Quiet-dt);
            for(int i=Sparks.Count-1;i>=0;i--){
                var f=Sparks[i];f.Age+=dt;
                if(f.Age>f.Span)Sparks.RemoveAt(i);else Sparks[i]=f;
            }
            switch(Moment){
                case Moment.Embrace:Embrace(dt,p);return;
                case Moment.Fall:if(Phase>.4f&&p.Next)Retry();return;
                case Moment.Ignite:Ignition(dt);return;
                case Moment.Reveal:if(Phase>2.1f||p.Next&&Phase>.72f)Advance();return;
            }
            if((Kind==Act.Decision||Kind==Act.Name)&&Book.Lost(Ch)){
                SetMoment(Moment.Ignite);return;
            }
            switch(Kind){
                case Act.Talk:
                    if(p.Next&&Local>.13f){
                        if(Book.cursor+1>=Step.Lines.Length)Advance();
                        else {Book.cursor++;Local=0;Emit(Beat.Tap);Bookmark();}
                    }
                    break;
                case Act.Decision:case Act.Name:Decide(real,p);break;
                case Act.Gift:
                    if(p.Pick>=1&&p.Pick<=3){
                        var gift=(Power)p.Pick;
                        if(HasGift(gift)) { Book.health=Book.Hearts;Book.charge=3; }
                        Book.gifts|=1<<p.Pick;Emit(Beat.Heal);Advance();
                    }
                    break;
                case Act.Wave:case Act.Trial:case Act.Circle:case Act.Road:
                    int version=Changed;
                    Move(dt,p);
                    if(version!=Changed)return;
                    if(Kind==Act.Wave)Wave(dt);
                    else if(Kind==Act.Trial)Challenge(dt,p);
                    else if(Kind==Act.Circle)Circle(dt,p);
                    else Travel(dt,p);
                    if(version!=Changed)return;
                    Hazards(dt);
                    if(version==Changed)Think(dt);
                    break;
                case Act.Mirror:case Act.Echo:case Act.Windows:Puzzle(dt,p);break;
                case Act.Stars:
                    if(Local>2.58f&&Local-dt<=2.58f)Emit(Beat.Boom);
                    if(Local>(Step.Variant==1?9:6)||Local>3.4f&&p.Next)Advance();break;
                case Act.Curtain:
                    if(Local>.3f&&p.Next)Advance();break;
            }
        }
        public Book Snapshot() => (Moment==Moment.Ignite||Moment==Moment.Complete?Book:checkpoint??Book).Copy();
    }
}
