using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class MissionBeacon : MonoBehaviour
    {
        public string missionId;
        public string label;
        public string categoryHint;

        private Transform _sign;
        private Transform _landing;
        private Transform _camera;
        private bool _animate;

        private void Start()
        {
            // Old generated scenes contain a cylinder. Keep its authored trigger bounds.
            if (TryGetComponent<Renderer>(out var placeholder)) placeholder.enabled=false;
            if (TryGetComponent<Collider>(out var zone)) zone.isTrigger=true;
            var def=MissionManager.Instance?.GetDefinition(missionId);
            var group=def?.category ?? MissionCategory.Exploration;
            int tint=group switch
            {
                MissionCategory.Racing => 0xffac39,
                MissionCategory.Combat => 0xff604a,
                MissionCategory.Exploration => 0x50e2ac,
                _ => 0x6bbcff
            };
            var p=transform.position;
            if (Mathf.Abs(p.z)<8.1f) p.z=12f;
            if (Mathf.Abs(p.x)<8.1f) p.x=12f;
            transform.position=p;
            var b=new Forms();
            for (int i=0;i<32;i++)
            {
                if (i%8==7) continue;
                Vector3 Edge(int k) => new Vector3(Mathf.Cos(k*Mathf.PI/16),0,Mathf.Sin(k*Mathf.PI/16));
                b.Tube(Edge(i)*1.12f,Edge(i+1)*1.12f,.048f,.048f,tint,5);
            }
            _landing=b.Bake(null,"Mission landing",new Vector3(p.x,.115f,p.z));
            _landing.SetParent(transform,true);
            Vector3[] frame={Vector3.up,Vector3.right,Vector3.down,Vector3.left,Vector3.up};
            for(int i=0;i<4;i++) b.Tube(frame[i]*.86f,frame[i+1]*.86f,.058f,.058f,tint,6);
            for(int j=-6;j<=6;j++)
                b.Box(0,j*.12f,0,1.57f-.235f*Mathf.Abs(j),.122f,.072f,0x112333);
            if (group==MissionCategory.Racing)
            {
                for(int i=-2;i<=2;i++) for(int j=-1;j<=1;j++)
                    b.Box(i*.144f,j*.144f,-.073f,.143f,.143f,.028f,(i+j)%2==0?tint:0x354556);
            }
            else if (group==MissionCategory.Combat)
            {
                for(int i=0;i<4;i++) b.Tube(frame[i]*.395f+Vector3.back*.07f,frame[i+1]*.395f+Vector3.back*.07f,.045f,.045f,tint);
                b.Box(0,0,-.08f,.16f,.16f,.04f,0xffffff);
            }
            else
            {
                for(int j=-1;j<=1;j+=2) for(int k=-1;k<=1;k+=2)
                    b.Tube(new Vector3(j*.32f,k*.161f-.1f,-.07f),new Vector3(0,k*.161f+.12f,-.07f),.067f,.067f,k==1?tint:0xffffff);
            }
            _sign=b.Bake(null,"Mission crest",p+Vector3.up*2.55f);
            _sign.SetParent(transform,true);
            _camera=UnityEngine.Camera.main?.transform;
            _animate=GameManager.Instance?.CurrentSave?.settings?.reducedMotion!=true;
        }

        private void LateUpdate()
        {
            if (!_camera || !_sign) return;
            Vector3 away=transform.position-_camera.position;
            bool show=away.sqrMagnitude<105*105 && MissionManager.Instance?.ActiveMission?.Status!=MissionStatus.Active;
            if (_sign.gameObject.activeSelf!=show)
            {
                _sign.gameObject.SetActive(show);
                _landing.gameObject.SetActive(show);
            }
            if (!show) return;
            away.y=0;
            float rise=_animate ? .116f*Mathf.Sin(Time.time*2) : 0;
            _sign.SetPositionAndRotation(transform.position+Vector3.up*(2.55f+rise),
                Quaternion.LookRotation(away.sqrMagnitude>.001f?away:Vector3.forward));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") && !(other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>()?.IsPlayerDriven ?? false)) return;
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || MissionManager.Instance == null) return;
            if (MissionManager.Instance.ActiveMission?.Status == MissionStatus.Active) return;
            gm.EnterChallenge(missionId);
        }
    }
}
