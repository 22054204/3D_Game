using System.Collections;
using NUnit.Framework;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Player;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.TestTools;

namespace ProjectFreedom.Tests.PlayMode
{
    public class GameplayPlayModeTests
    {
        [UnityTest]
        public IEnumerator GameManager_InitializesCleanlyWithoutDuplicates()
        {
            yield return null;
            Assert.IsNotNull(GameManager.Instance);
            Assert.IsNotNull(GameManager.Instance.CurrentSave);

            var extra = new GameObject("ExtraGM").AddComponent<GameManager>();
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);
            Assert.IsTrue(extra == null);
        }

        [UnityTest]
        public IEnumerator Player_OutOfBoundsFallRecoversToSafeSpawn()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(5f, 1f, 5f);

            var playerGo = new GameObject("TestPlayer");
            playerGo.AddComponent<CharacterController>();
            var pc = playerGo.AddComponent<PlayerController>();
            pc.SetSafeSpawn(new Vector3(0f, 1.5f, 0f));

            yield return new WaitForSeconds(0.15f);
            pc.TeleportTo(new Vector3(0f, -50f, 0f));
            yield return null;
            yield return null;

            Assert.Greater(pc.transform.position.y, -5f);

            Object.Destroy(playerGo);
            Object.Destroy(floor);
        }

        [UnityTest]
        public IEnumerator Vehicle_SafeExitFindsClearSpotAndSwitchesInputMap()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(40f, 1f, 40f);

            var inputGo = new GameObject("InputMgr");
            var input = inputGo.AddComponent<InputManager>();

            var playerGo = new GameObject("Player");
            playerGo.AddComponent<CharacterController>();
            var pc = playerGo.AddComponent<PlayerController>();
            pc.SetSafeSpawn(new Vector3(2f, 1.2f, 0f));

            var vehGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehGo.transform.position = new Vector3(0f, 1.0f, 0f);
            var vc = vehGo.AddComponent<VehicleController>();

            var interGo = new GameObject("VehicleInteraction");
            var inter = interGo.AddComponent<VehicleInteraction>();

            yield return null;
            inter.EnterVehicle(vc);
            Assert.IsTrue(inter.IsInVehicle);
            Assert.AreEqual(InputActionMapMode.Vehicle, input.CurrentMap);

            inter.ExitVehicle();
            Assert.IsFalse(inter.IsInVehicle);
            Assert.AreEqual(InputActionMapMode.OnFoot, input.CurrentMap);
            Assert.IsTrue(pc.gameObject.activeSelf);

            Object.Destroy(interGo);
            Object.Destroy(vehGo);
            Object.Destroy(playerGo);
            Object.Destroy(inputGo);
            Object.Destroy(floor);
        }
    }
}
