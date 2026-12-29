#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using System.Collections;
namespace Porch
{
    public sealed partial class PorchGame
    {
        string evidence;
        void StartReview()
        {
            var args=Environment.GetCommandLineArgs();
            int at=Array.IndexOf(args,"-porch-review");
            if(at<0||args.Length<=at+1)return;
            evidence=args[at+1];
            Directory.CreateDirectory(evidence);
            review=true;Application.runInBackground=true;
            zh=Array.IndexOf(args,"-porch-zh")>=0;
            mobile=Application.isMobilePlatform||Array.IndexOf(args,"-porch-touch")>=0;
            saved=null;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            StartCoroutine(Array.IndexOf(args,"-porch-film")>=0?Film():Proof());
        }
        IEnumerator Snap(string key)
        {
            stage.Render(game,screen,clock,.0334f,exhibit,orbit);
            yield return new WaitForEndOfFrame();
            Texture2D frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(evidence,key+".jpg"),frame.EncodeToJPG(94));
            Destroy(frame);
            Debug.Log("Captured "+key);
        }
        static Journey TestBeat(int ch,int step,int mask=1,int ticks=0)
        {
            var g=new Journey(Mode.Replay,ch,new Book{chapter=ch,step=step,burnt=mask});
            for(int i=0;i<ticks;i++)g.Update(Walkthrough.Input(g,mask,false));
            return g;
        }
        IEnumerator Proof()
        {
            yield return null;yield return null;
            clock=1.41f;
            yield return Snap("home");
            screen=ScreenId.How;yield return Snap("how");
            screen=ScreenId.Practice;yield return Snap("modes");
            screen=ScreenId.Book;saved=new Book{chapter=4,finished=7,burnt=3,found=7};page=1;
            yield return Snap("notebook");
            screen=ScreenId.Home;yield return Snap("continue");
            screen=ScreenId.Play;
            game=TestBeat(1,0,0);
            yield return Snap("porch");
            for(int m=0;m<2;m++){
                game=TestBeat(2,11,m==1?3:1);
                for(int i=0;i<4500 && game.Moment==Moment.Play;i++){
                    game.Update(Walkthrough.Input(game,m==1?895:513,false));
                    if(i==232||i==423){clock=game.Time;yield return Snap("combat-"+m+"-"+i);}
                }
                for(int j=0;j<190;j++){
                    game.Update(default);
                    clock=game.Time;
                    if(j==40||j==82||j==123||j==165)yield return Snap("arms-"+m+"-"+j);
                }
            }
            for(int c=1;c<=10;c++){
                game=TestBeat(c,0,c==1?0:1,41);
                yield return Snap("ch"+c);
            }
            foreach(var chapter in Story.Chapters)for(int step=0;step<chapter.Steps.Length;step++){
                if(chapter.Steps[step].Kind!=Act.Road)continue;
                var b=new Book{chapter=chapter.Id,step=step,cursor=1,burnt=chapter.Id>1?1:0};
                game=new Journey(Mode.Replay,chapter.Id,b);
                if(!game.OnJob)continue;
                for(int i=0;i<42;i++) {
                    game.Update(default);clock=game.Time;
                    stage.Render(game,screen,clock,.0167f);
                }
                yield return Snap("task-"+game.Job);
            }
            game=TestBeat(1,8,0);
            game.Book.repairs=1;
            bool fixing=false,wrong=false;
            for(int i=0;i<1340&&game.Kind==Act.Road;i++){
                game.Update(Walkthrough.Input(game,1,false));
                clock=game.Time;
                stage.Render(game,screen,clock,.0167f);
                if(i==63)yield return Snap("road");
                if(!fixing&&game.RepairTime>.79f){fixing=true;yield return Snap("fix");}
                if(!wrong&&game.RepairWrong&&game.RepairTime>1.39f){wrong=true;yield return Snap("mistake");}
            }
            game=TestBeat(1,5,0,36);yield return Snap("knot");
            game=TestBeat(1,7,0);
            yield return Snap("gift");
            game=TestBeat(2,2,1,54);
            yield return Snap("mirror");
            game=TestBeat(2,10);
            yield return Snap("decision");
            game=TestBeat(2,10,1,180);yield return Snap("keep");
            for(int j=0;j<83;j++)game.Update(new Pad{Burn=true});
            yield return Snap("last-resort");
            foreach(var chapter in Story.Chapters)for(int s=0;s<chapter.Steps.Length;s++) {
                var step=chapter.Steps[s];int n=chapter.Id;
                if(step.Kind!=Act.Decision&&step.Kind!=Act.Name)continue;
                game=TestBeat(n,s,n==1?0:1);
                for(int j=0;j<20;j++)game.Update(default);
                for(int j=0;j<249;j++) {
                    game.Update(new Pad{Burn=true});clock=game.Time;
                    if(n==2)stage.Render(game,screen,clock,.0167f);
                    if(j==102&&n==2)yield return Snap("remember");
                }
                yield return Snap("memory"+n);
            }
            game=TestBeat(10,6,383);yield return Snap("last");
            game=TestBeat(10,7,895,430);yield return Snap("june");
            game=TestBeat(10,8,895);
            yield return Snap("bed");
            game=null;screen=ScreenId.Gallery;exhibit=14;
            yield return Snap("gallery");
            Debug.Log("PORCH: camera checks done.");
            Application.Quit(0);
        }
    }
}
#endif
