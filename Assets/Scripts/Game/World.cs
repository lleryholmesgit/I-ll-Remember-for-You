using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;

namespace Porch
{
    // Coordinates are metres on the street plane. Positive Y is toward the player.
    public static class Geo
    {
        public const float Tau = (float)Math.PI * 2;
        public static float Clamp(float v, float lo = 0, float hi = 1) => Math.Max(lo, Math.Min(hi, v));
        public static float Smooth(float x) { x = Clamp(x); return x*x*(3-2*x); }
        public static float Sin(float v) => (float)Math.Sin(v);
        public static float Cos(float v) => (float)Math.Cos(v);
        public static V Polar(float a) => new V(Sin(a),Cos(a));
        public static float Angle(V v) => (float)Math.Atan2(v.X,v.Y);
        public static float Wrap(float a) => (float)Math.Atan2(Sin(a),Cos(a));
        public static V Norm(V v) => v.LengthSquared() < .00001f ? V.Zero : V.Normalize(v);
        public static V Left(V v) => new V(v.Y,-v.X);
        public static V Towards(V p,V target,float max)
        {
            var d=target-p;
            return d.LengthSquared() < max*max ? target : p+Norm(d)*max;
        }
        public static V Nearest(V p,V a,V b)
        {
            var d=b-a;
            return a+d*Clamp(V.Dot(p-a,d)/Math.Max(.0001f,d.LengthSquared()));
        }
        public static float Line(V p,V a,V b) => V.Distance(p,Nearest(p,a,b));
        public static float Cross(V a,V b) => a.X*b.Y-a.Y*b.X;
        public static bool Inside(V p,V a,V b,V c)
        {
            float det=Cross(b-a,c-a);
            if(Math.Abs(det)<.8f)return false;
            float u=Cross(b-p,c-p)/det, v=Cross(c-p,a-p)/det;
            return u>=-.015f && v>=-.015f && u+v<=1.015f;
        }
    }

    public readonly struct Words
    {
        public readonly string En,Zh;
        public Words(string en,string zh) { En=en; Zh=zh; }
        public string In(bool zh) => zh ? Zh??En??"" : En??Zh??"";
        public bool Empty => string.IsNullOrEmpty(En);
        public static implicit operator Words(string pair)
        {
            if(string.IsNullOrEmpty(pair))return default;
            int k=pair.IndexOf('|');
            return k<0?new Words(pair,pair):new Words(pair.Substring(0,k),pair.Substring(k+1));
        }
        public override string ToString() => En;
    }

    public sealed class Role
    {
        public readonly string Key,Family;
        public readonly Words Name,Move,Counter;
        public readonly float Height,Width;
        public Role(string key,string family,string zh,string en,string zm,string em,string zc,string ec,float h,float w)
        {
            Key=key; Family=family; Name=new Words(en,zh); Move=new Words(em,zm);
            Counter=new Words(ec,zc); Height=h; Width=w;
        }
    }

    public enum Act { Talk, Road, Wave, Circle, Mirror, Echo, Windows, Gift, Trial, Decision, Name, Stars, Curtain }
    public enum Trial { Moth, Keeper, King, Projector, Funnel, Coat, Chairs, Foreman, Lost, Corridor, Last }
    public enum Place { Porch, Fair, Carousel, DriveIn, Wind, Station, Table, Grid, Miles, Ward, Bed }
    public enum Mode { Story, Night, Study, Duet, Mirrors, Circuits, Watch, Replay }
    public enum Moment { Play, Embrace, Ignite, Reveal, Fall, Complete }
    public enum Beat { Tap, Hit, Heal, Slam, Spark, Chime, Bell, Glass, Boom, Dash, Call, Shatter, Buzz, Catch, Turn, Click, Hurt, Phone, Hold, Latch, Perfect, Arc, Wind, Break, Wave, Wrong, Heart }
    public enum Power { None, Duet, Circuit, Boots }
    public enum Hint { None, Pin, Recall, Snipped, Protected, Shelter, Lost, Mended, Short, Ration, High, Ground, Light, Wrong, Order, Catch, Fall, Dodge, Reconnect, Gift, Open, Voice, Invincible, Ready, Charged, Interrupt, Matched, Block, Fix, Warm, Echo, Hand, NoTorch, NoHug, NoCatch, NoFood, NoShield, NoSong, NoWay, NoWait, Remember, Full, LostWire }

    public readonly struct ScriptLine
    {
        public readonly string Speaker;
        public readonly Words Text;
        public ScriptLine(string speaker,Words text) { Speaker=speaker; Text=text; }
    }
    public sealed class Step
    {
        public readonly Act Kind;
        public readonly int Variant;
        public readonly Words Name;
        public readonly ScriptLine[] Lines;
        public readonly int[] Pack;
        public readonly int Branch;
        public Step(Act kind,int variant=0,Words name=default,ScriptLine[] lines=null,int[] pack=null,int branch=0)
        {
            Kind=kind; Variant=variant; Name=name; Lines=lines; Pack=pack; Branch=branch;
        }
    }
    public sealed class Chapter
    {
        public readonly int Id;
        public readonly Place Set;
        public readonly Words Name,Year,Memory,Cost,Page;
        public readonly Step[] Steps;
        public Chapter(int id,Place set,Words name,Words year,Words memory,Words cost,Words page,params Step[] steps)
        {
            Id=id; Set=set; Name=name; Year=year; Memory=memory; Cost=cost; Page=page; Steps=steps;
        }
    }

    // Save only committed story decisions and the start of the current challenge.
    // Replaying a chapter and the practice rooms own independent copies.
    [Serializable]
    public sealed class Book
    {
        public int version=3,chapter=1,step,burnt,finished,found,gifts,chosen;
        public int health=6,charge,warmth,repairs,hugs,missed,badRepairs;
        public int cursor,mask=-1,moves,assist,extra,words,seconds;
        public bool done,snack=true,afterWave;
        public bool Lost(int n) => (burnt&(1<<(n-1)))!=0;
        public bool Told(int n) => n==8 ? (finished&128)!=0 : Lost(n);
        public bool Full => (burnt & 895)==895 && (finished&128)!=0;
        public bool Has(Power p) => (gifts&(1<<(int)p))!=0;
        public int Hearts => Lost(6)?5:6;
        public Book Copy() => (Book)MemberwiseClone();
        public bool Valid()
        {
            if(version!=3||chapter<1||chapter>10||step<0||step>=Story.Chapters[chapter-1].Steps.Length)return false;
            if((burnt&~895)!=0||(finished&~1023)!=0||health<1||health>6||charge<0||charge>3)return false;
            if(cursor<0||cursor>32||mask < -1 ||mask>255||repairs<0||hugs<0||missed<0)return false;
            if(chapter>1&&!Lost(1))return false;
            if((chosen&~382)!=0||(chosen&burnt)!=0||(gifts&~14)!=0||(found&~1023)!=0)return false;
            if(badRepairs<0||warmth<0||warmth>1||seconds<0||assist<0||assist>1||moves<0)return false;
            var s=Story.Chapters[chapter-1].Steps[step];
            if(afterWave&&s.Kind!=Act.Wave&&!(s.Kind==Act.Trial&&s.Variant==(int)Trial.Lost&&s.Pack[0]==2))return false;
            if(cursor>0&&(s.Lines==null||cursor>=s.Lines.Length))return false;
            if(s.Kind==Act.Road){
                if(extra<0||extra>6||words<0||words>63)return false;
                if(s.Variant==2&&Mirrors.Count(words)!=extra)return false;
            }
            if(done && (!Lost(10)||chapter!=10))return false;
            return true;
        }
    }
    public struct Pad
    {
        public V Move;
        public bool Attack,Dash,Wire,Burn,Next,Help,Auto,Back;
        public int Pick; // 1-based mirror, card or response
    }
    public class LightPost
    {
        public V P;
        public bool Lit,Broken,Shorted,Busy;
        public float Glow;
        public LightPost(V pos,bool lit=true,bool broken=false) { P=pos; Lit=lit; Broken=broken; }
    }
    public sealed class Foe
    {
        public readonly int Id,Type;
        public V Pos,Face,From,Aim;
        public int Hp,MaxHp,Stage,Round,Target;
        public float Age,Time,Delay,Flash,Stun,Previous,Armor;
        public bool Away,Hit,Snapped;
        public Foe(int id,int kind,V pos,int hp)
        {
            Id=id; Type=kind; Pos=pos; Hp=MaxHp=hp; Face=Geo.Norm(-pos); Delay=.6f+.14f*(id%5); Target=-1;
        }
        public bool Keeper => Type==0||Type==6||Type==12||Type==16;
        public bool Shooter => Type==3||Type==7||Type==10||Type==13||Type==17||Type==18;
        public bool Winding => Stage==1;
        public bool Charging => Stage==2;
        public bool Guarded => Armor>0;
    }
    public enum Danger { Bolt, Plate, Circle, Ring, Drop, Track, Curtain, Ice, Gale, Cut, Horse, Surge, Whip }
    public sealed class Threat
    {
        public Danger Kind;
        public V P,Dir,Origin;
        public float Age,Delay,Life,Size,Speed,Angle;
        public int Owner;
        public bool Hit,Reflected,Defused;
        public float Remaining => Delay-Age;
        public bool Live => Age>=Delay && Age<Delay+Life && !Defused;
        public float Progress => Geo.Clamp((Age-Delay)/Life);
        public bool Missile => Kind==Danger.Bolt||Kind==Danger.Plate;
    }
    public struct Flash
    {
        public Beat Kind;
        public V A,B;
        public float Age,Span,Size;
        public int Seed;
    }
}
