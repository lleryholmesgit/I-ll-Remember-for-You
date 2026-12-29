using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;
using static Porch.Geo;

namespace Porch
{
    // A beam enters from the right. The closing boards share the same hardware.
    // Changing the inlet from row 0 to row 2 changes the player's solution.
    public sealed class Mirrors
    {
        public readonly V[] Cells;
        public readonly int Start,Goal,Door;
        public readonly List<int> Solutions=new List<int>();
        public Mirrors(string coords,string mask,int target,int entry=0)
        {
            Cells=new V[mask.Length];Goal=target;Door=entry;
            for(int j=0;j<Cells.Length;j++){
                Cells[j]=new V(coords[2*j]-'0',coords[2*j+1]-'0');
                if(mask[j]=='1')Start|=1<<j;
            }
            for(int i=0;i<1<<Cells.Length;i++)if(Trace(i))Solutions.Add(i);
            if(Solutions.Count==0)throw new ArgumentException("Disconnected cabinet "+coords);
        }
        public bool Trace(int mask,List<V> points=null,List<int> hits=null)
        {
            int x=4,y=Door,dx=-1,dy=0;
            hits?.Clear();points?.Clear();points?.Add(new V(3.88f,Door));
            for(int n=0;n<49;n++){
                x+=dx;y+=dy;
                if(x<0||x>3||y<0||y>2){
                    bool ok=x<0&&y==Goal;
                    points?.Add(new V(ok?-.95f:Clamp(x,-.62f,3.87f),Clamp(y,-.55f,2.55f)));
                    return ok;
                }
                int id=Array.IndexOf(Cells,new V(x,y));
                if(id<0)continue;
                hits?.Add(id);points?.Add(Cells[id]);
                int sign=(mask&(1<<id))!=0?1:-1,old=dx;
                dx=sign*dy;dy=sign*old;
            }
            return false;
        }
        public static int Count(int k){int n=0;while(k>0){n++;k&=k-1;}return n;}
        public int Hint(int mask,List<int> hits)
        {
            int best=-1,min=int.MaxValue;
            foreach(int good in Solutions) {
                int d=Count(mask^good);if(d<min){min=d;best=good;}
            }
            foreach(int i in hits)if(((best^mask)&(1<<i))!=0)return i;
            return -1;
        }
        public static readonly Mirrors[] Boards={
            new Mirrors("30321211","0101",1),
            new Mirrors("303121220200","011100",0),
            new Mirrors("303222200001","110010",1),
            new Mirrors("202131320200","010110",0),
            new Mirrors("3031321110","01100",0),
            new Mirrors("3031321110","01100",0,2)
        };
    }

    public sealed partial class Journey
    {
        public int BoardIndex => Step.Variant==4&&!HasHug?5:Step.Variant;
        public Mirrors Cabinet => Mirrors.Boards[BoardIndex];
        public readonly List<V> Beam=new List<V>();
        public readonly List<int> Contacts=new List<int>();
        public bool Solved,Auto,ShowTarget;
        public int Suggestion,Tap=-1,EchoAt,EchoIndex;
        public float PuzzleDelay,PuzzleTime,TapTime;
        public V CircuitBase,CircuitTop,CircuitEnd,Fault;
        public readonly List<V> Targets=new List<V>();
        public V Anchor => CircuitBase+new V(1.15f,.13f);
        public bool HasFault => Step.Variant>0;
        public int Connected {get{int n=0;foreach(var t in Targets)if(InLoop(t))n++;return n;}}
        public bool ValidCircle => Looping&&Connected==Targets.Count&&(!HasFault||!InLoop(Fault));
        public static readonly int[][] Patterns={
            new[]{0,2,1,3},new[]{3,1,2,1,0},new[]{1,0,3,2,3,1},new[]{2,0,2,3,1,0,3}
        };
        public int[] Sequence => Patterns[Step.Variant];
        public int Lights => 4+Step.Variant;
        public int AllOn => (1<<Lights)-1;
        public int WindowPress(int mask,int k)
        {
            int n=Lights;return mask^(1<<k)^(1<<((k+1)%n))^(1<<((k+n-1)%n));
        }
        public int NextMove()
        {
            if(Kind==Act.Mirror)return Cabinet.Hint(Book.mask,Contacts);
            if(Kind==Act.Echo)return Sequence[Math.Min(EchoIndex,Sequence.Length-1)];
            int pick=-1,best=Lights+1;
            for(int i=0;i<=AllOn;i++){
                int n=Mirrors.Count(i);if(n>=best)continue;
                int state=Book.mask,first=-1;
                for(int j=0;j<Lights;j++)if((i&(1<<j))!=0){state=WindowPress(state,j);if(first<0)first=j;}
                if(state==AllOn){best=n;pick=first;}
            }
            return pick;
        }
        void ResetPuzzle()
        {
            Beam.Clear();Contacts.Clear();Targets.Clear();Suggestion=Tap=EchoAt=-1;
            EchoIndex=0;Solved=ShowTarget=Auto=false;PuzzleTime=PuzzleDelay=TapTime=0;
        }
        void StartPuzzle()
        {
            Auto=Book.assist!=0;
            if(Kind==Act.Mirror){
                if(Book.mask<0||Book.mask>=1<<Cabinet.Cells.Length)Book.mask=Cabinet.Start;
                Solved=Cabinet.Trace(Book.mask,Beam,Contacts);
                PuzzleDelay=.79f;
            }
            if(Kind==Act.Echo){ EchoIndex=0;EchoAt=-1;PuzzleDelay=Sequence.Length*.71f+.68f; }
            if(Kind==Act.Windows){
                if(Book.mask<0||Book.mask>AllOn){
                    int k=AllOn;
                    foreach(int i in new[]{1,3,5,6})if(i<Lights)k=WindowPress(k,i);
                    if(k==AllOn)k=WindowPress(k,0);
                    Book.mask=k;
                }
                Solved=Book.mask==AllOn;
            }
        }
        void CompletePuzzle()
        {
            if(!Auto) {
                if(Book.health<Book.Hearts)Book.health++;
                else Gain();
            }
            Fx(Beat.Chime,June);SetMoment(Moment.Reveal);
        }
        void Puzzle(float dt,Pad p)
        {
            PuzzleTime+=dt;TapTime=Math.Max(0,TapTime-dt);
            if(Solved){CompletePuzzle();return;}
            if(p.Auto){Auto=true;Book.assist=1;ShowTarget=true;Bookmark();}
            if(Kind==Act.Echo&&p.Help&&!Auto){
                EchoAt=-1;EchoIndex=0;PuzzleDelay=Sequence.Length*.71f+.68f;
            }
            if(p.Help&&Kind!=Act.Echo) {
                Suggestion=NextMove();ShowTarget=true;Emit(Beat.Tap);
            }
            if(PuzzleDelay>0){
                PuzzleDelay-=dt;
                if(Kind==Act.Echo&&!Auto){
                    int j=Sequence.Length-1-(int)Math.Floor(PuzzleDelay/.71f);
                    if(j>=0&&j<Sequence.Length&&j!=EchoAt){EchoAt=j;Tap=Sequence[j];TapTime=.47f;Emit(Beat.Click);}
                }
                return;
            }
            int pick=p.Pick-1;
            if(Auto) {pick=NextMove();PuzzleDelay=.42f;}
            if(pick<0)return;
            if(Kind==Act.Mirror){
                if(pick>=Cabinet.Cells.Length)return;
                Book.mask^=1<<pick;
                Solved=Cabinet.Trace(Book.mask,Beam,Contacts);
            }else if(Kind==Act.Echo){
                if(pick>=4)return;
                if(pick!=Sequence[EchoIndex]){
                    EchoIndex=0;EchoAt=-1;PuzzleDelay=Sequence.Length*.71f+.68f;
                    Cue(Hint.Wrong);Emit(Beat.Wrong);return;
                }
                EchoIndex++;Solved=EchoIndex==Sequence.Length;
            }else{
                if(pick>=Lights)return;
                Book.mask=WindowPress(Book.mask,pick);Solved=Book.mask==AllOn;
            }
            Tap=pick;TapTime=.33f;Book.moves++;Suggestion=-1;ShowTarget=false;
            Emit(Beat.Turn);
            if(!Solved)Bookmark();
        }
        void StartCircle()
        {
            int n=Step.Variant;
            float s=n%2==0?1:-1;
            CircuitBase=new V(-4.91f*s,2.41f);
            CircuitTop=new V(.18f*s,-2.77f);
            CircuitEnd=new V(4.052f*s,2.329f);
            June=CircuitBase+new V(-.78f*s,1.43f);Hum=Bound(June+new V(1.15f,.13f));
            Lamps.Add(new LightPost(CircuitTop));
            Targets.Add(new V(-.59f*s,.58f));Targets.Add(new V(1.11f*s,.91f));
            if(n>=2)Targets.Add(new V(.26f*s,-.967f));
            if(n>=3)Targets.Add(new V(-1.5f*s,1.28f));
            Fault=new V(3.38f*s,-1.16f);
            ShowTarget=n==0;
        }
        public V CircuitGuide => !Wired?CircuitBase:!Looping?CircuitTop:CircuitEnd;
        void Circle(float dt,Pad p)
        {
            if(Solved){CompletePuzzle();return;}
            if(p.Help||p.Attack)ShowTarget=true;
            if(p.Auto){Auto=ShowTarget=true;Book.assist=1;}
            if(Step.Variant>=2)Fault=new V((Step.Variant%2==0?1:-1)*(2.175f+1.5f*Sin(Local*1.35f)),.33f+1.04f*Cos(Local*1.35f));
            if(Auto){
                June=Towards(June,CircuitGuide,dt*5.41f);
                if(V.Distance(June,CircuitGuide)<.094f&&CanPin) {
                    if(!Wired&&V.Distance(Hum,Anchor)<.28f)Plant();
                    else if(Looping&&ValidCircle)CheckCircuit();
                }else if(!Wired&&V.Distance(June,CircuitBase)<.05f)Hum=Towards(Hum,Anchor,dt*5);
                if(Wired&&V.Distance(Hum,Anchor)>.68f){Pinned=false;Loop=-1;}
            }
        }
        void CheckCircuit()
        {
            if(ValidCircle){Solved=true;Fx(Beat.Arc,June,1,.38f,Hum);return;}
            Cue(!Looping?Hint.Pin:InLoop(Fault)?Hint.Wrong:Hint.Order);
            Pinned=false;Loop=-1;PinCD=.22f;ShowTarget=true;Emit(Beat.Wrong);
        }
    }
}
