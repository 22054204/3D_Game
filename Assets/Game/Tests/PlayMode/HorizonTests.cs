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
        public IEnumerator LicenseRunCreditsFourPhysicalGates()
        {
            var gm=GameManager.Instance;
            gm.EnterMainMenu();
            yield return new WaitUntil(()=>!gm.SceneLoader.IsLoading);
            yield return null;
            gm.EnterChallenge("mis_01_drive_tutorial");
            yield return new WaitUntil(()=>!gm.SceneLoader.IsLoading);
            yield return new WaitForSeconds(.55f);
            var car=Object.FindFirstObjectByType<VehicleInteraction>().FindNearestVehicle();
            var body=car.GetComponent<Rigidbody>();
            var mission=ProjectFreedom.Missions.MissionManager.Instance.ActiveMission;
            var contacts=new Collider[12];
            var run=gm.StartCoroutine(RuntimeSmokeAuditor.DriveTutorial(4));
            for(int i=0;i<19 && mission.Status==MissionStatus.Active;i++)
            {
                yield return new WaitForSeconds(1);
                string names="";
                int count=Physics.OverlapBoxNonAlloc(body.position+Vector3.up*.5f,new Vector3(1.1f,.65f,2.2f),contacts,body.rotation,~0,QueryTriggerInteraction.Ignore);
                for(int j=0;j<count;j++)
                {
                    var name=contacts[j].name;
                    if(!names.Contains(name)) names+=name+" ";
                }
                Debug.Log($"[License] t={i+1} gates={mission.CurrentCount} xyz={car.transform.position} v={car.CurrentSpeedKmh:F1} gas={car.ThrottleInput} ground={car.IsGrounded} contacts={names}");
            }
            yield return run;
            Assert.AreEqual(4,mission.CurrentCount);
            Assert.AreEqual(MissionStatus.Completed,mission.Status);
            CollectionAssert.Contains(gm.SaveService.LoadOrCreate().progression.completedMissions,mission.Definition.id);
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
