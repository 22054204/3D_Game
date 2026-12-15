using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Player;
using ProjectFreedom.Vehicles;
using UnityEngine;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.World
{
    // Scene-local arcade rules. Only the fine goes into the existing career wallet.
    public sealed class ValleyPatrol : MonoBehaviour
    {
        public int Level { get; private set; }
        public bool Searching { get; private set; }
        public float Detain { get; private set; }
        public int LastFine { get; private set; }
        public string Notice { get; private set; }
        public float Remaining => Mathf.Max(0,_expiry-Time.time);
        private readonly StreetCar[] _units=new StreetCar[2];
        private VehicleInteraction _link;
        private Transform _walker;
        private float _expiry,_lastSeen,_noticeUntil,_grace,_sample;
        private Vector3 _destination,_previous;
        private bool _tracked;
        private int _lead;

        internal void Begin(VehicleInteraction link)
        {
            _link=link;
            _walker=FindFirstObjectByType<PlayerController>().transform;
            Vector3 P(float x,float z)=>new Vector3(x,.06f,z);
            _units[0]=StreetCar.Spawn(transform,"veh_bison",0x213753,P(54,-3),
                new[]{P(205,-3),P(205,105.5f),P(-3,105.5f),P(-3,-3)},8);
            _units[1]=StreetCar.Spawn(transform,"veh_ridge",0x26415d,P(-81,3),
                new[]{P(-209,3),P(-209,-134),P(3,-134),P(3,3)},9);
            foreach(var unit in _units) unit.MarkPatrol();
            var board=new Forms();
            board.Box(0,1.52f,0,4.6f,3.04f,3.2f,0x243b53);
            board.Box(0,1.71f,0,4.63f,1.05f,3.23f,0x76b8ce);
            board.Box(0,3.12f,0,5.4f,.24f,4.1f,0xe3ede9);
            board.Box(0,.52f,0,4.7f,.22f,3.25f,0xe6b845);
            board.Box(1.11f,1.23f,1.65f,1.13f,2.4f,.13f,0x172b44);
            board.Box(0,2.68f,1.65f,4.6f,.37f,.09f,0x315985);
            var station=board.Bake(transform,"Valley patrol post",P(-20,-19));
            var solid=station.gameObject.AddComponent<BoxCollider>();
            solid.size=new Vector3(4.7f,3.2f,3.4f);
            solid.center=Vector3.up*1.6f;
            var text=new GameObject("Station sign").AddComponent<TextMesh>();
            text.transform.SetParent(station,false);
            text.transform.localPosition=new Vector3(0,2.69f,1.72f);
            text.transform.localRotation=Quaternion.Euler(0,180,0);
            text.anchor=TextAnchor.MiddleCenter;
            text.fontSize=44;
            text.characterSize=.067f;
            text.text="VALLEY    /    PATROL";
        }

        private Transform Subject => _link.CurrentVehicle ? _link.CurrentVehicle.transform : _walker;

        internal void Report(int severity)
        {
            if (Time.time<_grace || severity<=0 || !_link || GameManager.Instance.State!=GameState.Playing) return;
            Vector3 p=Subject.position;
            if (Level==0)
            {
                _lead=(_units[0].transform.position-p).sqrMagnitude<(_units[1].transform.position-p).sqrMagnitude ? 0 : 1;
                _tracked=false;
                Detain=0;
                _previous=p;
            }
            Level=Mathf.Min(3,Level+severity);
            Searching=false;
            _destination=p;
            _lastSeen=Time.time;
            _expiry=Time.time+13+4*Level;
            _sample=0;
            Notice=null;
        }

        private void Finish(bool arrest)
        {
            var gm=GameManager.Instance;
            if (arrest)
            {
                var wallet=gm.CurrentSave.progression;
                LastFine=Mathf.Min(wallet.credits,Level*10);
                wallet.credits-=LastFine;
                gm.NotifyProgressionChanged();
                Notice=$"ARRESTED   /   {LastFine} CR fine   /   Released";
            }
            else Notice="ALL CLEAR   /   Search ended";
            foreach (var unit in _units) unit.StandDown();
            Level=0;
            Detain=0;
            Searching=false;
            _grace=Time.time+4;
            _noticeUntil=Time.time+4;
        }

        private void Update()
        {
            if (!_link || !GameManager.Instance || GameManager.Instance.State!=GameState.Playing || Time.timeScale==0) return;
            if (Notice!=null && Time.time>=_noticeUntil) Notice=null;
            if (Level==0 || Time.time<_sample) return;
            _sample=Time.time+.1f;
            var actor=Subject;
            Vector3 p=actor.position;
            bool slow=(p-_previous).sqrMagnitude<.045f;
            _previous=p;
            bool cornered=false,seen=false;
            for (int i=0;i<2;i++)
            {
                if (i!=_lead && Level<2) continue;
                var unit=_units[i];
                float range=(p-unit.transform.position).sqrMagnitude;
                if (range>65*65 || !unit.CanSee(actor)) continue;
                seen=true;
                cornered|=range<7*7;
            }
            if (seen)
            {
                _tracked=true;
                _destination=p;
                _lastSeen=Time.time;
                _expiry=Time.time+10+3*Level;
                Searching=false;
            }
            else if (Time.time-_lastSeen>(_tracked?1.8f:4)) Searching=true;
            if (!_tracked && !Searching) _destination=p;
            if (Time.time>=_expiry) { Finish(false); return; }
            Detain=cornered && slow ? Mathf.Min(1,Detain+.032f) : 0;
            if (Detain>=1) { Finish(true); return; }
            for (int i=0;i<2;i++)
                if (i==_lead || Level>1) _units[i].Dispatch(_destination,Level,Searching);
        }
    }
}
