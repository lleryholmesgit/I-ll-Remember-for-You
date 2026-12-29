using UnityEngine;
using static Porch.StageMath;

namespace Porch
{
    public sealed partial class PorchGame
    {
        static readonly string[] Times={"6:00","8:00","5:30","6:45"};
        static readonly string[] Doors={"3","9","5","7"};
        string TaskButton(Journey g)
        {
            switch(g.Job){
                case Errand.Post:return g.Book.extra%2==0?S("Take","取信"):S("Post","投递");
                case Errand.Key:return S("Turn","拧动");
                case Errand.Drive:return S("Look","查看");
                case Errand.Train:return S("Check","查看");
                case Errand.Table:return S("Set","摆放");
                case Errand.Grid:return g.Book.extra==0?S("Answer","接听"):S("Light","送电");
                default:return S("Knock","敲门");
            }
        }
        void TaskLabels(Journey g)
        {
            int near=g.NearestFixture;
            for(int i=0;i<g.Fixtures;i++){
                string text=null;
                switch(g.Job){
                    case Errand.Rooms:text=Doors[i];break;
                    case Errand.Train:text=Times[i];break;
                    case Errand.Table:
                        if(g.Used(i))text=i==2?"Walter":i==0?"Rose":i==3?"Ellen":"June";
                        else if(i>=2)text=S("Moon","月亮");
                        break;
                }
                if(text==null)continue;
                var p=Project(At(g.Fixture(i),g.Job==Errand.Rooms?2.76f:2.18f));
                float width=Mathf.Max(68,text.Length*16);
                Paint(Around(p.x,p.y,width,36),Fade(Navy,.93f),10);
                Center(Around(p.x,p.y,width-7,36),text,21,g.Used(i)?Aqua:Paper,true);
            }
            if(!g.ByFoot) {
                string line=g.MissedTouch>0?S("Try another spot.","再找找看。"):
                    near>=0?(mobile?TaskButton(g):"E   ·   "+TaskButton(g)):S("Move into a ring.","走到光圈里。");
                Paint(Around(W*.5f,Bottom-67,222,49),Fade(Navy,.81f),24);
                Center(Around(W*.5f,Bottom-67,204,44),line,20,g.MissedTouch>0?Coral:near>=0?Aqua:Paper,true);
            }
            if(g.LastTouch>8&&!g.JobHint&&!g.Easy) {
                Button(Box(R-222,Top,143,57),mobile?S("Hint","提示"):S("Hint   H","提示   H"),Key.Auto,false,0,18);
            }
        }
    }
}
