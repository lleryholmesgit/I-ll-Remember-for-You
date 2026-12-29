#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.IO;
using System.Globalization;
using System.Collections;
using UnityEngine;
namespace Porch
{
    public sealed partial class PorchGame
    {
        // Reproducible playtest footage from ordinary game input. No story save is read or written.
        IEnumerator Film()
        {
            yield return null;yield return null;
            AudioListener.volume=0;
            sound.Mute=false;
            easy=false;reduced=stage.Reduced=false;
            Time.captureFramerate=30;
            int frame=0;
            clock=0;
            using(var score=new StreamWriter(Path.Combine(evidence,"timeline.tsv"))){
                sound.Cue=(beat,gain,pitch)=>score.WriteLine(FormattableString.Invariant($"{frame}\tsfx\t{beat}\t{gain}\t{pitch}"));
                for(int scene=0;scene<5;scene++){
                    screen=scene==0?ScreenId.Home:ScreenId.Play;
                    game=null;
                    if(scene==1){
                        game=TestBeat(1,8,0);game.Book.repairs=1;
                    }
                    if(scene==2)game=new Journey(Mode.Study,1);
                    if(scene==3)game=new Journey(Mode.Replay,2,new Book{chapter=2,cursor=1,burnt=1});
                    if(scene==4)game=new Journey(Mode.Duet);
                    if(game!=null)game.Sound=sound.Sound;
                    bool hurt=false;
                    int eventFrame=0;
                    for(int i=0;i<1700;i++){
                        Pad input=default;
                        if(game!=null)for(int step=0;step<2;step++){
                            input=scene==2?default:Walkthrough.Input(game,895,false);
                            game.Update(input);
                        }
                        if(scene==1&&game.Reading>.78f)break;
                        if(scene==2){
                            if(!hurt&&game.Concern>0){hurt=true;eventFrame=i;}
                            if(hurt&&i>eventFrame+49||i>213)break;
                        }
                        if(scene==3&&(!game.OnJob||i>178))break;
                        if(scene==4&&(game.Moment==Moment.Complete||game.Kind==Act.Stars&&game.Local>5.26f))break;
                        joystick=-1;
                        if(mobile&&input.Move.LengthSquared()>.02f) {
                            joystick=1;stickHome=new Vector2(L+116,Bottom-96);
                            stickPoint=stickHome+new Vector2(input.Move.X,input.Move.Y)*64;
                        }
                        clock+=1f/30;
                        stage.Render(game,screen,clock,1f/30,exhibit,orbit);
                        sound.Step(game,false,1f/30);
                        score.WriteLine(FormattableString.Invariant(
                            $"{frame}\tframe\t{scene}\t{game?.Kind}\t{game?.Moment}\t{sound.MusicLevel:F4}\t{game?.Book.step}"));
                        yield return new WaitForEndOfFrame();
                        var capture=ScreenCapture.CaptureScreenshotAsTexture();
                        if(capture==null){Debug.LogError("No Metal capture target");Application.Quit(2);yield break;}
                        File.WriteAllBytes(Path.Combine(evidence,"f"+frame.ToString("D5",CultureInfo.InvariantCulture)+".jpg"),capture.EncodeToJPG(94));
                        Destroy(capture);frame++;
                        if(frame%120==0){score.Flush();Debug.Log("PORCH: frame "+frame);}
                        if(scene==0&&i>=52)break;
                    }
                }
                sound.Cue=null;
            }
            Debug.Log("PORCH: reel completed with "+frame+" frames.");
            Time.captureFramerate=0;Application.Quit(0);
        }
    }
}
#endif
