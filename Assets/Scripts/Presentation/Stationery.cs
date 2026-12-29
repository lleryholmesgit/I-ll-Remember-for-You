using UnityEngine;
using static Porch.StageMath;
using static Porch.Geo;

namespace Porch
{
    public sealed partial class PorchGame
    {
        const float H=720;
        float W,L,R,Top,Bottom;
        static readonly Color Navy=Hex(0x0d1928),Ink=Hex(0x1b2934),Paper=Hex(0xffefcf),Amber=Hex(0xffc465),
            Fog=Hex(0xc0ced2),Aqua=Hex(0x8ff5df),Coral=Hex(0xff907b),Black=Hex(0x030914),White=Hex(0xfff6e5);
        Font roman,heading,chinese;
        GUIStyle label;
        Texture2D leftVeil,rightVeil,dawn,shade,vignette,star,heart,soft;
        static Texture2D Texture(string name,int w,int h,System.Func<float,float,Color> shade)
        {
            var a=new Texture2D(w,h,TextureFormat.RGBA32,false);
            a.wrapMode=TextureWrapMode.Clamp;a.filterMode=FilterMode.Bilinear;a.name=name;
            var data=new Color32[w*h];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[x+y*w]=shade(x/(w-1f),1-y/(h-1f));
            a.SetPixels32(data);a.Apply(false,true);return a;
        }
        void InitializeSkin()
        {
            roman=Resources.Load<Font>("Fonts/CreekSans");
            heading=Resources.Load<Font>("Fonts/JuneSerif");
            chinese=Resources.Load<Font>("Fonts/PorchSC");
            leftVeil=Texture("Curtain",192,6,(x,y)=>Fade(White,Mathf.Min(.974f,1.27f*(1-Smooth(x)))));
            rightVeil=Texture("Wing",192,6,(x,y)=>Fade(White,Mathf.Min(.995f,1.43f*Smooth(x))));
            dawn=Texture("Foot",6,144,(x,y)=>Fade(White,Smooth(y)));
            shade=Texture("Brow",6,144,(x,y)=>Fade(White,1-Smooth(y)));
            vignette=Texture("Lens",223,159,(x,y)=>Fade(White,Clamp(.74f*Mathf.Pow(2.21f*((x-.5f)*(x-.5f)+(y-.5f)*(y-.5f)),2))));
            soft=Texture("Bulb",80,80,(x,y)=>Fade(White,Mathf.Pow(Clamp(1-2*Vector2.Distance(new Vector2(x,y),Vector2.one*.5f)),2.44f)));
            star=Texture("Brass",90,90,(x,y)=>{
                float m=2*x-1,n=2*y-1;
                float a=Mathf.Repeat(Mathf.Atan2(m,-n)+Mathf.PI*.2f,Tau*.2f)-Mathf.PI*.2f;
                float r=Mathf.Sqrt(m*m+n*n);
                return Fade(White,Clamp((.984f-r*(Mathf.Cos(a)+2.065f*Mathf.Abs(Mathf.Sin(a))))*34));
            });
            heart=Texture("Heart",81,81,(x,y)=>{
                float m=(x-.5f)*2.43f,n=(.54f-y)*2.49f;
                float q=m*m+n*n-.87f;
                return Fade(White,Clamp(.5f-62*(q*q*q-m*m*n*n*n)));
            });
        }
        void DisposeSkin()
        {
            foreach(var obj in new Object[]{leftVeil,rightVeil,dawn,shade,vignette,soft,star,heart})
                if(obj!=null)Destroy(obj);
        }
        static Rect Box(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        static Rect Around(float x,float y,float w,float h)=>new Rect(x-w*.5f,y-h*.5f,w,h);
        static Rect Grow(Rect rect,float n)=>Box(rect.x-n,rect.y-n,rect.width+2*n,rect.height+2*n);
        static void Tile(Rect r,Texture image,Color color)
        {
            if(color.a<=0||r.width<=0||r.height<=0)return;
            var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,image);GUI.color=old;
        }
        static void Paint(Rect r,Color c,float radius=0)
        {
            if(r.width<=0||r.height<=0||c.a<=0)return;
            if(radius<=0)Tile(r,Texture2D.whiteTexture,c);
            else GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        }
        static void Frame(Rect r,Color c,float n=1,float radius=10)=>GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,n,radius);
        static void Spot(float x,float y,float d,Color c)=>Paint(Around(x,y,d,d),c,d*.5f);
        static void Rod(Vector2 a,Vector2 b,float width,Color c)
        {
            var delta=b-a;
            if(delta.sqrMagnitude<.01f)return;
            var mat=GUI.matrix;
            // Compose in the virtual 720-high canvas. RotateAroundPivot uses screen pixels
            // and would separate mirror segments from their pivots at Retina resolutions.
            GUI.matrix=mat*Matrix4x4.TRS(new Vector3(a.x,a.y,0),
                Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
            Paint(Box(-width/2,-width/2,delta.magnitude+width,width),c,width*.5f);
            GUI.matrix=mat;
        }
        void Glint(float x,float y,float size,Color c,float halo=.45f)
        {
            Tile(Around(x,y,size*2.56f,size*2.56f),soft,Fade(c,halo));Tile(Around(x,y,size,size),star,c);
        }
        void Track(Rect r,float progress,Color c)
        {
            Paint(r,Fade(White,.18f),r.height*.5f);r.width*=Clamp(progress);Paint(r,c,r.height*.5f);
        }
        string S(string en,string cn)=>zh?cn:en;
        void Print(Rect rect,string text,float size,Color color,bool bold=false,TextAnchor at=TextAnchor.MiddleLeft,bool serif=false,bool wrap=false)
        {
            if(string.IsNullOrEmpty(text))return;
            bool han=false;
            for(int i=0;i<text.Length;i++)if(text[i]>=0x3000){han=true;break;}
            label.font=han?chinese:serif?heading:roman;
            label.alignment=at;label.fontSize=(int)size;label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.normal.textColor=color;label.wordWrap=wrap;
            content.text=text;
            if(wrap){
                while(label.fontSize>14&&label.CalcHeight(content,rect.width)>rect.height+1)label.fontSize--;
            }else{
                var sz=label.CalcSize(content);
                float factor=Mathf.Min(1,Mathf.Min((rect.width-1)/Mathf.Max(1,sz.x),rect.height/Mathf.Max(1,sz.y)));
                if(factor<1)label.fontSize=Mathf.Max(11,(int)(label.fontSize*factor));
            }
            GUI.Label(rect,content,label);
        }
        void Center(Rect rect,string text,float size,Color c,bool bold=false,bool serif=false,bool wrap=false)=>Print(rect,text,size,c,bold,TextAnchor.MiddleCenter,serif,wrap);
        void Right(Rect rect,string text,float size,Color c,bool bold=false)=>Print(rect,text,size,c,bold,TextAnchor.MiddleRight);
        readonly GUIContent content=new GUIContent();
        void Touch(Rect r,Key key,int id=0,bool circle=false)
        {
            if(key!=Key.Empty)targets.Add(new Target{area=r,key=key,n=id,radial=circle});
        }
        void Button(Rect r,string text,Key key,bool active=false,int id=0,float size=23,bool warn=false)
        {
            bool hover=!mobile&&!review&&r.Contains(pointer);
            var fill=warn?Coral:Amber;
            Paint(r,active?(hover?Paper:fill):hover?Hex(0x354552):Hex(0x152639,.94f),12);
            if(!active)Frame(r,Fade(hover?Amber:Paper,hover?.86f:.32f),1.45f,12);
            Center(Grow(r,-7),text,size,active?Navy:White,true);
            Touch(r,key,id);
        }
        void Back(string alternate=null)
        {
            var r=Box(L,Top,126,58);
            Button(r,alternate??S("Back","返回"),Key.Back,false,0,21);
        }
        void Logo(float x,float y,float width,string text)
        {
            Glint(x+12,y+12,24,Amber);
            Print(Box(x+38,y-2,width-43,31),text,18,Amber,true);
            Paint(Box(x+3,y+42,width-8,1.1f),Fade(Amber,.42f));
        }
        void Pair(Rect r,string hint,string action)
        {
            Print(Box(r.x,r.y,r.width*.61f,r.height),hint,21,Paper);
            Right(Box(r.x+r.width*.62f,r.y,r.width*.38f,r.height),action,21,Amber,true);
        }
        Vector2 Project(Vector3 pos)
        {
            var p=view.WorldToViewportPoint(pos);return new Vector2(p.x*W,(1-p.y)*H);
        }
        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint||Screen.width<=0||Screen.height<=0)return;
            if(label==null)label=new GUIStyle(GUI.skin.label){richText=false,padding=new RectOffset(),margin=new RectOffset(),clipping=TextClipping.Clip};
            var matrix=GUI.matrix;
            float scale=Screen.height/H;
            W=Screen.width/scale;
            Rect safe=Screen.safeArea;
            L=Mathf.Max(27,safe.xMin/scale+13);R=W-Mathf.Max(27,(Screen.width-safe.xMax)/scale+13);
            Top=Mathf.Max(21,(Screen.height-safe.yMax)/scale+9);Bottom=H-Mathf.Max(23,safe.yMin/scale+6);
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            painted=screen;revision=game?.Changed??-1;targets.Clear();
            Tile(Box(0,0,W,H),vignette,Fade(Black,.849f));
            if(W<860){
                Paint(Box(0,0,W,H),Navy);
                Center(Box(19,230,W-38,264),S("Turn your device sideways","请横屏游玩"),31,Paper,true,true,true);
            }else switch(screen){
                case ScreenId.Home:Home();break;
                case ScreenId.How:How();break;
                case ScreenId.Book:Notebook();break;
                case ScreenId.Practice:Practice();break;
                case ScreenId.Gallery:Gallery();break;
                case ScreenId.Chapters:Chapters();break;
                case ScreenId.Confirm:Confirm();break;
                case ScreenId.Pause:PausePanel();break;
                case ScreenId.Play:Playing(game);break;
            }
            GUI.matrix=matrix;
        }
    }
}
