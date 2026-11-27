using System;
using System.Collections.Generic;
using EffectLib;
using Vintagestory.API.Common;

namespace Alchemy
{
    // Blanket effects per potion tier, for built-in potions only.
    public static class PotionTierEffects
    {
        private static ICoreAPI api;

        public static void Init(ICoreAPI coreApi) => api = coreApi;

        public static string TierOf(AssetLocation source)
        {
            if (source == null || api?.World == null)
                return null;

            CollectibleObject col =
                (CollectibleObject)api.World.GetItem(source) ?? api.World.GetBlock(source);
            if (col == null)
                return null;

            string strength = null;
            col.Variant?.TryGetValue("strength", out strength);
            return strength ?? "weak";
        }

        private static readonly (
            string Stat,
            System.Func<AlchemyConfig, float> Weak,
            System.Func<AlchemyConfig, float> Medium,
            System.Func<AlchemyConfig, float> Strong
        )[] StatTable =
        [
            ("walkspeed", c => c.WeakTierWalkSpeed, c => c.MediumTierWalkSpeed, c => c.StrongTierWalkSpeed),
            ("meleeWeaponsDamage", c => c.WeakTierMeleeDamage, c => c.MediumTierMeleeDamage, c => c.StrongTierMeleeDamage),
            ("rangedWeaponsAcc", c => c.WeakTierRangedAccuracy, c => c.MediumTierRangedAccuracy, c => c.StrongTierRangedAccuracy),
            ("rangedWeaponsDamage", c => c.WeakTierRangedDamage, c => c.MediumTierRangedDamage, c => c.StrongTierRangedDamage),
            ("rangedWeaponsSpeed", c => c.WeakTierRangedSpeed, c => c.MediumTierRangedSpeed, c => c.StrongTierRangedSpeed),
            ("healingeffectivness", c => c.WeakTierHealingEffectiveness, c => c.MediumTierHealingEffectiveness, c => c.StrongTierHealingEffectiveness),
            ("hungerrate", c => c.WeakTierHungerRate, c => c.MediumTierHungerRate, c => c.StrongTierHungerRate),
            ("animalLootDropRate", c => c.WeakTierAnimalLootDrop, c => c.MediumTierAnimalLootDrop, c => c.StrongTierAnimalLootDrop),
            ("animalSeekingRange", c => c.WeakTierAnimalSeekingRange, c => c.MediumTierAnimalSeekingRange, c => c.StrongTierAnimalSeekingRange),
            ("forageDropRate", c => c.WeakTierForageDrop, c => c.MediumTierForageDrop, c => c.StrongTierForageDrop),
            ("wildCropDropRate", c => c.WeakTierWildCropDrop, c => c.MediumTierWildCropDrop, c => c.StrongTierWildCropDrop),
            ("rustyGearDropRate", c => c.WeakTierGearDrop, c => c.MediumTierGearDrop, c => c.StrongTierGearDrop),
            ("vesselContentsDropRate", c => c.WeakTierVesselContentsDrop, c => c.MediumTierVesselContentsDrop, c => c.StrongTierVesselContentsDrop),
            ("miningSpeedMul", c => c.WeakTierMiningSpeed, c => c.MediumTierMiningSpeed, c => c.StrongTierMiningSpeed),
            ("oreDropRate", c => c.WeakTierOreDrop, c => c.MediumTierOreDrop, c => c.StrongTierOreDrop),
            ("maxhealthExtraPoints", c => c.WeakTierMaxHealth, c => c.MediumTierMaxHealth, c => c.StrongTierMaxHealth),
        ];

        private static T Pick<T>(string tier, T weak, T medium, T strong) =>
            tier switch
            {
                "strong" => strong,
                "medium" => medium,
                _ => weak,
            };

        public static void Apply(EffectContext ctx)
        {
            if (ctx.Duration == 0)
                return;

            string tier = TierOf(ctx.Source);
            if (tier == null)
                return;

            AlchemyConfig cfg = AlchemyConfig.Loaded;
            float tierMul = PotionConsumableLogic.GetStrengthMultiplier(tier);
            float mul = tierMul > float.Epsilon ? ctx.PotencyMul / tierMul : 1f;

            foreach (var row in StatTable)
            {
                float value = Pick(tier, row.Weak, row.Medium, row.Strong)(cfg);
                if (Math.Abs(value) > float.Epsilon)
                    ctx.StatModifiers[row.Stat] =
                        ctx.StatModifiers.GetValueOrDefault(row.Stat) + value * mul;
            }

            float health = Pick(tier, cfg.WeakTierHealth, cfg.MediumTierHealth, cfg.StrongTierHealth);
            if (Math.Abs(health) > float.Epsilon)
            {
                ctx.Health += health * mul;
                float tickSec = Pick(
                    tier,
                    cfg.WeakTierHealthTickSec,
                    cfg.MediumTierHealthTickSec,
                    cfg.StrongTierHealthTickSec
                );
                if (ctx.TickSec == 0 && tickSec > 0)
                    ctx.TickSec = tickSec;
            }
        }

        public static (float damage, float intox, float psych, float satLoss) DrinkingSideEffects(
            string tier
        )
        {
            if (tier == null)
                return (0f, 0f, 0f, 0f);

            AlchemyConfig c = AlchemyConfig.Loaded;
            return Pick(
                tier,
                (c.WeakTierDrinkingDamage, c.WeakTierDrinkingIntoxication, c.WeakTierDrinkingPsychedelic, c.WeakTierDrinkingSaturationLoss),
                (c.MediumTierDrinkingDamage, c.MediumTierDrinkingIntoxication, c.MediumTierDrinkingPsychedelic, c.MediumTierDrinkingSaturationLoss),
                (c.StrongTierDrinkingDamage, c.StrongTierDrinkingIntoxication, c.StrongTierDrinkingPsychedelic, c.StrongTierDrinkingSaturationLoss)
            );
        }
    }
}
