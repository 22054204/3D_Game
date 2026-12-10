using System;
using System.Collections.Generic;

namespace ProjectFreedom.Domain
{
    [Serializable]
    public struct VehicleSpec
    {
        public string id;
        public string displayName;
        public VehicleArchetype archetype;
        public float maxSpeedKmh;
        public float acceleration;
        public float brakeForce;
        public float steeringAngle;
        public float grip;
        public float offroadGripMultiplier;
        public float boostMultiplier;
        public float mass;
        public int creditCost;

        public VehicleSpec WithUpgradeTier(int tier)
        {
            int t = DomainMath.Clamp(tier, 0, 3);
            var copy = this;
            copy.maxSpeedKmh *= 1f + 0.08f * t;
            copy.acceleration *= 1f + 0.10f * t;
            copy.grip *= 1f + 0.05f * t;
            copy.boostMultiplier += 0.05f * t;
            return copy;
        }
    }

    [Serializable]
    public struct ColorOption
    {
        public string id;
        public string displayName;
        public float r;
        public float g;
        public float b;
        public int creditCost;
    }

    [Serializable]
    public struct OutfitOption
    {
        public string id;
        public string displayName;
        public float primaryR, primaryG, primaryB;
        public float accentR, accentG, accentB;
        public int creditCost;
    }

    public static class GameCatalog
    {
        public static List<VehicleSpec> GetVehicles()
        {
            return new List<VehicleSpec>
            {
                new VehicleSpec
                {
                    id = "veh_sedan",
                    displayName = "Horizon GT-4",
                    archetype = VehicleArchetype.Sedan,
                    maxSpeedKmh = 115f,
                    acceleration = 28f,
                    brakeForce = 42f,
                    steeringAngle = 32f,
                    grip = 1.0f,
                    offroadGripMultiplier = 0.72f,
                    boostMultiplier = 1.25f,
                    mass = 1250f,
                    creditCost = 0
                },
                new VehicleSpec
                {
                    id = "veh_sports",
                    displayName = "Vortex Apex",
                    archetype = VehicleArchetype.SportsCoupe,
                    maxSpeedKmh = 152f,
                    acceleration = 38f,
                    brakeForce = 52f,
                    steeringAngle = 35f,
                    grip = 1.15f,
                    offroadGripMultiplier = 0.58f,
                    boostMultiplier = 1.38f,
                    mass = 1080f,
                    creditCost = 500
                },
                new VehicleSpec
                {
                    id = "veh_buggy",
                    displayName = "Dune Striker X",
                    archetype = VehicleArchetype.OffroadBuggy,
                    maxSpeedKmh = 126f,
                    acceleration = 33f,
                    brakeForce = 45f,
                    steeringAngle = 38f,
                    grip = 1.05f,
                    offroadGripMultiplier = 0.96f,
                    boostMultiplier = 1.32f,
                    mass = 1180f,
                    creditCost = 450
                }
            };
        }

        public static VehicleSpec GetVehicleById(string id)
        {
            var list = GetVehicles();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].id == id) return list[i];
            }
            return list[0];
        }

        public static List<ColorOption> GetColors()
        {
            return new List<ColorOption>
            {
                new ColorOption { id = "col_azure", displayName = "Horizon Blue", r = 0.16f, g = 0.48f, b = 0.88f, creditCost = 0 },
                new ColorOption { id = "col_crimson", displayName = "Signal Red", r = 0.84f, g = 0.18f, b = 0.22f, creditCost = 0 },
                new ColorOption { id = "col_lime", displayName = "Volt Lime", r = 0.42f, g = 0.82f, b = 0.22f, creditCost = 0 },
                new ColorOption { id = "col_amber", displayName = "Solar Amber", r = 0.94f, g = 0.62f, b = 0.12f, creditCost = 100 },
                new ColorOption { id = "col_cobalt", displayName = "Midnight Cobalt", r = 0.10f, g = 0.22f, b = 0.54f, creditCost = 120 },
                new ColorOption { id = "col_emerald", displayName = "Emerald Mint", r = 0.12f, g = 0.70f, b = 0.50f, creditCost = 120 },
                new ColorOption { id = "col_titanium", displayName = "Titanium Slate", r = 0.42f, g = 0.46f, b = 0.52f, creditCost = 150 },
                new ColorOption { id = "col_gold", displayName = "Champion Gold", r = 0.95f, g = 0.78f, b = 0.20f, creditCost = 300 }
            };
        }

        public static ColorOption GetColorById(string id)
        {
            var list = GetColors();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].id == id) return list[i];
            }
            return list[0];
        }

        public static List<OutfitOption> GetOutfits()
        {
            return new List<OutfitOption>
            {
                new OutfitOption { id = "outfit_ranger", displayName = "Horizon Ranger", primaryR = 0.18f, primaryG = 0.46f, primaryB = 0.82f, accentR = 0.95f, accentG = 0.65f, accentB = 0.15f, creditCost = 0 },
                new OutfitOption { id = "outfit_tactical", displayName = "Arena Striker", primaryR = 0.22f, primaryG = 0.26f, primaryB = 0.30f, accentR = 0.90f, accentG = 0.25f, accentB = 0.25f, creditCost = 200 },
                new OutfitOption { id = "outfit_pilot", displayName = "Apex Pilot", primaryR = 0.88f, primaryG = 0.88f, primaryB = 0.90f, accentR = 0.15f, accentG = 0.72f, accentB = 0.88f, creditCost = 250 }
            };
        }

        public static OutfitOption GetOutfitById(string id)
        {
            var list = GetOutfits();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].id == id) return list[i];
            }
            return list[0];
        }
    }
}
