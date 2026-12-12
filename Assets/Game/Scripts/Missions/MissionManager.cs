using System.Collections.Generic;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using UnityEngine;

namespace ProjectFreedom.Missions
{
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        public List<MissionDefinition> Catalog { get; private set; }
        public MissionInstanceState ActiveMission { get; private set; }
        public Vector3 ActiveObjectiveWorldPos { get; private set; }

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
            ActiveMission = new MissionInstanceState(def);
            ActiveMission.Start();
            return true;
        }

        public void SetObjectiveTarget(Vector3 worldPos)
        {
            ActiveObjectiveWorldPos = worldPos;
        }

        public void AdvanceActiveObjective(int amount = 1)
        {
            if (ActiveMission == null || ActiveMission.Status != MissionStatus.Active) return;
            ActiveMission.AdvanceProgress(amount);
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
        }
    }
}
