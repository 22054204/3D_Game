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

        private Text _headerText;
        private Text _vehicleStatsText;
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
            UIBuilderHelper.AddVerticalLayout(left, 8f, 14);

            _headerText = UIBuilderHelper.CreateText(left, "Header", "GARAGE & CUSTOMIZATION", 20, TextAnchor.MiddleLeft,
                new Color(0.95f, 0.80f, 0.28f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _headerText.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;

            _vehicleStatsText = UIBuilderHelper.CreateText(left, "Stats", "", 15, TextAnchor.UpperLeft,
                Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _vehicleStatsText.gameObject.AddComponent<LayoutElement>().preferredHeight = 110f;

            UIBuilderHelper.CreateButton(left, "NextVeh", "Next Vehicle", new Color(0.22f, 0.38f, 0.62f), () =>
            {
                _vehicleIdx = (_vehicleIdx + 1) % GameCatalog.GetVehicles().Count;
                RefreshPreview();
            }, 38f);

            UIBuilderHelper.CreateButton(left, "BuyOrSelectVeh", "Select / Purchase Vehicle", new Color(0.16f, 0.56f, 0.34f),
                OnSelectOrBuyVehicle, 38f);

            UIBuilderHelper.CreateButton(left, "UpgradeVeh", "Upgrade Vehicle Performance", new Color(0.54f, 0.38f, 0.14f),
                OnUpgradeVehicle, 38f);

            UIBuilderHelper.CreateButton(left, "CycleColor", "Cycle Paint Color", new Color(0.28f, 0.32f, 0.48f),
                OnCycleColor, 38f);

            UIBuilderHelper.CreateButton(left, "CycleOutfit", "Cycle Character Outfit", new Color(0.28f, 0.32f, 0.48f),
                OnCycleOutfit, 38f);

            UIBuilderHelper.CreateButton(left, "CycleWeapon", "Cycle Blaster Loadout", new Color(0.45f, 0.24f, 0.24f),
                OnCycleWeapon, 38f);

            UIBuilderHelper.CreateButton(left, "ToFreeRoam", "Drive into Free Roam", new Color(0.18f, 0.48f, 0.72f), () =>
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

            var vehicles = GameCatalog.GetVehicles();
            var v = vehicles[_vehicleIdx];
            bool unlocked = save.progression.unlockedVehicles.Contains(v.id);
            int tier = ProgressionCalculator.GetUpgradeTier(save.progression, v.id);
            var upgraded = v.WithUpgradeTier(tier);
            bool active = save.selectedVehicleId == v.id;

            var colorOpt = GameCatalog.GetColorById(save.selectedVehicleColorId);
            var outfitOpt = GameCatalog.GetOutfitById(save.selectedOutfitId);
            var wpnStats = WeaponStats.CreateDefault((WeaponCategory)_weaponIdx);

            _headerText.text = $"GARAGE | Credits: {save.progression.credits} CR";
            _vehicleStatsText.text =
                $"Vehicle: {v.displayName} [{(active ? "EQUIPPED" : (unlocked ? "OWNED" : $"LOCKED - {v.creditCost} CR"))}]\n" +
                $"Upgrade Tier: {tier}/3 | Top Speed: {upgraded.maxSpeedKmh:F0} km/h | Accel: {upgraded.acceleration:F1}\n" +
                $"Paint: {colorOpt.displayName} | Outfit: {outfitOpt.displayName}\n" +
                $"Blaster: {wpnStats.displayName} ({(save.progression.unlockedWeapons.Contains(wpnStats.id) ? "Unlocked" : $"{wpnStats.creditCost} CR")})";

            if (previewVehicle != null)
            {
                previewVehicle.LoadSpec(v.id, tier);
                previewVehicle.ApplyPaintColor(new Color(colorOpt.r, colorOpt.g, colorOpt.b));
            }
            if (characterPreviewRenderer != null)
            {
                Player.Traveller.Fit(characterPreviewRenderer.transform.root,new Color(outfitOpt.primaryR, outfitOpt.primaryG, outfitOpt.primaryB));
            }
        }

        private void OnSelectOrBuyVehicle()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            var v = GameCatalog.GetVehicles()[_vehicleIdx];
            if (!save.progression.unlockedVehicles.Contains(v.id))
            {
                if (!ProgressionCalculator.TrySpendCredits(save.progression, v.creditCost)) return;
                ProgressionCalculator.UnlockItem(save.progression, v.id);
            }
            save.selectedVehicleId = v.id;
            GameManager.Instance.NotifyProgressionChanged();
            RefreshPreview();
        }

        private void OnUpgradeVehicle()
        {
            var save = GameManager.Instance?.CurrentSave;
            if (save == null) return;
            var v = GameCatalog.GetVehicles()[_vehicleIdx];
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
