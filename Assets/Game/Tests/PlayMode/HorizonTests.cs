using System.Collections;
using NUnit.Framework;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Racing;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.TestTools;

namespace ProjectFreedom.Tests.PlayMode
{
    public class ContactCounter : MonoBehaviour
    {
        public int rivalContacts;
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.TryGetComponent<VehicleController>(out var v) && v.IsAiControlled)
                rivalContacts++;
        }
    }

    public class HorizonTests
    {
        [Test]
        public void ExistingMixKeepsGainsAndZeroSurvivesMigration()
        {
            var s = new GameSettingsData {schemaVersion=1,masterVolume=.3f,musicVolume=0,muted=true};
            s.Sanitize();
            Assert.AreEqual(.3f,s.masterVolume);
            Assert.Zero(s.musicVolume);
            Assert.True(s.muted);
            Assert.AreEqual(.5f,s.vehicleVolume);
            s.vehicleVolume=0;
            s.Sanitize();
            Assert.Zero(s.vehicleVolume);
        }

        [UnityTest]
        public IEnumerator StartupAndScore()
        {
            var gm = GameManager.Instance;
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Bootstrap");
            var deadline=Time.realtimeSinceStartup+15;
            int previous=0, changes=0;
            while (Time.realtimeSinceStartup<deadline)
            {
                yield return null;
                var intro=Object.FindFirstObjectByType<ProjectFreedom.UI.SunsetIntro>();
                if (!intro) continue;
                Assert.GreaterOrEqual(intro.Percent,previous);
                if (previous!=intro.Percent) changes++;
                previous=intro.Percent;
                if (previous==100) break;
            }
            Assert.AreEqual(100,previous);
            Assert.Greater(changes,1);
            Assert.NotNull(GameObject.Find("BtnSettings"));
            var mix=gm.GraphicsAndAudio;
            Assert.AreEqual("ElectricDreams",mix.MenuMusic.clip.name);
            Assert.AreEqual("TwilightEcho",mix.WorldMusic.clip.name);
            Assert.True(mix.MenuMusic.loop && mix.WorldMusic.loop);
            Assert.AreEqual(AudioClipLoadType.Streaming,mix.WorldMusic.clip.loadType);
            yield return new WaitForSecondsRealtime(.5f);
        }

        [UnityTest]
        public IEnumerator RivalsPassIdleStarter()
        {
            var gm = GameManager.Instance;
            gm.EnterRacing(RaceModeType.Circuit, 0, DifficultyLevel.Medium);
            yield return new WaitUntil(() => !gm.SceneLoader.IsLoading);
            yield return null;
            var race = Object.FindFirstObjectByType<RaceManager>();
            var car = race.PlayerVehicle;
            var counter = car.gameObject.AddComponent<ContactCounter>();
            yield return new WaitUntil(() => race.IsRaceRunning);
            var start = car.transform.position;
            float throttle = 0, displacement = 0;
            while (race.RaceElapsedSeconds < 6f)
            {
                throttle = Mathf.Max(throttle, car.ThrottleInput);
                displacement = Mathf.Max(displacement, Vector3.ProjectOnPlane(car.transform.position - start, Vector3.up).magnitude);
                yield return null;
            }
            Debug.Log($"[Grid] contacts={counter.rivalContacts} throttle={throttle} displacement={displacement:F2}m");
            Assert.Zero(throttle);
            Assert.Zero(counter.rivalContacts);
            Assert.Less(displacement, 0.4f);
        }
    }
}
