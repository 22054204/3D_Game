using UnityEngine;
using ProjectFreedom.Domain;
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
            var spec=GameCatalog.GetVehicleById(model);
            var type=spec.archetype;
            int trimLevel=spec.trim;
            bool exotic=type==VehicleArchetype.Exotic, sport=type==VehicleArchetype.SportsCoupe;
            bool pickup=type==VehicleArchetype.Pickup, suv=type==VehicleArchetype.SUV;
            bool hatch=type==VehicleArchetype.Hatch, muscle=type==VehicleArchetype.Muscle;
            bool luxe=type==VehicleArchetype.Luxury;
            bool trail=type==VehicleArchetype.OffroadBuggy || pickup || suv;
            float roof=spec.BodyHeight, end=spec.HalfLength;
            float belt=trail?1.05f:exotic?.724f:sport?.79f:luxe?.977f:.90f;
            float baseY=trail?.46f:exotic?.175f:.25f;
            float radius=(trail?.446f:hatch?.306f:.348f)+.009f*trimLevel;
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
            Slice(end,trail || muscle || luxe ? .914f : .803f,belt-(exotic?.213f:trail || luxe?.052f:.154f),baseY+.025f,Paint);
            Seal(end,baseY+.2f,Paint);
            float back=pickup?-.51f:suv || hatch?-end+.1f:exotic?-1.74f:sport?-1.62f:muscle?-1.26f:-1.41f;
            float topBack=pickup?-.37f:suv || hatch?back+.19f:trail?-.88f:muscle?-.63f:-.77f+.05f*trimLevel;
            Slice(back,.819f,belt+.08f,belt-.15f,Glass);
            Slice(topBack,.731f,roof,belt-.15f,Glass);
            Slice(.36f,.715f,roof-.015f,belt-.15f,Glass);
            Slice(1.126f,.825f,belt+.02f,belt-.185f,Glass);
            Seal(1.126f,belt-.05f,Glass);
            b.Box(0,roof-.018f,(topBack+.36f)*.5f,1.38f,.052f,.36f-topBack,trimLevel==1?Tyre:Paint);
            if (pickup)
            {
                b.Box(0,belt+.064f,-1.44f,1.6f,.052f,1.68f,Tyre);
                for (int s=-1;s<=1;s+=2) b.Box(.84f*s,belt+.12f,-1.42f,.13f,.27f,1.86f,Paint);
                b.Box(0,belt+.09f,-end+.04f,1.77f,.25f,.12f,Paint);
                for(int j=-5;j<=5;j++) b.Box(.133f*j,belt+.1f,-1.43f,.04f,.03f,1.5f,0x38424c);
            }
            if (suv || pickup)
            {
                for (int s=-1;s<=1;s+=2)
                {
                    b.Box(.58f*s,roof+.052f,(topBack+.32f)*.5f,.074f,.095f,.32f-topBack,Steel);
                    b.Box(.98f*s,.42f,0,.185f,.08f,2.13f,Tyre);
                }
                b.Box(0,.69f,end+.065f,1.83f,.15f,.17f,Tyre);
            }
            if (muscle)
            {
                b.Box(0,belt+.035f,1.46f,.65f,.141f,.58f,Tyre);
                for(int s=-1;s<=1;s+=2)
                {
                    b.Box(.195f*s,roof+.012f,-.14f,.19f,.014f,.94f,0xe6ddd1);
                    b.Box(.195f*s,belt+.05f,-1.68f,.19f,.027f,.69f,0xe6ddd1);
                }
            }
            if (luxe)
            {
                b.Box(0,.609f,end+.016f,.87f,.55f,.06f,Tyre);
                for(int j=-8;j<=8;j++) b.Box(.048f*j,.615f,end+.056f,.021f,.506f,.023f,Steel);
                for(int s=-1;s<=1;s+=2) b.Box(.941f*s,belt-.12f,0,.026f,.034f,3.5f,Steel);
            }
            if (exotic)
            {
                for (int s=-1;s<=1;s+=2)
                {
                    b.Box(.941f*s,.427f,-.68f,.071f,.304f,.48f,Tyre);
                    b.Box(.974f*s,.202f,0,.112f,.077f,2.08f,Tyre);
                    b.Tube(new Vector3(.66f*s,roof,.2f),new Vector3(.8f*s,belt,-1.75f),.046f,.107f,Paint);
                }
                b.Box(0,.192f,end+.012f,1.84f,.037f,.229f,Tyre);
                for(int j=-5;j<=5;j++) b.Box(j*.14f,.26f,-end,.025f,.21f,.31f,Tyre);
            }
            if (hatch || suv)
                b.Box(0,roof+.025f,back,1.57f,.074f,.32f,trimLevel==0?Paint:Tyre);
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
                if(sport || exotic && trimLevel>0) b.Box(s*.57f,belt+.12f,-1.878f,.06f,.23f,.17f,Tyre);
                if (trail && !suv)
                    b.Tube(new Vector3(s*.76f,belt,-1.78f),new Vector3(.704f*s,roof-.045f,topBack),.052f,.052f,Tyre);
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
            if(sport || exotic && trimLevel>0) b.Box(0,belt+.241f,-1.878f,1.98f,.065f,.24f,Tyre);
            if(trimLevel>0) b.Box(0,belt-.102f,-end-.062f,1.59f,.034f,.034f,0xfc5425);
            if(trail && (!suv || trimLevel>0))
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
                int spokes = (muscle || pickup ? 5 : luxe ? 14 : 8) + trimLevel*2;
                for(int k=0;k<spokes;k++)
                {
                    float a=k*Mathf.PI*2/spokes;
                    var spoke=new Vector3(0,Mathf.Sin(a),Mathf.Cos(a));
                    b.Tube(axis*.193f,axis*.2f+spoke*radius*.66f,.032f,.016f,Steel,5);
                }
                wheels[i]=b.Bake(shell,"Alloy",new Vector3(side*(trail?.92f:.833f),radius,(i<2?1:-1)*(end*.647f)));
            }
        }
    }
}
