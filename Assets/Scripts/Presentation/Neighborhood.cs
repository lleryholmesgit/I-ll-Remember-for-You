using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;
using D=System.Numerics.Vector2;

namespace Porch
{
    public sealed partial class Theatre
    {
        static readonly string[] PostSet={"Bag","BoxRed","BoxGreen","BoxBlue"};
        static readonly string[] TimeSet={"Six","Eight","HalfPast","QuarterTo"};
        static readonly string[] GridSet={"Clock","Phone","Kit","House"};
        static readonly string[] StreetNames={"Picket","Stall","Stall","CarTeal","Picket","Bench","Chair","Pole","CarRed","Clinic","Chair"};
        void Street(Place set,Journey g)
        {
            bool hall=set==Place.Ward||set==Place.Table;
            bool stalls=set==Place.Fair||set==Place.Carousel;
            bool cinema=set==Place.DriveIn;
            bool farm=set==Place.Wind||set==Place.Porch;
            string prop=StreetNames[(int)set];
            for(int k=-1;k<=1;k+=2){
                for(int i=0;i<7;i++) {
                    float z=4.53f-i*5.42f;
                    if(Mathf.Abs(g.June.Y-z)>18.71f&&!g.OnJob)continue;
                    float edge=stalls?7.38f:cinema?7.51f:hall?6.43f:6.89f;
                    if(set!=Place.Grid) {
                        string key=cinema&&i%2==0?"CarRed":prop;
                        if(set==Place.Miles&&i%3!=0)key="Picket";
                        if(farm&&i%3==1)key=set==Place.Porch?"BoxRed":"Tent";
                        if(set==Place.Table&&i%2==0)key="Plate";
                        float angle=key=="Picket"?90:k*-83;
                        var p=V(k*edge,0,z);
                        shop.Prop(key,key+"C"+k+"."+i).Set(p,Euler(0,angle),key=="Picket"?1.52f:1);
                        Shadow(p,1.06f,1.9f,.66f);
                    }
                    if(hall) {
                        var top=V(k*6.6f,2.59f,z);
                        ink.Beam(top,top+V(0,0,-5.46f),.093f,Hex(0x739990));
                        fire.Glow(top,1.379f,set==Place.Ward?Blue:Gold);
                        continue;
                    }
                    if(!stalls&&!cinema&&set!=Place.Station) {
                        var q=shop.Prop("Pole","post"+(i*2+(k+1)/2));
                        q.Set(V(k*7.92f,0,z),Euler(0,k<0?180:0));
                    }
                    if(stalls||set==Place.Grid||set==Place.Miles||farm) {
                        Vector3 last=V(k*7.92f,4.878f,z);
                        for(int n=1;n<=8;n++){
                            Vector3 pt=V(k*7.92f,4.878f-.61f*Sin(n*.3927f),z-5.42f*n/8);
                            ink.Beam(last,pt,.023f,Hex(0x111d35));last=pt;
                            if(stalls&&n%2==0)fire.Glow(pt,.41f,n%4==0?Mint:Gold);
                        }
                    }
                    if(!cinema&&!stalls)for(int j=0;j<2;j++){
                        int id=(i*2+(k+1)/2)*2+j;
                        var b=shop.Prop("Fir","tree"+id);
                        b.Set(V((10.19f+1.24f*Sin(i*16.7f+j))*k,0,z-j*2.27f),Quaternion.identity,1.13f+.365f*Sin(i+j*8.1f));
                    }
                }
            }
        }
        void Errands(Journey g)
        {
            var job=g.Job;
            int near=g.NearestFixture;
            for(int i=0;i<g.Fixtures;i++){
                bool target=i==g.StepGoal&&g.ShowAnswer;
                bool spent=g.Used(i);
                D mid=g.Fixture(i);
                Vector3 p=At(mid);
                Color c=target?Gold:spent?Mint:Blue;
                if(job==Errand.Stars) {
                    if(spent)continue;
                    float height=3.07f+.117f*Sin(t*4+i);
                    var top=At(mid,height);
                    fire.Star(top,.311f,Hot,Cos(t*2+i)*.243f);
                    fire.Glow(top,1.73f,Gold);
                    fire.Beam(p,top,.016f,Fade(Gold,.42f));
                    Marker(mid,.816f,Gold);
                    continue;
                }
                string prop;float scale=1;float yaw=i%2==0?16:-16;
                var at=p+V(0,0,-.58f);
                switch(job){
                    case Errand.Post:prop=PostSet[i];break;
                    case Errand.Key:
                        prop="spring";scale=.84f;
                        yaw=90+360*i/3+g.CarouselAngle*Mathf.Rad2Deg;
                        at=p+V(0,.156f*Mathf.Abs(Sin(t*6+i)),0);
                        if(target)fire.Star(p+Vector3.up*1.864f,.235f,Gold,t);
                        break;
                    case Errand.Drive:
                        prop=i<2?"CarRed":"CarTeal";scale=.541f;
                        at=p+V(0,0,-1.429f);yaw=0;
                        if(target) {
                            for(int s=-1;s<=1;s+=2){
                                var head=p+V(s*.426f,.4f,-.21f);
                                fire.Glow(head,1.43f,Hot);
                                fire.Beam(head,head+V(0,-.318f,1.842f),.167f,Fade(Gold,.48f),.52f);
                            }
                            // The slip of a dress glows only for a few seconds.
                            var rose=shop.Prop("drape","Rose");
                            rose.Set(p+V(0,.091f,0),Euler(0,19),.61f);rose.Sample(t*.6f);
                            rose.Tint(.69f,0,0xffeebb);
                        }
                        break;
                    case Errand.Shelter:prop="Tent";scale=.81f;c=target?Mint:Hex(0x68789b);break;
                    case Errand.Train:prop=TimeSet[i];scale=.81f;break;
                    case Errand.Table:prop=spent?"Plate":"Chair";scale=.88f;
                        if(i>=2)fire.Glow(p+V(0,1.286f,-.65f),1.45f,Blue);
                        break;
                    case Errand.Grid:prop=GridSet[i];scale=.94f;break;
                    default:prop="Clinic";scale=.741f;break;
                }
                var obj=shop.Prop(prop,prop+"Q"+i);
                obj.Set(at,Euler(0,yaw),scale);
                if(job==Errand.Key)obj.Sample(t*1.34f,2);
                Shadow(at,.836f,.521f,.83f);
                float r=job==Errand.Shelter?1.48f:(target||near==i?1.09f:.714f);
                Marker(mid,r,Fade(c,target||near==i?.97f:.54f),target&&job!=Errand.Key);
            }
        }
    }
}
