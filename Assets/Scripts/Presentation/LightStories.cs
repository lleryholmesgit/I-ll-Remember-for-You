using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class Theatre
    {
        // The outline of the memory passes behind the two characters as the light leaves.
        void Remember(int chapter,float age)
        {
            float q=Clamp(age/1.98f),alpha=Ease(q,0,.18f)*(1-Ease(q,.68f,1));
            if(alpha<=0)return;
            var shade=Fade(Gold,.84f*alpha);
            var pale=Fade(Hot,alpha);
            var cool=Fade(Mint,alpha);
            var center=V(0,2.46f,-4.27f);
            float drift=Reduced?.5f:q;
            switch(chapter){
                case 1:
                    for(int i=0;i<21;i++){
                        float f=Ease(q,.022f*i,.022f*i+.14f);
                        Vector3 p=V((i%7-3)*2.19f,.61f+.78f*(i/7),-3.67f-1.39f*(i/7));
                        fire.Star(p,.17f*f,pale);
                        fire.Glow(p,2.177f*f,shade);
                        if(q>.51f)fire.Beam(p,center,.026f,shade);
                    }
                    fire.Beam(center,center+Vector3.up*(7*Ease(q,.45f,.81f)),.226f,pale,.52f);
                    break;
                case 2:
                    Vector3 axis=center+V(-7.618f+drift*15.236f,.35f,-1.2f);
                    fire.Ring(axis,2.78f,.065f,shade,0,Tau,true,72);
                    fire.Ring(axis,2.54f,.035f,pale,0,Tau,true,72);
                    for(int j=0;j<12;j++){
                        float a=j*Tau/12-drift*5.48f;
                        Vector3 pod=axis+V(Cos(a)*2.68f,Sin(a)*2.68f,0);
                        fire.Beam(axis,pod,.023f,shade);
                        fire.Star(pod,.19f,pale,a);
                        fire.Glow(pod,.692f,j%3==0?cool:shade);
                    }
                    fire.Glow(axis,2.36f,shade);break;
                case 3:
                    for(int s=-1;s<=1;s+=2){
                        Vector3 lens=center+V(3.14f*s,.77f,0);
                        fire.Ring(lens,1.51f,.054f,pale,0,Tau,true);
                        for(int i=0;i<6;i++){
                            float a=i*Tau/6+drift*5;
                            fire.Ring(lens+V(.94f*Cos(a),.94f*Sin(a),0),.27f,.061f,shade,0,Tau,true);
                        }
                        fire.Quad(lens,lens+Vector3.up*.09f,Heart+Vector3.down*.47f,Heart+Vector3.up*.76f,
                            Fade(Hot,alpha*.54f),Fade(Gold,.014f));
                    }break;
                case 4:
                    for(int i=0;i<18;i++){
                        float h=i*.352f,r=.25f+h*.55f;
                        var origin=V(0,h,-4.2f);
                        fire.Ring(origin,r,.034f,Fade(Blue,alpha*.78f),i*1.21f+drift*9,Tau*.68f);
                    }
                    fire.Bolt(center-Vector3.up*2.46f,center+Vector3.up*6,drift*2,cool,.118f);
                    fire.Glow(center,4.2f,cool);
                    break;
                case 5:
                    for(int i=0;i<4;i++){
                        var baseOfCar=V(16.8f-26.4f*drift-i*5.1f,1.25f,-4.19f);
                        Vector3 a=baseOfCar+V(0,2.09f,0),b=baseOfCar+V(4.69f,0,0);
                        fire.Beam(baseOfCar,b,.078f,shade);
                        fire.Beam(a,b+Vector3.up*2.09f,.092f,shade);
                        for(int s=0;s<4;s++){
                            var mid=baseOfCar+V(.694f+1.04f*s,1.25f,0);
                            fire.Beam(mid-V(.31f,0,0),mid+V(.31f,0,0),.39f,pale);
                        }
                        for(int j=0;j<3;j++)fire.Ring(baseOfCar+V(.61f+j*1.63f,-.54f,0),.52f,.057f,cool,0,Tau,true);
                        if(i==0)fire.Glow(b+Vector3.up*.65f,2.98f,pale);
                    }break;
                case 6:
                    for(int i=0;i<7;i++){
                        float a=i*Tau/7+drift*.56f;
                        Vector3 family=V(Cos(a)*4.43f,.04f,-4.44f+2.95f*Sin(a));
                        float height=i==2||i==4?1.38f:2.07f;
                        Vector3 head=family+Vector3.up*height;
                        fire.Glow(head,1.13f,shade);
                        fire.Ring(head,.268f,.062f,pale,0,Tau,true);
                        fire.Beam(head-Vector3.up*.38f,family,.124f,shade,2.19f);
                        fire.Beam(family+Vector3.up*.912f,Heart,.021f,shade);
                    }break;
                case 7:
                    for(int i=-4;i<=4;i++){
                        var post=V(i*2.1f,4.1f-.43f*Mathf.Abs(i),-5.52f);
                        fire.Beam(post,post-Vector3.up*5,.073f,cool);
                        fire.Glow(post,1.5f,cool);
                        fire.Bolt(Heart,post,drift*1.86f+i,cool,.036f);
                        fire.Beam(post-Vector3.right*.48f,post+Vector3.right*.48f,.05f,pale);
                    }break;
                case 9:case 10:
                    for(int k=0;k<4;k++){
                        Vector3 a=Heart;
                        for(int i=1;i<=9;i++){
                            float f=Ease(q,(i-1)*.034f,i*.034f+.36f);
                            Vector3 b=Vector3.Lerp(Heart,V((k-1.52f)*4.513f+Sin(i*2.88f+k)*2.3f,
                                1.71f+.548f*i+Cos(i*3.78f),-4.56f),f);
                            fire.Star(b,.121f*f,pale,i);fire.Glow(b,.818f*f,shade);
                            fire.Beam(a,b,.016f,Fade(Gold,.51f*alpha));a=b;
                        }
                    }break;
            }
        }
    }
}
