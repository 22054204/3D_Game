using System.Collections.Generic;
using ProjectFreedom.Core;
using ProjectFreedom.Combat;
using ProjectFreedom.World;
using ProjectFreedom.Vehicles;
using ProjectFreedom.Domain;
using UnityEngine;

namespace ProjectFreedom.Missions
{
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        public List<MissionDefinition> Catalog { get; private set; }
        public MissionInstanceState ActiveMission { get; private set; }
        public const string DeliveryId = "mis_05_timed_delivery";
        public const string ParkingId = "mis_06_precision_park";
        public const string RampsId = "mis_07_stunt_ramps";
        public const string RelayId = "mis_14_combined_ops";
        public Transform Objective { get; private set; }
        public int TargetsRemaining => _drones.Count;
        private readonly List<TargetDummy> _drones = new List<TargetDummy>();
        private ObjectiveGate[] _gates;
        private ObjectiveGate _pickup;
        public bool IsDeliveryStop(ObjectiveGate gate) =>
            ActiveMission.CurrentCount == 0 ? gate == _pickup : gate != _pickup;
        private ObjectiveGate[] _relay;
        private TargetDummy[] _range;
        private CollectibleShard[] _shards;
        private float _nextGuideUpdate;
        private VehicleInteraction _interaction;
        public bool NeedsVehicle { get; private set; }

        public bool IsRelayGate(ObjectiveGate gate)
        {
            if (_relay == null || _relay.Length != 3) return false;
            return ActiveMission.CurrentCount switch
            {
                0 => gate == _relay[0],
                2 => gate == _relay[1],
                3 => gate == _relay[2],
                _ => false
            };
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Catalog = MissionCatalog.CreateDefaultMissions();
        }

        private void Start()
        {
            if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.PendingMissionId))
            {
                string id = GameManager.Instance.PendingMissionId;
                GameManager.Instance.PendingMissionId = string.Empty;
                StartMission(id);
            }
        }

        public MissionDefinition GetDefinition(string id)
        {
            for (int i = 0; i < Catalog.Count; i++)
            {
                if (Catalog[i].id == id) return Catalog[i];
            }
            return null;
        }

        public bool StartMission(string missionId)
        {
            var def = GetDefinition(missionId);
            if (def == null) return false;
            AbandonActiveMission();
            if (_gates == null)
            {
                _interaction = FindFirstObjectByType<VehicleInteraction>();
                _gates = FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None);
                var destination = System.Array.Find(_gates, gate => gate.targetMissionId == DeliveryId);
                if (destination != null)
                {
                    _pickup = Instantiate(destination, new Vector3(103f, 2f, 106f), Quaternion.identity, destination.transform.parent);
                    _pickup.name = "IndustrialCargoPickup";
                    System.Array.Resize(ref _gates, _gates.Length + 1);
                    _gates[_gates.Length - 1] = _pickup;
                }
                _range = FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);
                _shards = FindObjectsByType<CollectibleShard>(FindObjectsSortMode.None);
                _relay = System.Array.FindAll(_gates, gate => gate.targetMissionId == RelayId);
                // Generated gate suffixes encode the order of the three relay stops.
                System.Array.Sort(_relay, (a, b) => string.CompareOrdinal(a.name, b.name));
                if (_relay.Length == 3) _relay[1].transform.position = _relay[0].transform.position + Vector3.forward * 10f;
            }
            ActiveMission = new MissionInstanceState(def);
            ActiveMission.Start();
            return true;
        }

        private void SpawnRelayTargets()
        {
            var origin = _relay[0].transform.position;
            var board = _range[0].BoardMaterial;
            for (int i = 0; i < 4; i++)
            {
                var bot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bot.name = $"RelayDrone_{i}";
                bot.transform.position = origin + new Vector3((i - 1.5f) * 4f, i % 2 == 0 ? -0.3f : 1f, 8f);
                bot.transform.localScale = new Vector3(1.45f, 1.1f, 1.1f);
                bot.GetComponent<Renderer>().sharedMaterial = board;
                var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visor.transform.SetParent(bot.transform, false);
                visor.transform.localPosition = new Vector3(0f, 0f, -0.44f);
                visor.transform.localScale = new Vector3(0.63f, 0.23f, 0.16f);
                visor.GetComponent<Renderer>().sharedMaterial = _relay[0].GetComponent<Renderer>().sharedMaterial;
                var drone = bot.AddComponent<TargetDummy>();
                drone.SingleUse = true;
                drone.ConfigureMoving(true, 1.2f, 1.3f + i * 0.27f);
                drone.OnTargetHit += ClearRelayTarget;
                _drones.Add(drone);
            }
        }

        private void ClearRelayTarget(TargetDummy drone)
        {
            if (!_drones.Remove(drone)) return;
            drone.OnTargetHit -= ClearRelayTarget;
            drone.gameObject.SetActive(false);
            Destroy(drone.gameObject);
            Objective = null;
            _nextGuideUpdate = 0f;
            if (_drones.Count == 0) AdvanceActiveObjective();
            else GameManager.Instance?.GraphicsAndAudio.PlaySfx("checkpoint");
        }

        private void ClearObjectives()
        {
            foreach (var drone in _drones)
            {
                drone.OnTargetHit -= ClearRelayTarget;
                drone.gameObject.SetActive(false);
                Destroy(drone.gameObject);
            }
            _drones.Clear();
            Objective = null;
            _nextGuideUpdate = 0f;
        }

        private void RefreshGuide()
        {
            // Refresh at 5 Hz. Never scan the scene in the render loop.
            if (Time.time < _nextGuideUpdate) return;
            _nextGuideUpdate = Time.time + 0.2f;
            var cam = UnityEngine.Camera.main;
            if (cam == null) return;
            var origin = cam.transform.position;
            float nearest = float.MaxValue;
            Objective = null;
            void Consider(Transform candidate)
            {
                float distance = (candidate.position - origin).sqrMagnitude;
                if (distance >= nearest) return;
                nearest = distance;
                Objective = candidate;
            }
            var def = ActiveMission.Definition;
            NeedsVehicle = _interaction != null && !_interaction.IsInVehicle &&
                (def.category == MissionCategory.DrivingChallenge || def.id == "mis_01_drive_tutorial" ||
                 (def.id == RelayId && ActiveMission.CurrentCount == 0));
            if (NeedsVehicle)
            {
                var car = _interaction.FindNearestVehicle();
                if (car != null) Objective = car.transform;
            }
            else if (def.id == "mis_09_target_practice")
            {
                foreach (var dummy in _range) Consider(dummy.transform);
            }
            else if (ActiveMission.Definition.id == "mis_12_hidden_beacons")
            {
                foreach (var shard in _shards)
                    if (shard.GetComponent<Collider>().enabled) Consider(shard.transform);
            }
            else if (_drones.Count > 0)
            {
                foreach (var drone in _drones) Consider(drone.transform);
            }
            else
            {
                foreach (var gate in _gates)
                    if (gate.IsAvailable(ActiveMission)) Consider(gate.transform);
            }
        }

        public void AdvanceActiveObjective(int amount = 1)
        {
            if (ActiveMission == null || ActiveMission.Status != MissionStatus.Active) return;
            ActiveMission.AdvanceProgress(amount);
            Objective = null;
            _nextGuideUpdate = 0f;
            if (ActiveMission.Definition.id == RelayId && ActiveMission.CurrentCount == 1)
                SpawnRelayTargets();
            if (ActiveMission.Status == MissionStatus.Completed && GameManager.Instance != null)
            {
                ActiveMission.TryClaimReward(GameManager.Instance.CurrentSave.progression);
                GameManager.Instance.NotifyProgressionChanged();
                GameManager.Instance.GraphicsAndAudio.PlaySfx("victory");
            }
            else
            {
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("checkpoint");
            }
        }

        public void AbandonActiveMission()
        {
            ActiveMission?.Abandon();
            ClearObjectives();
        }

        public void RetryActiveMission()
        {
            if (ActiveMission != null)
            {
                // Each attempt owns its own timer, progress and consumed objectives.
                StartMission(ActiveMission.Definition.id);
            }
        }

        private void Update()
        {
            if (ActiveMission == null || ActiveMission.Status != MissionStatus.Active) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            ActiveMission.Tick(Time.deltaTime);
            if (ActiveMission.Status == MissionStatus.Failed) ClearObjectives();
            else RefreshGuide();
        }
    }
}
