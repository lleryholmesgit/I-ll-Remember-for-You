using System;
using System.Collections.Generic;
using Porch;
using System.Numerics;

static class Routes
{
    static void Require(bool yes,string why){ if(!yes)throw new Exception(why); }
    static string Where(Journey x) =>
        $"chapter {x.Ch} step {x.Book.step} {x.Kind} {x.Step.Variant} {x.Trial} {x.Count}/{x.MaxCount} at {x.Local:F1} {x.June} {x.Hum} {x.Book.cursor} doors={x.LitCount} n={x.Foes.Count} loop={x.Loop} hp={x.Book.health} {x.Moment}";
    static int Sim(Journey x,int lost,bool verbose=false,bool automatic=false)
    {
        int stamp=-1,wait=0,i=0,falls=0;
        for(;i<550000;i++){
            if(x.Changed!=stamp){
                stamp=x.Changed;
                if(verbose)Console.WriteLine($"t={i/60} "+Where(x));
                if(x.Moment==Moment.Fall&&++falls>16)throw new Exception("Too many retries "+Where(x));
                if(x.Moment==Moment.Complete)break;
                wait=0;
                if(x.Mode==Mode.Story)Require(x.Snapshot().Valid(),"Bad snapshot "+Where(x));
            }
            if(++wait>60*97)throw new Exception("No progression "+Where(x));
            var p=Walkthrough.Input(x,lost,true,!automatic);
            x.Update(p);
            if(x.Mode==Mode.Watch&&x.Round>=4)break;
        }
        Require(i<550000,"Stuck "+Where(x));
        if(x.Mode==Mode.Story){
            Require(x.Book.done&&x.Book.finished==1023,"Ending "+Where(x));
            Require(x.Book.burnt==lost,"Burnt "+x.Book.burnt+" vs "+lost);
            Require(x.Book.Full==(lost==895),"Notebook");
            Require(x.Book.badRepairs>0&&x.Book.repairs>0,"No crossed wire");
            Require(x.Book.hugs>0 && x.Book.missed>0==x.Book.Lost(2),"No change in embrace");
        }
        Console.WriteLine($"{x.Mode} {x.Selection} mask={lost} seconds={i/60} retries={falls} hugs={x.Book.hugs}/{x.Book.missed} repairs={x.Book.repairs} wrong={x.Book.badRepairs} chain={x.Chains} catches={x.Catches} blocks={x.HitsBlocked} rides={x.Rides} hand={x.SafeHands}");
        return i;
    }
    static void Main(string[] args)
    {
        Contracts.Verify();
        int cases=0;var points=new List<Vector2>();var contacts=new List<int>();
        foreach(var cabinet in Mirrors.Boards){
            for(int m=0;m<1<<cabinet.Cells.Length;m++){
                int mask=m,j=0;
                while(!cabinet.Trace(mask,points,contacts)){
                    int i=cabinet.Hint(mask,contacts);
                    Require(i>=0&&j++<cabinet.Cells.Length,"Beam "+m);
                    mask^=1<<i;
                }
                cases++;
            }
        }
        Console.WriteLine($"Mirrors {cases} ok");
        if(args.Length>0&&args[0]=="all"){
            for(int i=0;i<128;i++)Sim(new Journey(),513|((i&63)<<1)|((i&64)<<2));
            for(int i=0;i<20;i++)Sim(new Journey(Mode.Study,i),0);
            for(int i=0;i<20;i+=5)Sim(new Journey(Mode.Night,i),0);
            Sim(new Journey(Mode.Watch),0);
            Sim(new Journey(Mode.Duet),513);Sim(new Journey(Mode.Duet),895);
            Sim(new Journey(Mode.Circuits),0,false,true);
            Sim(new Journey(Mode.Mirrors),0,false,true);
            return;
        }
        foreach(var mask in new[]{513,895})Sim(new Journey(),mask,args.Length>0);
        foreach(var mask in new[]{513,895})Sim(new Journey(Mode.Duet),mask);
    }
}
