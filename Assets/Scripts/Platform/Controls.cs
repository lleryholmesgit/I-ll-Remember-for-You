using System;
using System.Collections.Generic;
using UnityEngine;
using D=System.Numerics.Vector2;

namespace Porch
{
    public sealed partial class PorchGame
    {
        enum Key
        {
            Empty,Start,Keep,New,Book,How,Practice,Gallery,Chapters,Home,Back,Lang,Mute,Easy,Reduce,Touch,Pause,Retry,
            Select,Prev,Next,Family,Study,Night,Watch,Duet,Mirrors,Circuits,Page,Replay,Fire,Step,Dash,Wire,Attack,Help,Auto
        }
        struct Target
        {
            public Rect area;public Key key;public int n;public bool radial;
            public bool Has(Vector2 pt)=>radial?(pt-area.center).sqrMagnitude<=area.width*area.width*.25f:area.Contains(pt);
        }
        const string SaveId="harlan.book.v3";
        readonly List<Target> targets=new List<Target>(46);
        Soundtrack sound;
        Book saved;
        ScreenId returnTo;
        bool zh,easy,mobile,muted,reduced;
        int page,joystick=-1,turnTouch=-1,fireTouch=-1;
        float acc;
        Vector2 stickHome,stickPoint,pointer;
        bool attackButton,flameButton;
        Pad pending;
        ScreenId painted;
        int revision;
        static bool IsZH => Application.systemLanguage==SystemLanguage.Chinese||
            Application.systemLanguage==SystemLanguage.ChineseSimplified||Application.systemLanguage==SystemLanguage.ChineseTraditional;
        static bool Pref(string k,bool init=false)=>PlayerPrefs.GetInt("harlan."+k,init?1:0)!=0;
        static void Setting(string k,bool value){PlayerPrefs.SetInt("harlan."+k,value?1:0);PlayerPrefs.Save();}
        static Book Read(string id)
        {
            if(!PlayerPrefs.HasKey(id))return null;
            try{var b=JsonUtility.FromJson<Book>(PlayerPrefs.GetString(id));return b!=null&&b.Valid()?b:null;}
            catch(ArgumentException){return null;}
        }
        void SaveStory(Book book)
        {
            if(review||!book.Valid())return;
            if(saved!=null)PlayerPrefs.SetString(SaveId+".previous",JsonUtility.ToJson(saved));
            saved=book.Copy();PlayerPrefs.SetString(SaveId,JsonUtility.ToJson(saved));PlayerPrefs.Save();
        }
        partial void InitPlay()
        {
            saved=Read(SaveId)??Read(SaveId+".previous");
            zh=Pref("chinese",IsZH);easy=Pref("assist");mobile=Application.isMobilePlatform||Pref("touch");
            muted=Pref("mute");reduced=stage.Reduced=Pref("reduce");sound=new Soundtrack(gameObject){Mute=muted};
            Input.multiTouchEnabled=true;Input.simulateMouseWithTouches=false;
            InitializeSkin();
        }
        partial void StopPlay(){sound?.Dispose();DisposeSkin();}
        void Begin(Mode kind,int selected=0,Book resume=null)
        {
            game=new Journey(kind,selected,resume,easy,SaveStory){Sound=sound.Sound};
            Jump(ScreenId.Play);
        }
        void Jump(ScreenId next)
        {
            if(next==ScreenId.Home||next==ScreenId.Practice||next==ScreenId.Chapters||next==ScreenId.Gallery)game=null;
            screen=next;acc=0;joystick=turnTouch=fireTouch=-1;pending=default;
            targets.Clear();attackButton=flameButton=false;
        }
        void StoreAndPause()
        {
            if(game?.Mode==Mode.Story)SaveStory(game.Snapshot());
            if(screen==ScreenId.Play&&game?.Moment!=Moment.Complete)Jump(ScreenId.Pause);
            sound?.Step(game,true,.05f);
        }
        void OnApplicationPause(bool value){if(value&&!review)StoreAndPause();}
        void OnApplicationFocus(bool value)
        {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            if(!review)AudioListener.pause=!value;
#endif
            if(!value&&!review)StoreAndPause();
        }
        void OnApplicationQuit(){if(!review&&game?.Mode==Mode.Story)SaveStory(game.Snapshot());}
        void Return()
        {
            if(screen==ScreenId.Play){
                if(game.Moment==Moment.Complete)Jump(ScreenId.Home);
                else Jump(ScreenId.Pause);
            }else if(screen==ScreenId.Pause)Jump(ScreenId.Play);
            else if(screen==ScreenId.How||screen==ScreenId.Book)Jump(returnTo);
            else if(screen==ScreenId.Gallery)Jump(ScreenId.Practice);
            else Jump(ScreenId.Home);
        }
        void Action(Key key,int id=0)
        {
            if(key==Key.Empty)return;
            if(key<Key.Fire&&key!=Key.Mute)sound.Sound(Beat.Tap);
            switch(key){
                case Key.Back:Return();break;
                case Key.Pause:Jump(screen==ScreenId.Pause?ScreenId.Play:ScreenId.Pause);break;
                case Key.Home:Jump(ScreenId.Home);break;
                case Key.Start:
                    if(saved?.done==true) {page=9;returnTo=ScreenId.Home;Jump(ScreenId.Book);}
                    else Begin(Mode.Story,0,saved);break;
                case Key.New:
                    if(saved==null||screen==ScreenId.Confirm)Begin(Mode.Story);else Jump(ScreenId.Confirm);break;
                case Key.Lang:zh=!zh;Setting("chinese",zh);break;
                case Key.Mute:muted=!muted;sound.Mute=muted;Setting("mute",muted);break;
                case Key.Easy:
                    easy=!easy;Setting("assist",easy);if(game!=null)game.Easy=easy;break;
                case Key.Reduce:reduced=!reduced;stage.Reduced=reduced;Setting("reduce",reduced);break;
                case Key.Touch:mobile=!mobile;Setting("touch",mobile);break;
                case Key.How:returnTo=screen;Jump(ScreenId.How);break;
                case Key.Practice:Jump(ScreenId.Practice);break;
                case Key.Gallery:Jump(ScreenId.Gallery);break;
                case Key.Chapters:Jump(ScreenId.Chapters);break;
                case Key.Replay:Begin(Mode.Replay,id);break;
                case Key.Book:
                    returnTo=screen;page=Mathf.Clamp((saved?.chapter??1)-1,0,9);Jump(ScreenId.Book);break;
                case Key.Page:page=Mathf.Clamp(id,0,9);break;
                case Key.Family:exhibit=id*5;orbit=0;break;
                case Key.Prev:exhibit=(exhibit+19)%20;orbit=0;break;
                case Key.Next:exhibit=(exhibit+1)%20;orbit=0;break;
                case Key.Study:Begin(Mode.Study,exhibit);break;
                case Key.Night:Begin(Mode.Night,exhibit);break;
                case Key.Watch:Begin(Mode.Watch);break;
                case Key.Duet:Begin(Mode.Duet);break;
                case Key.Mirrors:Begin(Mode.Mirrors);break;
                case Key.Circuits:Begin(Mode.Circuits);break;
                case Key.Retry:game.Retry();Jump(ScreenId.Play);break;
                case Key.Wire:pending.Wire=true;break;
                case Key.Dash:pending.Dash=true;break;
                case Key.Keep:pending.Next=true;break;
                case Key.Step:pending.Next=true;break;
                case Key.Help:pending.Help=true;break;
                case Key.Auto:pending.Auto=true;break;
                case Key.Select:pending.Pick=id;break;
                case Key.Attack:pending.Attack=true;break;
            }
        }
        Target What(Vector2 point)
        {
            for(int i=targets.Count-1;i>=0;i--)if(targets[i].Has(point))return targets[i];
            return default;
        }
        void Finger(int finger,Vector2 pt,bool down,bool up,float distance)
        {
            if(up){
                if(joystick==finger)joystick=-1;
                if(turnTouch==finger)turnTouch=-1;
                if(fireTouch==finger)fireTouch=-1;
                return;
            }
            if(finger==joystick) {stickPoint=pt;return;}
            if(finger==turnTouch) {orbit+=distance*.42f;return;}
            var target=What(pt);
            if(down&&target.key==Key.Empty){
                if(screen==ScreenId.Play&&game!=null&&game.Moment==Moment.Play&&game.Control&&pt.x<W*.49f&&pt.y>H*.28f&&joystick==-1){
                    joystick=finger;stickHome=stickPoint=pt;return;
                }
                if(screen==ScreenId.Gallery){turnTouch=finger;return;}
            }
            if(fireTouch==finger&&target.key!=Key.Fire){fireTouch=-1;return;}
            if(target.key==Key.Fire){
                if(down&&fireTouch<0)fireTouch=finger;
                if(fireTouch==finger)flameButton=true;
                return;
            }
            if(target.key==Key.Attack)attackButton=true;
            if(down)Action(target.key,target.n);
        }
        static bool Press(KeyCode key)=>Input.GetKeyDown(key);
        static bool Down(KeyCode key)=>Input.GetKey(key);
        void Keyboard()
        {
            bool ok=Press(KeyCode.Return)||Press(KeyCode.KeypadEnter);
            if(Press(KeyCode.Escape)){Return();return;}
            if(Press(KeyCode.M))Action(Key.Mute);
            if(Press(KeyCode.L))Action(Key.Lang);
            if(screen==ScreenId.Home) {
                if(ok)Action(Key.Start);
                if(Press(KeyCode.G))Action(Key.Gallery);
                if(Press(KeyCode.P))Action(Key.Practice);
                if(Press(KeyCode.B))Action(Key.Book);
                if(Press(KeyCode.T))Action(Key.Duet);
            }else if(screen==ScreenId.Gallery){
                if(Press(KeyCode.LeftArrow))Action(Key.Prev);
                if(Press(KeyCode.RightArrow))Action(Key.Next);
                if(ok)Action(Key.Study);
                var letters=new[]{KeyCode.A,KeyCode.C,KeyCode.E,KeyCode.F};
                for(int k=0;k<4;k++)if(Press(letters[k]))Action(Key.Family,k);
                for(int k=0;k<5;k++)if(Press(KeyCode.Alpha1+k))exhibit=exhibit/5*5+k;
            }else if(screen==ScreenId.Book){
                if(Press(KeyCode.LeftArrow))Action(Key.Page,page-1);
                if(Press(KeyCode.RightArrow))Action(Key.Page,page+1);
            }else if(screen==ScreenId.Pause&&ok)Action(Key.Pause);
            else if(screen==ScreenId.Play&&game!=null){
                if(game.Moment==Moment.Complete){if(ok)Action(Key.Home);return;}
                if(Press(KeyCode.P)){Action(Key.Pause);return;}
                if(game.Moment==Moment.Fall){if(ok||Press(KeyCode.J))Action(Key.Retry);return;}
                pending.Wire|=Press(KeyCode.E);
                pending.Dash|=Press(KeyCode.K)||Press(KeyCode.Space);
                pending.Next|=ok||Press(KeyCode.J);
                pending.Help|=Press(KeyCode.J);
                pending.Auto|=Press(KeyCode.H);
                pending.Attack|=Press(KeyCode.J);
                for(int k=0;k<7;k++)if(Press(KeyCode.Alpha1+k))pending.Pick=k+1;
            }
        }
        partial void Controls(float dt)
        {
            sound.Step(game,screen!=ScreenId.Play&&game!=null,dt);
            if(painted!=screen||game!=null&&revision!=game.Changed)targets.Clear();
            if(Screen.height<=0)return;
            float factor=720f/Screen.height;
            flameButton=attackButton=false;
            pointer=new Vector2(Input.mousePosition.x*factor,H-Input.mousePosition.y*factor);
            if(!Application.isMobilePlatform)Keyboard();
            int touches=Input.touchCount;
            for(int i=0;i<touches;i++){
                var touch=Input.GetTouch(i);
                var pos=new Vector2(touch.position.x*factor,H-touch.position.y*factor);
                bool up=touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled;
                Finger(touch.fingerId,pos,touch.phase==TouchPhase.Began,up,touch.deltaPosition.x*factor);
            }
            if(!Application.isMobilePlatform&&touches==0){
                var current=pointer;
                if(Input.GetMouseButton(0)||Input.GetMouseButtonUp(0))
                    Finger(10000,current,Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0),current.x-prevPointer.x);
                prevPointer=current;
            }
            if(screen!=ScreenId.Play||game==null)return;
            Pad p=pending;
            var move=new D();
            if(!Application.isMobilePlatform){
                if(Down(KeyCode.A)||Down(KeyCode.LeftArrow))move.X-=1;
                if(Down(KeyCode.D)||Down(KeyCode.RightArrow))move.X+=1;
                if(Down(KeyCode.W)||Down(KeyCode.UpArrow))move.Y-=1;
                if(Down(KeyCode.S)||Down(KeyCode.DownArrow))move.Y+=1;
                p.Attack|=Down(KeyCode.J);p.Burn=Down(KeyCode.F);
            }
            if(joystick!=-1){
                var v=Vector2.ClampMagnitude((stickPoint-stickHome)/68f,1);
                if(v.sqrMagnitude>.015f)move=new D(v.x,v.y);
            }
            p.Move=move;p.Burn|=flameButton;p.Attack|=attackButton;
            acc+=dt;
            while(acc>=Journey.Tick){
                int last=game.Changed;
                game.Update(p);acc-=Journey.Tick;
                p=new Pad{Move=move,Attack=p.Attack,Burn=p.Burn};
                pending=default;
                if(last!=game.Changed){
                    targets.Clear();fireTouch=joystick=-1;acc=0;break;
                }
            }
        }
        Vector2 prevPointer;
    }
}
