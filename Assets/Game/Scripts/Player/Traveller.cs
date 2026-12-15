using UnityEngine;
using ProjectFreedom.World;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.Player
{
    public sealed class Traveller : MonoBehaviour
    {
        private Transform _hips, _torso, _head;
        private readonly Transform[] _thigh=new Transform[2], _shin=new Transform[2], _arm=new Transform[2], _forearm=new Transform[2];
        private float _footOffset, _lean;
        private bool _driver;
        private float _phase, _pace, _bend, _aim;
        private Renderer _jacket;
        public void Dress(Color color)
        {
            Finish(_jacket,color);
            for(int i=0;i<2;i++)
            {
                Finish(_arm[i].GetComponent<Renderer>(),color);
                Finish(_forearm[i].GetComponent<Renderer>(),color);
            }
        }

        public static Traveller Fit(Transform parent,Color dye,int accent=0xeeb15e,int style=0)
        {
            var rig=parent.GetComponent<Traveller>();
            if(!rig)
            {
                foreach(var r in parent.GetComponentsInChildren<MeshRenderer>()) r.enabled=false;
                rig=parent.gameObject.AddComponent<Traveller>();
                rig.Build(accent,style);
            }
            rig.Dress(dye);
            return rig;
        }

        private void Build(int stripe,int style)
        {
            _driver=style==0;
            const int hair=0x352422, pants=0x273447,sole=0xdce4de;
            int skin=style%3==0?0xb6704c:style%3==1?0xe5a575:0x854931;
            var b=new Forms();
            _hips=new GameObject("Pelvis").transform;
            _hips.SetParent(transform,false);
            b.Oval(0,.012f,0,.181f,.123f,.122f,pants);
            b.Tube(Vector3.up*.046f,Vector3.up*.116f,.18f,.172f,Tyre,12,.69f);
            b.Box(0,.081f,.119f,.065f,.044f,.012f,Steel);
            b.Tube(Vector3.up*.109f,Vector3.up*.426f,.169f,.228f,Paint,12,.68f);
            b.Oval(0,.432f,0,.247f,.104f,.149f,Paint,12);
            b.Tube(Vector3.up*.494f,Vector3.up*.627f,.075f,.069f,skin);
            b.Tube(Vector3.up*.48f,Vector3.up*.55f,.139f,.116f,Tyre);
            b.Box(0,.284f,.14f,.014f,.352f,.013f,Steel);
            b.Box(0,.39f,-.143f,.312f,.026f,.016f,stripe);
            for(int s=-1;s<=1;s+=2)
            {
                b.Box(.125f*s,.237f,.106f,.083f,.114f,.039f,Paint);
                b.Box(.125f*s,.283f,.127f,.08f,.012f,.013f,stripe);
            }
            if (style==0)
            {
                // Club 17 racing suit with piping, a high collar and sewn number panels.
                b.Tube(Vector3.up*.473f,Vector3.up*.564f,.143f,.103f,0x142638,16,.83f);
                b.Tube(Vector3.up*.537f,Vector3.up*.552f,.111f,.109f,stripe,16,.89f);
                b.Tube(Vector3.up*.03f,Vector3.up*.095f,.186f,.184f,0x162331,14,.75f);
                b.Box(0,.063f,.14f,.083f,.047f,.019f,Steel);
                for (int side=-1;side<=1;side+=2)
                {
                    b.Oval(.183f*side,.333f,0,.052f,.157f,.112f,0x112133,10);
                    b.Tube(new Vector3(side*.159f,.09f,0),new Vector3(side*.223f,.432f,0),.026f,.031f,stripe,8);
                    for(int face=-1;face<=1;face+=2)
                    {
                        b.Tube(new Vector3(side*.218f,.46f,face*.092f), new Vector3(0,.388f,face*.161f),.026f,.017f,sole,7);
                        b.Tube(new Vector3(side*.154f,.121f,face*.093f),new Vector3(side*.075f,.186f,face*.15f),.013f,.018f,stripe,7);
                    }
                }
                for(int f=-1;f<=1;f+=2)
                {
                    b.Box(0,.298f,f*.153f,.218f,.186f,.018f,0x101d2c);
                    b.Box(0,.377f,f*.165f,.215f,.018f,.008f,stripe);
                    b.Box(.05f*f,.287f,f*.168f,.031f,.121f,.01f,sole);
                    b.Box(.064f*f,.338f,f*.168f,.04f,.022f,.01f,sole);
                    b.Box(-.036f*f,.336f,f*.168f,.083f,.026f,.01f,sole);
                    b.Tube(new Vector3(-f*.064f,.333f,f*.168f),new Vector3(-f*.018f,.23f,f*.168f),.015f,.014f,sole,8);
                }
            }
            _torso=b.Bake(_hips,style==0?"Apex racing suit":"Field jacket");
            _jacket=_torso.GetComponent<Renderer>();
            b.Oval(0,.085f,.012f,.108f,.149f,.115f,skin,14);
            b.Oval(0,.132f,-.015f,.117f,.128f,.122f,hair,14);
            b.Oval(0,.185f,.035f,.114f,.061f,.107f,hair,12);
            b.Oval(0,.062f,.122f,.018f,.029f,.022f,skin,7);
            b.Box(0,.013f,.11f,.046f,.006f,.005f,0x813e35);
            for(int s=-1;s<=1;s+=2)
            {
                b.Oval(s*.104f,.069f,0,.02f,.036f,.019f,skin,7);
                b.Box(s*.046f,.096f,.117f,.029f,.013f,.012f,hair);
                b.Box(s*.046f,.118f,.116f,.046f,.008f,.011f,hair);
            }
            if (style==0)
            {
                b.Tube(new Vector3(0,-.043f,.03f),new Vector3(0,.083f,.015f),.076f,.106f,skin,16,1.08f);
                b.Oval(0,.137f,-.033f,.122f,.123f,.122f,hair,16);
                for(int k=0;k<7;k++)
                {
                    float x=(k-3)*.028f;
                    b.Tube(new Vector3(x,.192f,.082f),new Vector3(x+.024f,.24f-.013f*Mathf.Abs(k-4),-.053f),
                        .041f,.029f,k%2==0?0x292029:0x392934,9);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    b.Oval(.051f*s,.094f,.125f,.058f,.032f,.019f,0x101b25,12);
                    b.Box(.051f*s,.103f,.144f,.061f,.005f,.005f,0x73acbf);
                    b.Tube(new Vector3(.106f*s,.099f,.123f),new Vector3(.114f*s,.114f,-.018f),.008f,.008f,stripe,6);
                    b.Oval(.079f*s,.048f,-.096f,.038f,.067f,.034f,hair,10);
                }
                b.Box(0,.103f,.135f,.04f,.009f,.014f,Tyre);
                b.Box(0,.008f,.119f,.051f,.006f,.008f,0x75392d);
            }
            if(style==2)
            {
                b.Oval(0,.183f,0,.127f,.089f,.142f,stripe);
                b.Box(0,.091f,.119f,.206f,.07f,.031f,Glass);
            }
            _head=b.Bake(_torso,"Head",Vector3.up*.622f);
            for(int i=0;i<2;i++)
            {
                float s=i*2-1;
                b.Tube(Vector3.zero,Vector3.down*.40f,.107f,.078f,pants);
                b.Oval(0,-.392f,0,.079f,.087f,.084f,pants);
                b.Box(s*.084f,-.216f,0,.033f,.113f,.123f,0x39485a);
                if (_driver)
                {
                    b.Tube(new Vector3(s*.102f,-.015f,0),new Vector3(s*.083f,-.366f,0),.021f,.018f,stripe,7);
                    b.Oval(0,-.369f,.06f,.072f,.092f,.047f,0x121e2a);
                }
                _thigh[i]=b.Bake(_hips,"Hip",new Vector3(s*.101f,0,0));
                b.Tube(Vector3.zero,Vector3.down*.354f,.074f,.058f,pants);
                b.Tube(Vector3.down*.275f,Vector3.down*.396f,.076f,.069f,Tyre);
                b.Oval(0,-.37f,.06f,.078f,.064f,.147f,Tyre);
                b.Oval(0,-.41f,.06f,.081f,.033f,.151f,sole);
                if (_driver)
                {
                    b.Tube(Vector3.down*.25f,Vector3.down*.285f,.075f,.074f,stripe,10);
                    b.Box(s*.076f,-.376f,.059f,.016f,.023f,.137f,stripe);
                    b.Box(0,-.347f,.123f,.116f,.016f,.038f,sole);
                }
                _shin[i]=b.Bake(_thigh[i],"Knee",Vector3.down*.397f);
                b.Oval(0,-.02f,0,.092f,.103f,.099f,Paint);
                b.Tube(Vector3.zero,Vector3.down*.296f,.088f,.062f,Paint);
                b.Tube(Vector3.down*.14f,Vector3.down*.173f,.082f,.079f,stripe);
                if (_driver)
                {
                    b.Oval(0,-.02f,0,.101f,.097f,.105f,0x172435);
                    b.Tube(Vector3.down*.072f,Vector3.down*.097f,.092f,.089f,sole);
                    for(int j=0;j<3;j++) b.Box(.09f*s,-.016f*j,-.016f+j*.016f,.022f,.017f,.035f,stripe);
                }
                _arm[i]=b.Bake(_torso,"Shoulder",new Vector3(s*(_driver?.242f:.23f),.432f,0));
                b.Oval(0,0,0,.063f,.066f,.063f,Paint);
                b.Tube(Vector3.zero,Vector3.down*.232f,.067f,.047f,Paint);
                b.Tube(Vector3.down*.2f,Vector3.down*.257f,.052f,.05f,Tyre);
                b.Oval(0,-.303f,0,.049f,.078f,.055f,_driver?Tyre:skin);
                b.Oval(-s*.037f,-.298f,.025f,.019f,.043f,.021f,_driver?Tyre:skin);
                if (_driver)
                {
                    b.Tube(Vector3.down*.186f,Vector3.down*.212f,.061f,.059f,stripe,10);
                    b.Box(.046f*s,-.302f,0,.012f,.054f,.064f,sole);
                }
                _forearm[i]=b.Bake(_arm[i],"Elbow",Vector3.down*.29f);
            }
            if (TryGetComponent<PlayerController>(out _)) _footOffset=.065f;
            Pose(0,true);
        }

        // Idle passengers bend at the hips and knees. A startled civilian briefly
        // shields the head, or falls to one side before standing back up.
        public void Rest(float sit,float fall,float flinch)
        {
            Pose(0,true);
            float lean=Mathf.Max(sit,fall);
            _hips.localPosition=Vector3.up*Mathf.Lerp(_hips.localPosition.y,.595f,sit);
            _hips.localPosition=Vector3.Lerp(_hips.localPosition,Vector3.up*.235f,fall);
            _hips.localRotation=Quaternion.Euler(0,0,fall*80);
            _torso.localRotation=Quaternion.Euler(9*sit+27*flinch+18*fall,0,0);
            _head.localRotation=Quaternion.Euler(-5*sit+18*flinch,Mathf.Sin(Time.time*.93f)*19,0);
            for (int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                _thigh[i].localRotation=Quaternion.Euler(-91*sit-fall*(24+side*13),0,side*6);
                _shin[i].localRotation=Quaternion.Euler(93*sit+fall*(50+side*21),0,0);
                _arm[i].localRotation=Quaternion.Euler(-23*lean-flinch*57,0,side*(9+flinch*21));
                _forearm[i].localRotation=Quaternion.Euler(-52*lean-flinch*78,0,0);
            }
        }

        public void Pose(float speed,bool grounded,bool crouch=false,bool aim=false,float land=0,bool reload=false,float turn=0)
        {
            float dt=Time.deltaTime;
            _pace=Mathf.MoveTowards(_pace,Mathf.Clamp01(speed/3.8f),dt*6);
            _lean=Mathf.Lerp(_lean,Mathf.Clamp(turn,-1,1),1-Mathf.Exp(-9*dt));
            if (grounded)
                _phase+=speed*dt*(_driver ? Mathf.PI/Mathf.Lerp(1.48f,1.92f,Mathf.InverseLerp(5,8,speed)) : Mathf.Lerp(2.95f,1.72f,speed/9));
            _bend=Mathf.MoveTowards(_bend,crouch?1:0,dt*6);
            _aim=Mathf.MoveTowards(_aim,aim?1:0,dt*7);
            float swing=Mathf.Sin(_phase)*_pace;
            float breath=Mathf.Sin(Time.time*2.2f)*.008f;
            float run=Mathf.InverseLerp(4,9,speed);
            _hips.localPosition=new Vector3(swing*.023f,.834f-_footOffset+breath+Mathf.Abs(swing)*.041f-.32f*_bend-land*.41f,0);
            float idle = _driver ? (1-_pace)*(1-_aim)*Mathf.Sin(Time.time*1.35f) : 0f;
            _hips.localRotation=Quaternion.Euler(0,-4*swing,1.3f*idle);
            _torso.localRotation=Quaternion.Euler(_pace*(5+run*9)+_bend*28+land*20,11*swing*(1-_aim)+idle*3,-2*swing-_lean*_pace*10);
            _head.localRotation=Quaternion.Euler(-_pace*6-_bend*18,-swing*5+idle*9,_lean*_pace*3);
            for(int i=0;i<2;i++)
            {
                float s=2*i-1, cycle=s*swing;
                float lift=Mathf.Max(0,s*Mathf.Cos(_phase))*_pace;
                float knee=grounded?5+lift*(36+run*32)+_bend*87+land*110:47+s*19;
                float hip=grounded?cycle*(29+run*14)-knee*.47f:-26+s*28;
                _thigh[i].localRotation=Quaternion.Euler(hip,0,s*2);
                _shin[i].localRotation=Quaternion.Euler(knee,0,0);
                float arm=reload?-26:Mathf.Lerp(9-cycle*29+run*22, -69,_aim);
                _arm[i].localRotation=Quaternion.Euler(arm,-s*_aim*12,s*(6+(grounded?0:24)));
                _forearm[i].localRotation=Quaternion.Euler(reload?-96:Mathf.Lerp(-18-run*51,-21,_aim),0,0);
            }
        }
    }
}
