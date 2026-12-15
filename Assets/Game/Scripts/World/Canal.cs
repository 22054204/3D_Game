using UnityEngine;
using static ProjectFreedom.World.Architecture;

namespace ProjectFreedom.World
{
    // Shallow crossing over the continuous valley floor. Both decks meet the
    // carriageway at grade, avoiding physics seams at the bridge approaches.
    public sealed class Canal : MonoBehaviour
    {
        private Material _water;
        public static bool OnDeck(Vector3 p) => p.x<=-207 && p.x>=-249 &&
            (Mathf.Abs(p.z)<4.8f || Mathf.Abs(p.z-108)<4.8f);
        public static bool InWater(Vector3 p) => Mathf.Abs(p.x+228)<8 && Mathf.Abs(p.z-36)<140 && !OnDeck(p);

        private void Awake()
        {
            var b=new Forms();
            b.Quad(new Vector3(-236,.047f,-104),new Vector3(-236,.047f,176),
                new Vector3(-220,.047f,176),new Vector3(-220,.047f,-104),0xffffff);
            var sheet=b.Bake(transform,"West channel");
            _water=new Material(Resources.Load<Shader>("Tidal"));
            var surface=sheet.GetComponent<Renderer>();
            surface.sharedMaterial=_water;
            surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            b.Box(-244,.052f,54,10,.012f,118,0x434e59);
            for (int j=0;j<12;j++) b.Box(-244,.072f,10+j*8,.137f,.012f,3.8f,Mark);
            foreach (int z in new[]{0,108})
            {
                b.Box(-230.5f,.069f,z,37,.02f,10,0x475465);
                for (int k=-238;k<=-216;k+=2) b.Box(k,.083f,z,.062f,.009f,9.3f,0x677780);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float edge=z+sign*4.85f;
                    b.Box(-228,.11f,edge,22,.135f,.39f,Cream);
                    b.Box(-228,1.1f,edge,22,.102f,.147f,0xf19e43);
                    b.Box(-228,.54f,edge,22,.09f,.12f,Iron);
                    for(int i=-238;i<=-218;i+=2)
                        b.Box(i,.62f,edge,.161f,1.19f,.17f,Iron);
                    var rail=gameObject.AddComponent<BoxCollider>();
                    rail.size=new Vector3(22,1.17f,.26f);
                    rail.center=new Vector3(-228,.58f,edge);
                    b.Box(-230.5f,.089f,z+sign*4.33f,34,.009f,.148f,Cream);
                }
            }
            // Reeds leave three access points for wading and driving.
            for(int i=0;i<108;i++)
            {
                float z=-102+i*2.55f;
                if (Mathf.Abs(z)<9 || Mathf.Abs(z-108)<9 || Mathf.Abs(z-52)<8) continue;
                float x=(i%2==0?-220:-236)+Mathf.Sin(z)*.46f;
                for(int k=-2;k<=2;k++)
                {
                    float h=.49f+.26f*Mathf.Sin(3.21f*k-z);
                    var pt=new Vector3(x+k*.14f,0,z+k*.16f);
                    b.Tube(pt,pt+new Vector3(k*.071f,h,.15f),.055f,.012f,k%2==0?0x729344:0xb0ae49,4);
                }
            }
            for(int i=0;i<5;i++)
            {
                float z=22+i*14;
                if (i==2) continue;
                int awning=i%2==0 ? 0xb54b31 : 0x298979;
                b.Box(-216,.52f,z,2,1.04f,4.6f,0x815b42);
                for (int j=-1;j<=1;j+=2) b.Box(-216,1.83f,z+j*2,.113f,2.4f,.12f,Iron);
                for(int j=-4;j<=4;j++) b.Box(-216,2.96f,z+j*.56f,3.42f,.19f,.556f,j%2==0?awning:Cream);
                for(int j=-5;j<=5;j++) b.Oval(-216,1.15f,z+j*.36f,.56f,.2f,.19f,j%2==0?0x80a837:0xf28d25,6);
                var stall=gameObject.AddComponent<BoxCollider>();
                stall.center=new Vector3(-216,1.45f,z);
                stall.size=new Vector3(2,2.9f,4.6f);
            }
            b.Bake(transform,"Canal market and bridges");
        }

        private void OnDestroy() { if (_water) Destroy(_water); }
    }
}
