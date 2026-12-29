using System;
using System.Linq;
using V=System.Numerics.Vector2;
using Porch;

static class Contracts
{
    static void Check(bool ok,string error) { if(!ok)throw new Exception(error); }
    static void Run(Journey g,int ticks,Pad pad=default) { for(int i=0;i<ticks;i++)g.Update(pad); }
    static Book Decision(int chapter)
    {
        var steps=Story.Chapters[chapter-1].Steps;
        int k=Array.FindIndex(steps,s=>s.Kind==Act.Decision||s.Kind==Act.Name);
        return new Book{chapter=chapter,step=k,burnt=chapter==1?0:1,finished=(1<<(chapter-1))-1};
    }
    public static void Verify()
    {
        var fire=new Pad{Burn=true};
        var keep=new Pad{Next=true};
        int burned=0,second=0,tasks=0;
        foreach(var chapter in Story.Chapters) {
            int ch=chapter.Id;
            for(int s=0;s<chapter.Steps.Length;s++){
                if(chapter.Steps[s].Kind!=Act.Road)continue;
                var b=new Book{chapter=ch,step=s,cursor=1,burnt=ch==1?0:1};
                var game=new Journey(from:b);
                if(!game.OnJob)continue;
                int count=game.JobCount;
                for(int i=0;i<2700&&game.OnJob;i++){
                    int progress=game.Book.extra;
                    game.Update(Walkthrough.Input(game));
                    if(game.Book.extra==progress)continue;
                    var checkpoint=game.Snapshot();
                    Check(checkpoint.Valid(),"Bad street checkpoint "+game.Job);
                    game=new Journey(from:checkpoint);
                    Check(game.Book.extra==progress+1,"Lost street progress");
                }
                Check(!game.OnJob && game.Book.extra==count,"Street resume "+game.Job);
                tasks++;
            }
            if(ch==8)continue;
            Book latest=null;
            var decision=new Journey(from:Decision(ch),save:b=>latest=b.Copy());
            Run(decision,144,fire);
            Check(!decision.Book.Lost(ch),"Held input spilled into a decision");
            Run(decision,1);
            Run(decision,119,fire);
            Check(!latest.Lost(ch)&&decision.Moment==Moment.Play,"Burn before two seconds");
            Run(decision,1);
            Check(decision.Hold==0&&!decision.Book.Lost(ch),"Release failed");
            Run(decision,120,fire);
            Check(decision.Moment==Moment.Ignite&&latest.Lost(ch)&&latest.Valid(),"Lost ignition "+ch);
            decision.Retry();
            Check(decision.Snapshot().Lost(ch),"Retry refunded a memory");
            var after=new Journey(from:latest);
            Run(after,1);
            Check(after.Moment==Moment.Ignite,"Could undo with restart");
            Run(after,193);
            Check(after.Book.Lost(ch)&&after.Book.step>latest.step,"Could not leave ignition on resume");
            burned++;
            if(ch==1||ch==10) {
                var required=new Journey(from:Decision(ch));
                Run(required,180,keep);
                Check(required.Kind==decision.Kind,"Mandatory choice bypassed");
                continue;
            }
            var fight=new Journey(from:Decision(ch));
            Run(fight,22);Run(fight,1,keep);
            fight=new Journey(from:fight.Snapshot());
            Check(fight.LastResort&&fight.Kind==Act.Trial,"Spared boss not restored");
            Run(fight,2);Run(fight,38,fire);Run(fight,1);
            Check(fight.LastResort&&fight.Hold==0,"Battle cancellation failed");
            Run(fight,120,fire);
            Check(fight.Moment==Moment.Ignite&&fight.Book.Lost(ch)&&fight.Snapshot().Valid(),"Late sacrifice "+ch);
            second++;
        }
        Check(tasks==9&&burned==9&&second==7,"Missing memory scenes");
        var warm=new Journey(from:new Book{chapter=2,step=11,burnt=1,warmth=1});
        var cold=new Journey(from:new Book{chapter=2,step=11,burnt=3});
        foreach(var g in new[]{warm,cold}){
            bool seen=false,concern=false;
            for(int i=0;i<3600 && g.Moment==Moment.Play;i++) {
                float gap=V.Distance(g.June,g.Hum);
                g.Update(default);
                if(g.Alert&&g.Gaze!=g.June)seen=true;
                if(g.Concern>0&&g.Gaze==g.June&&V.Distance(g.June,g.Hum)<gap)concern=true;
            }
            Check(seen&&concern,"Hum's reaction missing");
            Check(g.Moment==Moment.Fall,"Passive player should not survive indefinitely");
            g.Retry();
            Check(g.Book.health==g.Book.Hearts&&g.Moment==Moment.Play,"Retry failed");
        }
        Check(warm.Rides>0&&cold.Rides==0&&warm.Book.warmth==1&&cold.Book.warmth==0,"Shoulder / shield consequence missing");
        foreach(var mask in new[]{1,3}){
            var won=new Journey(from:new Book{chapter=2,step=11,burnt=mask});
            for(int i=0;i<4000&&won.Moment==Moment.Play;i++)won.Update(Walkthrough.Input(won));
            Check(won.Moment==Moment.Embrace,"Did not reach last wave");
            var resume=new Journey(from:won.Snapshot());
            Check(resume.Moment==Moment.Embrace,"Had to refight after a victory");
            Run(resume,214);
            Check(resume.Book.step>11&&resume.Book.hugs+resume.Book.missed==1,"Repeat hug on reload");
            Check(resume.Book.warmth==(mask==1?1:0),"Wrong shield on resume");
        }
        var saveCount=0;
        foreach(var mode in new[]{Mode.Replay,Mode.Study,Mode.Duet,Mode.Night,Mode.Watch,Mode.Mirrors,Mode.Circuits}) {
            var other=new Journey(mode,1,save:b=>saveCount++);
            for(int i=0;i<1500;i++)other.Update(Walkthrough.Input(other));
        }
        Check(saveCount==0,"Practice changed the main story");
        Check(!new Book{chapter=64}.Valid()&&!new Book{cursor=12}.Valid()&&
            !new Book{chapter=2,chosen=2,burnt=3}.Valid(),"Bad save accepted");
        Console.WriteLine($"Contracts: {tasks} street tasks with reloads, {burned} burn/cancel/resume, {second} boss changes, danger, injury, ride, retry, save isolation OK");
    }
}
