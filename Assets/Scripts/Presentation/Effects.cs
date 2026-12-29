using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;
using D=System.Numerics.Vector2;
namespace Porch
{
    public sealed partial class Theatre
    {
        void Hazards(Journey g)
        {
            int horses=0;
            foreach(var h in g.Threats){
                if(h.Defused)continue;
                float f=h.Live?1:Clamp(h.Age/Mathf.Max(.01f,h.Delay));
                var color=h.Reflected?Mint:h.Kind==Danger.Gale?Blue:h.Live||f>.72f?Red:Gold;
                Vector3 p=At(h.P,.085f);
                switch(h.Kind){
                    case Danger.Plate:case Danger.Bolt:
                        if(!h.Live)fire.Beam(p,At(h.P+h.Dir*3.17f,.112f),.041f,Fade(color,.61f),.021f);
                        p.y=.764f;
                        fire.Disc(p,Camera.transform.right*h.Size,Camera.transform.up*h.Size,Hot,.7f,14);
                        fire.Glow(p,h.Size*3.78f,color);
                        if(h.Kind==Danger.Plate)fire.Ring(p,h.Size+.134f,.074f,Gold);
                        fire.Beam(p,p-At(h.Dir)*.812f,h.Size*.64f,Fade(color,.67f),.03f);
                        break;
                    case Danger.Gale:case Danger.Surge:
                        if(!h.Live) p.x*=.84f;
                        for(int i=0;i<6;i++){
                            float x=h.Size*i*.261f;
                            var shift=V(x*h.Dir.X,.167f+i*.062f,g.Kind==Act.Road?g.June.Y:0);
                            var side=V(0,0,6);
                            fire.Beam(p-side+shift,p+side+shift,.057f,Fade(color,.83f-i*.09f));
                        }
                        break;
                    case Danger.Curtain:
                        for(int k=-1;k<=1;k+=2){
                            Vector3 start=p+V(k*h.Size,0,0),end=V(k*9,.18f,h.P.Y);
                            fire.Beam(start,end,.257f,Fade(color,.57f),1,true);
                            ink.Quad(start,end,start+Vector3.up*1.73f,end+Vector3.up*1.73f,Hex(0xe5373f,.76f),Hex(0xfb295a,.13f));
                            fire.Glow(start,.617f,Hot);
                        }
                        break;
                    case Danger.Cut:case Danger.Whip:
                        Vector3 a=At(h.Dir*h.Size);
                        var q=h.Kind==Danger.Cut?p:p-a;
                        ink.Beam(q,p+a,.62f,Fade(color,h.Live?.48f:.22f),1,true);
                        fire.Beam(q,p+a,h.Live?.11f:.046f,color);
                        if(h.Live)fire.Bolt(q+Vector3.up*.41f,p+a+Vector3.up*.41f,t,color,.039f);
                        break;
                    case Danger.Horse:
                        p=h.Live?p:At(h.Origin+Polar(h.Angle)*h.Size,.06f);
                        Marker(new D(p.x,-p.z),.8f,color);
                        p.y=.132f+Mathf.Abs(Sin(t*6))*.253f;
                        var horse=shop.Prop("spring","runner"+horses++);
                        horse.Set(p,Euler(0,-(h.Angle+Mathf.Max(0,-h.Remaining)*h.Speed)*Mathf.Rad2Deg-90),.67f);
                        horse.Sample(t,2);break;
                    case Danger.Ring:
                        float r=h.Live?h.Size*h.Progress:.742f;
                        fire.Ring(p,r,.17f,color);fire.Ring(p,r+.12f,.053f,Hot);
                        break;
                    default:
                        ink.Oval(p,h.Size,h.Size,Fade(color,h.Live?.5f:.211f),.58f);
                        fire.Ring(p,h.Size,.062f,color);
                        if(!h.Live)fire.Ring(p,(1-f)*h.Size,.105f,Gold);
                        if(h.Kind==Danger.Drop) {
                            fire.Beam(p,p+Vector3.up*(h.Live?3.4f:1),h.Live?.323f:.057f,Fade(color,.56f),.17f);
                            fire.Star(p+Vector3.up*(.12f+(1-f)*3.44f),.23f,Hot,t*3.34f);
                        }
                        break;
                }
            }
        }
        void Effects(Journey g)
        {
            foreach(var e in g.Sparks){
                float k=e.Age/e.Span;var p=At(e.A,.076f);
                var hue=e.Kind==Beat.Hurt||e.Kind==Beat.Break?Red:e.Kind==Beat.Wrong?Blue:
                    e.Kind==Beat.Heal||e.Kind==Beat.Arc||e.Kind==Beat.Perfect||e.Kind==Beat.Call?Mint:Gold;
                if(e.Kind==Beat.Arc||e.Kind==Beat.Hit||e.Kind==Beat.Call||e.Kind==Beat.Latch||e.Kind==Beat.Dash){
                    Vector3 start=At(e.A,.864f),end=At(e.B,.89f);
                    if((end-start).sqrMagnitude>.05f)fire.Bolt(start,end,t,Fade(hue,1-k),.062f*(1-k));
                    if(e.Kind==Beat.Hit||e.Kind==Beat.Dash)continue;
                }
                if(e.Kind==Beat.Slam||e.Kind==Beat.Chime||e.Kind==Beat.Perfect||e.Kind==Beat.Shatter){
                    fire.Ring(p,e.Size*Ease(k,0,1),.119f*(1-k),Fade(hue,1-k));
                    fire.Oval(p,e.Size,e.Size,Fade(hue,(1-k)*.39f),0);
                }
                if(Reduced)continue;
                for(int i=0;i<13;i++){
                    float angle=e.Seed+i*2.412f,r=(.55f+.22f*Sin(i*13))*e.Size*k;
                    var at=p+V(Sin(angle)*r,.65f+(2.66f+Cos(angle*7))*k-3.34f*k*k,Cos(angle)*r);
                    fire.Dot(at,.071f*(1-k),hue);
                }
            }
        }
        static readonly int[] Word={
            0b0011100010000101001001100,0b1000110001100011000101110,
            0b1000111001101011001110001,0b1111110000111101000011111};
        void SkyShow(Journey g,bool burning)
        {
            float age=burning?g.Phase-1.13f:g.Local-2.55f;
            if(age<0)return;
            if(burning){
                Remember(g.Ch,age);
                for(int i=0;i<4;i++){
                    float k=Clamp((age-.126f*i)/1.41f);
                    fire.Ring(Heart,8*k,.093f,Fade(i%2==0?Hot:Mint,1-k),0,Tau,true,82);
                }
                fire.Glow(Heart,5.72f,Fade(Hot,1-Clamp(age)));
            }
            bool end=!burning&&g.Step.Variant==1;
            for(int j=0;j<(burning&&g.Ch!=2?0:Reduced?3:11);j++){
                float d=(age-j*.311f);
                if(d<0||d>1.93f)continue;
                float x=5.97f*Sin(j*2.307f),y=5.47f+1.583f*Cos(j*3.93f);
                Vector3 center=V(x,y,-5);
                Color c=j%4==0?Gold:j%4==1?Mint:j%4==2?Hex(0xf96199):Blue;
                for(int n=0;n<39;n++){
                    float a=n*2.45f+j,rad=(2.71f+Sin(n*1.52f))*d/(.75f+d);
                    var p=center+V(Cos(a)*rad,Sin(a)*rad-d*d*.47f,Cos(a*7)*1.31f);
                    fire.Beam(p,p+V(Cos(a)*.156f,Sin(a)*.188f-d*.13f,0),.019f,Fade(c,1-d/1.93f));
                    fire.Dot(p,.038f,Fade(c,1-d/1.93f));
                }
            }
            if(end)for(int j=0;j<4;j++)for(int i=0;i<25;i++)if((Word[j]&(1<<(24-i)))!=0){
                float k=Ease(age,.31f+j*.245f+i*.033f,2.21f+j*.245f+i*.033f);
                Vector3 p=V((j*6+i%5-11)*.364f,7.941f-i/5*.364f,-4.23f);
                p=Vector3.Lerp(Heart,p,k);
                fire.Glow(p,.421f,Gold,10);fire.Star(p,.092f,Hot,k*Tau);
            }
        }
    }
}
