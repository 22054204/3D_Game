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
        public int trim;
        public int Toughness => DomainMath.Clamp((int)(mass / 22f + offroadGripMultiplier * 12), 40, 100);
        public string Category => archetype switch
        {
            VehicleArchetype.SportsCoupe => "Sports",
            VehicleArchetype.OffroadBuggy => "Off-road",
            VehicleArchetype.Hatch => "Compact",
            _ => archetype.ToString()
        };
        public float BodyHeight => archetype switch
        {
            VehicleArchetype.SUV => 1.86f,
            VehicleArchetype.Pickup => 1.78f,
            VehicleArchetype.OffroadBuggy => 1.67f,
            VehicleArchetype.Exotic => 1.14f,
            VehicleArchetype.SportsCoupe => 1.27f,
            VehicleArchetype.Muscle => 1.36f,
            VehicleArchetype.Hatch => 1.56f,
            _ => 1.49f
        } + .038f * trim;
        public float HalfLength => archetype switch
        {
            VehicleArchetype.Hatch => 1.72f,
            VehicleArchetype.Pickup => 2.38f,
            VehicleArchetype.Luxury => 2.31f,
            VehicleArchetype.SUV => 2.17f,
            VehicleArchetype.OffroadBuggy => 1.84f,
            VehicleArchetype.Muscle => 2.20f,
            _ => 2.06f
        } + .035f * trim;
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
        // Arcade units. Preserve the original three ids, order and prices for existing saves.
        private static VehicleSpec Car(string key, string name, VehicleArchetype type, int price,
            int speed, int acceleration, int brakes, int steering, float grip, float dirt,
            float boost, int kg, int trim)
        {
            return new VehicleSpec
            {
                id="veh_"+key, displayName=name, archetype=type, creditCost=price,
                maxSpeedKmh=speed, acceleration=acceleration, brakeForce=brakes,
                steeringAngle=steering, grip=grip, offroadGripMultiplier=dirt,
                boostMultiplier=boost, mass=kg, trim=trim
            };
        }

        private static readonly VehicleSpec[] Fleet =
        {
            Car("sedan","Horizon GT-4",VehicleArchetype.Sedan,0,115,28,42,32,1,.72f,1.25f,1250,0),
            Car("sports","Vortex Apex",VehicleArchetype.SportsCoupe,500,152,38,52,35,1.15f,.58f,1.38f,1080,0),
            Car("buggy","Dune Striker X",VehicleArchetype.OffroadBuggy,450,126,33,45,38,1.05f,.96f,1.32f,1180,0),
            Car("finch","Finch Club",VehicleArchetype.Hatch,180,108,30,46,40,1.11f,.78f,1.20f,950,0),
            Car("switch","Switch RS",VehicleArchetype.Hatch,340,132,35,48,39,1.14f,.81f,1.29f,1010,1),
            Car("mesa","Mesa 4X",VehicleArchetype.SUV,520,122,30,47,33,1.04f,.98f,1.24f,1740,0),
            Car("ranger","Trailhead Six",VehicleArchetype.Pickup,620,135,32,51,31,1.06f,.94f,1.31f,1890,0),
            Car("flare","Flare S",VehicleArchetype.SportsCoupe,720,159,39,55,36,1.19f,.63f,1.32f,1150,1),
            Car("bison","Bison Eight",VehicleArchetype.Muscle,790,166,43,51,30,.99f,.66f,1.36f,1520,0),
            Car("envoy","Envoy LX",VehicleArchetype.Luxury,890,154,35,55,33,1.14f,.73f,1.28f,1620,0),
            Car("ridge","Ridgeline XT",VehicleArchetype.SUV,940,148,37,54,35,1.12f,.97f,1.35f,1800,1),
            Car("outpost","Outpost Baja",VehicleArchetype.Pickup,1040,156,39,53,36,1.13f,1,1.34f,1700,1),
            Car("sirocco","Sand Kite",VehicleArchetype.OffroadBuggy,1160,149,41,52,41,1.16f,1,1.39f,1040,1),
            Car("volta","Volta R",VehicleArchetype.Muscle,1320,179,47,57,33,1.08f,.65f,1.41f,1460,1),
            Car("regent","Regent Twelve",VehicleArchetype.Luxury,1550,174,41,61,34,1.21f,.71f,1.35f,1690,1),
            Car("ion","Ion GT",VehicleArchetype.Exotic,1850,189,46,62,37,1.24f,.58f,1.38f,1170,0),
            Car("nova","Nova Vector",VehicleArchetype.Exotic,2200,202,49,63,36,1.27f,.54f,1.41f,1120,1),
            Car("zenith","Zenith One",VehicleArchetype.Exotic,2750,214,51,65,38,1.31f,.56f,1.43f,1090,2)
        };

        public static List<VehicleSpec> GetVehicles() => new List<VehicleSpec>(Fleet);

        public static VehicleSpec GetVehicleById(string id)
        {
            foreach (var vehicle in Fleet) if (vehicle.id == id) return vehicle;
            return Fleet[0];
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
