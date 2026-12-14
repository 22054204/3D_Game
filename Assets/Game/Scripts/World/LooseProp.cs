using UnityEngine;

namespace ProjectFreedom.World
{
    // Anchored street furniture releases on a substantial normal impact.
    public sealed class LooseProp : MonoBehaviour
    {
        private Rigidbody _body;

        public void Anchor()
        {
            var seat = gameObject.AddComponent<BoxCollider>();
            seat.size = new Vector3(4,1.15f,.77f);
            seat.center = new Vector3(0,.575f,.04f);
            _body = gameObject.AddComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.mass = 85;
            _body.angularDamping = 2f;
            _body.linearDamping = .85f;
        }

        internal void Impact(Collision impact)
        {
            if (!_body.isKinematic || impact.contactCount == 0) return;
            var normal = impact.GetContact(0).normal;
            float speed = Mathf.Abs(Vector3.Dot(impact.relativeVelocity, normal));
            if (speed < 12f) return;
            _body.isKinematic = false;
            _body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            _body.linearVelocity = -normal * Mathf.Min(8f, speed*.46f) + Vector3.up * 1.5f;
            _body.angularVelocity = Vector3.Cross(Vector3.up, -normal)*2f;
        }
    }
}
