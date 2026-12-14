using UnityEngine;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.World
{
    // Bake the decoration of each neighbourhood together, retaining original gameplay colliders.
    internal sealed class Architecture
    {
        internal readonly Forms b=new Forms();
        internal const int Cream=0xe0caaa, Mark=0xf4dda1, Iron=0x394557, Orange=0xd66432;

        internal void Tower(float x,float z,float h)
        {
            int plaster=((int)x%3==0)?0xbd7860:((int)x%4==0)?0x859298:0xd2bb97;
            b.Box(x,h/2,z,18,h,18,plaster);
            b.Box(x,h+.22f,z,18.64f,.44f,18.64f,Cream);
            b.Box(x-3,h+1.4f,z+1,6,2.4f,4,Iron);
            b.Box(x+2,h+.8f,z-3,2,1.6f,3,Steel);
            b.Box(x,.11f,z,21.5f,.12f,21.5f,0xaea398);
            for(int side=-1;side<=1;side+=2)
            {
                for(int level=0;level<h-2;level+=3)
                {
                    b.Box(x,level+2.93f,z+side*9.06f,18,.14f,.29f,Cream);
                    b.Box(x+side*9.06f,level+2.93f,z,.29f,.14f,18,Cream);
                    for(int i=-7;i<=7;i+=3)
                    {
                        int pane=(level+i)%8==0?0xffcd7d:Glass;
                        b.Box(x+i,level+1.65f,z+side*9.02f,1.92f,1.78f,.09f,pane);
                        b.Box(x+side*9.02f,level+1.65f,z+i,.09f,1.78f,1.92f,pane);
                    }
                }
                b.Box(x,1.36f,z+side*9.15f,3.31f,2.7f,.18f,Iron);
                for(int s=-1;s<=1;s+=2)
                {
                    b.Box(x+s*.68f,1.35f,z+side*9.28f,1.2f,2.48f,.10f,Glass);
                    b.Box(x+s*.14f,1.25f,z+side*9.36f,.033f,.58f,.054f,Steel);
                    b.Box(x+s*6,1.31f,z+side*9.13f,4.91f,2.36f,.19f,Glass);
                    b.Box(x+s*6,1.33f,z+side*9.28f,.139f,2.36f,.094f,Cream);
                    b.Box(x+s*6,2.57f,z+side*9.39f,5.32f,.23f,1.07f,Iron);
                }
                b.Box(x,2.86f,z+side*9.7f,6.24f,.25f,1.64f,Orange);
            }
        }

        internal void Mill(float x,float z)
        {
            b.Box(x,4.5f,z,24,9,16,0x7f8a91);
            b.Box(x,9,z,24.9f,.51f,16.9f,Iron);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=-11;j<=11;j+=2) b.Box(x+j,4.5f,z+s*8.04f,.12f,9,.14f,Steel);
                for(int j=-8;j<=8;j+=8)
                {
                    b.Box(x+j,3,z+s*8.16f,6,6,.11f,Iron);
                    b.Box(x+j,7.7f,z+s*8.16f,7,.93f,.1f,Glass);
                    for(int y=1;y<10;y++) b.Box(x+j,y*.55f,z+s*8.24f,5.76f,.058f,.05f,Steel);
                }
                b.Box(x,6.49f,z+s*8.4f,24,.57f,1,Orange);
            }
            b.Tube(new Vector3(x+7,9,z),new Vector3(x+7,15,z),1,.74f,Iron);
        }

        internal void Freight(float x,float z,Vector3 size)
        {
            b.Box(x,size.y/2,z,size.x,size.y,size.z,(int)x%2==0?0x276378:0xae4830);
            for(int i=-5;i<=5;i++) b.Box(x+i*size.x*.09f,size.y/2,z,.07f,size.y,size.z+.1f,Iron);
            for(int i=0;i<2;i++) b.Box(x,i*(size.y-.14f)+.07f,z,size.x+.14f,.14f,size.z+.18f,Iron);
        }

        internal GameObject solids;

        private void Post(float x,float z,float height,float radius)
        {
            if (!solids) return;
            var post = solids.AddComponent<CapsuleCollider>();
            post.radius = radius;
            post.height = height;
            post.center = new Vector3(x,height*.5f,z);
        }

        internal void Lamp(float x,float z,Transform owner=null)
        {
            if (!owner && solids) owner=solids.transform;
            var pole=owner ? new Forms() : b;
            float a=owner ? 0 : x, c=owner ? 0 : z;
            pole.Tube(new Vector3(a,0,c),new Vector3(a,5.9f,c),.135f,.077f,Iron,7);
            pole.Box(a-.58f,5.87f,c,1.24f,.141f,.247f,Iron);
            pole.Tube(new Vector3(a,0,c),new Vector3(a,.65f,c),.206f,.165f,Iron,7);
            pole.Tube(new Vector3(a,.5f,c),new Vector3(a,.61f,c),.183f,.178f,0xffab33,7);
            if (!owner)
            {
                pole.Box(a-1,5.764f,c,.723f,.092f,.314f,0xffefa3);
                return;
            }
            var node=pole.Bake(owner,"Streetlight",new Vector3(x,0,z));
            pole.Box(0,0,0,.723f,.092f,.314f,Forms.Paint);
            var bulb=pole.Bake(node,"Lamp",new Vector3(-1,5.764f,0)).GetComponent<MeshRenderer>();
            Forms.Finish(bulb,new Color(1.85f,1.54f,.74f));
            node.gameObject.AddComponent<LooseProp>().Anchor(new Vector3(.16f,5.9f,0),14,108,true,bulb);
        }

        internal void Tree(float x,float z,float h)
        {
            if (solids && (Mathf.Abs(x)==15 && z==44 || Mathf.Abs(x)==13 && z==25))
            {
                var sapling=new Architecture();
                sapling.Tree(0,0,h);
                var node=sapling.b.Bake(solids.transform,"Young tree",new Vector3(x,0,z));
                node.gameObject.AddComponent<LooseProp>().Anchor(new Vector3(.245f*h,4*h,0),22,230,false);
                return;
            }
            Post(x,z,4*h,.245f*h);
            int leaf=Mathf.Sin(x)>0?0x719446:0x477853;
            b.Tube(new Vector3(x,0,z),new Vector3(x,4*h,z),.252f*h,.126f*h,0x704834,7);
            b.Oval(x,4.64f*h,z,1.96f*h,2*h,1.78f*h,leaf,7);
            b.Oval(x-h*1.19f,4*h,z+h*.867f,1.48f*h,1.38f*h,1.35f*h,0x547e3b,7);
            b.Oval(x+h,5.5f*h,z,1.31f*h,1.45f*h,1.43f*h,0x92aa4d,7);
        }

        internal void Rock(float x,float z,float w,float h)
        {
            if (solids)
            {
                var rock = solids.AddComponent<BoxCollider>();
                rock.center = new Vector3(x,h*.5f,z);
                rock.size = new Vector3(w*1.64f,h,w*1.5f);
            }
            for(int j=0;j<4;j++)
            {
                float t=j*.25f;
                var a=new Vector3(x,h*t,z);
                b.Tube(a,a+Vector3.up*h*.26f,w*(1-t*.49f),w*(.94f-t*.55f),
                    j%2==0?0xb4603c:0xd4824a,7,.87f);
            }
        }

        internal void Plaza(Transform owner)
        {
            ValleyRoads.Paint(b);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<12;i++)
                {
                    b.Box(s*11,.082f,i-5.5f,3,.012f,.51f,Cream);
                    b.Box(i-5.5f,.082f,s*11,.51f,.012f,3,Cream);
                }
                for(int i=-5;i<=5;i++)
                {
                    if(i==0) continue;
                    if (i != 3) Lamp(s*8.6f,i*36);
                    Lamp(i*36,s*8.6f);
                    if (i != -4) Tree(s*15,i*36+8,1.16f);
                    Tree(i*36+8,s*15,1.06f);
                }
                for(int k=0;k<3;k++) Tree(s*(13+k*5),25,.77f+.15f*k);
                var bench = new Forms();
                bench.Box(0,.48f,0,4,.174f,.67f,0x8c5938);
                bench.Box(0,.89f,.35f,4,.54f,.116f,0x8c5938);
                for(int k=-1;k<=1;k+=2) bench.Box(k*1.56f,.22f,0,.18f,.45f,.54f,Iron);
                var prop = bench.Bake(owner,"Plaza bench",new Vector3(s*17,0,21));
                prop.gameObject.AddComponent<LooseProp>().Anchor(new Vector3(4,1.15f,.77f),12,85,false);
                var street=new Forms();
                void Place(string name,float z,Vector3 size,float release,float mass)
                {
                    var item=street.Bake(owner,name,new Vector3(s*11,0,z));
                    item.gameObject.AddComponent<LooseProp>().Anchor(size,release,mass,true);
                }
                street.Tube(Vector3.zero,Vector3.up,.32f,.39f,0x28746e,10);
                street.Tube(Vector3.up,Vector3.up*1.1f,.42f,.38f,Iron,10);
                street.Box(0,.75f,0,.33f,.14f,.76f,Cream);
                Place("Recycling bin",48,new Vector3(.39f,1.1f,0),5,28);
                street.Box(0,1.33f,0,.12f,2.66f,.12f,Steel);
                street.Box(0,2.36f,0,1.21f,.79f,.12f,0x135473);
                for(int j=-1;j<=1;j+=2)
                    street.Tube(new Vector3(-.17f,2.36f+j*.21f,-.08f),new Vector3(.17f,2.36f,-.08f),.06f,.06f,Cream);
                Place("Direction sign",57,new Vector3(.095f,2.68f,0),9,47);
                street.Box(0,.68f,0,2.5f,.47f,.18f,Orange);
                for(int j=-2;j<=2;j++) street.Box(.48f*j,.68f,0,.21f,.46f,.19f,Cream);
                for(int j=-1;j<=1;j+=2) street.Box(j,.224f,0,.21f,.45f,.55f,Iron);
                Place("Work barrier",67,new Vector3(2.5f,.92f,.53f),7,66);
                for(int i=0;i<6;i++) b.Box((3.3f+i*2.51f)*s,.074f,6.6f,.081f,.009f,5.2f,Cream);
                b.Box(s*9.6f,.075f,9.18f,12.65f,.009f,.113f,Cream);
            }
        }

        internal void Country()
        {
            for(int i=0;i<3;i++)
            {
                float x=-191+i*35,z=-222;
                b.Box(x,3,z,15,6,13,0xb85234);
                b.Box(x,3,z+6.5f,5.2f,5.9f,.2f,Iron);
                for(int s=-1;s<=1;s+=2)
                {
                    b.Quad(new Vector3(x,9,z-8*s),new Vector3(x,9,z+8*s),new Vector3(x+s*8,5.8f,z+8*s),new Vector3(x+s*8,5.8f,z-8*s),Iron);
                    b.Tube(new Vector3(x+s*2.6f,0,z+6.689f),new Vector3(x-s*2.6f,5.77f,z+6.689f),.14f,.14f,Cream,5);
                    var peak=new Vector3(x,9,z+6.5f*s);
                    b.Quad(new Vector3(x-7.5f*s,6,peak.z),new Vector3(x+7.5f*s,6,peak.z),peak,peak,0xb85234);
                }
                b.Tube(new Vector3(x+11,0,z),new Vector3(x+11,9,z),2,2,Steel,12);
                b.Tube(new Vector3(x+11,9,z),new Vector3(x+11,11,z),2.3f,.14f,Iron,12);
            }
            var rails=new Forms();
            for(int i=0;i<12;i++)
            {
                for(int k=-4;k<4;k+=4)
                {
                    rails.Box(k,.66f,0,.18f,1.32f,.19f,0x775134);
                    for(int j=0;j<2;j++) rails.Box(k+2,.44f+j*.54f,0,4,.149f,.135f,0xad8157);
                }
                var node=rails.Bake(solids.transform,"Fence panel",new Vector3(-192+i*8,0,-196));
                node.gameObject.AddComponent<LooseProp>().Anchor(new Vector3(7.99f,1.32f,.2f),10,95,false);
            }
            for(int i=0;i<8;i++)
            {
                Rock(68+i*23,-222,13,15+(i%3)*8);
                Rock(224,-50-i*22,13,18+(i%4)*6);
            }
        }
    }
}
