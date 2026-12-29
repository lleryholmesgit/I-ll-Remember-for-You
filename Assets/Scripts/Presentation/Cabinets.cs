using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class PorchGame
    {
        void Panel(Journey g)
        {
            float w=Mathf.Min(679,W*.549f);
            float x=W*.5f-w*.89f;
            if(x<L+10)x=L+10;
            float unit=Mathf.Min(121,w/5.7f);
            float mid=x+w*.5f;
            bool relay=g.Kind==Act.Mirror,echo=g.Kind==Act.Echo;
            string title=relay?S("Star mirrors","转镜点星"):echo?S("Tune the radio","收音机里的回声"):S("Windows in the dark","长夜里的窗");
            string goal=relay?S("Turn the mirrors to light the star.","旋转铜镜，把光送进星灯。"):echo?S("Repeat the lights in order.","记住亮灯的顺序，再依次轻触。"):S("Light every window. Each switch flips its neighbors too.","点亮所有窗。每个开关也会影响左右两扇。");
            Tile(Box(0,0,W,191),shade,Fade(Black,.92f));
            Glint(x+14,49,25,Amber);
            Print(Box(x+42,21,w-42,56),title,34,Paper,true,TextAnchor.MiddleLeft,true);
            Print(Box(x,77,w+34,41),goal,22,White);
            float hh=396,yy=151;
            Paint(Box(x-5,yy+4,w+10,hh+8),Hex(0x542d29),25);
            Paint(Box(x-5,yy-5,w+10,hh+10),Hex(0xb56e3d),25);
            var face=Box(x,yy,w,hh);
            Paint(face,Hex(0x152e3b),22);
            Frame(Grow(face,-9),Hex(0x52777a),2.23f,16);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){
                Spot(mid+a*(w/2-24),face.center.y+b*(hh/2-24),11,Hex(0xaf693e));
                Spot(mid+a*(w/2-24),face.center.y+b*(hh/2-24),5,Amber);
            }
            if(relay){
                var m=g.Cabinet;
                Vector2 AtCell(System.Numerics.Vector2 cell)=>new Vector2(mid+(cell.X-1.37f)*unit,face.center.y+(cell.Y-1)*unit);
                var receiver=AtCell(new System.Numerics.Vector2(-.95f,m.Goal));
                for(int row=0;row<3;row++)for(int col=0;col<4;col++) {
                    var slot=AtCell(new System.Numerics.Vector2(col,row));
                    Spot(slot.x,slot.y,8,Hex(0x496068));
                }
                var prev=Project(stage.BeamOrigin);
                for(int i=0;i<g.Beam.Count;i++){
                    var p=AtCell(g.Beam[i]);
                    Color wire=g.Solved?Aqua:Amber;
                    if(g.Local>.38f) {
                        Rod(prev,p,18,Fade(wire,.136f));Rod(prev,p,7,Fade(wire,.59f));Rod(prev,p,3.3f,White);
                        Tile(Around(p.x,p.y,72,72),soft,Fade(wire,.62f));
                    }
                    prev=p;
                }
                Glint(receiver.x,receiver.y,unit*.54f,g.Solved?White:Amber,g.Solved?1:.27f);
                for(int n=0;n<m.Cells.Length;n++){
                    var pos=AtCell(m.Cells[n]);float r=unit*.331f;
                    bool next=g.Suggestion==n,lit=g.Contacts.Contains(n);
                    var c=next?Aqua:lit?Amber:Hex(0xdb8650);
                    if(next)Tile(Around(pos.x,pos.y,3.71f*r,3.71f*r),soft,Aqua);
                    Spot(pos.x,pos.y,r*2,Hex(0x0a1927));
                    Frame(Around(pos.x,pos.y,r*2,r*2),c,next?5:3,r);
                    float angle=((g.Book.mask>>n&1)!=0?1:-1)*Mathf.PI*.25f;
                    if(n==g.Tap&&!reduced)angle*=1-2*Smooth((g.TapTime-.11f)/.22f);
                    var dx=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*r*.78f;
                    Rod(pos-dx,pos+dx,r*.334f,c);
                    Rod(pos-dx-Vector2.up*2,pos+dx-Vector2.up*2,r*.117f,Paper);
                    if(!mobile)Center(Around(pos.x+r*.824f,pos.y-r*.817f,23,24),(n+1).ToString(),16,White,true);
                    Touch(Around(pos.x,pos.y,unit*.952f,unit*.952f),Key.Select,n+1);
                }
            }else if(echo){
                bool play=g.PuzzleDelay>0;
                string sub=play?S("Listen…","仔细听……"):S("Your turn","轮到你");
                Center(Box(x+22,196,w-44,46),sub,28,Paper,true,true);
                for(int i=0;i<g.Sequence.Length;i++)Spot(mid+(i-(g.Sequence.Length-1)*.5f)*32,278,13,(play?i<=g.EchoAt:i<g.EchoIndex)?Amber:Hex(0x52717b));
                for(int j=0;j<4;j++){
                    float cx=mid+(j-1.5f)*w*.212f,v=w*.176f;
                    var lamp=Box(cx-v*.5f,323,v,145);
                    bool hot=j==g.Tap&&g.TapTime>0;
                    Paint(lamp,hot?Amber:Hex(0x0c1c2b),13);Frame(lamp,Fade(Paper,.48f),2,13);
                    Spot(cx,367,38,hot?White:Hex(0x365168));
                    if(hot)Tile(Around(cx,367,v,v),soft,White);
                    Center(Around(cx,424,v-9,42),(j+1).ToString(),26,hot?Ink:Paper,true);
                    Touch(lamp,Key.Select,j+1);
                }
            }else{
                int n=g.Lights;float v=(w-54)/n;
                for(int k=0;k<n;k++){
                    float cx=mid+(k-(n-1)*.5f)*v;
                    var r=Around(cx,340,v*.762f,121);
                    bool on=(g.Book.mask&(1<<k))!=0;
                    Paint(Grow(r,4),g.Suggestion==k?Aqua:Hex(0x9d6542),5);
                    Paint(r,on?Amber:Hex(0x091928),3);
                    Paint(Around(cx,340,5,121),Navy);Paint(Around(cx,326,r.width,5),Navy);
                    if(on)Tile(Around(cx,340,v+33,195),soft,Fade(White,.85f));
                    Center(Around(cx,455,v*.944f,53),(k+1).ToString(),27,Paper,true);
                    if(g.Suggestion==k)Glint(cx,231,31,Aqua);
                    Touch(Around(cx,355,v*.97f,229),Key.Select,k+1);
                }
            }
            if(g.Moment==Moment.Play){
                Button(Box(x,589,w*.407f,67),echo?S("Again","再听一遍"):S("Hint","提示"),Key.Help,false,0,22);
                Button(Box(x+w*.433f,589,w*.567f,67),S("Do it together","一起点亮"),Key.Auto,false,0,22);
                if(g.Toast==Hint.Wrong&&g.ToastTime>0)Center(Box(x,661,w,39),S("Let's listen again.","没关系，再听一遍。"),20,Amber,true);
            }
        }
    }
}
