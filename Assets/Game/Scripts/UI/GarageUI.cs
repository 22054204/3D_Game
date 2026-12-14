using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    public class GarageUI : MonoBehaviour
    {
        [SerializeField] private Transform vehiclePreviewPivot;
        [SerializeField] private VehicleController previewVehicle;
        [SerializeField] private Renderer characterPreviewRenderer;

        private Text _headerText, _vehicleStatsText, _notice;
        private Button _drive, _buy, _upgrade, _paint, _outfit, _gear;
        private readonly System.Collections.Generic.List<VehicleSpec> _fleet = GameCatalog.GetVehicles();
        private Player.Traveller _preview;

        private int _vehicleIdx;
        private int _colorIdx;
        private int _outfitIdx;
        private int _weaponIdx;

        private void Start()
        {
            if (InputManager.Instance != null) InputManager.Instance.SetActionMap(InputActionMapMode.UI);
            var save = GameManager.Instance?.CurrentSave;
            if (save != null)
            {
                _vehicleIdx = Mathf.Max(0, GameCatalog.GetVehicles().FindIndex(v => v.id == save.selectedVehicleId));
                _colorIdx = Mathf.Max(0, GameCatalog.GetColors().FindIndex(c => c.id == save.selectedVehicleColorId));
                _outfitIdx = Mathf.Max(0, GameCatalog.GetOutfits().FindIndex(o => o.id == save.selectedOutfitId));
                for (int i = 0; i < 3; i++)
                    if (WeaponStats.CreateDefault((WeaponCategory)i).id == save.selectedWeaponId) _weaponIdx = i;
            }
            var preview=UnityEngine.Camera.main;
            if(preview)
            {
                preview.fieldOfView=54;
                preview.transform.SetPositionAndRotation(new Vector3(-.13f,1.92f,-5.6f),Quaternion.Euler(10,-3,0));
            }
            BuildUI();
            UIBuilderHelper.Focus(_headerText.transform.parent);
            RefreshPreview();
        }

        private void Update()
        {
            if (_preview) _preview.Pose(0,true);
            if (vehiclePreviewPivot != null)
            {
                vehiclePreviewPivot.Rotate(0f, 18f * Time.deltaTime, 0f, Space.World);
            }
        }

        private void BuildUI()
        {
            var canvas = UIBuilderHelper.CreateOverlayCanvas("GarageCanvas", 10);
            var root = UIBuilderHelper.CreateFullStretchPanel(canvas.transform, "Root", Color.clear);
            root.gameObject.AddComponent<SafeAreaFitter>();

            var left = UIBuilderHelper.CreatePanel(root, "GaragePanel", new Color(0.08f, 0.11f, 0.17f, 0.90f),
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(18f, 18f), new Vector2(400f, -18f));
            UIBuilderHelper.AddVerticalLayout(left, 7f, 15);
            Text Line(string id, int size, int height, Color tone)
            {
                var text = UIBuilderHelper.CreateText(left,id,"",size,TextAnchor.MiddleLeft,tone,
                    Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
                text.gameObject.AddComponent<LayoutElement>().preferredHeight=height;
                return text;
            }
            _headerText = Line("Header",21,34,new Color(1,.82f,.34f));
            _vehicleStatsText = Line("Stats",16,124,Color.white);
            var nav = UIBuilderHelper.CreateFullStretchPanel(left,"Browse",Color.clear);
            nav.gameObject.AddComponent<LayoutElement>().preferredHeight=44;
            var layout = nav.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth=layout.childControlHeight=true;
            layout.spacing=5;
            var blue = new Color(.18f,.35f,.52f);
            void Browse(int direction, bool group)
            {
                var current = _fleet[_vehicleIdx].archetype;
                if (group)
                {
                    var next = (VehicleArchetype)(((int)current+1) % System.Enum.GetValues(typeof(VehicleArchetype)).Length);
                    _vehicleIdx=_fleet.FindIndex(v=>v.archetype==next);
                }
                else _vehicleIdx=(_vehicleIdx+direction+_fleet.Count)%_fleet.Count;
                RefreshPreview();
            }
            UIBuilderHelper.CreateButton(nav,"PrevVeh","<  Previous",blue,()=>Browse(-1,false),44,16);
            UIBuilderHelper.CreateButton(nav,"NextVeh","Next  >",blue,()=>Browse(1,false),44,16);
            UIBuilderHelper.CreateButton(nav,"NextType","Class  >>",blue,()=>Browse(1,true),44,16);
            _buy=UIBuilderHelper.CreateButton(left,"BuyOrSelectVeh","",new Color(.07f,.48f,.33f),OnSelectOrBuyVehicle,46);
            _upgrade=UIBuilderHelper.CreateButton(left,"UpgradeVeh","",new Color(.52f,.32f,.11f),OnUpgradeVehicle,41,16);
            _notice=Line("WalletHint",15,45,new Color(.53f,.90f,.97f));
            _paint=UIBuilderHelper.CreateButton(left,"CycleColor","",blue,OnCycleColor,41,15);
            _outfit=UIBuilderHelper.CreateButton(left,"CycleOutfit","",blue,OnCycleOutfit,41,15);
            _gear=UIBuilderHelper.CreateButton(left,"CycleWeapon","",blue,OnCycleWeapon,41,15);

            _drive=UIBuilderHelper.CreateButton(left, "ToFreeRoam", "Drive into Free Roam", new Color(0.18f, 0.48f, 0.72f), () =>
            {
                GameManager.Instance?.SaveNow();
                GameManager.Instance?.EnterFreeRoam();
            }, 40f);

            UIBuilderHelper.CreateButton(left, "BackMenu", "Back to Main Menu", new Color(0.25f, 0.28f, 0.34f), () =>
            {
                GameManager.Instance?.SaveNow();
                GameManager.Instance?.EnterMainMenu();
            }, 36f);
        }

        private void RefreshPreview()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;

            var v = _fleet[_vehicleIdx];
            var p = save.progression;
            bool owned=p.unlockedVehicles.Contains(v.id);
            int tier=ProgressionCalculator.GetUpgradeTier(p,v.id);
            var spec=v.WithUpgradeTier(tier);
            bool active=save.selectedVehicleId==v.id;
            var colorOpt=GameCatalog.GetColorById(save.selectedVehicleColorId);
            var outfitOpt=GameCatalog.GetOutfitById(save.selectedOutfitId);
            var selected=GameCatalog.GetVehicleById(save.selectedVehicleId);
            _headerText.text=$"GARAGE    /    {p.credits:N0} CR";
            _vehicleStatsText.text =
                $"{_vehicleIdx+1:00} / {_fleet.Count}     {v.displayName}    {v.Category}\n" +
                $"{(active?"Equipped":owned?"Owned":"For sale")}    /    Upgrade {tier}/3    /    {spec.maxSpeedKmh:F0} km/h\n" +
                $"Accel {spec.acceleration:F0}    Turn {spec.steeringAngle:F0}    Boost x{spec.boostMultiplier:F2}\n" +
                $"Dirt grip {spec.offroadGripMultiplier:P0}    Toughness {spec.Toughness}/100\n" +
                $"{colorOpt.displayName}   /   {outfitOpt.displayName}";
            void Label(Button button,string label) => button.GetComponentInChildren<Text>().text=label;
            Label(_buy,active?"Equipped":owned?"Equip vehicle":$"Buy & equip    /    {v.creditCost} CR");
            _buy.interactable=!active && (owned || p.credits>=v.creditCost);
            int cost=200*(tier+1);
            Label(_upgrade,!owned?"Own this vehicle to upgrade":tier==3?"Performance maxed":$"Upgrade to tier {tier+1}    /    {cost} CR");
            _upgrade.interactable=owned && tier<3 && p.credits>=cost;
            _notice.text=!owned && p.credits<v.creditCost
                ? $"Need {v.creditCost-p.credits} more CR. Find gold tokens, complete challenges or enter races."
                : $"Driving {selected.displayName}  /  {p.unlockedVehicles.Count} owned\nEarn CR in races, arenas and the valley.";
            string Item(string id,string name,int price) => ProgressionCalculator.IsUnlocked(p,id)
                ? "Equip "+name : $"Buy {name}   /   {price} CR";
            var colors=GameCatalog.GetColors();
            var outfits=GameCatalog.GetOutfits();
            var nextColor=colors[(_colorIdx+1)%colors.Count];
            var nextSuit=outfits[(_outfitIdx+1)%outfits.Count];
            var nextGear=WeaponStats.CreateDefault((WeaponCategory)((_weaponIdx+1)%3));
            Label(_paint,"Paint   /   "+Item(nextColor.id,nextColor.displayName,nextColor.creditCost));
            Label(_outfit,"Suit   /   "+Item(nextSuit.id,nextSuit.displayName,nextSuit.creditCost));
            Label(_gear,"Gear   /   "+Item(nextGear.id,nextGear.displayName,nextGear.creditCost));
            _drive.GetComponentInChildren<Text>().text="Free Roam   /   "+selected.displayName;

            if (previewVehicle != null)
            {
                previewVehicle.LoadSpec(v.id, tier);
                previewVehicle.ApplyPaintColor(new Color(colorOpt.r, colorOpt.g, colorOpt.b));
            }
            if (characterPreviewRenderer != null)
            {
                _preview=Player.Traveller.Fit(characterPreviewRenderer.transform.root,new Color(outfitOpt.primaryR,outfitOpt.primaryG,outfitOpt.primaryB));
            }
        }

        private void OnSelectOrBuyVehicle()
        {
            var gm=GameManager.Instance;
            if (!ProgressionCalculator.TryEquipVehicle(gm.CurrentSave,_fleet[_vehicleIdx].id)) return;
            gm.NotifyProgressionChanged();
            RefreshPreview();
        }

        private void OnUpgradeVehicle()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            var v = _fleet[_vehicleIdx];
            if (ProgressionCalculator.TryUpgradeVehicle(save.progression, v.id))
            {
                GameManager.Instance.NotifyProgressionChanged();
                RefreshPreview();
            }
        }

        private void OnCycleColor()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            var colors = GameCatalog.GetColors();
            _colorIdx = (_colorIdx + 1) % colors.Count;
            var c = colors[_colorIdx];
            if (!save.progression.unlockedColors.Contains(c.id))
            {
                if (ProgressionCalculator.TrySpendCredits(save.progression, c.creditCost))
                {
                    ProgressionCalculator.UnlockItem(save.progression, c.id);
                    save.selectedVehicleColorId = c.id;
                }
                else
                {
                    RefreshPreview();
                    _notice.text = $"Need {c.creditCost-save.progression.credits} more CR for {c.displayName}.\nYour selection is unchanged.";
                    return;
                }
            }
            else
            {
                save.selectedVehicleColorId = c.id;
            }
            GameManager.Instance.SaveNow();
            RefreshPreview();
        }

        private void OnCycleOutfit()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            var outfits = GameCatalog.GetOutfits();
            _outfitIdx = (_outfitIdx + 1) % outfits.Count;
            var o = outfits[_outfitIdx];
            if (!save.progression.unlockedOutfits.Contains(o.id))
            {
                if (ProgressionCalculator.TrySpendCredits(save.progression, o.creditCost))
                {
                    ProgressionCalculator.UnlockItem(save.progression, o.id);
                    save.selectedOutfitId = o.id;
                }
                else
                {
                    RefreshPreview();
                    _notice.text = $"Need {o.creditCost-save.progression.credits} more CR for {o.displayName}.\nYour selection is unchanged.";
                    return;
                }
            }
            else
            {
                save.selectedOutfitId = o.id;
            }
            GameManager.Instance.SaveNow();
            RefreshPreview();
        }

        private void OnCycleWeapon()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            _weaponIdx = (_weaponIdx + 1) % 3;
            var w = WeaponStats.CreateDefault((WeaponCategory)_weaponIdx);
            if (!save.progression.unlockedWeapons.Contains(w.id))
            {
                if (ProgressionCalculator.TrySpendCredits(save.progression, w.creditCost))
                {
                    ProgressionCalculator.UnlockItem(save.progression, w.id);
                    save.selectedWeaponId = w.id;
                }
                else
                {
                    RefreshPreview();
                    _notice.text = $"Need {w.creditCost-save.progression.credits} more CR for {w.displayName}.\nYour selection is unchanged.";
                    return;
                }
            }
            else
            {
                save.selectedWeaponId = w.id;
            }
            GameManager.Instance.SaveNow();
            RefreshPreview();
        }
    }
}
