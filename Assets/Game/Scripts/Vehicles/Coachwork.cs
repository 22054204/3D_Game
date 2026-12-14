using UnityEngine;
using ProjectFreedom.World;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.Vehicles
{
    internal sealed class Coachwork
    {
        public readonly Transform shell;
        public readonly Renderer brakes;
        public readonly Transform[] wheels = new Transform[4];
        private readonly Renderer _panels;
        public string Model { get; }
        public void PaintBody(Color color) => Finish(_panels,color);

        public Coachwork(Transform parent,string model)
        {
            Model=model;
            bool sport=model=="veh_sports", trail=model=="veh_buggy";
            float roof=trail?1.67f:sport?1.27f:1.49f;
            float belt=trail?1.01f:sport?.79f:.9f;
            float end=trail?1.84f:2.06f;
            float baseY=trail?.52f:.25f;
            float radius=trail?.446f:.348f;
            var b=new Forms();
            // Chamfered sections, tail to nose. Keep glass faces outward so cockpit view is clear.
            Vector3[] last=null;
            void Slice(float z,float w,float top,float floor,int color)
            {
                var ring=new Vector3[8];
                for(int i=0;i<4;i++)
                {
                    float x=i==0?w-.11f:i==3?w-.105f:w;
                    float y=i==0?floor:i==1?floor+.09f:i==2?top-.11f:top;
                    ring[i+1]=new Vector3(x,y,z);
                    ring[(8-i)%8]=new Vector3(-x,y,z);
                }
                for(int i=0;i<8;i++)
                {
                    int j=(i+1)%8;
                    if(last!=null) b.Quad(last[i],last[j],ring[j],ring[i],color);
                    else b.Quad(ring[j],ring[i],new Vector3(0,(top+floor)*.5f,z),new Vector3(0,(top+floor)*.5f,z),color);
                }
                last=ring;
            }
            void Seal(float z,float y,int color)
            {
                var c=new Vector3(0,y,z);
                for(int i=0;i<8;i++) b.Quad(last[i],last[(i+1)%8],c,c,color);
                last=null;
            }
            Slice(-end,.82f,belt-.03f,baseY+.06f,Paint);
            Slice(-end+.25f,.96f,belt+.04f,baseY,Paint);
            Slice(-1.2f,.96f,belt+.045f,baseY,Paint);
            Slice(.48f,.925f,belt,baseY,Paint);
            Slice(1.33f,.96f,belt-.034f,baseY,Paint);
            Slice(end,.813f,belt-.154f,baseY+.025f,Paint);
            Seal(end,baseY+.2f,Paint);
            float back=sport?-1.62f:-1.41f;
            float topBack=trail?-.88f:-.77f;
            Slice(back,.819f,belt+.08f,belt-.15f,Glass);
            Slice(topBack,.731f,roof,belt-.15f,Glass);
            Slice(.36f,.715f,roof-.015f,belt-.15f,Glass);
            Slice(1.126f,.825f,belt+.02f,belt-.185f,Glass);
            Seal(1.126f,belt-.05f,Glass);
            b.Box(0,roof-.018f,-.214f,1.31f,.052f,1.113f,Paint);
            b.Box(0,baseY+.044f,0,1.83f,.128f,2.22f,Tyre);
            b.Box(0,baseY+.114f,end,.83f,.172f,.04f,Tyre);
            b.Box(0,baseY+.166f,-end,1.53f,.208f,.048f,Tyre);
            b.Box(0,baseY+.205f,-end-.03f,.42f,.13f,.02f,0xf5d79d);
            for(int j=-2;j<=2;j++) b.Box(j*.065f,baseY+.205f,-end-.045f,.034f,.066f,.013f,Tyre);
            for(int j=0;j<3;j++) b.Box(0,baseY+.052f+.052f*j,end+.03f,.79f,.013f,.02f,Steel);
            for(int s=-1;s<=1;s+=2)
            {
                int trim=trail?Tyre:Paint;
                b.Tube(new Vector3(.77f*s,belt,back),new Vector3(s*.682f,roof-.055f,topBack),.12f,.086f,trim);
                b.Tube(new Vector3(.78f*s,belt,1.13f),new Vector3(.67f*s,roof-.056f,.36f),.061f,.053f,trim);
                b.Tube(new Vector3(.8f*s,belt,-.27f),new Vector3(.70f*s,roof-.056f,-.27f),.053f,.046f,Tyre);
                b.Box(.918f*s,belt-.16f,-.14f,.043f,.037f,.205f,Steel);
                b.Box(.94f*s,baseY+.1f,0,.056f,.063f,1.86f,Tyre);
                b.Box(.938f*s,belt+.062f,.64f,.306f,.103f,.162f,trim);
                b.Box(.99f*s,belt+.067f,.55f,.174f,.074f,.014f,Steel);
                b.Box(.58f*s,belt-.253f,end,.353f,.094f,.05f,0xe2f9ff);
                b.Box(.58f*s,belt-.14f,-end,.434f,.119f,.045f,Tyre);
                b.Tube(new Vector3(.58f*s,baseY+.109f,-end),new Vector3(.58f*s,baseY+.109f,-end-.101f),.072f,.071f,Steel);
                if(sport) b.Box(s*.57f,belt+.12f,-1.878f,.06f,.23f,.17f,Tyre);
                if(trail) b.Tube(new Vector3(s*.76f,belt,-1.78f),new Vector3(.704f*s,roof,-.83f),.052f,.052f,Tyre);
            }
            // Tail trim and rear-window heating elements follow the slope of the glass.
            b.Box(0,belt-.142f,-end-.024f,.72f,.057f,.036f,Tyre);
            b.Box(0,belt-.122f,-end-.055f,.127f,.062f,.017f,Steel);
            b.Box(0,baseY+.018f,-end+.023f,1.52f,.067f,.169f,Tyre);
            for(int j=1;j<=6;j++)
            {
                float t=j/7f;
                b.Box(0,Mathf.Lerp(belt+.08f,roof,t)+.007f,Mathf.Lerp(back,topBack,t),1.23f,.007f,.022f,0x405762);
            }
            for(int side=-1;side<=1;side+=2)
            {
                b.Box(side*.588f,belt-.089f,-end-.04f,.408f,.018f,.016f,0xff965b);
                b.Box(side*.586f,belt-.191f,-end-.041f,.393f,.018f,.016f,0xffd9a6);
                b.Box(side*.61f,baseY+.108f,-end-.109f,.087f,.084f,.023f,Tyre);
            }
            if(sport) b.Box(0,belt+.241f,-1.878f,1.98f,.065f,.24f,Tyre);
            if(trail)
            {
                b.Box(0,roof+.051f,.18f,1.27f,.1f,.15f,Tyre);
                for(int i=-4;i<=4;i++) b.Box(i*.14f,roof+.06f,.26f,.117f,.076f,.035f,0xffefa1);
            }
            shell=new GameObject("Running gear").transform;
            shell.SetParent(parent,false);
            _panels=b.Bake(shell,"Enamel").GetComponent<Renderer>();
            for(int s=-1;s<=1;s+=2) b.Box(.58f*s,belt-.136f,-end-.03f,.397f,.075f,.024f,Paint);
            brakes=b.Bake(_panels.transform,"Stop lamps").GetComponent<Renderer>();
            for(int i=0;i<4;i++)
            {
                int side=i%2==0?-1:1;
                Vector3 axis=Vector3.right*side;
                b.Tube(-axis*.174f,axis*.173f,radius,radius,Tyre,20);
                b.Tube(axis*.174f,axis*.185f,radius*.703f,radius*.664f,Steel,20);
                b.Tube(axis*.186f,axis*.19f,radius*.603f,radius*.603f,0x303848,20);
                for(int k=0;k<8;k++)
                {
                    float a=k*Mathf.PI/4;
                    var spoke=new Vector3(0,Mathf.Sin(a),Mathf.Cos(a));
                    b.Tube(axis*.193f,axis*.2f+spoke*radius*.66f,.032f,.016f,Steel,5);
                }
                wheels[i]=b.Bake(shell,"Alloy",new Vector3(side*(trail?.92f:.833f),radius,(i<2?1:-1)*(trail?1.21f:1.338f)));
            }
        }
    }
}
