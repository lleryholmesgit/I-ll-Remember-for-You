using UnityEngine;
using System;
using System.IO;
using System.Collections;

namespace Porch
{
    [DefaultExecutionOrder(-90)]
    public sealed partial class PorchGame:MonoBehaviour
    {
        Theatre stage;
        Camera view;
        Journey game;
        ScreenId screen=ScreenId.Home;
        float clock;
        bool review=false;
        int exhibit;
        float orbit;
#if UNITY_EDITOR
        [SerializeField,Range(0,10),Tooltip("0 opens the title screen. Chapters 1–10 are rehearsals that never write to the main save.")]
        int rehearseChapter=0;
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Load()
        {
            if(FindFirstObjectByType<PorchGame>()==null)new GameObject(Story.Title).AddComponent<PorchGame>();
        }
        void Awake()
        {
            Application.targetFrameRate=60;QualitySettings.vSyncCount=0;
            QualitySettings.antiAliasing=4;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            view=new GameObject("Harlan Creek").AddComponent<Camera>();
            view.transform.SetParent(transform,false);view.gameObject.tag="MainCamera";
            view.gameObject.AddComponent<AudioListener>();
            stage=new Theatre(transform,view);
            InitPlay();
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
            Application.runInBackground=true;
            StartCoroutine(FinishFirstPaint());
#endif
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            StartReview();
#endif
#if UNITY_EDITOR
            if(!review&&rehearseChapter>0)Begin(Mode.Replay,rehearseChapter);
#endif
        }
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
        IEnumerator FinishFirstPaint()
        {
            // A Finder/terminal launch may arrive without key-window status.
            // Present the title before restoring Unity's normal unfocused pause.
            if(!Application.isFocused)AudioListener.pause=true;
            var end=new WaitForEndOfFrame();
            for(int i=0;i<5;i++)yield return end;
            if(!review)Application.runInBackground=false;
        }
#endif
        partial void InitPlay();
        partial void Controls(float dt);
        partial void StopPlay();
        void Update()
        {
            float delta=Mathf.Min(Time.unscaledDeltaTime,.1f);
            if(!review){
                clock+=delta;Controls(delta);
                stage.Render(game,screen,clock,delta,exhibit,orbit);
            }
        }
        void OnDestroy(){StopPlay();stage?.Dispose();}
    }
}
