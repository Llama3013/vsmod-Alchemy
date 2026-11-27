using System.Linq;
using System.Reflection;
using Vintagestory.API.Datastructures;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Alchemy
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    public class AlchemyConfig
    {
        public static AlchemyConfig Loaded { get; set; } = new AlchemyConfig();

        private static readonly PropertyInfo[] SyncProps =
        [
            .. typeof(AlchemyConfig)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite),
        ];

        public void WriteToWorldConfig(ITreeAttribute cfg)
        {
            foreach (PropertyInfo prop in SyncProps)
            {
                switch (prop.GetValue(this))
                {
                    case bool b:
                        cfg.SetBool(prop.Name, b);
                        break;
                    case int i:
                        cfg.SetInt(prop.Name, i);
                        break;
                    case float f:
                        cfg.SetFloat(prop.Name, f);
                        break;
                    case string s:
                        cfg.SetString(prop.Name, s);
                        break;
                }
            }

            WriteDynamicWorldConfig(cfg);
        }

        // I just create dynamic config for patches to understand when batches of config are set
        private void WriteDynamicWorldConfig(ITreeAttribute cfg)
        {
            cfg.SetBool(
                "AnyPotionEnabled",
                PotionDefinitions.All.Any(def =>
                    !def.Utility && PotionDefinitions.IsEnabled(this, def)
                )
            );

            cfg.SetBool(
                "AnyUtilityPotionEnabled",
                PotionDefinitions.All.Any(def =>
                    def.Utility && PotionDefinitions.IsEnabled(this, def)
                )
            );

            cfg.SetBool("AnyPotionStrengthEnabled", AllowMediumPotions || AllowStrongPotions);

            cfg.SetBool(
                "AnyFlaskSizeEnabled",
                AllowSmallFlasks || AllowMediumFlasks || AllowLargeFlasks
            );
        }

        public AlchemyConfigSyncPacket ToSyncPacket()
        {
            AlchemyConfigSyncPacket packet = new();
            foreach (PropertyInfo prop in SyncProps)
            {
                switch (prop.GetValue(this))
                {
                    case bool b:
                        packet.Bools[prop.Name] = b;
                        break;
                    case int i:
                        packet.Ints[prop.Name] = i;
                        break;
                    case float f:
                        packet.Floats[prop.Name] = f;
                        break;
                    case string s:
                        packet.Strings[prop.Name] = s;
                        break;
                }
            }
            return packet;
        }

        public void ApplySyncPacket(AlchemyConfigSyncPacket packet)
        {
            foreach (PropertyInfo prop in SyncProps)
            {
                if (prop.PropertyType == typeof(bool) && packet.Bools.TryGetValue(prop.Name, out bool b))
                    prop.SetValue(this, b);
                else if (prop.PropertyType == typeof(int) && packet.Ints.TryGetValue(prop.Name, out int i))
                    prop.SetValue(this, i);
                else if (prop.PropertyType == typeof(float) && packet.Floats.TryGetValue(prop.Name, out float f))
                    prop.SetValue(this, f);
                else if (prop.PropertyType == typeof(string) && packet.Strings.TryGetValue(prop.Name, out string s))
                    prop.SetValue(this, s);
            }
        }

        public string Comment { get; } =
            "Set any potions you want to Allow to true. This will remove them from the multiplayer/singleplayer server. Make sure to remove any potions/potion bases that are in your world before disabling otherwise the world will provide some errors that can probably be ignored. Changing this field won't do anything.";
        public bool AllowRecallPotion { get; set; } = true;
        public bool AllowGlowPotion { get; set; } = true;
        public bool AllowWaterBreathePotion { get; set; } = true;
        public bool AllowColdResistPotion { get; set; } = true;
        public bool AllowNutritionPotion { get; set; } = true;
        public bool AllowTemporalPotion { get; set; } = true;
        public bool AllowReshapePotion { get; set; } = true;
        public bool AllowGrowPotion { get; set; } = true;
        public bool AllowShrinkPotion { get; set; } = true;

        public bool AllowArcherPotion { get; set; } = true;
        public bool AllowHealingEffectPotion { get; set; } = true;
        public bool AllowHungerEnhancePotion { get; set; } = true;
        public bool AllowHungerSupressPotion { get; set; } = true;
        public bool AllowHunterPotion { get; set; } = true;
        public bool AllowLooterPotion { get; set; } = true;
        public bool AllowMeleePotion { get; set; } = true;
        public bool AllowMiningPotion { get; set; } = true;
        public bool AllowPoisonPotion { get; set; } = true;
        public bool AllowPredatorPotion { get; set; } = true;
        public bool AllowRegenPotion { get; set; } = true;
        public bool AllowScentMaskPotion { get; set; } = true;
        public bool AllowSpeedPotion { get; set; } = true;
        public bool AllowVitalityPotion { get; set; } = true;
        public bool AllowReshapePotionRecipe { get; set; } = true;
        public bool AllowGrowPotionRecipe { get; set; } = true;
        public bool AllowShrinkPotionRecipe { get; set; } = true;
        public bool AllowToxicMushrooms { get; set; } = true;
        public bool AllowPsychedelicMushrooms { get; set; } = true;

        public bool RecallPotionStrongRecipe { get; set; } = true;
        public bool GlowPotionStrongRecipe { get; set; } = false;
        public bool WaterBreathePotionStrongRecipe { get; set; } = false;
        public bool ColdResistPotionStrongRecipe { get; set; } = false;
        public bool NutritionPotionStrongRecipe { get; set; } = false;
        public bool TemporalPotionStrongRecipe { get; set; } = true;
        public bool ReshapePotionStrongRecipe { get; set; } = true;
        public bool GrowPotionStrongRecipe { get; set; } = false;
        public bool ShrinkPotionStrongRecipe { get; set; } = false;
        public bool FallPotionStrongRecipe { get; set; } = false;
        public bool ClimbPotionStrongRecipe { get; set; } = false;

        public bool AllowHerbballs { get; set; } = true;
        public bool AllowMediumPotions { get; set; } = true;
        public bool AllowStrongPotions { get; set; } = true;

        // public bool AllowCuttings { get; set; } = true;

        public bool AllowClayFlasks { get; set; } = true;
        public bool AllowSmallFlasks { get; set; } = true;
        public bool AllowMediumFlasks { get; set; } = true;
        public bool AllowLargeFlasks { get; set; } = true;
        public bool AllowGlassThrowableFlasks { get; set; } = true;
        public bool AllowClayThrowableFlasks { get; set; } = true;
        public bool AllowAcidAsPotion { get; set; } = true;

        public bool AllowHerbRackMolds { get; set; } = true;
        public bool AllowHerbRacks { get; set; } = true;

        public bool AllowPotionBrewingCauldron { get; set; } = true;
        public bool AllowCauldronInVanillaFirepit { get; set; } = false;

        // public bool AllowPotionBrewingCauldronMold { get; set; } = true;

        // public bool AllowDecorativeRacks { get; set; } = true;

        public bool AllowWeaponCoating { get; set; } = true;
        public bool AllowBarrelCoating { get; set; } = true;
        public bool AllowVanillaContainerDrinking { get; set; } = false;
        public bool OnlyOnePotionAtATime { get; set; } = false;
        public bool SideEffectStrengthMultiplier { get; set; } = true;

        public bool AllowPotionExclusivity { get; set; } = false;

        public string ArcherPotionGroup { get; set; } = "combat";
        public string MeleePotionGroup { get; set; } = "combat";
        public string VitalityPotionGroup { get; set; } = "combat";
        public string SpeedPotionGroup { get; set; } = "combat";

        public string HungerEnhancePotionGroup { get; set; } = "survival";
        public string HungerSupressPotionGroup { get; set; } = "survival";
        public string HealingEffectPotionGroup { get; set; } = "survival";
        public string RegenPotionGroup { get; set; } = "survival";

        public string HunterPotionGroup { get; set; } = "utility";
        public string PredatorPotionGroup { get; set; } = "utility";
        public string ScentMaskPotionGroup { get; set; } = "utility";
        public string LooterPotionGroup { get; set; } = "utility";
        public string MiningPotionGroup { get; set; } = "utility";

        public string NutritionPotionGroup { get; set; } = "special";
        public string GlowPotionGroup { get; set; } = "special";
        public string WaterBreathePotionGroup { get; set; } = "special";
        public string ColdResistPotionGroup { get; set; } = "special";
        public string FallPotionGroup { get; set; } = "special";
        public string ClimbPotionGroup { get; set; } = "special";
        public string FlightPotionGroup { get; set; } = "special";

        public string TemporalPotionGroup { get; set; } = "solo";
        public string RecallPotionGroup { get; set; } = "solo";
        public string ReshapePotionGroup { get; set; } = "solo";

        public string PoisonPotionGroup { get; set; } = "none";
        public string GrowPotionGroup { get; set; } = "none";
        public string ShrinkPotionGroup { get; set; } = "none";

        public bool ArcherPotionResetsEffects { get; set; } = false;
        public bool HealingEffectPotionResetsEffects { get; set; } = false;
        public bool HungerEnhancePotionResetsEffects { get; set; } = true;
        public bool HungerSupressPotionResetsEffects { get; set; } = false;
        public bool HunterPotionResetsEffects { get; set; } = false;
        public bool LooterPotionResetsEffects { get; set; } = false;
        public bool MeleePotionResetsEffects { get; set; } = false;
        public bool MiningPotionResetsEffects { get; set; } = false;
        public bool PoisonPotionResetsEffects { get; set; } = false;
        public bool PredatorPotionResetsEffects { get; set; } = false;
        public bool RegenPotionResetsEffects { get; set; } = false;
        public bool ScentMaskPotionResetsEffects { get; set; } = false;
        public bool SpeedPotionResetsEffects { get; set; } = false;
        public bool VitalityPotionResetsEffects { get; set; } = false;
        public bool RecallPotionResetsEffects { get; set; } = false;
        public bool GlowPotionResetsEffects { get; set; } = false;
        public bool WaterBreathePotionResetsEffects { get; set; } = false;
        public bool ColdResistPotionResetsEffects { get; set; } = false;
        public bool NutritionPotionResetsEffects { get; set; } = false;
        public bool TemporalPotionResetsEffects { get; set; } = false;
        public bool ReshapePotionResetsEffects { get; set; } = false;
        public bool GrowPotionResetsEffects { get; set; } = false;
        public bool ShrinkPotionResetsEffects { get; set; } = false;
        public bool FallPotionResetsEffects { get; set; } = false;
        public bool ClimbPotionResetsEffects { get; set; } = false;
        public bool FlightPotionResetsEffects { get; set; } = false;

        public bool ArcherPotionReplaceIfActive { get; set; } = false;
        public bool HealingEffectPotionReplaceIfActive { get; set; } = false;
        public bool HungerEnhancePotionReplaceIfActive { get; set; } = false;
        public bool HungerSupressPotionReplaceIfActive { get; set; } = false;
        public bool HunterPotionReplaceIfActive { get; set; } = false;
        public bool LooterPotionReplaceIfActive { get; set; } = false;
        public bool MeleePotionReplaceIfActive { get; set; } = false;
        public bool MiningPotionReplaceIfActive { get; set; } = false;
        public bool PoisonPotionReplaceIfActive { get; set; } = false;
        public bool PredatorPotionReplaceIfActive { get; set; } = false;
        public bool RegenPotionReplaceIfActive { get; set; } = false;
        public bool ScentMaskPotionReplaceIfActive { get; set; } = false;
        public bool SpeedPotionReplaceIfActive { get; set; } = false;
        public bool VitalityPotionReplaceIfActive { get; set; } = false;
        public bool RecallPotionReplaceIfActive { get; set; } = false;
        public bool GlowPotionReplaceIfActive { get; set; } = false;
        public bool WaterBreathePotionReplaceIfActive { get; set; } = false;
        public bool ColdResistPotionReplaceIfActive { get; set; } = false;
        public bool NutritionPotionReplaceIfActive { get; set; } = false;
        public bool TemporalPotionReplaceIfActive { get; set; } = false;
        public bool ReshapePotionReplaceIfActive { get; set; } = false;
        public bool GrowPotionReplaceIfActive { get; set; } = false;
        public bool ShrinkPotionReplaceIfActive { get; set; } = false;
        public bool FallPotionReplaceIfActive { get; set; } = false;
        public bool ClimbPotionReplaceIfActive { get; set; } = false;
        public bool FlightPotionReplaceIfActive { get; set; } = false;

        public bool ArcherPotionScalesDuration { get; set; } = true;
        public bool HealingEffectPotionScalesDuration { get; set; } = true;
        public bool HungerEnhancePotionScalesDuration { get; set; } = true;
        public bool HungerSupressPotionScalesDuration { get; set; } = true;
        public bool HunterPotionScalesDuration { get; set; } = true;
        public bool LooterPotionScalesDuration { get; set; } = true;
        public bool MeleePotionScalesDuration { get; set; } = true;
        public bool MiningPotionScalesDuration { get; set; } = true;
        public bool PoisonPotionScalesDuration { get; set; } = false;
        public bool PredatorPotionScalesDuration { get; set; } = true;
        public bool RegenPotionScalesDuration { get; set; } = false;
        public bool ScentMaskPotionScalesDuration { get; set; } = true;
        public bool SpeedPotionScalesDuration { get; set; } = true;
        public bool VitalityPotionScalesDuration { get; set; } = true;

        public bool AllowDrinkingArcher { get; set; } = true;
        public bool AllowDrinkingHealingEffect { get; set; } = true;
        public bool AllowDrinkingHungerEnhance { get; set; } = true;
        public bool AllowDrinkingHungerSupress { get; set; } = true;
        public bool AllowDrinkingHunter { get; set; } = true;
        public bool AllowDrinkingLooter { get; set; } = true;
        public bool AllowDrinkingMelee { get; set; } = true;
        public bool AllowDrinkingMining { get; set; } = true;
        public bool AllowDrinkingPoison { get; set; } = true;
        public bool AllowDrinkingPredator { get; set; } = true;
        public bool AllowDrinkingRegen { get; set; } = true;
        public bool AllowDrinkingScentMask { get; set; } = true;
        public bool AllowDrinkingSpeed { get; set; } = true;
        public bool AllowDrinkingVitality { get; set; } = true;
        public bool AllowDrinkingRecall { get; set; } = true;
        public bool AllowDrinkingGlow { get; set; } = true;
        public bool AllowDrinkingWaterBreathe { get; set; } = true;
        public bool AllowDrinkingColdResist { get; set; } = true;
        public bool AllowDrinkingNutrition { get; set; } = true;
        public bool AllowDrinkingTemporal { get; set; } = true;
        public bool AllowDrinkingReshape { get; set; } = true;
        public bool AllowDrinkingGrow { get; set; } = true;
        public bool AllowDrinkingShrink { get; set; } = true;
        public bool AllowDrinkingFall { get; set; } = true;
        public bool AllowDrinkingClimb { get; set; } = true;
        public bool AllowDrinkingFlight { get; set; } = true;

        public bool AllowThrowingArcher { get; set; } = false;
        public bool AllowThrowingHealingEffect { get; set; } = false;
        public bool AllowThrowingHungerEnhance { get; set; } = false;
        public bool AllowThrowingHungerSupress { get; set; } = false;
        public bool AllowThrowingHunter { get; set; } = false;
        public bool AllowThrowingLooter { get; set; } = false;
        public bool AllowThrowingMelee { get; set; } = false;
        public bool AllowThrowingMining { get; set; } = false;
        public bool AllowThrowingPoison { get; set; } = true;
        public bool AllowThrowingPredator { get; set; } = false;
        public bool AllowThrowingRegen { get; set; } = true;
        public bool AllowThrowingScentMask { get; set; } = false;
        public bool AllowThrowingSpeed { get; set; } = false;
        public bool AllowThrowingVitality { get; set; } = false;
        public bool AllowThrowingRecall { get; set; } = false;
        public bool AllowThrowingGlow { get; set; } = false;
        public bool AllowThrowingWaterBreathe { get; set; } = false;
        public bool AllowThrowingColdResist { get; set; } = false;
        public bool AllowThrowingNutrition { get; set; } = false;
        public bool AllowThrowingTemporal { get; set; } = false;
        public bool AllowThrowingReshape { get; set; } = false;
        public bool AllowThrowingGrow { get; set; } = false;
        public bool AllowThrowingShrink { get; set; } = false;
        public bool AllowThrowingFall { get; set; } = false;
        public bool AllowThrowingClimb { get; set; } = false;
        public bool AllowThrowingFlight { get; set; } = false;

        public bool AllowCoatingArcher { get; set; } = false;
        public bool AllowCoatingHealingEffect { get; set; } = false;
        public bool AllowCoatingHungerEnhance { get; set; } = false;
        public bool AllowCoatingHungerSupress { get; set; } = false;
        public bool AllowCoatingHunter { get; set; } = false;
        public bool AllowCoatingLooter { get; set; } = false;
        public bool AllowCoatingMelee { get; set; } = false;
        public bool AllowCoatingMining { get; set; } = false;
        public bool AllowCoatingPoison { get; set; } = true;
        public bool AllowCoatingPredator { get; set; } = false;
        public bool AllowCoatingRegen { get; set; } = true;
        public bool AllowCoatingScentMask { get; set; } = false;
        public bool AllowCoatingSpeed { get; set; } = false;
        public bool AllowCoatingVitality { get; set; } = false;
        public bool AllowCoatingRecall { get; set; } = false;
        public bool AllowCoatingGlow { get; set; } = false;
        public bool AllowCoatingWaterBreathe { get; set; } = false;
        public bool AllowCoatingColdResist { get; set; } = false;
        public bool AllowCoatingNutrition { get; set; } = false;
        public bool AllowCoatingTemporal { get; set; } = false;
        public bool AllowCoatingReshape { get; set; } = false;
        public bool AllowCoatingGrow { get; set; } = false;
        public bool AllowCoatingShrink { get; set; } = false;
        public bool AllowCoatingFall { get; set; } = false;
        public bool AllowCoatingClimb { get; set; } = false;
        public bool AllowCoatingFlight { get; set; } = false;


        public bool AllowFallPotion { get; set; } = true;
        public bool AllowFallPotionRecipe { get; set; } = true;
        public float FallPotionDamageReduction { get; set; } = 0.75f;
        public int FallPotionDuration { get; set; } = 600;

        public bool AllowClimbPotion { get; set; } = true;
        public bool AllowClimbPotionRecipe { get; set; } = true;
        public int ClimbPotionDuration { get; set; } = 300;

        public bool AllowFlightPotion { get; set; } = true;
        public int FlightPotionDuration { get; set; } = 300;

        public float WeakPotionMultiplier { get; set; } = 1.0f;
        public float MediumPotionMultiplier { get; set; } = 2.0f;
        public float StrongPotionMultiplier { get; set; } = 3.0f;

        public float WeakPotionDurationMultiplier { get; set; } = 0.75f;
        public float MediumPotionDurationMultiplier { get; set; } = 1.0f;
        public float StrongPotionDurationMultiplier { get; set; } = 2.0f;

        public float ArcherPotionAcc { get; set; } = 0.05f;
        public float ArcherPotionDamage { get; set; } = 0.2f;
        public float ArcherPotionSpeed { get; set; } = 0.2f;
        public int ArcherPotionDuration { get; set; } = 600;
        public float HealingEffectPotionValue { get; set; } = 0.3f;
        public int HealingEffectPotionDuration { get; set; } = 600;
        public float HungerEnhancePotionValue { get; set; } = 0.3f;
        public int HungerEnhancePotionDuration { get; set; } = 600;
        public float HungerSupressPotionValue { get; set; } = -0.3f;
        public int HungerSupressPotionDuration { get; set; } = 600;
        public float HunterPotionAnimalDrop { get; set; } = 0.2f;
        public float HunterPotionAnimalSeek { get; set; } = -0.05f;
        public float HunterPotionForageDrop { get; set; } = 0.2f;
        public float HunterPotionWildDrop { get; set; } = 0.2f;
        public int HunterPotionDuration { get; set; } = 600;
        public float LooterPotionForageDrop { get; set; } = 0.2f;
        public float LooterPotionGearDrop { get; set; } = 0.2f;
        public float LooterPotionVesselContentDrop { get; set; } = 0.3f;
        public float LooterPotionWildDrop { get; set; } = 0.2f;
        public int LooterPotionDuration { get; set; } = 600;
        public float MeleePotionDamage { get; set; } = 0.3f;
        public int MeleePotionDuration { get; set; } = 600;
        public float MiningPotionSpeed { get; set; } = 0.3f;
        public float MiningPotionOreDrop { get; set; } = 0.15f;
        public int MiningPotionDuration { get; set; } = 600;
        public float PoisonPotionHealth { get; set; } = -0.5f;
        public float PoisonPotionTickSec { get; set; } = 3f;
        public int PoisonPotionDuration { get; set; } = 30;
        public float PredatorPotionAnimalSeek { get; set; } = 0.4f;
        public int PredatorPotionDuration { get; set; } = 600;
        public float RegenPotionHealth { get; set; } = 0.5f;
        public float RegenPotionTickSec { get; set; } = 3f;
        public int RegenPotionDuration { get; set; } = 30;
        public float ScentMaskPotionAnimalSeek { get; set; } = -0.2f;
        public int ScentMaskPotionDuration { get; set; } = 600;
        public float SpeedPotionValue { get; set; } = 0.25f;
        public int SpeedPotionDuration { get; set; } = 300;
        public float VitalityPotionMaxHealth { get; set; } = 0.25f;
        public int VitalityPotionDuration { get; set; } = 300;
        public int GlowPotionDuration { get; set; } = 1000;
        public int WaterBreathePotionDuration { get; set; } = 1000;
        public int ColdResistPotionDuration { get; set; } = 1000;
        public float NutritionPotionRetainedNutrition { get; set; } = 0.9f;
        public float StabilityPotionTemporalStabilityGain { get; set; } = 0.2f;
        public int GlowPotionStrength { get; set; } = 15;

        public float GrowPotionSizeChange { get; set; } = 0.5f;
        public float ShrinkPotionSizeChange { get; set; } = -0.5f;
        public float GrowShrinkMinHeight { get; set; } = 0.5f;
        public float GrowShrinkMaxHeight { get; set; } = 3.0f;

        public int WeaponCoatCharges { get; set; } = 5;
        public float WeaponCoatEffectMultiplier { get; set; } = 0.9f;
        public float WeaponCoatApplyTime { get; set; } = 2f;
        public float PotionDrinkTime { get; set; } = 1.5f;
        public float PotionEatTime { get; set; } = 1.5f;
        public bool ScalePotionTimeWithHealing { get; set; } = false;
        public float PotionConsumeMaxTimeMultiplier { get; set; } = 3.0f;

        public float PotionConsumeLitres { get; set; } = 0.25f;
        public float PotionDrinkCheckLitres { get; set; } = 0.24f;
        public float WeaponCoatConsumeLitres { get; set; } = 0.25f;
        public float WeaponCoatCheckLitres { get; set; } = 0.24f;

        // Weapons are matched by vanilla item/block tags (comma-separated); arrows as of VS 1.22.7 have no
        // reliable tag of their own, so projectiles are matched by wildcard item code instead.
        public string CoatableWeaponTags { get; set; } = "weapon-melee";
        public string CoatableProjectilesCodes { get; set; } = "*arrow*";

        public float ThrowableFlaskSplashRadius { get; set; } = 2.5f;
        public float ThrowableFlaskEffectMultiplier { get; set; } = 0.5f;

        public float DrinkingPotionIntoxicationAmount { get; set; } = 0f;
        public float DrinkingPotionPsychedelicAmount { get; set; } = 0f;
        public float DrinkingPotionSaturationLossAmount { get; set; } = 0f;
        public float DrinkingPotionDamageAmount { get; set; } = 0f;

        // Tier blanket effects (all built-in potions of that tier, not scaled by strength)
        // Weak
        public float WeakTierWalkSpeed { get; set; } = 0f;
        public float WeakTierMeleeDamage { get; set; } = 0f;
        public float WeakTierRangedAccuracy { get; set; } = 0f;
        public float WeakTierRangedDamage { get; set; } = 0f;
        public float WeakTierRangedSpeed { get; set; } = 0f;
        public float WeakTierHealingEffectiveness { get; set; } = 0f;
        public float WeakTierHungerRate { get; set; } = 0f;
        public float WeakTierAnimalLootDrop { get; set; } = 0f;
        public float WeakTierAnimalSeekingRange { get; set; } = 0f;
        public float WeakTierForageDrop { get; set; } = 0f;
        public float WeakTierWildCropDrop { get; set; } = 0f;
        public float WeakTierGearDrop { get; set; } = 0f;
        public float WeakTierVesselContentsDrop { get; set; } = 0f;
        public float WeakTierMiningSpeed { get; set; } = 0f;
        public float WeakTierOreDrop { get; set; } = 0f;
        public float WeakTierMaxHealth { get; set; } = 0f;
        public float WeakTierHealth { get; set; } = 0f;
        public float WeakTierHealthTickSec { get; set; } = 0f;
        public float WeakTierDrinkingDamage { get; set; } = 0f;
        public float WeakTierDrinkingIntoxication { get; set; } = 0f;
        public float WeakTierDrinkingPsychedelic { get; set; } = 0f;
        public float WeakTierDrinkingSaturationLoss { get; set; } = 0f;

        // Medium
        public float MediumTierWalkSpeed { get; set; } = 0f;
        public float MediumTierMeleeDamage { get; set; } = 0f;
        public float MediumTierRangedAccuracy { get; set; } = 0f;
        public float MediumTierRangedDamage { get; set; } = 0f;
        public float MediumTierRangedSpeed { get; set; } = 0f;
        public float MediumTierHealingEffectiveness { get; set; } = 0f;
        public float MediumTierHungerRate { get; set; } = 0f;
        public float MediumTierAnimalLootDrop { get; set; } = 0f;
        public float MediumTierAnimalSeekingRange { get; set; } = 0f;
        public float MediumTierForageDrop { get; set; } = 0f;
        public float MediumTierWildCropDrop { get; set; } = 0f;
        public float MediumTierGearDrop { get; set; } = 0f;
        public float MediumTierVesselContentsDrop { get; set; } = 0f;
        public float MediumTierMiningSpeed { get; set; } = 0f;
        public float MediumTierOreDrop { get; set; } = 0f;
        public float MediumTierMaxHealth { get; set; } = 0f;
        public float MediumTierHealth { get; set; } = 0f;
        public float MediumTierHealthTickSec { get; set; } = 0f;
        public float MediumTierDrinkingDamage { get; set; } = 0f;
        public float MediumTierDrinkingIntoxication { get; set; } = 0f;
        public float MediumTierDrinkingPsychedelic { get; set; } = 0f;
        public float MediumTierDrinkingSaturationLoss { get; set; } = 0f;

        // Strong
        public float StrongTierWalkSpeed { get; set; } = 0f;
        public float StrongTierMeleeDamage { get; set; } = 0f;
        public float StrongTierRangedAccuracy { get; set; } = 0f;
        public float StrongTierRangedDamage { get; set; } = 0f;
        public float StrongTierRangedSpeed { get; set; } = 0f;
        public float StrongTierHealingEffectiveness { get; set; } = 0f;
        public float StrongTierHungerRate { get; set; } = 0f;
        public float StrongTierAnimalLootDrop { get; set; } = 0f;
        public float StrongTierAnimalSeekingRange { get; set; } = 0f;
        public float StrongTierForageDrop { get; set; } = 0f;
        public float StrongTierWildCropDrop { get; set; } = 0f;
        public float StrongTierGearDrop { get; set; } = 0f;
        public float StrongTierVesselContentsDrop { get; set; } = 0f;
        public float StrongTierMiningSpeed { get; set; } = 0f;
        public float StrongTierOreDrop { get; set; } = 0f;
        public float StrongTierMaxHealth { get; set; } = 0f;
        public float StrongTierHealth { get; set; } = 0f;
        public float StrongTierHealthTickSec { get; set; } = 0f;
        public float StrongTierDrinkingDamage { get; set; } = 0f;
        public float StrongTierDrinkingIntoxication { get; set; } = 0f;
        public float StrongTierDrinkingPsychedelic { get; set; } = 0f;
        public float StrongTierDrinkingSaturationLoss { get; set; } = 0f;

        // Archer
        public float ArcherPotionWalkSpeed { get; set; } = 0f;
        public float ArcherPotionMeleeDamage { get; set; } = 0f;
        public float ArcherPotionHealingEffectiveness { get; set; } = 0f;
        public float ArcherPotionHungerRate { get; set; } = 0f;
        public float ArcherPotionAnimalLootDrop { get; set; } = 0f;
        public float ArcherPotionAnimalSeekingRange { get; set; } = 0f;
        public float ArcherPotionForageDrop { get; set; } = 0f;
        public float ArcherPotionWildCropDrop { get; set; } = 0f;
        public float ArcherPotionGearDrop { get; set; } = 0f;
        public float ArcherPotionVesselContentsDrop { get; set; } = 0f;
        public float ArcherPotionMiningSpeed { get; set; } = 0f;
        public float ArcherPotionOreDrop { get; set; } = 0f;
        public float ArcherPotionMaxHealth { get; set; } = 0f;
        public float ArcherPotionHealth { get; set; } = 0f;
        public float ArcherPotionHealthTickSec { get; set; } = 0f;

        // HealingEffect
        public float HealingEffectPotionWalkSpeed { get; set; } = 0f;
        public float HealingEffectPotionMeleeDamage { get; set; } = 0f;
        public float HealingEffectPotionRangedAccuracy { get; set; } = 0f;
        public float HealingEffectPotionRangedDamage { get; set; } = 0f;
        public float HealingEffectPotionRangedSpeed { get; set; } = 0f;
        public float HealingEffectPotionHungerRate { get; set; } = 0f;
        public float HealingEffectPotionAnimalLootDrop { get; set; } = 0f;
        public float HealingEffectPotionAnimalSeekingRange { get; set; } = 0f;
        public float HealingEffectPotionForageDrop { get; set; } = 0f;
        public float HealingEffectPotionWildCropDrop { get; set; } = 0f;
        public float HealingEffectPotionGearDrop { get; set; } = 0f;
        public float HealingEffectPotionVesselContentsDrop { get; set; } = 0f;
        public float HealingEffectPotionMiningSpeed { get; set; } = 0f;
        public float HealingEffectPotionOreDrop { get; set; } = 0f;
        public float HealingEffectPotionMaxHealth { get; set; } = 0f;
        public float HealingEffectPotionHealth { get; set; } = 0f;
        public float HealingEffectPotionHealthTickSec { get; set; } = 0f;

        // HungerEnhance
        public float HungerEnhancePotionWalkSpeed { get; set; } = 0f;
        public float HungerEnhancePotionMeleeDamage { get; set; } = 0f;
        public float HungerEnhancePotionRangedAccuracy { get; set; } = 0f;
        public float HungerEnhancePotionRangedDamage { get; set; } = 0f;
        public float HungerEnhancePotionRangedSpeed { get; set; } = 0f;
        public float HungerEnhancePotionHealingEffectiveness { get; set; } = 0f;
        public float HungerEnhancePotionAnimalLootDrop { get; set; } = 0f;
        public float HungerEnhancePotionAnimalSeekingRange { get; set; } = 0f;
        public float HungerEnhancePotionForageDrop { get; set; } = 0f;
        public float HungerEnhancePotionWildCropDrop { get; set; } = 0f;
        public float HungerEnhancePotionGearDrop { get; set; } = 0f;
        public float HungerEnhancePotionVesselContentsDrop { get; set; } = 0f;
        public float HungerEnhancePotionMiningSpeed { get; set; } = 0f;
        public float HungerEnhancePotionOreDrop { get; set; } = 0f;
        public float HungerEnhancePotionMaxHealth { get; set; } = 0f;
        public float HungerEnhancePotionHealth { get; set; } = 0f;
        public float HungerEnhancePotionHealthTickSec { get; set; } = 0f;

        // HungerSupress
        public float HungerSupressPotionWalkSpeed { get; set; } = 0f;
        public float HungerSupressPotionMeleeDamage { get; set; } = 0f;
        public float HungerSupressPotionRangedAccuracy { get; set; } = 0f;
        public float HungerSupressPotionRangedDamage { get; set; } = 0f;
        public float HungerSupressPotionRangedSpeed { get; set; } = 0f;
        public float HungerSupressPotionHealingEffectiveness { get; set; } = 0f;
        public float HungerSupressPotionAnimalLootDrop { get; set; } = 0f;
        public float HungerSupressPotionAnimalSeekingRange { get; set; } = 0f;
        public float HungerSupressPotionForageDrop { get; set; } = 0f;
        public float HungerSupressPotionWildCropDrop { get; set; } = 0f;
        public float HungerSupressPotionGearDrop { get; set; } = 0f;
        public float HungerSupressPotionVesselContentsDrop { get; set; } = 0f;
        public float HungerSupressPotionMiningSpeed { get; set; } = 0f;
        public float HungerSupressPotionOreDrop { get; set; } = 0f;
        public float HungerSupressPotionMaxHealth { get; set; } = 0f;
        public float HungerSupressPotionHealth { get; set; } = 0f;
        public float HungerSupressPotionHealthTickSec { get; set; } = 0f;

        // Hunter
        public float HunterPotionWalkSpeed { get; set; } = 0f;
        public float HunterPotionMeleeDamage { get; set; } = 0f;
        public float HunterPotionRangedAccuracy { get; set; } = 0f;
        public float HunterPotionRangedDamage { get; set; } = 0f;
        public float HunterPotionRangedSpeed { get; set; } = 0f;
        public float HunterPotionHealingEffectiveness { get; set; } = 0f;
        public float HunterPotionHungerRate { get; set; } = 0f;
        public float HunterPotionGearDrop { get; set; } = 0f;
        public float HunterPotionVesselContentsDrop { get; set; } = 0f;
        public float HunterPotionMiningSpeed { get; set; } = 0f;
        public float HunterPotionOreDrop { get; set; } = 0f;
        public float HunterPotionMaxHealth { get; set; } = 0f;
        public float HunterPotionHealth { get; set; } = 0f;
        public float HunterPotionHealthTickSec { get; set; } = 0f;

        // Looter
        public float LooterPotionWalkSpeed { get; set; } = 0f;
        public float LooterPotionMeleeDamage { get; set; } = 0f;
        public float LooterPotionRangedAccuracy { get; set; } = 0f;
        public float LooterPotionRangedDamage { get; set; } = 0f;
        public float LooterPotionRangedSpeed { get; set; } = 0f;
        public float LooterPotionHealingEffectiveness { get; set; } = 0f;
        public float LooterPotionHungerRate { get; set; } = 0f;
        public float LooterPotionAnimalLootDrop { get; set; } = 0f;
        public float LooterPotionAnimalSeekingRange { get; set; } = 0f;
        public float LooterPotionMiningSpeed { get; set; } = 0f;
        public float LooterPotionOreDrop { get; set; } = 0f;
        public float LooterPotionMaxHealth { get; set; } = 0f;
        public float LooterPotionHealth { get; set; } = 0f;
        public float LooterPotionHealthTickSec { get; set; } = 0f;

        // Melee
        public float MeleePotionWalkSpeed { get; set; } = 0f;
        public float MeleePotionRangedAccuracy { get; set; } = 0f;
        public float MeleePotionRangedDamage { get; set; } = 0f;
        public float MeleePotionRangedSpeed { get; set; } = 0f;
        public float MeleePotionHealingEffectiveness { get; set; } = 0f;
        public float MeleePotionHungerRate { get; set; } = 0f;
        public float MeleePotionAnimalLootDrop { get; set; } = 0f;
        public float MeleePotionAnimalSeekingRange { get; set; } = 0f;
        public float MeleePotionForageDrop { get; set; } = 0f;
        public float MeleePotionWildCropDrop { get; set; } = 0f;
        public float MeleePotionGearDrop { get; set; } = 0f;
        public float MeleePotionVesselContentsDrop { get; set; } = 0f;
        public float MeleePotionMiningSpeed { get; set; } = 0f;
        public float MeleePotionOreDrop { get; set; } = 0f;
        public float MeleePotionMaxHealth { get; set; } = 0f;
        public float MeleePotionHealth { get; set; } = 0f;
        public float MeleePotionHealthTickSec { get; set; } = 0f;

        // Mining
        public float MiningPotionWalkSpeed { get; set; } = 0f;
        public float MiningPotionMeleeDamage { get; set; } = 0f;
        public float MiningPotionRangedAccuracy { get; set; } = 0f;
        public float MiningPotionRangedDamage { get; set; } = 0f;
        public float MiningPotionRangedSpeed { get; set; } = 0f;
        public float MiningPotionHealingEffectiveness { get; set; } = 0f;
        public float MiningPotionHungerRate { get; set; } = 0f;
        public float MiningPotionAnimalLootDrop { get; set; } = 0f;
        public float MiningPotionAnimalSeekingRange { get; set; } = 0f;
        public float MiningPotionForageDrop { get; set; } = 0f;
        public float MiningPotionWildCropDrop { get; set; } = 0f;
        public float MiningPotionGearDrop { get; set; } = 0f;
        public float MiningPotionVesselContentsDrop { get; set; } = 0f;
        public float MiningPotionMaxHealth { get; set; } = 0f;
        public float MiningPotionHealthExtra { get; set; } = 0f;
        public float MiningPotionHealthExtraTickSec { get; set; } = 0f;

        // Poison
        public float PoisonPotionWalkSpeed { get; set; } = 0f;
        public float PoisonPotionMeleeDamage { get; set; } = 0f;
        public float PoisonPotionRangedAccuracy { get; set; } = 0f;
        public float PoisonPotionRangedDamage { get; set; } = 0f;
        public float PoisonPotionRangedSpeed { get; set; } = 0f;
        public float PoisonPotionHealingEffectiveness { get; set; } = 0f;
        public float PoisonPotionHungerRate { get; set; } = 0f;
        public float PoisonPotionAnimalLootDrop { get; set; } = 0f;
        public float PoisonPotionAnimalSeekingRange { get; set; } = 0f;
        public float PoisonPotionForageDrop { get; set; } = 0f;
        public float PoisonPotionWildCropDrop { get; set; } = 0f;
        public float PoisonPotionGearDrop { get; set; } = 0f;
        public float PoisonPotionVesselContentsDrop { get; set; } = 0f;
        public float PoisonPotionMiningSpeed { get; set; } = 0f;
        public float PoisonPotionOreDrop { get; set; } = 0f;
        public float PoisonPotionMaxHealth { get; set; } = 0f;

        // Predator
        public float PredatorPotionWalkSpeed { get; set; } = 0f;
        public float PredatorPotionMeleeDamage { get; set; } = 0f;
        public float PredatorPotionRangedAccuracy { get; set; } = 0f;
        public float PredatorPotionRangedDamage { get; set; } = 0f;
        public float PredatorPotionRangedSpeed { get; set; } = 0f;
        public float PredatorPotionHealingEffectiveness { get; set; } = 0f;
        public float PredatorPotionHungerRate { get; set; } = 0f;
        public float PredatorPotionAnimalLootDrop { get; set; } = 0f;
        public float PredatorPotionForageDrop { get; set; } = 0f;
        public float PredatorPotionWildCropDrop { get; set; } = 0f;
        public float PredatorPotionGearDrop { get; set; } = 0f;
        public float PredatorPotionVesselContentsDrop { get; set; } = 0f;
        public float PredatorPotionMiningSpeed { get; set; } = 0f;
        public float PredatorPotionOreDrop { get; set; } = 0f;
        public float PredatorPotionMaxHealth { get; set; } = 0f;
        public float PredatorPotionHealth { get; set; } = 0f;
        public float PredatorPotionHealthTickSec { get; set; } = 0f;

        // Regen
        public float RegenPotionWalkSpeed { get; set; } = 0f;
        public float RegenPotionMeleeDamage { get; set; } = 0f;
        public float RegenPotionRangedAccuracy { get; set; } = 0f;
        public float RegenPotionRangedDamage { get; set; } = 0f;
        public float RegenPotionRangedSpeed { get; set; } = 0f;
        public float RegenPotionHealingEffectiveness { get; set; } = 0f;
        public float RegenPotionHungerRate { get; set; } = 0f;
        public float RegenPotionAnimalLootDrop { get; set; } = 0f;
        public float RegenPotionAnimalSeekingRange { get; set; } = 0f;
        public float RegenPotionForageDrop { get; set; } = 0f;
        public float RegenPotionWildCropDrop { get; set; } = 0f;
        public float RegenPotionGearDrop { get; set; } = 0f;
        public float RegenPotionVesselContentsDrop { get; set; } = 0f;
        public float RegenPotionMiningSpeed { get; set; } = 0f;
        public float RegenPotionOreDrop { get; set; } = 0f;
        public float RegenPotionMaxHealth { get; set; } = 0f;

        // ScentMask
        public float ScentMaskPotionWalkSpeed { get; set; } = 0f;
        public float ScentMaskPotionMeleeDamage { get; set; } = 0f;
        public float ScentMaskPotionRangedAccuracy { get; set; } = 0f;
        public float ScentMaskPotionRangedDamage { get; set; } = 0f;
        public float ScentMaskPotionRangedSpeed { get; set; } = 0f;
        public float ScentMaskPotionHealingEffectiveness { get; set; } = 0f;
        public float ScentMaskPotionHungerRate { get; set; } = 0f;
        public float ScentMaskPotionAnimalLootDrop { get; set; } = 0f;
        public float ScentMaskPotionForageDrop { get; set; } = 0f;
        public float ScentMaskPotionWildCropDrop { get; set; } = 0f;
        public float ScentMaskPotionGearDrop { get; set; } = 0f;
        public float ScentMaskPotionVesselContentsDrop { get; set; } = 0f;
        public float ScentMaskPotionMiningSpeed { get; set; } = 0f;
        public float ScentMaskPotionOreDrop { get; set; } = 0f;
        public float ScentMaskPotionMaxHealth { get; set; } = 0f;
        public float ScentMaskPotionHealth { get; set; } = 0f;
        public float ScentMaskPotionHealthTickSec { get; set; } = 0f;

        // Speed
        public float SpeedPotionMeleeDamage { get; set; } = 0f;
        public float SpeedPotionRangedAccuracy { get; set; } = 0f;
        public float SpeedPotionRangedDamage { get; set; } = 0f;
        public float SpeedPotionRangedSpeed { get; set; } = 0f;
        public float SpeedPotionHealingEffectiveness { get; set; } = 0f;
        public float SpeedPotionHungerRate { get; set; } = 0f;
        public float SpeedPotionAnimalLootDrop { get; set; } = 0f;
        public float SpeedPotionAnimalSeekingRange { get; set; } = 0f;
        public float SpeedPotionForageDrop { get; set; } = 0f;
        public float SpeedPotionWildCropDrop { get; set; } = 0f;
        public float SpeedPotionGearDrop { get; set; } = 0f;
        public float SpeedPotionVesselContentsDrop { get; set; } = 0f;
        public float SpeedPotionMiningSpeed { get; set; } = 0f;
        public float SpeedPotionOreDrop { get; set; } = 0f;
        public float SpeedPotionMaxHealth { get; set; } = 0f;
        public float SpeedPotionHealth { get; set; } = 0f;
        public float SpeedPotionHealthTickSec { get; set; } = 0f;

        // Vitality
        public float VitalityPotionWalkSpeed { get; set; } = 0f;
        public float VitalityPotionMeleeDamage { get; set; } = 0f;
        public float VitalityPotionRangedAccuracy { get; set; } = 0f;
        public float VitalityPotionRangedDamage { get; set; } = 0f;
        public float VitalityPotionRangedSpeed { get; set; } = 0f;
        public float VitalityPotionHealingEffectiveness { get; set; } = 0f;
        public float VitalityPotionHungerRate { get; set; } = 0f;
        public float VitalityPotionAnimalLootDrop { get; set; } = 0f;
        public float VitalityPotionAnimalSeekingRange { get; set; } = 0f;
        public float VitalityPotionForageDrop { get; set; } = 0f;
        public float VitalityPotionWildCropDrop { get; set; } = 0f;
        public float VitalityPotionGearDrop { get; set; } = 0f;
        public float VitalityPotionVesselContentsDrop { get; set; } = 0f;
        public float VitalityPotionMiningSpeed { get; set; } = 0f;
        public float VitalityPotionOreDrop { get; set; } = 0f;
        public float VitalityPotionHealth { get; set; } = 0f;
        public float VitalityPotionHealthTickSec { get; set; } = 0f;

        // Per-potion drinking side effects (additive with global blanket, scaled by strength)
        // Archer
        public float ArcherPotionDrinkingDamage { get; set; } = 0f;
        public float ArcherPotionDrinkingIntoxication { get; set; } = 0f;
        public float ArcherPotionDrinkingPsychedelic { get; set; } = 0f;
        public float ArcherPotionDrinkingSaturationLoss { get; set; } = 0f;

        // HealingEffect
        public float HealingEffectPotionDrinkingDamage { get; set; } = 0f;
        public float HealingEffectPotionDrinkingIntoxication { get; set; } = 0f;
        public float HealingEffectPotionDrinkingPsychedelic { get; set; } = 0f;
        public float HealingEffectPotionDrinkingSaturationLoss { get; set; } = 0f;

        // HungerEnhance
        public float HungerEnhancePotionDrinkingDamage { get; set; } = 0f;
        public float HungerEnhancePotionDrinkingIntoxication { get; set; } = 0f;
        public float HungerEnhancePotionDrinkingPsychedelic { get; set; } = 0f;
        public float HungerEnhancePotionDrinkingSaturationLoss { get; set; } = 0f;

        // HungerSupress
        public float HungerSupressPotionDrinkingDamage { get; set; } = 0f;
        public float HungerSupressPotionDrinkingIntoxication { get; set; } = 0f;
        public float HungerSupressPotionDrinkingPsychedelic { get; set; } = 0f;
        public float HungerSupressPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Hunter
        public float HunterPotionDrinkingDamage { get; set; } = 0f;
        public float HunterPotionDrinkingIntoxication { get; set; } = 0f;
        public float HunterPotionDrinkingPsychedelic { get; set; } = 0f;
        public float HunterPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Looter
        public float LooterPotionDrinkingDamage { get; set; } = 0f;
        public float LooterPotionDrinkingIntoxication { get; set; } = 0f;
        public float LooterPotionDrinkingPsychedelic { get; set; } = 0f;
        public float LooterPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Melee
        public float MeleePotionDrinkingDamage { get; set; } = 0f;
        public float MeleePotionDrinkingIntoxication { get; set; } = 0f;
        public float MeleePotionDrinkingPsychedelic { get; set; } = 0f;
        public float MeleePotionDrinkingSaturationLoss { get; set; } = 0f;

        // Mining
        public float MiningPotionDrinkingDamage { get; set; } = 0f;
        public float MiningPotionDrinkingIntoxication { get; set; } = 0f;
        public float MiningPotionDrinkingPsychedelic { get; set; } = 0f;
        public float MiningPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Poison
        public float PoisonPotionDrinkingDamage { get; set; } = 0f;
        public float PoisonPotionDrinkingIntoxication { get; set; } = 0f;
        public float PoisonPotionDrinkingPsychedelic { get; set; } = 0f;
        public float PoisonPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Predator
        public float PredatorPotionDrinkingDamage { get; set; } = 0f;
        public float PredatorPotionDrinkingIntoxication { get; set; } = 0f;
        public float PredatorPotionDrinkingPsychedelic { get; set; } = 0f;
        public float PredatorPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Regen
        public float RegenPotionDrinkingDamage { get; set; } = 0f;
        public float RegenPotionDrinkingIntoxication { get; set; } = 0f;
        public float RegenPotionDrinkingPsychedelic { get; set; } = 0f;
        public float RegenPotionDrinkingSaturationLoss { get; set; } = 0f;

        // ScentMask
        public float ScentMaskPotionDrinkingDamage { get; set; } = 0f;
        public float ScentMaskPotionDrinkingIntoxication { get; set; } = 0f;
        public float ScentMaskPotionDrinkingPsychedelic { get; set; } = 0f;
        public float ScentMaskPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Speed
        public float SpeedPotionDrinkingDamage { get; set; } = 0f;
        public float SpeedPotionDrinkingIntoxication { get; set; } = 0f;
        public float SpeedPotionDrinkingPsychedelic { get; set; } = 0f;
        public float SpeedPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Vitality
        public float VitalityPotionDrinkingDamage { get; set; } = 0f;
        public float VitalityPotionDrinkingIntoxication { get; set; } = 0f;
        public float VitalityPotionDrinkingPsychedelic { get; set; } = 0f;
        public float VitalityPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Glow
        public float GlowPotionDrinkingDamage { get; set; } = 0f;
        public float GlowPotionDrinkingIntoxication { get; set; } = 0f;
        public float GlowPotionDrinkingPsychedelic { get; set; } = 0f;
        public float GlowPotionDrinkingSaturationLoss { get; set; } = 0f;

        // WaterBreathe
        public float WaterBreathePotionDrinkingDamage { get; set; } = 0f;
        public float WaterBreathePotionDrinkingIntoxication { get; set; } = 0f;
        public float WaterBreathePotionDrinkingPsychedelic { get; set; } = 0f;
        public float WaterBreathePotionDrinkingSaturationLoss { get; set; } = 0f;

        // ColdResist
        public float ColdResistPotionDrinkingDamage { get; set; } = 0f;
        public float ColdResistPotionDrinkingIntoxication { get; set; } = 0f;
        public float ColdResistPotionDrinkingPsychedelic { get; set; } = 0f;
        public float ColdResistPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Nutrition
        public float NutritionPotionDrinkingDamage { get; set; } = 0f;
        public float NutritionPotionDrinkingIntoxication { get; set; } = 0f;
        public float NutritionPotionDrinkingPsychedelic { get; set; } = 0f;
        public float NutritionPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Recall
        public float RecallPotionDrinkingDamage { get; set; } = 0f;
        public float RecallPotionDrinkingIntoxication { get; set; } = 0f;
        public float RecallPotionDrinkingPsychedelic { get; set; } = 0f;
        public float RecallPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Temporal
        public float TemporalPotionDrinkingDamage { get; set; } = 0f;
        public float TemporalPotionDrinkingIntoxication { get; set; } = 0f;
        public float TemporalPotionDrinkingPsychedelic { get; set; } = 0f;
        public float TemporalPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Reshape
        public float ReshapePotionDrinkingDamage { get; set; } = 0f;
        public float ReshapePotionDrinkingIntoxication { get; set; } = 0f;
        public float ReshapePotionDrinkingPsychedelic { get; set; } = 0f;
        public float ReshapePotionDrinkingSaturationLoss { get; set; } = 0f;

        // Grow
        public float GrowPotionDrinkingDamage { get; set; } = 0f;
        public float GrowPotionDrinkingIntoxication { get; set; } = 0f;
        public float GrowPotionDrinkingPsychedelic { get; set; } = 0f;
        public float GrowPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Shrink
        public float ShrinkPotionDrinkingDamage { get; set; } = 0f;
        public float ShrinkPotionDrinkingIntoxication { get; set; } = 0f;
        public float ShrinkPotionDrinkingPsychedelic { get; set; } = 0f;
        public float ShrinkPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Fall
        public float FallPotionDrinkingDamage { get; set; } = 0f;
        public float FallPotionDrinkingIntoxication { get; set; } = 0f;
        public float FallPotionDrinkingPsychedelic { get; set; } = 0f;
        public float FallPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Climb
        public float ClimbPotionDrinkingDamage { get; set; } = 0f;
        public float ClimbPotionDrinkingIntoxication { get; set; } = 0f;
        public float ClimbPotionDrinkingPsychedelic { get; set; } = 0f;
        public float ClimbPotionDrinkingSaturationLoss { get; set; } = 0f;

        // Flight
        public float FlightPotionDrinkingDamage { get; set; } = 0f;
        public float FlightPotionDrinkingIntoxication { get; set; } = 0f;
        public float FlightPotionDrinkingPsychedelic { get; set; } = 0f;
        public float FlightPotionDrinkingSaturationLoss { get; set; } = 0f;
    }
}
