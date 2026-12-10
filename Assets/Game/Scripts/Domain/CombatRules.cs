using System;

namespace ProjectFreedom.Domain
{
    public class HealthModel
    {
        public float MaxHealth { get; private set; }
        public float CurrentHealth { get; private set; }
        public float MaxShield { get; private set; }
        public float CurrentShield { get; private set; }
        public bool IsDefeated => CurrentHealth <= 0f;

        public HealthModel(float maxHealth = 100f, float maxShield = 50f)
        {
            MaxHealth = Math.Max(1f, maxHealth);
            MaxShield = Math.Max(0f, maxShield);
            CurrentHealth = MaxHealth;
            CurrentShield = MaxShield;
        }

        public float ApplyDamage(float rawDamage)
        {
            if (rawDamage <= 0f || IsDefeated) return 0f;

            float remaining = rawDamage;
            float absorbed = 0f;
            if (CurrentShield > 0f)
            {
                absorbed = Math.Min(CurrentShield, remaining);
                CurrentShield -= absorbed;
                remaining -= absorbed;
            }

            float healthLost = Math.Min(CurrentHealth, remaining);
            CurrentHealth -= healthLost;
            return absorbed + healthLost;
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || IsDefeated) return;
            CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        }

        public void RechargeShield(float amount)
        {
            if (amount <= 0f || IsDefeated || MaxShield <= 0f) return;
            CurrentShield = Math.Min(MaxShield, CurrentShield + amount);
        }

        public void Reset()
        {
            CurrentHealth = MaxHealth;
            CurrentShield = MaxShield;
        }
    }

    [Serializable]
    public struct WeaponStats
    {
        public string id;
        public string displayName;
        public WeaponCategory category;
        public float damage;
        public float fireInterval;
        public int magazineSize;
        public float reloadDuration;
        public float range;
        public float projectileSpeed;
        public float spreadDegrees;
        public int creditCost;

        public static WeaponStats CreateDefault(WeaponCategory category)
        {
            switch (category)
            {
                case WeaponCategory.RapidBlaster:
                    return new WeaponStats
                    {
                        id = "wpn_rapid",
                        displayName = "Pulse Repeater",
                        category = WeaponCategory.RapidBlaster,
                        damage = 14f,
                        fireInterval = 0.12f,
                        magazineSize = 30,
                        reloadDuration = 1.6f,
                        range = 65f,
                        projectileSpeed = 75f,
                        spreadDegrees = 2.6f,
                        creditCost = 300
                    };
                case WeaponCategory.PrecisionBlaster:
                    return new WeaponStats
                    {
                        id = "wpn_precision",
                        displayName = "Vector Rail",
                        category = WeaponCategory.PrecisionBlaster,
                        damage = 55f,
                        fireInterval = 0.75f,
                        magazineSize = 8,
                        reloadDuration = 1.9f,
                        range = 120f,
                        projectileSpeed = 120f,
                        spreadDegrees = 0.25f,
                        creditCost = 450
                    };
                default:
                    return new WeaponStats
                    {
                        id = "wpn_standard",
                        displayName = "Arc Carbine",
                        category = WeaponCategory.StandardBlaster,
                        damage = 25f,
                        fireInterval = 0.28f,
                        magazineSize = 18,
                        reloadDuration = 1.35f,
                        range = 80f,
                        projectileSpeed = 85f,
                        spreadDegrees = 1.1f,
                        creditCost = 0
                    };
            }
        }
    }

    public class WeaponState
    {
        public WeaponStats Stats { get; private set; }
        public int AmmoInClip { get; private set; }
        public bool IsReloading { get; private set; }
        public float ReloadRemaining { get; private set; }
        public float CooldownRemaining { get; private set; }

        public WeaponState(WeaponStats stats)
        {
            Stats = stats;
            AmmoInClip = Math.Max(1, stats.magazineSize);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;

            if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Math.Max(0f, CooldownRemaining - deltaTime);
            }

            if (IsReloading)
            {
                ReloadRemaining -= deltaTime;
                if (ReloadRemaining <= 0f)
                {
                    IsReloading = false;
                    ReloadRemaining = 0f;
                    AmmoInClip = Math.Max(1, Stats.magazineSize);
                }
            }
        }

        public bool CanFire()
        {
            return !IsReloading && CooldownRemaining <= 0f && AmmoInClip > 0;
        }

        public bool TryFire(out float damage)
        {
            if (!CanFire())
            {
                damage = 0f;
                return false;
            }

            AmmoInClip--;
            CooldownRemaining = Math.Max(0.02f, Stats.fireInterval);
            damage = Stats.damage;
            if (AmmoInClip == 0)
            {
                StartReload();
            }
            return true;
        }

        public bool StartReload()
        {
            if (IsReloading || AmmoInClip >= Stats.magazineSize) return false;
            IsReloading = true;
            ReloadRemaining = Math.Max(0.2f, Stats.reloadDuration);
            return true;
        }

        public void CancelReload()
        {
            IsReloading = false;
            ReloadRemaining = 0f;
        }
    }
}
