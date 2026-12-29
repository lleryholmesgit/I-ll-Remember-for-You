using System.Collections.Generic;
using UnityEngine;

namespace Porch
{
    // Both the score and the copper foley reel belong to the earlier playable.
    public sealed class Soundtrack
    {
        readonly AudioSource tune;
        readonly AudioSource[] channels=new AudioSource[10];
        readonly Dictionary<Beat,AudioClip> clips=new Dictionary<Beat,AudioClip>();
        int next;
        public bool Mute;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        public System.Action<Beat,float,float> Cue;
        public float MusicLevel=>tune.volume;
#endif
        public Soundtrack(GameObject root)
        {
            tune=root.AddComponent<AudioSource>();
            tune.playOnAwake=false;tune.volume=0;tune.loop=true;tune.spatialBlend=0;
            tune.clip=Resources.Load<AudioClip>("Audio/porch");
            tune.Play();
            for(int i=0;i<channels.Length;i++){
                var src=channels[i]=root.AddComponent<AudioSource>();
                src.playOnAwake=false;src.spatialBlend=0;
            }
            var bank=Resources.Load<AudioClip>("Audio/copper");
            Add(bank,Beat.Spark,.014f,.31f);Add(bank,Beat.Slam,.50f,1.26f);
            Add(bank,Beat.Catch,2.16f,1.38f);Add(bank,Beat.Chime,3.683f,.94f);
            Add(bank,Beat.Bell,3.677f,.486f);Add(bank,Beat.Glass,4.75f,.94f);
            Add(bank,Beat.Boom,5.96f,2.44f);Add(bank,Beat.Tap,8.64f,.34f);
            Add(bank,Beat.Wind,5.946f,.54f);
            Resources.UnloadAsset(bank);
        }
        void Add(AudioClip bank,Beat key,float start,float length)
        {
            int n=bank.channels,rate=bank.frequency;
            int offset=(int)(start*rate),frames=Mathf.Min(bank.samples-offset,(int)(rate*length));
            if(frames<=0)return;
            float[] samples=new float[frames*n];bank.GetData(samples,offset);
            for(int i=0;i<samples.Length;i++){
                float f=Mathf.Min(i/((float)rate*n*.005f),(samples.Length-1-i)/((float)rate*n*.039f));
                samples[i]*=Mathf.Clamp01(f);
            }
            var sound=AudioClip.Create(key.ToString(),frames,n,rate,false);
            sound.SetData(samples,0);clips[key]=sound;
        }
        void Play(Beat clip,float vol,float pitch=1)
        {
            if(Mute||!clips.TryGetValue(clip,out var sample))return;
            #if DEVELOPMENT_BUILD || UNITY_EDITOR
            Cue?.Invoke(clip,vol,pitch);
#endif
            var channel=channels[next++%channels.Length];
            channel.clip=sample;channel.volume=vol;channel.pitch=pitch;channel.Play();
        }
        public void Sound(Beat kind)
        {
            switch(kind){
                case Beat.Hit:Play(Beat.Spark,.21f,1.27f);break;
                case Beat.Arc:Play(Beat.Spark,.42f,.74f);break;
                case Beat.Heart:Play(Beat.Chime,.31f,.73f);Play(Beat.Slam,.11f,.87f);break;
                case Beat.Hold:Play(Beat.Catch,.32f,.86f);break;
                case Beat.Heal:case Beat.Chime:Play(Beat.Chime,.32f,1.16f);break;
                case Beat.Wave:Play(Beat.Wind,.14f,.71f);break;
                case Beat.Wrong:case Beat.Break:Play(Beat.Glass,.29f,.78f);break;
                case Beat.Hurt:Play(Beat.Slam,.48f,.81f);Play(Beat.Tap,.36f,.76f);break;
                case Beat.Dash:Play(Beat.Wind,.27f,1.88f);break;
                case Beat.Call:Play(Beat.Catch,.18f,2.56f);break;
                case Beat.Perfect:Play(Beat.Glass,.31f,1.28f);break;
                case Beat.Slam:Play(Beat.Slam,.37f,1.03f);break;
                case Beat.Shatter:Play(Beat.Glass,.39f,1.12f);break;
                case Beat.Latch:Play(Beat.Tap,.42f,.9f);Play(Beat.Bell,.19f,1.36f);break;
                case Beat.Phone:Play(Beat.Bell,.42f,1.63f);break;
                case Beat.Turn:case Beat.Click:Play(Beat.Tap,.39f,1.07f);break;
                case Beat.Boom:Play(Beat.Boom,.69f);break;
                default:Play(kind,.31f);break;
            }
        }
        public void Step(Journey g,bool paused,float dt)
        {
            bool silence=g!=null&&g.Moment==Moment.Ignite&&g.Phase>.62f&&g.Phase<1.14f;
            float gain=g!=null&&!g.HasSong?0:.283f;
            if(g!=null&&g.Hold>0)gain*=Mathf.Lerp(1,.19f,g.Hold*.5f);
            if(g!=null&&g.Book.Full&&g.Moment==Moment.Complete)gain=.36f;
            tune.volume=Mute||silence?0:Mathf.MoveTowards(tune.volume,paused?gain*.39f:gain,dt*.69f);
            for(int i=0;i<channels.Length;i++)channels[i].mute=Mute||silence;
        }
        public void Dispose(){foreach(var c in clips.Values)Object.Destroy(c);}
    }
}
