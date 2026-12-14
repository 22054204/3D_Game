using UnityEngine;

namespace ProjectFreedom.World
{
    // Own exactly the transient mesh allocated by Forms.Bake.
    public sealed class PartMesh : MonoBehaviour
    {
        private void OnDestroy()
        {
            if (TryGetComponent<MeshFilter>(out var filter)) Destroy(filter.sharedMesh);
        }
    }
}
