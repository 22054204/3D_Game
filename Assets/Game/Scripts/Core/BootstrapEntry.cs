using System.Collections;
using UnityEngine;

namespace ProjectFreedom.Core
{
    public class BootstrapEntry : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return null;
            if (GameManager.Instance != null)
            {
                ProjectFreedom.UI.SunsetIntro.Begin(GameManager.Instance);
            }
        }
    }
}
