using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ProjectFreedom.Tests.PlayMode
{
    public class InteractionTests
    {
        private Mouse mouse;
        private Touchscreen screen;
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior background;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode editorBehavior;
#endif

        [Test]
        public void PlayerRequiresNativeInputSystem()
        {
#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
            Assert.Fail("Active Input Handling must be Input System Package (New). Virtual devices alone cannot prove native input is enabled.");
#endif
        }

        [UnitySetUp]
        public IEnumerator Boot()
        {
            // Batchmode has no focused Game view. Route the test devices to the player
            // loop for this test only. Keep production focus handling unchanged.
            background = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            editorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            mouse = InputSystem.AddDevice<Mouse>();
            screen = InputSystem.AddDevice<Touchscreen>();
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(GameManager.SceneBootstrap);
            yield return Arrive(GameManager.SceneMainMenu);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(mouse);
            InputSystem.RemoveDevice(screen);
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = background;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = editorBehavior;
#endif
            yield return null;
        }

        private static IEnumerator Arrive(string scene)
        {
            float deadline = Time.realtimeSinceStartup + 12f;
            while (SceneManager.GetActiveScene().name != scene || GameManager.Instance.SceneLoader.IsLoading)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, scene);
                yield return null;
            }
            yield return null;
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length);
            var module = EventSystem.current.currentInputModule as InputSystemUIInputModule;
            Assert.IsNotNull(module);
            Assert.IsTrue(module.point.action.enabled && module.leftClick.action.enabled);
        }

        [UnityTest]
        public IEnumerator City_CarContacts()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var rb=car.GetComponent<Rigidbody>();
            var shell=car.GetComponent<BoxCollider>();
            var parked=System.Array.Find(Object.FindObjectsByType<ProjectFreedom.Vehicles.VehicleController>(FindObjectsSortMode.None),
                c=>c!=car && !c.IsAiControlled).GetComponent<Rigidbody>();
            var moving=System.Array.Find(Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None),
                c=>c.name=="Commuter" && c.transform.forward.z>.9f && c.position.z>90);
            Assert.IsNotNull(moving);
            var camera=UnityEngine.Camera.main.transform;
            int previous=Time.captureFramerate;
            try
            {
                Time.captureFramerate=50;
                foreach(var other in new[]{moving,parked})
                {
                    var hull=other.GetComponent<BoxCollider>();
                    for(int type=0;type<3;type++)
                    {
                        var start=new Vector3(3,.05f,148);
                        var dir=type==1 ? Vector3.right : type==2 ? new Vector3(.22f,0,.9755f) : Vector3.forward;
                        float initial=other==moving ? 8 : 0;
                        var approach=type==1 ? new Vector3(-6,0,initial*.14f) :
                            type==2 ? new Vector3(-2.67f,0,-4.1f) : Vector3.back*7;
                        void Stage()
                        {
                            other.position=start;
                            other.rotation=Quaternion.identity;
                            if (!other.isKinematic)
                            {
                                other.angularVelocity=Vector3.zero;
                                other.linearVelocity=Vector3.forward*initial;
                            }
                            rb.position=start+approach;
                            rb.rotation=Quaternion.LookRotation(dir);
                            rb.angularVelocity=Vector3.zero;
                            rb.linearVelocity=Vector3.zero;
                        }
                        Stage();
                        yield return new WaitForSeconds(.48f);
                        Stage();
                        rb.linearVelocity=dir*23;
                        float depth=0,transfer=0,armDelta=0,arm=0,before=car.Condition;
                        int losses=0;
                        Assert.IsFalse(other.isKinematic);
                        for(int frame=0;frame<30;frame++)
                        {
                            float health=car.Condition;
                            yield return null;
                            if (health>car.Condition) losses++;
                            if (Physics.ComputePenetration(shell,rb.position,rb.rotation,hull,other.position,other.rotation,out _,out float overlap))
                                depth=Mathf.Max(depth,overlap);
                            transfer=Mathf.Max(transfer,type==0 ? other.linearVelocity.z-initial : other.linearVelocity.x);
                            float next=Vector3.Distance(camera.position,car.transform.position+Vector3.up*2);
                            if (arm>0) armDelta=Mathf.Max(armDelta,Mathf.Abs(next-arm));
                            arm=next;
                        }
                        Debug.Log($"[Contacts] moving={other==moving} angle={type} depth={depth:F3} transfer={transfer:F2} loss={before-car.Condition:F1} events={losses} camera={armDelta:F3}");
                        Assert.Less(depth,.29f);
                        Assert.Less(armDelta,.52f);
                        Assert.AreEqual(type==2 ? 0 : 1,losses);
                        if (type!=2) Assert.Greater(transfer,2.4f);
                    }
                    other.position=new Vector3(3,.1f,182);
                }
            }
            finally { Time.captureFramerate=previous; }
        }

        [UnityTest]
        public IEnumerator City_PileupKeysAndBeams()
        {
            var gm=GameManager.Instance;
            var prefs=gm.CurrentSave.settings;
            string keys=prefs.drivingKeys;
            bool left=prefs.leftHandedTouch,learned=prefs.learnedBasics;
            try
            {
                prefs.learnedBasics=false;
                prefs.leftHandedTouch=true;
                prefs.drivingKeys="IKJO";
                gm.EnterFreeRoam();
                yield return Arrive(GameManager.SceneOpenWorld);
                yield return EnableTouch();
                var text=GameObject.Find("DrivingLesson/Hint").GetComponent<Text>();
                StringAssert.Contains("right stick",text.text);
                var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
                var car=link.FindNearestVehicle();
                link.EnterVehicle(car);
                yield return new WaitForSeconds(.25f);
                StringAssert.Contains("double up",text.text);
                yield return Pause();
                yield return Press("ToggleTouch",true);
                yield return Press("Resume",true);
                yield return new WaitForSeconds(.15f);
                StringAssert.Contains("Hold I",text.text);
                yield return KeyPress(Key.L);
                Assert.IsTrue(car.LightsOn);
                var beams=car.transform.Find("Dipped beams");
                Assert.AreEqual(2,beams.childCount);
                var block=new MaterialPropertyBlock();
                beams.GetChild(0).GetComponent<Renderer>().GetPropertyBlock(block);
                Assert.Less(block.GetColor("_Tint").a,.2f);
                var body=car.GetComponent<Rigidbody>();
                GameObject Wall(int x)
                {
                    var obstacle=GameObject.CreatePrimitive(PrimitiveType.Cube);
                    obstacle.transform.position=new Vector3(x,1,80);
                    obstacle.transform.localScale=new Vector3(3,2,1);
                    return obstacle;
                }
                var a=Wall(-3);
                var b=Wall(3);
                foreach(var wall in new[]{a,a,b})
                {
                    float hp=car.Condition;
                    body.position=new Vector3(wall.transform.position.x,.05f,76.72f);
                    body.rotation=Quaternion.identity;
                    body.angularVelocity=Vector3.zero;
                    body.linearVelocity=Vector3.forward*18;
                    yield return new WaitForSeconds(.075f);
                    if (wall==a && hp<100) Assert.AreEqual(hp,car.Condition);
                    else Assert.Less(car.Condition,hp);
                    body.position=new Vector3(0,.05f,68);
                    body.linearVelocity=Vector3.zero;
                    yield return new WaitForSeconds(.04f);
                }
                StringAssert.Contains("Brake with K",text.text);
                yield return new WaitForSeconds(.45f);
                float last=car.Condition;
                body.position=new Vector3(3,.05f,76.72f);
                body.linearVelocity=Vector3.forward*18;
                yield return new WaitForSeconds(.15f);
                Assert.Less(car.Condition,last);
                link.ExitVehicle();
                Assert.IsFalse(car.LightsOn);
            }
            finally
            {
                prefs.drivingKeys=keys;
                prefs.leftHandedTouch=left;
                prefs.learnedBasics=learned;
                gm.SaveNow();
            }
        }

        [UnityTest]
        public IEnumerator City_PlazaCycle()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var signals=Object.FindFirstObjectByType<ProjectFreedom.World.PlazaSignals>();
            var walkers=Object.FindObjectsByType<ProjectFreedom.World.Visitor>(FindObjectsSortMode.None);
            var crossing=System.Array.Find(walkers,v=>v.Waiting);
            Assert.IsNotNull(crossing);
            Assert.IsTrue(System.Array.Exists(walkers,v=>v.Sitting));
            var traffic=Object.FindObjectsByType<ProjectFreedom.World.StreetCar>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(traffic.Length,6);
            var hatch=System.Array.Find(traffic,c=>c.Model=="veh_finch" && c.transform.position.x<-20);
            var north=System.Array.Find(traffic,c=>c.Model=="veh_sedan");
            int capture=Time.captureFramerate;
            bool stopped=false,passed=false,protectedWalk=false;
            try
            {
                Time.captureFramerate=30;
                Time.timeScale=3;
                while (signals.Clock<29)
                {
                    if (signals.Clock<9.9f && hatch.AtSignal && hatch.transform.position.x<-14 &&
                        hatch.GetComponent<Rigidbody>().linearVelocity.magnitude<1.6f) stopped=true;
                    if (signals.EastWest && hatch.transform.position.x>5) passed=true;
                    if (crossing.Crossing && Mathf.Abs(crossing.transform.position.x)<3)
                    {
                        Assert.IsTrue(signals.Walk);
                        protectedWalk=true;
                    }
                    yield return null;
                }
                Debug.Log($"[Plaza] stopped={stopped} passed={passed} crossing={protectedWalk} end={crossing.transform.position} turns={north.Turns} north={north.transform.position}");
                Assert.IsTrue(stopped && passed && protectedWalk);
                Assert.IsTrue(crossing.Waiting);
                Assert.Greater(crossing.transform.position.x,8);
                Assert.Greater(north.Turns,0);
                Assert.Less(north.transform.position.x,-42);
                Assert.AreEqual(209,north.transform.position.z,2f);
            }
            finally { Time.captureFramerate=capture; Time.timeScale=1; }
        }

        [UnityTest]
        public IEnumerator City_PedestrianContactAndRecovery()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var walker=System.Array.Find(Object.FindObjectsByType<ProjectFreedom.World.Visitor>(FindObjectsSortMode.None),
                v=>v.ResidentId==1);
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            body.position=walker.transform.position-Vector3.forward*3.1f;
            body.rotation=Quaternion.identity;
            body.linearVelocity=Vector3.forward*19;
            yield return new WaitForSeconds(.3f);
            Assert.IsTrue(walker.Down);
            body.position=new Vector3(3,.1f,47);
            body.linearVelocity=Vector3.zero;
            yield return new WaitForSeconds(5.5f);
            Assert.IsFalse(walker.Down);
            Assert.IsFalse(walker.GetComponent<Collider>().isTrigger);
        }

        [UnityTest]
        public IEnumerator City_PursuitAndArrest()
        {
            var gm=GameManager.Instance;
            gm.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var police=Object.FindFirstObjectByType<ProjectFreedom.World.ValleyPatrol>();
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            var wallet=gm.CurrentSave.progression;
            int previous=wallet.credits;
            var units=System.Array.FindAll(Object.FindObjectsByType<ProjectFreedom.World.StreetCar>(FindObjectsSortMode.None),
                c=>c.name=="Valley Patrol");
            Assert.AreEqual(2,units.Length);
            int capture=Time.captureFramerate;
            try
            {
                wallet.credits=13;
                body.position=new Vector3(8.6f,.06f,31);
                body.rotation=Quaternion.identity;
                body.linearVelocity=Vector3.forward*26;
                yield return new WaitForSeconds(.46f);
                Assert.AreEqual(1,police.Level);
                StringAssert.Contains("WANTED",GameObject.Find("PatrolStatus").GetComponent<Text>().text);
                Assert.AreEqual(1,System.Array.FindAll(units,c=>c.Dispatched && c.SirenActive).Length);
                body.position=new Vector3(11,.06f,43);
                body.rotation=Quaternion.identity;
                body.angularVelocity=Vector3.zero;
                body.linearVelocity=Vector3.forward*23;
                yield return new WaitForSeconds(.5f);
                Assert.AreEqual(2,police.Level);
                Assert.IsTrue(System.Array.TrueForAll(units,c=>c.Dispatched));
                body.position=new Vector3(83,.06f,-3);
                body.linearVelocity=body.angularVelocity=Vector3.zero;
                var lead=System.Array.Find(units,c=>c.transform.position.x>0);
                Assert.IsNotNull(lead);
                float start=Vector3.Distance(lead.transform.position,body.position);
                Time.captureFramerate=30;
                Time.timeScale=2;
                float deadline=Time.time+13;
                float nearest=start;
                while (Time.time<deadline && police.Level>0)
                {
                    nearest=Mathf.Min(nearest,Vector3.Distance(lead.transform.position,body.position));
                    yield return null;
                }
                Debug.Log($"[Patrol] start={start:F2} nearest={nearest:F2} result={police.Notice} fine={police.LastFine} unit={lead.transform.position}");
                Assert.Less(nearest,7);
                Assert.AreEqual(0,police.Level);
                Assert.AreEqual(13,police.LastFine);
                Assert.AreEqual(0,gm.SaveService.LoadOrCreate().progression.credits);
                Assert.IsTrue(System.Array.TrueForAll(units,c=>!c.Dispatched && !c.SirenActive));
                yield return new WaitForSeconds(.65f);
                Assert.AreEqual(0,wallet.credits);
            }
            finally
            {
                Time.timeScale=1;
                Time.captureFramerate=capture;
                wallet.credits=previous;
                gm.SaveNow();
            }
        }

        [UnityTest]
        public IEnumerator City_SearchAndEscape()
        {
            var gm=GameManager.Instance;
            gm.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var police=Object.FindFirstObjectByType<ProjectFreedom.World.ValleyPatrol>();
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            int credits=gm.CurrentSave.progression.credits;
            var walker=System.Array.Find(Object.FindObjectsByType<ProjectFreedom.World.Visitor>(FindObjectsSortMode.None),
                v=>v.ResidentId==1);
            body.position=walker.transform.position-Vector3.forward*3.1f;
            body.rotation=Quaternion.identity;
            body.linearVelocity=Vector3.forward*19;
            yield return new WaitForSeconds(.42f);
            Assert.AreEqual(2,police.Level);
            body.position=new Vector3(8.6f,.06f,31);
            body.rotation=Quaternion.identity;
            body.angularVelocity=Vector3.zero;
            body.linearVelocity=Vector3.forward*27;
            yield return new WaitForSeconds(.5f);
            Assert.AreEqual(3,police.Level);
            body.position=new Vector3(-186,.06f,-132);
            body.linearVelocity=body.angularVelocity=Vector3.zero;
            int capture=Time.captureFramerate;
            try
            {
                Time.captureFramerate=30;
                Time.timeScale=3;
                yield return new WaitForSeconds(5);
                Assert.IsTrue(police.Searching);
                float remaining=police.Remaining;
                gm.PauseGame();
                yield return null;
                Assert.AreEqual(remaining,police.Remaining,.05f);
                gm.ResumeGame();
                Time.timeScale=3;
                yield return new WaitForSeconds(remaining+.4f);
                Assert.AreEqual(0,police.Level);
                Assert.IsFalse(police.Searching);
                StringAssert.Contains("ALL CLEAR",police.Notice);
                Assert.AreEqual(credits,gm.CurrentSave.progression.credits);
            }
            finally { Time.captureFramerate=capture; Time.timeScale=1; }
        }

        [UnityTest]
        public IEnumerator City_ClimateAndCanal()
        {
            var gm=GameManager.Instance;
            var prefs=gm.CurrentSave.settings;
            int hour=prefs.cityTime,weather=prefs.cityWeather;
            try
            {
                prefs.cityTime=prefs.cityWeather=0;
                yield return Press("BtnSettings");
                yield return Press("Controls");
                yield return Press("CityTime");
                yield return Press("CityWeather");
                var saved=gm.SaveService.LoadOrCreate().settings;
                Assert.AreEqual(1,saved.cityTime);
                Assert.AreEqual(1,saved.cityWeather);
                gm.EnterFreeRoam();
                yield return Arrive(GameManager.SceneOpenWorld);
                var sky=ProjectFreedom.World.ValleySky.Current;
                var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
                var car=link.FindNearestVehicle();
                link.EnterVehicle(car);
                var body=car.GetComponent<Rigidbody>();
                yield return new WaitForSeconds(.65f);
                Assert.IsFalse(sky.Lamps || car.LightsOn);
                Assert.AreEqual(12,sky.Hour);
                prefs.cityWeather=2;
                prefs.cityTime=3;
                yield return new WaitForSeconds(3.1f);
                Assert.Greater(sky.Night,.9f);
                Assert.Greater(sky.Wet,.91f);
                Assert.IsTrue(sky.Lamps && car.LightsOn);
                var rain=GameObject.Find("Local rain").GetComponent<ParticleSystem>();
                Assert.Greater(rain.particleCount,0);
                Assert.LessOrEqual(rain.particleCount,rain.main.maxParticles);
                yield return KeyPress(Key.L);
                Assert.IsFalse(car.LightsOn);
                prefs.cityWeather=3;
                yield return new WaitForSeconds(3.1f);
                Assert.IsFalse(sky.Raining);
                Assert.Less(RenderSettings.fogEndDistance,90);
                foreach(int z in new[]{0,108})
                {
                    body.position=new Vector3(-215,.07f,z);
                    body.rotation=Quaternion.LookRotation(Vector3.left);
                    body.angularVelocity=Vector3.zero;
                    body.linearVelocity=Vector3.left*16;
                    yield return new WaitForSeconds(1.82f);
                    Assert.Less(body.position.x,-237);
                    Assert.IsFalse(car.Wading);
                }
                var sheet=GameObject.Find("West channel").GetComponent<Renderer>();
                Assert.IsTrue(sheet.sharedMaterial.shader.isSupported);
                body.position=new Vector3(-228,.07f,51);
                body.rotation=Quaternion.LookRotation(Vector3.forward);
                body.angularVelocity=Vector3.zero;
                body.linearVelocity=Vector3.forward*16;
                yield return new WaitForSeconds(.65f);
                Assert.IsTrue(car.Wading);
                Assert.Less(body.linearVelocity.magnitude,8);
                gm.EnterMainMenu();
                yield return Arrive(GameManager.SceneMainMenu);
                Assert.IsNull(ProjectFreedom.World.ValleySky.Current);
                Assert.AreEqual(Vector4.zero,Shader.GetGlobalVector("_ValleyTime"));
            }
            finally
            {
                prefs.cityTime=hour;
                prefs.cityWeather=weather;
                gm.SaveNow();
            }
        }

        [UnityTest]
        public IEnumerator City_PileupLimits()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            var panels=System.Array.FindAll(Object.FindObjectsByType<ProjectFreedom.World.LooseProp>(FindObjectsSortMode.None),
                p=>p.name=="Fence panel");
            System.Array.Sort(panels,(a,b)=>a.transform.position.x.CompareTo(b.transform.position.x));
            Assert.AreEqual(12,panels.Length);
            var particles=Object.FindFirstObjectByType<ProjectFreedom.World.RoadEffects>().GetComponentsInChildren<ParticleSystem>();
            Assert.AreEqual(2,particles.Length);
            int capture=Time.captureFramerate;
            int peak=0;
            try
            {
                Time.captureFramerate=30;
                foreach(var panel in panels)
                {
                    body.position=panel.transform.position+new Vector3(0,.06f,-3.6f);
                    body.angularVelocity=Vector3.zero;
                    body.rotation=Quaternion.identity;
                    body.linearVelocity=Vector3.forward*28;
                    yield return new WaitForSeconds(.19f);
                    Assert.IsTrue(panel.Broken);
                    int fallen=System.Array.FindAll(panels,p=>p && p.Broken).Length;
                    Assert.LessOrEqual(fallen,8);
                    peak=Mathf.Max(peak,fallen);
                    foreach(var ps in particles) Assert.LessOrEqual(ps.particleCount,ps.main.maxParticles);
                }
                Assert.AreEqual(8,peak);
                Assert.IsTrue(car.Disabled);
                Debug.Log($"[Debris] released={panels.Length} peak={peak} buffers={particles.Length}");
            }
            finally { Time.captureFramerate=capture; }
        }

        [UnityTest]
        public IEnumerator City_Endurance()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var fleet=Object.FindObjectsByType<ProjectFreedom.World.StreetCar>(FindObjectsSortMode.None);
            Assert.AreEqual(8,fleet.Length);
            foreach(var fixture in Object.FindObjectsByType<ProjectFreedom.Combat.TargetDummy>(FindObjectsSortMode.None))
                foreach(var c in fixture.GetComponentsInChildren<Collider>())
                    Assert.Less(c.bounds.max.x,-7f,"Fixture protrudes into southbound road");
            var prefs=GameManager.Instance.CurrentSave.settings;
            int originalTime=prefs.cityTime;
            prefs.cityTime=1;
            var last=new Vector3[fleet.Length];
            var held=new float[fleet.Length];
            var longest=new float[fleet.Length];
            var distance=new float[fleet.Length];
            int capture=Time.captureFramerate;
            try
            {
                Time.captureFramerate=30;
                Time.timeScale=5;
                float start=Time.time,next=0;
                for(int i=0;i<fleet.Length;i++) last[i]=fleet[i].transform.position;
                while (Time.time-start<185)
                {
                    if (Time.time>=next)
                    {
                        next=Time.time+.45f;
                        for(int i=0;i<fleet.Length;i++)
                        {
                            var car=fleet[i];
                            var position=car.transform.position;
                            float travel=Vector3.Distance(last[i],position);
                            distance[i]+=travel;
                            last[i]=position;
                            if (travel>.5f || car.AtSignal) held[i]=0;
                            else held[i]+=.5f;
                            longest[i]=Mathf.Max(longest[i],held[i]);
                        }
                    }
                    yield return null;
                }
                for(int i=0;i<fleet.Length;i++)
                    Debug.Log($"[Route] {fleet[i].Model} turns={fleet[i].Turns} metres={distance[i]:F0} hold={longest[i]:F1} end={fleet[i].transform.position}");
                for(int i=0;i<fleet.Length;i++)
                {
                    Assert.GreaterOrEqual(fleet[i].Turns,4,fleet[i].Model+" loop");
                    Assert.Greater(distance[i],650,fleet[i].Model+" moved");
                    Assert.Less(longest[i],32,fleet[i].Model+" blocked");
                }
            }
            finally { prefs.cityTime=originalTime; Time.captureFramerate=capture; Time.timeScale=1; }
        }

        [UnityTest]
        public IEnumerator City_NightParkingAndMorningMerge()
        {
            var gm=GameManager.Instance;
            var prefs=gm.CurrentSave.settings;
            int capture=Time.captureFramerate,originalTime=prefs.cityTime,weather=prefs.cityWeather;
            try
            {
                prefs.cityTime=3;
                prefs.cityWeather=1;
                gm.EnterFreeRoam();
                yield return Arrive(GameManager.SceneOpenWorld);
                Time.captureFramerate=30;
                Time.timeScale=5;
                var fleet=Object.FindObjectsByType<ProjectFreedom.World.StreetCar>(FindObjectsSortMode.None);
                int parked=0;
                float deadline=Time.time+193;
                var last=System.Array.ConvertAll(fleet,c=>c.transform.position);
                while(Time.time<deadline && parked<2)
                {
                    yield return null;
                    parked=0;
                    for(int i=0;i<fleet.Length;i++)
                    {
                        var car=fleet[i];
                        if (car.Parked) parked++;
                        Assert.Less(Vector3.Distance(last[i],car.transform.position),5,car.Model+" jumped");
                        last[i]=car.transform.position;
                    }
                }
                foreach(var c in fleet) Debug.Log($"[Parking] {c.Model} parked={c.Parked} at={c.transform.position} turns={c.Turns}");
                Assert.AreEqual(2,parked);
                var pair=System.Array.FindAll(fleet,c=>c.Parked);
                yield return new WaitForSeconds(2);
                foreach(var c in pair)
                {
                    Assert.AreEqual(-9.4f,c.transform.position.z,1);
                    Assert.Less(c.GetComponent<Rigidbody>().linearVelocity.magnitude,.4f);
                }
                var queued=pair[0];
                var wait=GameObject.CreatePrimitive(PrimitiveType.Cube);
                wait.transform.position=new Vector3(queued.transform.position.x+5,.85f,-3);
                prefs.cityTime=1;
                yield return new WaitForSeconds(1.3f);
                Assert.IsTrue(queued.Parked);
                Object.Destroy(wait);
                yield return new WaitForSeconds(12);
                foreach(var c in pair)
                {
                    Assert.IsFalse(c.Parked);
                    Assert.AreEqual(-3,c.transform.position.z,1.35f);
                }
                Assert.AreEqual(8,Object.FindObjectsByType<ProjectFreedom.World.StreetCar>(FindObjectsSortMode.None).Length);
            }
            finally
            {
                prefs.cityTime=originalTime;
                prefs.cityWeather=weather;
                Time.captureFramerate=capture;
                Time.timeScale=1;
            }
        }

        [UnityTest]
        public IEnumerator Valley_HeldAccelerationKeepsChaseDistance()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link = Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car = link.FindNearestVehicle();
            link.EnterVehicle(car);
            var camera = UnityEngine.Camera.main.transform;
            float peak = 0, previous = 0, speed = 0;
            int frames = 0;
            int original = Time.captureFramerate;
            try
            {
                Time.captureFramerate = 30;
                yield return new WaitForSeconds(.55f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                while (car.transform.position.z < 88 && frames++ < 175)
                {
                    yield return null;
                    float arm = Vector3.Distance(camera.position, car.transform.position + Vector3.up * 2f);
                    if (previous > 0) peak = Mathf.Max(peak, Mathf.Abs(arm - previous));
                    previous = arm;
                    speed = Mathf.Max(speed, car.CurrentSpeedKmh);
                }
            }
            finally
            {
                Time.captureFramerate = original;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            }
            Debug.Log($"[Chase] frames={frames} speed={speed:F1} peak change={peak:F3} m");
            Assert.Greater(speed, 65f);
            Assert.Less(peak, .12f);
        }

        [UnityTest]
        public IEnumerator Valley_CrestsImpactsAndRepair()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var beacons=Object.FindObjectsByType<ProjectFreedom.World.MissionBeacon>(FindObjectsSortMode.None);
            Assert.AreEqual(14,beacons.Length);
            foreach (var zone in beacons)
            {
                Assert.IsFalse(zone.GetComponent<Renderer>().enabled);
                Assert.IsTrue(zone.GetComponent<Collider>().isTrigger);
                Assert.AreEqual(1,zone.GetComponentsInChildren<Collider>(true).Length);
                Assert.IsNotNull(zone.transform.Find("Mission crest"));
                Assert.IsNotNull(zone.transform.Find("Mission landing"));
                Assert.Greater(Mathf.Min(Mathf.Abs(zone.transform.position.x),Mathf.Abs(zone.transform.position.z)),8);
            }
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            var props=Object.FindObjectsByType<ProjectFreedom.World.LooseProp>(FindObjectsSortMode.None);
            var lamp=System.Array.Find(props,p=>Vector3.Distance(p.transform.position,new Vector3(8.6f,0,36))<.1f);
            var tree=System.Array.Find(props,p=>Vector3.Distance(p.transform.position,new Vector3(15,0,44))<.1f);
            void Hit(float x,float z,float speed)
            {
                body.position=new Vector3(x,.07f,z-5);
                body.rotation=Quaternion.identity;
                body.angularVelocity=Vector3.zero;
                body.linearVelocity=Vector3.forward*speed;
            }
            yield return new WaitForSeconds(.6f);
            Assert.IsTrue(lamp.Lit);
            Hit(8.6f,36,7);
            yield return new WaitForSeconds(.7f);
            Assert.IsTrue(lamp.Lit);
            Assert.AreEqual(100,car.Condition);
            Hit(8.6f,36,27);
            yield return new WaitForSeconds(.5f);
            Assert.IsTrue(lamp.Broken);
            Assert.IsFalse(lamp.Lit);
            Assert.Less(car.Condition,100);
            Hit(15,44,34);
            yield return new WaitForSeconds(.5f);
            Assert.IsTrue(tree.Broken);
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position=new Vector3(0,1,67);
            wall.transform.localScale=new Vector3(6,2,1);
            for(int i=0;i<4 && !car.Disabled;i++)
            {
                Hit(0,67,38);
                yield return new WaitForSeconds(.45f);
            }
            Assert.IsTrue(car.Disabled);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.L));
            yield return new WaitForSeconds(.35f);
            Assert.AreEqual(0,car.ThrottleInput);
            Assert.IsTrue(car.LightsOn);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));
            yield return new WaitForSeconds(.7f);
            Assert.Greater(car.RepairProgress,0);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return new WaitForSeconds(.2f);
            Assert.IsTrue(car.Disabled);
            Assert.AreEqual(0,car.RepairProgress);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));
            yield return new WaitForSeconds(2.85f);
            Assert.AreEqual(100,car.Condition);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
        }

        [UnityTest]
        public IEnumerator Valley_StreetsAndPhysicalProps()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link = Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car = link.FindNearestVehicle();
            var body = car.GetComponent<Rigidbody>();
            var bench = System.Array.Find(Object.FindObjectsByType<ProjectFreedom.World.LooseProp>(FindObjectsSortMode.None),
                prop => prop.name=="Plaza bench" && prop.transform.position.x > 0).GetComponent<Rigidbody>();
            var start = bench.position;
            Assert.IsTrue(bench.isKinematic);
            foreach (int x in new[]{ -207,207 })
                Assert.IsFalse(Physics.CheckBox(new Vector3(x,1,2),new Vector3(4,.8f,205),Quaternion.identity,~0,QueryTriggerInteraction.Ignore), "Outer avenue " + x);
            foreach (int z in new[]{ -203,-132,108,207 })
                foreach (var hit in Physics.OverlapBox(new Vector3(0,1,z),new Vector3(207,.8f,3.5f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
                    Assert.IsNotNull(hit.attachedRigidbody, $"Connector {z} blocked by {hit.name} at {hit.bounds.center}");
            void Drive(float x, float z, float speed)
            {
                body.position = new Vector3(x,.04f,z);
                body.rotation = Quaternion.identity;
                body.angularVelocity = Vector3.zero;
                body.linearVelocity = Vector3.forward * speed;
            }
            foreach (var obstacle in new[]{new Vector2(15,44),new Vector2(8.6f,36),new Vector2(17,21)})
            {
                Drive(obstacle.x,obstacle.y-6,10);
                yield return new WaitForSeconds(.67f);
                Debug.Log($"[Street] {obstacle} gap={obstacle.y-body.position.z:F2} speed={body.linearVelocity.magnitude:F2}");
                Assert.Less(body.position.z,obstacle.y-1.9f);
                Assert.Less(body.linearVelocity.magnitude,2f);
            }
            Assert.IsTrue(bench.isKinematic);
            Drive(17,13,25);
            yield return new WaitForSeconds(.6f);
            Assert.IsFalse(bench.isKinematic);
            Assert.Greater((bench.position-start).magnitude,.45f);
            Assert.IsTrue(GameObject.Find("Commuter").GetComponent<Collider>().enabled);
        }

        [UnityTest]
        public IEnumerator Valley_PedestrianYieldsAndReturns()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link = Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car = link.FindNearestVehicle();
            var walker = System.Array.Find(Object.FindObjectsByType<ProjectFreedom.World.Visitor>(FindObjectsSortMode.None),
                v => v.ResidentId==1);
            link.EnterVehicle(car);
            var body = car.GetComponent<Rigidbody>();
            body.position = new Vector3(10,.04f,walker.transform.position.z-9);
            body.linearVelocity = Vector3.forward * 11;
            yield return new WaitForSeconds(.65f);
            Assert.IsTrue(walker.Yielding);
            Assert.Greater(Mathf.Abs(walker.transform.position.x-10),1.5f);
            body.position = new Vector3(4,.04f,35);
            body.linearVelocity = Vector3.zero;
            yield return new WaitForSeconds(2.1f);
            Assert.IsFalse(walker.Yielding);
            Assert.AreEqual(10,walker.transform.position.x,.1f);
        }

        [UnityTest]
        public IEnumerator Garage_FleetPurchaseAndDelivery()
        {
            var gm = GameManager.Instance;
            var save = gm.CurrentSave;
            save.progression.credits = 300;
            save.selectedVehicleId = "veh_sedan";
            save.progression.unlockedVehicles.Remove("veh_zenith");
            yield return Press("BtnGarage",true);
            yield return Arrive(GameManager.SceneGarage);
            var preview = Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleController>();
            var buy = GameObject.Find("BuyOrSelectVeh").GetComponent<Button>();
            foreach (var model in GameCatalog.GetVehicles())
            {
                Assert.AreEqual(model.id,preview.VehicleId);
                Assert.AreEqual(4,System.Array.FindAll(preview.GetComponentsInChildren<Renderer>(),r=>r.name=="Alloy").Length);
                Assert.AreEqual(model.HalfLength*2,preview.GetComponent<BoxCollider>().size.z,.01f);
                yield return Press("NextVeh",true);
            }
            yield return Press("PrevVeh",true);
            Assert.IsFalse(buy.interactable);
            Assert.AreEqual(300,save.progression.credits);
            StringAssert.Contains("2450",GameObject.Find("WalletHint").GetComponent<Text>().text);
            save.progression.credits = 2970;
            yield return Press("NextType",true);
            Assert.AreEqual("veh_sedan",preview.VehicleId);
            yield return Press("PrevVeh",true);
            yield return Press("BuyOrSelectVeh",true);
            Assert.IsFalse(buy.interactable);
            Assert.AreEqual(220,gm.SaveService.LoadOrCreate().progression.credits);
            yield return Press("UpgradeVeh",true);
            Assert.AreEqual(20,gm.SaveService.LoadOrCreate().progression.credits);
            save.progression.unlockedColors.Remove("col_amber");
            for (int i=0;i<8 && save.selectedVehicleColorId!="col_lime";i++) yield return Press("CycleColor",true);
            yield return Press("CycleColor",true);
            Assert.AreEqual("col_lime",save.selectedVehicleColorId);
            Assert.AreEqual(20,save.progression.credits);
            StringAssert.Contains("Need 80",GameObject.Find("WalletHint").GetComponent<Text>().text);
            yield return Press("ToFreeRoam",true);
            yield return Arrive(GameManager.SceneOpenWorld);
            var car = Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>().FindNearestVehicle();
            Assert.AreEqual("veh_zenith",car.VehicleId);
            Assert.Greater(car.Spec.maxSpeedKmh,214);
            Assert.AreEqual(car.VehicleId,gm.SaveService.LoadOrCreate().selectedVehicleId);
            // Leave a default selection for subsequent tests using this disposable save.
            save.selectedVehicleId = "veh_sedan";
            gm.SaveNow();
        }

        [UnityTest]
        public IEnumerator Valley_TokensPersistOnceForFootAndCar()
        {
            var gm=GameManager.Instance;
            var progress=gm.CurrentSave.progression;
            progress.claimedRewardEvents.RemoveAll(key=>key.StartsWith("valley_token_"));
            int start=progress.credits;
            gm.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.AreEqual(12,Object.FindObjectsByType<ProjectFreedom.World.ValleyToken>(FindObjectsSortMode.None).Length);
            var walker=Object.FindFirstObjectByType<ProjectFreedom.Player.PlayerController>();
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            walker.TeleportTo(GameObject.Find("valley_token_city").transform.position);
            yield return new WaitForSeconds(.3f);
            Assert.AreEqual(start+75,progress.credits);
            link.EnterVehicle(car);
            car.GetComponent<Rigidbody>().position=GameObject.Find("valley_token_north").transform.position;
            yield return new WaitForSeconds(.3f);
            Assert.AreEqual(start+175,gm.SaveService.LoadOrCreate().progression.credits);
            gm.EnterMainMenu();
            yield return Arrive(GameManager.SceneMainMenu);
            gm.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.IsNull(GameObject.Find("valley_token_city"));
            Assert.IsNull(GameObject.Find("valley_token_north"));
            Assert.AreEqual(start+175,gm.CurrentSave.progression.credits);
        }

        [UnityTest]
        public IEnumerator MixersDragSaveAndRestore()
        {
            var gm = GameManager.Instance;
            var s = gm.CurrentSave.settings;
            yield return Press("BtnSettings");
            yield return Press("Mixer",true);
            yield return Press("DefaultAudio");
            Assert.AreEqual(1,s.masterVolume);
            foreach (string key in new[]{"Master","Music","Effects","Vehicle","Environment","Combat"}) Hit("Gain"+key);
            var pos = Hit("GainMusic");
            Finger(9,pos,TouchPhase.Began);
            yield return null;
            yield return null;
            Finger(9,pos+Vector2.right*100,TouchPhase.Moved);
            yield return null;
            yield return null;
            Finger(9,pos+Vector2.right*100,TouchPhase.Ended);
            yield return new WaitForSecondsRealtime(.45f);
            Assert.Greater(s.musicVolume,.54f);
            Assert.AreEqual(s.musicVolume,gm.SaveService.LoadOrCreate().settings.musicVolume,.001f);
            Assert.AreEqual(.25f,gm.GraphicsAndAudio.VehicleGain);
            yield return Press("Silence");
            Assert.AreEqual(0,AudioListener.volume);
            yield return Press("DefaultAudio",true);
            Assert.AreEqual(1,AudioListener.volume);
            Assert.AreEqual(.5f,s.musicVolume);
        }

        private static Vector2 Hit(string name)
        {
            Canvas.ForceUpdateCanvases();
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, name);
            var rt = go.GetComponent<RectTransform>();
            var pos = RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
            Assert.IsTrue(new Rect(0, 0, Screen.width, Screen.height).Contains(pos), $"{name} off screen at {pos}");
            var hits = new List<RaycastResult>();
            var es = EventSystem.current;
            es.RaycastAll(new PointerEventData(es) { position = pos }, hits);
            Assert.IsNotEmpty(hits, name);
            Assert.AreSame(go, ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject),
                $"{name} blocked by {hits[0].gameObject.name} at {pos}");
            return pos;
        }

        private void Finger(int id, Vector2 pos, TouchPhase phase)
        {
            InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, position = pos, phase = phase });
        }

        private IEnumerator Press(string name, bool touch = false)
        {
            var pos = Hit(name);
            var module = (InputSystemUIInputModule)EventSystem.current.currentInputModule;
            bool pressed = false;
            void Observe(InputAction.CallbackContext ctx)
            {
                if (ctx.control.device == (touch ? (InputDevice)screen : mouse) && ctx.ReadValueAsButton())
                    pressed = true;
            }
            module.leftClick.action.performed += Observe;
            if (!touch)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { position = pos });
                yield return null;
                yield return null;
                Assert.Less(Vector2.Distance(mouse.position.ReadValue(), pos), 1f, "Mouse position " + name);
            }
            if (touch) Finger(1, pos, TouchPhase.Began);
            else InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            module.leftClick.action.performed -= Observe;
            Assert.IsTrue(pressed, $"UI click action missed {name} (touch={touch}, focus={EventSystem.current.isFocused})");
            Assert.IsTrue(EventSystem.current.IsPointerOverGameObject(touch ? 1 : mouse.deviceId),
                $"No pointer over {name} at {pos}, cursor {Cursor.lockState}");
            if (touch) Finger(1, pos, TouchPhase.Ended);
            else InputSystem.QueueStateEvent(mouse, new MouseState { position = pos });
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator SettingsByMouseAndTouch()
        {
            yield return Press("BtnSettings");
            Assert.IsNotNull(GameObject.Find("ToggleMute"));
            bool muted = GameManager.Instance.CurrentSave.settings.muted;
            yield return Press("ToggleMute", true);
            Assert.AreNotEqual(muted, GameManager.Instance.CurrentSave.settings.muted);
            yield return Press("BtnStats");
            Assert.IsNotNull(GameObject.Find("StatsBody"));
            yield return Press("BtnSettings", true);
            yield return Press("ToggleMute");
            Assert.AreEqual(muted, GameManager.Instance.CurrentSave.settings.muted);
        }

        [UnityTest]
        public IEnumerator BriefDesktopPressFiresOnceAndMiddleClickPauses()
        {
            yield return Press("BtnCombat");
            yield return Press("StartCombat");
            yield return Arrive(GameManager.SceneCombatArena);
            var actors = Object.FindObjectsByType<ProjectFreedom.Combat.CombatActor>(FindObjectsSortMode.None);
            var actor = System.Array.Find(actors, a => a.IsPlayer);
            var ammo = actor.ActiveWeapon.AmmoInClip;
            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
            InputSystem.QueueStateEvent(mouse, new MouseState());
            yield return null;
            yield return null;
            Assert.AreEqual(ammo - 1, actor.ActiveWeapon.AmmoInClip);
            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Middle));
            InputSystem.QueueStateEvent(mouse, new MouseState());
            yield return null;
            yield return null;
            Assert.AreEqual(GameState.Paused, GameManager.Instance.State);
            yield return Press("Resume");
            Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
            Assert.AreEqual(ammo - 1, actor.ActiveWeapon.AmmoInClip);
        }

        private IEnumerator KeyPress(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        private IEnumerator Pause()
        {
            yield return KeyPress(Key.Escape);
            Assert.AreEqual(GameState.Paused, GameManager.Instance.State);
            Assert.AreEqual(0, Time.timeScale);
            Assert.AreEqual(CursorLockMode.None, Cursor.lockState);
            Assert.AreEqual("Resume", EventSystem.current.currentSelectedGameObject.name);
        }

        [UnityTest]
        public IEnumerator KeyboardAndMouseWorldRoundTrip()
        {
            var first = EventSystem.current.currentSelectedGameObject;
            Assert.IsNotNull(first);
            yield return KeyPress(Key.DownArrow);
            Assert.AreNotEqual(first, EventSystem.current.currentSelectedGameObject);
            yield return Press("BtnHelp");
            Assert.IsNotNull(GameObject.Find("HelpBody"));
            yield return Press("BtnFreeRoam");
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.AreEqual(InputActionMapMode.OnFoot, InputManager.Instance.CurrentMap);
            var player = Object.FindFirstObjectByType<ProjectFreedom.Player.PlayerController>().transform;
            var start = player.position;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
            yield return new WaitForSecondsRealtime(0.35f);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            Assert.Greater(Vector3.ProjectOnPlane(player.position - start, Vector3.up).magnitude, 0.2f);
            yield return KeyPress(Key.M);
            yield return Press("WpUrban");
            Assert.AreEqual(1, Time.timeScale);
            yield return Pause();
            yield return KeyPress(Key.Enter);
            Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
            yield return Pause();
            yield return Press("SaveExit");
            yield return Arrive(GameManager.SceneMainMenu);
            yield return Press("BtnNewGame");
            Assert.AreEqual("ConfirmNo", EventSystem.current.currentSelectedGameObject.name);
            yield return Press("ConfirmNo");
            yield return Press("BtnContinue");
            yield return Arrive(GameManager.SceneOpenWorld);
        }

        [UnityTest]
        public IEnumerator LessonAndMobileHudStayUsable()
        {
            var gm=GameManager.Instance;
            gm.CurrentSave.settings.learnedBasics=false;
            yield return Press("BtnFreeRoam");
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.IsNotNull(GameObject.Find("District architecture"));
            Assert.IsNotNull(GameObject.Find("Avenues"));
            Assert.IsNotNull(GameObject.Find("Apex racing suit"));
            Assert.IsTrue(RenderSettings.skybox.shader.isSupported);
            Assert.IsTrue(GameObject.Find("Hub_Pad").GetComponent<Renderer>().sharedMaterial.shader.isSupported);
            yield return EnableTouch();
            var hint=GameObject.Find("Hint").GetComponent<Text>();
            StringAssert.Contains("left stick",hint.text);
            var player = Object.FindFirstObjectByType<ProjectFreedom.Player.PlayerController>().transform;
            var start = player.position;
            var centre = Hit("JoystickBG");
            var drag = centre + Vector2.up * 80f;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = centre });
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = centre }.WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = drag }.WithButton(MouseButton.Left));
            float until = Time.realtimeSinceStartup + .55f;
            while (Time.realtimeSinceStartup < until)
            {
                yield return null;
                Assert.IsFalse(InputManager.Instance.FirePressed || InputManager.Instance.FireHeld);
            }
            Assert.Greater(InputManager.Instance.MoveInput.y, .5f);
            Assert.Greater(Vector3.ProjectOnPlane(player.position - start, Vector3.up).magnitude, .3f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = drag });
            yield return null;
            yield return null;
            yield return null;
            Assert.AreEqual(Vector2.zero, InputManager.Instance.MoveInput);
            StringAssert.Contains("Swipe",hint.text);
            var stats=GameObject.Find("BottomRight").GetComponent<RectTransform>();
            var jump=GameObject.Find("Touch_JUMP").GetComponent<RectTransform>();
            var a=RectTransformUtility.CalculateRelativeRectTransformBounds(stats.parent,stats);
            var b=RectTransformUtility.CalculateRelativeRectTransformBounds(stats.parent,jump);
            Assert.Less(a.max.x,b.min.x);
            yield return Press("BtnPause",true);
            yield return Press("Lesson",true);
            Assert.True(gm.SaveService.LoadOrCreate().settings.learnedBasics);
            Assert.IsNull(GameObject.Find("DrivingLesson"));
            yield return Press("BtnPause",true);
            yield return Press("Lesson",true);
            Assert.IsNotNull(GameObject.Find("DrivingLesson"));
        }

        private IEnumerator EnableTouch()
        {
            yield return Pause();
            yield return Press("ToggleTouch", true);
            yield return Press("Resume", true);
            Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
            Assert.AreEqual(CursorLockMode.None, Cursor.lockState);
        }

        [UnityTest]
        public IEnumerator MultipleFingersMoveLookAimFireAndRelease()
        {
            yield return Press("BtnCombat", true);
            yield return Press("CycleDiff", true);
            yield return Press("StartCombat", true);
            yield return Arrive(GameManager.SceneCombatArena);
            yield return EnableTouch();
            var input = InputManager.Instance;
            var stick = Hit("JoystickBG");
            var pad = Hit("LookPad");
            var aim = Hit("Touch_AIM");
            var fire = Hit("Touch_FIRE");
            Finger(1, stick, TouchPhase.Began);
            Finger(2, pad, TouchPhase.Began);
            Finger(3, aim, TouchPhase.Began);
            Finger(4, fire, TouchPhase.Began);
            yield return null;
            yield return null;
            stick.y += 48;
            pad.x += 64;
            Finger(1, stick, TouchPhase.Moved);
            Finger(2, pad, TouchPhase.Moved);
            bool looked = false;
            for (int i = 0; i < 6; i++)
            {
                yield return null;
                looked |= input.LookDelta.x > 0;
            }
            Assert.IsTrue(looked, "Look drag");
            Assert.Greater(input.MoveInput.y, 0.1f);
            Assert.IsTrue(input.FireHeld && input.AimHeld);
            Finger(1, stick, TouchPhase.Ended);
            Finger(2, pad, TouchPhase.Ended);
            Finger(3, aim, TouchPhase.Ended);
            Finger(4, fire, TouchPhase.Ended);
            yield return null;
            yield return null;
            yield return null;
            Assert.IsFalse(input.FireHeld || input.AimHeld);
            Assert.AreEqual(Vector2.zero, input.MoveInput);
            yield return Press("BtnPause", true);
            yield return Press("SaveExit", true);
            yield return Arrive(GameManager.SceneMainMenu);
        }

        [UnityTest]
        public IEnumerator StreetFurnitureAndTouchService()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return Arrive(GameManager.SceneOpenWorld);
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            yield return EnableTouch();
            var body=car.GetComponent<Rigidbody>();
            var props=Object.FindObjectsByType<ProjectFreedom.World.LooseProp>(FindObjectsSortMode.None);
            foreach(var name in new[]{"Recycling bin","Direction sign","Work barrier","Fence panel"})
            {
                var item=System.Array.Find(props,p=>p.name==name);
                Assert.IsNotNull(item);
                body.position=item.transform.position+new Vector3(0,.08f,-4);
                body.rotation=Quaternion.identity;
                body.angularVelocity=Vector3.zero;
                body.linearVelocity=Vector3.forward*20;
                yield return new WaitForSeconds(.47f);
                Assert.IsTrue(item.Broken,name);
            }
            body.position=new Vector3(0,.08f,30);
            body.rotation=Quaternion.identity;
            body.angularVelocity=body.linearVelocity=Vector3.zero;
            yield return new WaitForSeconds(.55f);
            Assert.Less(car.Condition,100);
            var fix=Hit("Touch_FIX");
            Finger(4,fix,TouchPhase.Began);
            yield return new WaitForSeconds(.45f);
            Assert.Greater(car.RepairProgress,0);
            GameManager.Instance.PauseGame();
            yield return null;
            Finger(4,fix,TouchPhase.Ended);
            yield return null;
            GameManager.Instance.ResumeGame();
            yield return new WaitForSeconds(.2f);
            Assert.AreEqual(0,car.RepairProgress);
            Finger(5,fix,TouchPhase.Began);
            yield return new WaitForSeconds(2.9f);
            Finger(5,fix,TouchPhase.Ended);
            Assert.AreEqual(100,car.Condition);
            Assert.IsNull(GameObject.Find("Touch_FIX"));
        }

        [UnityTest]
        public IEnumerator MirroredDriveAndDisplaySettingsPersist()
        {
            var gm=GameManager.Instance;
            var old=JsonUtility.ToJson(gm.CurrentSave.settings);
            try
            {
                var legacy=JsonUtility.FromJson<GameSettingsData>("{\"fullscreenMode\":1,\"resolutionWidth\":1366,\"resolutionHeight\":768}");
                legacy.Sanitize();
                Assert.AreEqual("WASD",legacy.drivingKeys);
                Assert.AreEqual(1366,legacy.resolutionWidth);
                Assert.AreEqual(1,legacy.fullscreenMode);
                gm.CurrentSave.settings.leftHandedTouch=false;
                gm.CurrentSave.settings.drivingKeys="WASD";
                yield return Press("BtnSettings");
                yield return Press("Controls");
                float alpha=gm.CurrentSave.settings.touchOpacity;
                yield return Press("Opacity");
                yield return Press("Handedness");
                yield return Press("DisplayKeys");
                int mode=gm.CurrentSave.settings.fullscreenMode;
                yield return Press("Window");
                yield return Press("Resolution");
                yield return Press("ApplyDisplay");
                yield return Press("Bind0");
                yield return KeyPress(Key.A);
                Assert.AreEqual("WASD",gm.CurrentSave.settings.drivingKeys);
                yield return KeyPress(Key.I);
                var saved=gm.SaveService.LoadOrCreate().settings;
                Assert.AreEqual("IASD",saved.drivingKeys);
                Assert.AreEqual((mode+1)%3,saved.fullscreenMode);
                Assert.AreEqual(gm.CurrentSave.settings.resolutionWidth,saved.resolutionWidth);
                Assert.IsTrue(saved.leftHandedTouch);
                Assert.AreNotEqual(alpha,saved.touchOpacity);
                gm.EnterFreeRoam();
                yield return Arrive(GameManager.SceneOpenWorld);
                var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
                var car=link.FindNearestVehicle();
                link.EnterVehicle(car);
                yield return EnableTouch();
                var gas=Hit("Touch_GAS");
                var steer=Hit("Touch_LEFT");
                var boost=Hit("Touch_BOOST");
                Assert.Less(gas.x,Screen.width*.5f);
                Assert.Greater(steer.x,Screen.width*.5f);
                Assert.Less(steer.x,Hit("Touch_RIGHT").x);
                Finger(1,gas,TouchPhase.Began);
                Finger(2,steer,TouchPhase.Began);
                Finger(3,boost,TouchPhase.Began);
                yield return new WaitForSeconds(.3f);
                Assert.IsTrue(car.BoostInput && car.ThrottleInput==1 && car.SteerInput==-1);
                Finger(3,boost,TouchPhase.Canceled);
                yield return new WaitForSeconds(.2f);
                Assert.IsFalse(car.BoostInput);
                Assert.AreEqual(1,car.ThrottleInput);
                Finger(1,gas,TouchPhase.Ended);
                Finger(2,steer,TouchPhase.Ended);
                yield return new WaitForSeconds(.2f);
                Assert.AreEqual(0,car.ThrottleInput);
                yield return Press("Touch_LIGHT",true);
                Assert.IsTrue(car.LightsOn);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.I));
                yield return new WaitForSeconds(.2f);
                Assert.AreEqual(1,car.ThrottleInput);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            }
            finally
            {
                gm.CurrentSave.settings=JsonUtility.FromJson<GameSettingsData>(old);
                gm.SaveNow();
            }
        }

        [UnityTest]
        public IEnumerator RaceControlsAndChallengeRestart()
        {
            yield return Press("BtnRacing");
            yield return Press("CycleMode");
            yield return Press("CycleTrack", true);
            yield return Press("StartRace");
            yield return Arrive(GameManager.SceneRacingArena);
            Assert.AreEqual(InputActionMapMode.Vehicle, InputManager.Instance.CurrentMap);
            yield return EnableTouch();
            var gas = Hit("Touch_GAS");
            var steer = Hit("Touch_RIGHT");
            Finger(1, gas, TouchPhase.Began);
            Finger(2, steer, TouchPhase.Began);
            for (int i = 0; i < 5; i++) yield return null;
            Assert.AreEqual(1, InputManager.Instance.VehicleThrottle);
            Assert.AreEqual(1, InputManager.Instance.VehicleSteer);
            Finger(1, gas, TouchPhase.Ended);
            Finger(2, steer, TouchPhase.Ended);
            var brake = Hit("Touch_BRAKE");
            Finger(3, brake, TouchPhase.Began);
            for (int i = 0; i < 5; i++) yield return null;
            Assert.AreEqual(1, InputManager.Instance.VehicleBrakeReverse);
            Assert.AreEqual(0, InputManager.Instance.VehicleThrottle);
            Finger(3, brake, TouchPhase.Ended);
            yield return Press("BtnPause", true);
            yield return Press("SaveExit", true);
            yield return Arrive(GameManager.SceneMainMenu);
            yield return Press("BtnChallenges", true);
            yield return Press("mis_02_city_circuit", true);
            yield return Arrive(GameManager.SceneRacingArena);
            var mission = GameManager.Instance.ArenaMission;
            Assert.AreEqual("mis_02_city_circuit", mission.Definition.id);
            yield return Pause();
            yield return Press("Restart");
            Assert.AreEqual(MissionStatus.Abandoned, mission.Status);
            var retry = GameManager.Instance.ArenaMission;
            Assert.AreEqual(MissionStatus.Active, retry.Status);
            yield return Pause();
            yield return Press("FreeRoam");
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.AreEqual(MissionStatus.Abandoned, retry.Status);
        }

        [UnityTest]
        public IEnumerator GarageAndNavigationByTouch()
        {
            GameManager.Instance.CurrentSave.selectedVehicleColorId = "col_azure";
            yield return Press("BtnGarage", true);
            yield return Arrive(GameManager.SceneGarage);
            var save = GameManager.Instance.CurrentSave;
            string before = save.selectedVehicleColorId;
            yield return Press("CycleColor", true);
            Assert.AreNotEqual(before, save.selectedVehicleColorId);
            var stats = GameObject.Find("GaragePanel/Stats").GetComponent<Text>();
            string previous = stats.text;
            yield return Press("NextVeh", true);
            Assert.AreNotEqual(previous, stats.text);
            yield return Press("BackMenu", true);
            yield return Arrive(GameManager.SceneMainMenu);
            yield return Press("BtnSettings", true);
            yield return Press("PresetMed", true);
            Assert.AreEqual(QualityPresetLevel.Medium, save.settings.qualityPreset);
            yield return Press("PresetLow", true);
            Assert.AreEqual(QualityPresetLevel.Low, save.settings.qualityPreset);
        }

        [UnityTest]
        public IEnumerator ChallengeListScrollAndLandscapeHitTargets()
        {
            var canvas = GameObject.Find("MainMenuCanvas");
            var scaler = canvas.GetComponent<CanvasScaler>();
            Assert.AreEqual(CanvasScaler.ScreenMatchMode.Expand, scaler.screenMatchMode);
            yield return Press("BtnChallenges", true);
            var list = canvas.GetComponentInChildren<ScrollRect>();
            Assert.AreEqual(14, list.content.GetComponentsInChildren<Button>().Length);
            var pos = Hit("mis_02_city_circuit");
            Finger(1, pos, TouchPhase.Began);
            yield return null;
            yield return null;
            for (int i = 0; i < 6; i++)
            {
                pos.y += Screen.height * 0.065f;
                Finger(1, pos, TouchPhase.Moved);
                yield return null;
            }
            Finger(1, pos, TouchPhase.Ended);
            yield return new WaitForSecondsRealtime(0.9f);
            Assert.Less(list.verticalNormalizedPosition, 0.1f);
            yield return Press("mis_14_combined_ops", true);
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.AreEqual("mis_14_combined_ops", ProjectFreedom.Missions.MissionManager.Instance.ActiveMission.Definition.id);
            yield return EnableTouch();
            var input = InputManager.Instance;
            bool jumped = false;
            var jump = Hit("Touch_JUMP");
            Finger(1, jump, TouchPhase.Began);
            for (int i = 0; i < 4; i++)
            {
                yield return null;
                jumped |= input.JumpPressed;
            }
            Finger(1, jump, TouchPhase.Ended);
            Assert.IsTrue(jumped);
            yield return null;
            var link=Object.FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
            var walker=Object.FindFirstObjectByType<ProjectFreedom.Player.PlayerController>();
            var car=link.FindNearestVehicle();
            walker.TeleportTo(new Vector3(-22,.5f,-23));
            yield return new WaitForSeconds(.25f);
            Assert.IsNull(GameObject.Find("Touch_USE"));
            walker.TeleportTo(car.transform.position+Vector3.left*2f+Vector3.up*.4f);
            yield return new WaitForSeconds(.25f);
            var use = Hit("Touch_USE");
            Finger(2, use, TouchPhase.Began);
            yield return new WaitForSeconds(.25f);
            Finger(2, use, TouchPhase.Ended);
            yield return null;
            Assert.AreSame(car,link.CurrentVehicle);
            Assert.AreEqual(InputActionMapMode.Vehicle,input.CurrentMap);
            Assert.IsNull(GameObject.Find("Touch_USE"));
            Assert.IsNull(GameObject.Find("Touch_FIX"));
            yield return Press("Touch_EXIT",true);
            Assert.IsFalse(link.IsInVehicle);
            Assert.AreEqual(InputActionMapMode.OnFoot,input.CurrentMap);
        }

        [UnityTest]
        public IEnumerator LandscapeMenuFitsTabletAndWidePhone()
        {
            // Fit each virtual landscape viewport inside the Game view. Preserve screen-space
            // raycasting and simulate side cutouts rather than resizing the editor window.
            var root = GameObject.Find("MainMenuCanvas/Root").GetComponent<RectTransform>();
            var scaler = root.GetComponentInParent<CanvasScaler>();
            root.GetComponent<ProjectFreedom.UI.SafeAreaFitter>().enabled = false;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            foreach (var size in new[] { new Vector2(1024, 768), new Vector2(1280, 720), new Vector2(2400, 1080) })
            {
                float fit = Mathf.Min(Screen.width / size.x, Screen.height / size.y);
                scaler.scaleFactor = fit * Mathf.Min(size.x / 1280f, size.y / 720f);
                root.anchorMin = root.anchorMax = Vector2.one * 0.5f;
                root.sizeDelta = (size - new Vector2(80, 20)) * (fit / scaler.scaleFactor);
                yield return null;
                yield return null;
                yield return Press("BtnSettings", true);
                foreach (var button in root.GetComponentsInChildren<Button>())
                {
                    var center = Hit(button.name);
                    Assert.IsTrue(RectTransformUtility.RectangleContainsScreenPoint(root, center), button.name);
                }
                yield return Press("BtnStats", true);
                Assert.IsNotNull(GameObject.Find("StatsBody"));
            }
        }

        [UnityTest]
        public IEnumerator NewGameInDisposableProfile()
        {
            var gm = GameManager.Instance;
            if (!gm.SaveService.SaveFilePath.StartsWith(Application.temporaryCachePath))
                Assert.Ignore("Overwrite checks require a disposable CLI profile.");
            yield return Press("BtnNewGame", true);
            if (GameObject.Find("ConfirmYes") != null)
                yield return Press("ConfirmYes", true);
            yield return Arrive(GameManager.SceneOpenWorld);
            Assert.IsTrue(gm.HasSavedProgress());
            Assert.AreEqual(0, gm.CurrentSave.progression.completedMissions.Count);
        }
    }
}
