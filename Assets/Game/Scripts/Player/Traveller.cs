using UnityEngine;
using ProjectFreedom.World;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.Player
{
    public sealed class Traveller : MonoBehaviour
    {
        private Transform _hips, _torso, _head;
        private readonly Transform[] _thigh=new Transform[2], _shin=new Transform[2], _arm=new Transform[2], _forearm=new Transform[2];
        private float _footOffset;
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
            if(style==0)
            {
                b.Oval(0,.32f,-.156f,.139f,.195f,.069f,0x313a46);
                b.Box(0,.261f,-.207f,.207f,.128f,.049f,0x4b5a61);
                b.Box(0,.32f,-.233f,.199f,.017f,.012f,stripe);
                b.Box(0,.4f,-.225f,.047f,.05f,.009f,stripe);
            }
            _torso=b.Bake(_hips,"Field jacket");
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
                _thigh[i]=b.Bake(_hips,"Hip",new Vector3(s*.101f,0,0));
                b.Tube(Vector3.zero,Vector3.down*.354f,.074f,.058f,pants);
                b.Tube(Vector3.down*.275f,Vector3.down*.396f,.076f,.069f,Tyre);
                b.Oval(0,-.37f,.06f,.078f,.064f,.147f,Tyre);
                b.Oval(0,-.41f,.06f,.081f,.033f,.151f,sole);
                _shin[i]=b.Bake(_thigh[i],"Knee",Vector3.down*.397f);
                b.Oval(0,-.02f,0,.092f,.103f,.099f,Paint);
                b.Tube(Vector3.zero,Vector3.down*.296f,.088f,.062f,Paint);
                b.Tube(Vector3.down*.14f,Vector3.down*.173f,.082f,.079f,stripe);
                _arm[i]=b.Bake(_torso,"Shoulder",new Vector3(s*.23f,.432f,0));
                b.Oval(0,0,0,.063f,.066f,.063f,Paint);
                b.Tube(Vector3.zero,Vector3.down*.232f,.067f,.047f,Paint);
                b.Tube(Vector3.down*.2f,Vector3.down*.257f,.052f,.05f,Tyre);
                b.Oval(0,-.303f,0,.044f,.078f,.055f,skin);
                b.Oval(-s*.037f,-.298f,.025f,.019f,.043f,.021f,skin);
                _forearm[i]=b.Bake(_arm[i],"Elbow",Vector3.down*.29f);
            }
            if (TryGetComponent<PlayerController>(out _)) _footOffset=.065f;
            Pose(0,true);
        }

        public void Pose(float speed,bool grounded,bool crouch=false,bool aim=false,float land=0,bool reload=false)
        {
            float dt=Time.deltaTime;
            _pace=Mathf.MoveTowards(_pace,Mathf.Clamp01(speed/3.8f),dt*6);
            _phase+=speed*dt*Mathf.Lerp(2.95f,1.72f,speed/9);
            _bend=Mathf.MoveTowards(_bend,crouch?1:0,dt*6);
            _aim=Mathf.MoveTowards(_aim,aim?1:0,dt*7);
            float swing=Mathf.Sin(_phase)*_pace;
            float breath=Mathf.Sin(Time.time*2.2f)*.008f;
            float run=Mathf.InverseLerp(4,9,speed);
            _hips.localPosition=new Vector3(swing*.023f,.834f-_footOffset+breath+Mathf.Abs(swing)*.041f-.32f*_bend-land*.41f,0);
            _torso.localRotation=Quaternion.Euler(_pace*(5+run*7)+_bend*28,7*swing*(1-_aim),-2*swing);
            _head.localRotation=Quaternion.Euler(-_pace*6-_bend*18,-swing*5,0);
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
