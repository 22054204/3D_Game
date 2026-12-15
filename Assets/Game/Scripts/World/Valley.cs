using UnityEngine;
using System.Collections.Generic;
using ProjectFreedom.Core;
using ProjectFreedom.Player;
using static ProjectFreedom.World.Architecture;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.World
{
    public sealed class Valley : MonoBehaviour
    {
        private readonly Architecture blocks=new Architecture();
        private Forms b=>blocks.b;
        private readonly Dictionary<int,Material> surfaces=new Dictionary<int,Material>();
        private Material _sky;
        private GameObject[] _groves;
        private readonly List<Visitor> _walkers=new List<Visitor>();
        private Vehicles.VehicleInteraction _link;
        public ValleyPatrol Patrol { get; private set; }
        internal static Valley Active { get; private set; }

        internal void Accident(Vector3 point)
        {
            foreach(var walker in _walkers)
                if (walker.isActiveAndEnabled) walker.Alarm(point,12);
        }

        public static void Create(string scene)
        {
            if(scene!=GameManager.SceneOpenWorld && scene!=GameManager.SceneRacingArena &&
               scene!=GameManager.SceneCombatArena && scene!=GameManager.SceneGarage) return;
            var v=new GameObject("Valley details").AddComponent<Valley>();
            v.Construct(scene);
        }

        private void OnDestroy()
        {
            if (Active==this) Active=null;
            foreach(var m in surfaces.Values) Destroy(m);
            if(_sky) Destroy(_sky);
        }

        private void Surface(Renderer r,int rgb,bool tile=false)
        {
            if(!surfaces.TryGetValue(rgb,out var m))
            {
                m=new Material(Resources.Load<Shader>("Paving"));
                m.SetColor("_Tone",Ink(rgb));
                m.SetFloat("_Tile",tile?1:0);
                surfaces.Add(rgb,m);
            }
            r.sharedMaterial=m;
        }

        private void Construct(string scene)
        {
            _sky=new Material(Resources.Load<Shader>("Afterglow"));
            RenderSettings.skybox=_sky;
            RenderSettings.ambientLight=Ink(0xc5cdde);
            foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if(light.type==LightType.Directional)
                {
                    light.color=Ink(0xffe0b6);
                    light.transform.rotation=Quaternion.Euler(37,132,0);
                }
            if(scene==GameManager.SceneGarage)
            {
                Shader.SetGlobalVector("_Contact",new Vector4(-1.4f,-.8f,0,0));
                Surface(GameObject.Find("GarageFloor").GetComponent<Renderer>(),0x39414d,true);
                for(int i=-8;i<=8;i++)
                {
                    b.Box(i*2,2,5,1.98f,6,.2f,Iron);
                    b.Box(i*2,2,4.88f,.042f,6,.08f,Steel);
                    b.Box(i*2,1,4.82f,1.99f,.21f,.06f,Orange);
                    b.Box(i*2,3,4.82f,1.56f,.08f,.08f,0xffefd1);
                }
                b.Box(0,5,0,32,.2f,16,Iron);
                b.Box(0,4.74f,4.78f,32,.104f,.145f,Steel);
                b.Box(0,4.16f,4.76f,32,.35f,.19f,Orange);
                b.Tube(new Vector3(1.8f,0,0),new Vector3(1.8f,.098f,0),2.69f,2.62f,Tyre,48);
                b.Tube(new Vector3(1.8f,.045f,0),new Vector3(1.8f,.068f,0),2.71f,2.71f,Orange,48);
                b.Bake(transform,"Workshop");
                return;
            }
            bool world=scene==GameManager.SceneOpenWorld;
            bool race=scene==GameManager.SceneRacingArena;
            var env=GameObject.Find(world?"OpenWorld_Environment":race?"ArenaGround":"CombatArena_Env");
            if(!env) return;
            foreach(var r in env.GetComponentsInChildren<MeshRenderer>())
            {
                string label=r.name;
                var p=r.transform.position;
                float x=p.x,z=p.z;
                if (world && (label=="Road_NS" || label=="Road_EW" || label=="Hub_Pad" ||
                    label.EndsWith("_ZonePad") || label=="Countryside_Meadow"))
                {
                    r.GetComponent<Collider>().enabled=false;
                    if (label=="Road_NS" || label=="Road_EW")
                    {
                        bool ns = label=="Road_NS";
                        r.transform.position = new Vector3(0,.02f,ns ? 2 : 0);
                        r.transform.localScale = ns ? new Vector3(14,.05f,410) : new Vector3(414,.05f,14);
                    }
                }
                if(label=="Road_NS" || label=="Road_EW" || label=="Urban_ZonePad") Surface(r,0x484953);
                if(label=="ArenaGround" || label.StartsWith("Ground_")) Surface(r,0x839454);
                if(label=="Hub_Pad" || label=="Floor" || label=="Industrial_ZonePad") Surface(r,0x777675,true);
                if(label=="Countryside_Meadow") Surface(r,0x8ba346);
                if(label=="Desert_ZonePad") Surface(r,0xcd8852);
                if(label.StartsWith("Stripe_") || label.StartsWith("TreeTop_") || label.StartsWith("TreeTrunk_")) r.enabled=false;
                if(label.StartsWith("TreeTrunk_")) blocks.Tree(x,z,1.22f);
                if(label.StartsWith("StreetLight_")) {
                    r.enabled=false;
                    if (r.TryGetComponent<Collider>(out var oldPost)) oldPost.enabled=false;
                    blocks.Lamp(x,z,transform);
                }
                if(label.StartsWith("UrbanBldg_")) { r.enabled=false; blocks.Tower(x,z,p.y*2); }
                if(label.StartsWith("Warehouse_")) { r.enabled=false; blocks.Mill(x,z); }
                if(label.StartsWith("Container_") || label.StartsWith("Cover_"))
                {
                    r.enabled=false;
                    blocks.Freight(x,z,r.transform.localScale);
                }
                if(label.StartsWith("Landmark_"))
                {
                    r.enabled=false;
                    b.Tube(new Vector3(x,0,z),new Vector3(x,p.y*2,z),2.33f,1.4f,Cream);
                    for(int i=0;i<3;i++) b.Tube(new Vector3(x,p.y*2-4+i,z),new Vector3(x,p.y*2-3.6f+i,z),1.79f,1.79f,Orange);
                    b.Tube(new Vector3(x,p.y*2,z),new Vector3(x,p.y*2+2,z),2.1f,.15f,Iron);
                }
                if(label.StartsWith("StuntRamp_"))
                {
                    var arrows=new Forms();
                    for(int i=-2;i<=2;i++)
                        for(int side=-1;side<=1;side+=2)
                        {
                            float y=r.transform.localScale.y*.5f+.025f;
                            arrows.Tube(new Vector3(side*1.4f,y,i*2-1),new Vector3(0,y,i*2),.103f,.103f,Mark,6);
                        }
                    arrows.Bake(transform,"Run-up",r.transform.position).rotation=r.transform.rotation;
                }
                if(label.StartsWith("CanyonRock_"))
                {
                    // Leave the east return lane clear of the last outcrop.
                    x=Mathf.Min(x,193);
                    r.transform.position=new Vector3(x,p.y,z);
                    r.enabled=false;
                    blocks.Rock(x,z,7,p.y+r.transform.localScale.y*.5f);
                }
                if(label.StartsWith("Wall_"))
                {
                    if(world) Surface(r,0x876c57);
                    else for(int i=-42;i<=42;i+=6)
                    {
                        b.Box(x==0?i:x*.97f,2.5f,z==0?i:z*.97f,.64f,5.3f,.64f,Iron);
                        b.Box(x==0?i:x*.97f,4.7f,z==0?i:z*.97f,x==0?6:.69f,.3f,z==0?6:.69f,Orange);
                    }
                }
                if(label=="Hub_GaragePortal")
                {
                    r.enabled=false;
                    for(int s=-1;s<=1;s+=2) b.Box(x+2.3f*s,1.8f,z,.21f,3.6f,4.6f,Iron);
                    b.Box(x,3.6f,z,5,.37f,4.9f,Orange);
                    b.Box(x,3.36f,z,4.7f,.12f,4.6f,Mark);
                }
            }
            if(world)
            {
                b.Bake(transform,"District architecture");
                blocks.solids=gameObject;
                blocks.Plaza(transform);
                b.Bake(transform,"Avenues");
                blocks.Country();
                // These new solid buildings sit beyond the mission corridor.
                for(int i=0;i<3;i++)
                {
                    var barn=gameObject.AddComponent<BoxCollider>();
                    barn.center=new Vector3(-191+i*35,3,-222);
                    barn.size=new Vector3(15,6,13);
                    var silo=gameObject.AddComponent<CapsuleCollider>();
                    silo.center=new Vector3(-180+i*35,5,-222);
                    silo.radius=2; silo.height=10;
                }
                b.Bake(transform,"Farmland and mesas");
                _groves=new GameObject[3];
                for(int j=0;j<3;j++)
                {
                    var grove=new GameObject("Hedgerow");
                    grove.transform.SetParent(transform,false);
                    blocks.solids=grove;
                    for(int i=0;i<16;i++)
                    {
                        float x=-196+j*7+6*i, z=-38-j*24;
                        if (Mathf.Abs(x+z+210) > 6) blocks.Tree(x,z,.72f+.41f*Mathf.Abs(Mathf.Sin(i*6.7f)));
                    }
                    b.Bake(grove.transform,"Foliage");
                    _groves[j]=grove;
                }
                blocks.solids=null;
                for(int s=-1;s<=1;s+=2)
                    for(int i=-9;i<=9;i++)
                    {
                        blocks.Rock(i*28,s*266,19,15+8*Mathf.Cos(i*10));
                        blocks.Rock(s*266,i*28,19,18+6*Mathf.Sin(i*7));
                    }
                _link=FindFirstObjectByType<Vehicles.VehicleInteraction>();
                Life();
                ValleyToken.Place(transform);
            }
            else if(race) Track();
            else for(int i=-2;i<=2;i++) { blocks.Tower(i*23,64,15+3*Mathf.Abs(i)); blocks.Mill(i*29,-62); }
            b.Bake(transform,"Valley skyline");
        }

        private void Track()
        {
            int index=GameManager.Instance.SelectedTrackIndex;
            foreach(var track in FindObjectsByType<Racing.TrackDefinition>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                int count=track.transform.childCount;
                for(int n=0;n<count;n++)
                {
                    var seg=track.transform.GetChild(n);
                    if(!seg.name.StartsWith("RoadSeg_")) continue;
                    Surface(seg.GetComponent<Renderer>(),index==2?0xbf7843:0x3e424a);
                    float length=seg.localScale.z-11;
                    for(int i=-1;i<=1;i+=2)
                        for(float t=-length*.5f;t<length*.5f-1.25f;t+=2.5f)
                            b.Box(i*6.68f,.064f,t,.43f,.03f,2.5f,Mathf.FloorToInt(t/2.5f)%2==0?Orange:Cream);
                    b.Bake(track.transform,"Kerbs",seg.position).rotation=seg.rotation;
                }
            }
            for(int i=0;i<34;i++)
            {
                float t=i*.1848f;
                float x=126*Mathf.Cos(t),z=126*Mathf.Sin(t);
                if(index==1 && Mathf.Abs(z)<80) continue;
                if(index==2) blocks.Rock(x,z,11,13+i%5*4);
                else if(i%3==0) blocks.Tower(x,z,12+i%5*5);
                else blocks.Tree(x,z,1.6f);
            }
            if(index==1) return;
            for(int i=-2;i<=2;i++) { blocks.Tree(i*8,-8,1.2f); blocks.Lamp(i*8,8); }
        }

        private void Life()
        {
            // Earlier OpenWorld scenes place a stand and board inside the southbound
            // lane at (-4,-22). Re-space the whole row on the west side of the kerb.
            var range=FindObjectsByType<Combat.TargetDummy>(FindObjectsSortMode.None);
            System.Array.Sort(range,(a,b)=>a.transform.position.x.CompareTo(b.transform.position.x));
            for (int i=0;i<range.Length;i++)
                range[i].transform.position=new Vector3(-16+2*i,.05f,-22);
            Active=this;
            gameObject.AddComponent<ValleySky>();
            gameObject.AddComponent<Canal>();
            var signals=gameObject.AddComponent<PlazaSignals>();
            int[] palette={0xb85637,0x1a7772,0xc38929,0x785987,0x4476ac,0xaa4350,0x3278a4,0xf5c354,0x689948,0x9c5e38,0x20385c};
            for(int i=0;i<palette.Length;i++)
            {
                var walker=new GameObject("Visitor").transform;
                walker.SetParent(transform,false);
                if (i==10) walker.name="Patrol officer";
                var visitor=walker.gameObject.AddComponent<Visitor>();
                visitor.Begin(Traveller.Fit(walker,Ink(palette[i]),i%2==0?Cream:0xf9b348,1+i%3),i,signals);
                _walkers.Add(visitor);
            }
            Vector3 P(float x,float z)=>new Vector3(x,.06f,z);
            StreetCar.Spawn(transform,"veh_sedan",0x965141,P(3,110),
                new[]{P(3,209),P(-205,209),P(-205,-3),P(3,-3)},8).UseEveningBay(-162);
            StreetCar.Spawn(transform,"veh_mesa",0xe0dfcb,P(-3,170),
                new[]{P(-3,3),P(-209,3),P(-209,205),P(-3,205)},9);
            StreetCar.Spawn(transform,"veh_ranger",0x497e8a,P(102,3),
                new[]{P(-3,3),P(-3,-134),P(209,-134),P(209,3)},10);
            StreetCar.Spawn(transform,"veh_finch",0xe6a13d,P(-74,-3),
                new[]{P(205,-3),P(205,105.6f),P(-209,105.6f),P(-209,-3)},9).UseEveningBay(-126);
            StreetCar.Spawn(transform,"veh_envoy",0x4c6077,P(-3,-62),
                new[]{P(-3,-134),P(209,-134),P(209,110.3f),P(-3,110.3f)},11);
            StreetCar.Spawn(transform,"veh_finch",0x73569c,P(3,-104),
                new[]{P(3,110.3f),P(-205,110.3f),P(-205,-134),P(3,-134)},9);
            Patrol=gameObject.AddComponent<ValleyPatrol>();
            Patrol.Begin(_link);
        }

        private void Update()
        {
            if(_groves==null || Time.timeScale==0) return;

            var cam=UnityEngine.Camera.main;
            if(!cam) return;
            float density=GameManager.Instance.CurrentSave.settings.vegetationDensity;
            int groups=Mathf.Clamp(Mathf.RoundToInt(3*density),1,3);
            for(int i=0;i<3;i++)
                if(_groves[i].activeSelf!=(i<groups)) _groves[i].SetActive(i<groups);
            for(int i=0;i<_walkers.Count;i++)
            {
                var walker=_walkers[i];
                bool visible=(walker.transform.position-cam.transform.position).sqrMagnitude<70*70;
                if (walker.gameObject.activeSelf!=visible) walker.gameObject.SetActive(visible);
            }
        }

        private void FixedUpdate()
        {
            if (!_link) return;
            var driver=_link.CurrentVehicle;
            Rigidbody rb=driver ? driver.GetComponent<Rigidbody>() : null;
            foreach (var visitor in _walkers)
                if (visitor.isActiveAndEnabled) visitor.Walk(rb);


        }
    }
}
