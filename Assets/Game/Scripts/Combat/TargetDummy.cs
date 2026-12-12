using System;
using UnityEngine;

namespace ProjectFreedom.Combat
{
    public class TargetDummy : MonoBehaviour
    {
        [SerializeField] private bool isMoving = false;
        [SerializeField] private float moveAmplitude = 4.0f;
        [SerializeField] private float moveSpeed = 1.6f;
        [SerializeField] private Renderer targetRenderer;

        public event Action<TargetDummy> OnTargetHit;

        public bool SingleUse { get; set; }
        public Material BoardMaterial => targetRenderer.sharedMaterial;
        private Vector3 _origin;
        private float _phase;
        private float _cooldownTimer;

        private void Awake()
        {
            _origin = transform.position;
            if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f && targetRenderer != null)
                {
                    targetRenderer.material.color = new Color(0.95f, 0.35f, 0.18f);
                }
            }

            if (isMoving)
            {
                _phase += Time.deltaTime * moveSpeed;
                transform.position = _origin + transform.right * (Mathf.Sin(_phase) * moveAmplitude);
            }
        }

        public void RegisterHit(float damage)
        {
            if (_cooldownTimer > 0f) return;
            _cooldownTimer = 0.35f;
            if (SingleUse)
            {
                OnTargetHit?.Invoke(this);
                return;
            }
            if (targetRenderer != null)
            {
                targetRenderer.material.color = new Color(0.25f, 0.95f, 0.45f);
            }
            OnTargetHit?.Invoke(this);
            if (ProjectFreedom.Missions.MissionManager.Instance?.ActiveMission != null
                && ProjectFreedom.Missions.MissionManager.Instance.ActiveMission.Definition.id == "mis_09_target_practice")
            {
                ProjectFreedom.Missions.MissionManager.Instance.AdvanceActiveObjective(1);
            }
        }

        public void ConfigureMoving(bool move, float amplitude = 4f, float speed = 1.6f)
        {
            isMoving = move;
            moveAmplitude = amplitude;
            moveSpeed = speed;
        }
    }
}
