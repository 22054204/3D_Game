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

        internal void Lamp(float x,float z)
        {
            b.Tube(new Vector3(x,0,z),new Vector3(x,5.9f,z),.135f,.077f,Iron,7);
            b.Box(x-.58f,5.87f,z,1.24f,.141f,.247f,Iron);
            b.Box(x-1,5.764f,z,.723f,.092f,.314f,0xffefa3);
        }

        internal void Tree(float x,float z,float h)
        {
            int leaf=Mathf.Sin(x)>0?0x719446:0x477853;
            b.Tube(new Vector3(x,0,z),new Vector3(x,4*h,z),.252f*h,.126f*h,0x704834,7);
            b.Oval(x,4.64f*h,z,1.96f*h,2*h,1.78f*h,leaf,7);
            b.Oval(x-h*1.19f,4*h,z+h*.867f,1.48f*h,1.38f*h,1.35f*h,0x547e3b,7);
            b.Oval(x+h,5.5f*h,z,1.31f*h,1.45f*h,1.43f*h,0x92aa4d,7);
        }

        internal void Rock(float x,float z,float w,float h)
        {
            for(int j=0;j<4;j++)
            {
                float t=j*.25f;
                var a=new Vector3(x,h*t,z);
                b.Tube(a,a+Vector3.up*h*.26f,w*(1-t*.49f),w*(.94f-t*.55f),
                    j%2==0?0xb4603c:0xd4824a,7,.87f);
            }
        }

        internal void Plaza()
        {
            for(int i=-29;i<30;i++)
            {
                if(Mathf.Abs(i)<2) continue;
                b.Box(0,.075f,i*8,.16f,.012f,3.72f,Mark);
                b.Box(i*8,.075f,0,3.72f,.012f,.16f,Mark);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<12;i++)
                {
                    b.Box(s*11,.082f,i-5.5f,3,.012f,.51f,Cream);
                    b.Box(i-5.5f,.082f,s*11,.51f,.012f,3,Cream);
                }
                for(int i=-6;i<=6;i++)
                {
                    if(i==0) continue;
                    Lamp(s*8.6f,i*36);
                    Lamp(i*36,s*8.6f);
                    Tree(s*15,i*36+8,1.16f);
                    Tree(i*36+8,s*15,1.06f);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    b.Box(6.7f*s,.078f,j*123,.141f,.011f,232,Cream);
                    b.Box(j*123,.078f,6.7f*s,232,.011f,.141f,Cream);
                    b.Box(s*9,.021f,j*134,3.86f,.034f,213,0xb7a897);
                    b.Box(j*134,.021f,s*9,213,.034f,3.86f,0xb7a897);
                }
                for(int k=0;k<3;k++) Tree(s*(13+k*5),25,.77f+.15f*k);
                b.Box(s*17,.48f,21,4,.174f,.67f,0x8c5938);
                b.Box(s*17,.89f,21.35f,4,.54f,.116f,0x8c5938);
                for(int k=-1;k<=1;k+=2) b.Box(s*17+k*1.56f,.22f,21,.18f,.45f,.54f,Iron);
                for(int i=0;i<6;i++) b.Box((3.3f+i*2.51f)*s,.074f,6.6f,.081f,.009f,5.2f,Cream);
                b.Box(s*9.6f,.075f,9.18f,12.65f,.009f,.113f,Cream);
            }
            for(int j=-1;j<=1;j+=2)
                for(int s=-1;s<=1;s+=2)
                {
                    b.Box(s*98,.052f,j*104,185,.009f,10,j>0?0x545863:0x997955);
                    for(int i=1;i<22;i++) b.Box(s*(5+i*8),.062f,j*104,3.25f,.007f,.135f,Mark);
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
            for(int i=0;i<24;i++)
            {
                float x=-196+i*4;
                b.Box(x,.6f,-196,.18f,1.32f,.19f,0x775134);
                for(int j=0;j<2;j++) b.Box(x+2,.44f+j*.54f,-196,4,.149f,.135f,0xad8157);
                b.Box(x,.11f,-202,3.1f,.24f,8,0xd6a343);
            }
            for(int i=0;i<8;i++)
            {
                Rock(68+i*23,-222,13,15+(i%3)*8);
                Rock(224,-50-i*22,13,18+(i%4)*6);
            }
        }
    }
}
