using System;
using ProjectFreedom.Domain;
using UnityEngine;

namespace ProjectFreedom.Racing
{
    [Serializable]
    public class TrackDefinition : MonoBehaviour
    {
        public string trackId = "track_city";
        public string trackName = "Metro District Circuit";
        public RaceModeType defaultMode = RaceModeType.Circuit;
        public int totalLaps = 2;
        public float goldTimeSeconds = 45f;
        public float silverTimeSeconds = 60f;
        public float bronzeTimeSeconds = 80f;
        public Transform[] gridSpawns;
        public CheckpointTrigger[] checkpoints;
        public Transform[] aiWaypoints;
    }
}
