using UnityEngine;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.World
{
    // One protected walking phase at the plaza. Only approaching cars receive a stop
    // target. A car already beyond the stop bar must be allowed to leave the box.
    public sealed class PlazaSignals : MonoBehaviour
    {
        private readonly Renderer[] _lenses=new Renderer[12];
        private int _last=-1;
        private readonly LooseProp[] _posts=new LooseProp[4];
        private float _start;
        public float Clock => Mathf.Repeat(Time.time-_start,30);
        public bool Walk => Clock>=20;
        public bool CanStartCrossing => Clock>=20 && Clock<21.5f;
        public bool NorthSouth => Clock<8;
        public bool EastWest => Clock>=10 && Clock<18;

        public float StopDistance(Vector3 p,Vector3 heading)
        {
            bool vertical=Mathf.Abs(heading.z)>.85f;
            if (!vertical && Mathf.Abs(heading.x)<.85f) return float.PositiveInfinity;
            float offset=vertical ? p.x : p.z;
            float distance=vertical ? -p.z*Mathf.Sign(heading.z) : -p.x*Mathf.Sign(heading.x);
            if (Mathf.Abs(offset)>6.6f || distance<14 || distance>45 || (vertical ? NorthSouth : EastWest))
                return float.PositiveInfinity;
            return Mathf.Max(0,distance-15);
        }

        private void Awake()
        {
            _start=Time.time;
            var b=new Forms();
            for(int i=0;i<4;i++)
            {
                var turn=Quaternion.Euler(0,i*90,0);
                var site=turn*new Vector3(8.15f,0,-13.6f);
                b.Tube(Vector3.zero,Vector3.up*4.4f,.104f,.084f,Architecture.Iron,8);
                b.Box(0,3.83f,0,.68f,1.66f,.42f,0x18202d);
                b.Box(0,2.52f,0,.52f,.54f,.43f,0x18202d);
                var post=b.Bake(transform,"Plaza signal",site);
                post.rotation=turn;
                _posts[i]=post.gameObject.AddComponent<LooseProp>();
                _posts[i].Anchor(new Vector3(.14f,4.6f,0),16,120,true);
                for(int j=0;j<3;j++)
                {
                    if(j==2)
                    {
                        b.Box(0,.14f,0,.085f,.085f,.06f,Paint);
                        b.Box(0,.019f,0,.065f,.16f,.06f,Paint);
                        for (int d=-1;d<=1;d+=2)
                            b.Tube(new Vector3(0,-.04f,0),new Vector3(.087f*d,-.18f,0),.032f,.032f,Paint,5);
                    }
                    else b.Oval(0,0,0,.232f,.232f,.078f,Paint,12);
                    _lenses[3*i+j]=b.Bake(post,"Signal",new Vector3(0,j==2?2.52f:4.2f-j*.76f,-.235f)).GetComponent<Renderer>();
                }
                b.Box(3, .094f,-14,5.6f,.012f,.28f,Architecture.Cream);
                b.Bake(transform,"Stop bar").rotation=turn;
            }
            Update();
        }

        private void Update()
        {
            int state=Walk ? 3 : NorthSouth ? 1 : EastWest ? 2 : 0;
            for (int i=0;i<4;i++)
                if (_posts[i] && _posts[i].Broken && _lenses[3*i].enabled)
                    for (int j=0;j<3;j++) _lenses[3*i+j].enabled=false;
            if (_last==state) return;
            _last=state;
            for (int i=0;i<4;i++)
            {
                if (!_posts[i] || _posts[i].Broken) continue;
                bool pass=(i%2==0 ? NorthSouth : EastWest);
                Color off=Ink(0x323840);
                Finish(_lenses[i*3],pass ? off : new Color(2,.095f,.04f));
                Finish(_lenses[i*3+1],pass ? new Color(.02f,1.92f,.37f) : off);
                Finish(_lenses[i*3+2],Walk ? Color.white : off);
            }
        }
    }
}
