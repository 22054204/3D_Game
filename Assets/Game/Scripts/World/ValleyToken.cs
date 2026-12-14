using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Vehicles;
using UnityEngine;

namespace ProjectFreedom.World
{
    // Stable keys share the existing save ledger with challenges and shards.
    public sealed class ValleyToken : MonoBehaviour
    {
        private string _key;
        private Transform _coin;
        private int _value;

        internal static void Place(Transform parent)
        {
            var progress = GameManager.Instance.CurrentSave.progression;
            void Coin(string id, float x, float z, int value)
            {
                var key = "valley_token_" + id;
                if (progress.claimedRewardEvents.Contains(key)) return;
                var root = new GameObject(key);
                root.transform.SetParent(parent,false);
                root.transform.position = new Vector3(x,1.1f,z);
                var trigger = root.AddComponent<SphereCollider>();
                trigger.radius = 1.45f;
                trigger.isTrigger = true;
                var token = root.AddComponent<ValleyToken>();
                token._key = key;
                token._value = value;
                var mesh = new Forms();
                mesh.Tube(Vector3.back*.075f,Vector3.forward*.075f,.69f,.69f,0xffbd28,24);
                for (int s=-1;s<=1;s+=2)
                {
                    mesh.Tube(Vector3.forward*s*.074f,Vector3.forward*s*.088f,.57f,.57f,0xba6207,24);
                    mesh.Box(-.2f*s,0,s*.105f,.117f,.62f,.05f,0xffed8d);
                    mesh.Box(.035f*s,.255f,s*.105f,.51f,.121f,.05f,0xffed8d);
                    mesh.Box(-.012f*s,.02f,s*.105f,.386f,.106f,.05f,0xffed8d);
                }
                token._coin = mesh.Bake(root.transform,"Gold token");
            }
            Coin("city",-96,108,75);
            Coin("yard",110,108,75);
            Coin("fields",-116,-132,75);
            Coin("canyon",158,-132,75);
            Coin("north",0,201,100);
            Coin("east",207,4,100);
            Coin("south",0,-197,100);
            Coin("west",-207,4,100);
            Coin("nw",-207,207,125);
            Coin("ne",207,207,125);
            Coin("sw",-207,-203,125);
            Coin("se",207,-203,125);
        }

        private void Update()
        {
            _coin.localRotation = Quaternion.Euler(0,Time.time*85f,0);
            _coin.localPosition = Vector3.up*(.13f*Mathf.Sin(3f*Time.time));
        }

        private void OnTriggerEnter(Collider other)
        {
            var gm = GameManager.Instance;
            if (!gm || gm.State != GameState.Playing || !gameObject.activeSelf) return;
            if (!other.CompareTag("Player") && other.GetComponentInParent<VehicleController>()?.IsPlayerDriven != true) return;
            gameObject.SetActive(false);
            if (!ProgressionCalculator.GrantEventReward(gm.CurrentSave.progression,_key,new RewardGrant(_value,25))) return;
            gm.NotifyProgressionChanged();
            gm.GraphicsAndAudio.PlaySfx("checkpoint");
        }
    }
}
