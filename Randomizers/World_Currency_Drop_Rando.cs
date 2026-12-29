using System;
using System.Collections.Generic;

using BepInEx.Configuration;

using HarmonyLib;

#if TESTING

using MonoMod.Utils;

using Newtonsoft.Json;

#endif

using Smol_Randomizer.Settings;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Smol_Randomizer.Randomizers;

internal class World_Currency_Drop_Rando : Rando_Base
{
    /// <summary>We make a singleton of this rando</summary>
    private static readonly Lazy<World_Currency_Drop_Rando> instance = new(() => new World_Currency_Drop_Rando());

    /// <summary>Externally visible instance of this rando</summary>
    public static World_Currency_Drop_Rando Instance => instance.Value;

    /// <summary>Dictionary of multipliers per <see cref="Scene" /></summary>
    private readonly Dictionary<string, float> sceneMultiplier = [];

    /// <summary>Dictionary of Architect Crest multipliers per <see cref="Scene" /></summary>
    private readonly Dictionary<string, float> sceneACMultiplier = [];

    /// <summary>
    /// Shard multiplier when enemy consistancy is enabled (all <see cref="ICurrencyLimitRegion" /> drop same amount)
    /// </summary>
    private float consistantMultiplier;

    /// <summary>
    /// Architect multiplier when enemy consistancy is enabled (all <see cref="ICurrencyLimitRegion" /> drop same amount)
    /// </summary>
    private float consistantACMultiplier;

    /// <summary>The current <see cref="Scene" /> we are in</summary>
    private string currentScene = "";

    #region Randomizer_Info

    /// <summary>Used for registering this randomizer in the core for first frame to update currency <see cref="ICurrencyLimitRegion" /></summary>
    private Randomizer_Info eventActiveLimitRegion;

    /// <summary>Used for registering this randomizer in the core for when the <see cref="Scene" /> loads</summary>
    private Randomizer_Info eventOnSceneLoad;

    #endregion Randomizer_Info

    /// <summary>Constructor for this singleton</summary>
    private World_Currency_Drop_Rando()
        => InitRandomizer();

    protected override void InitRandomizer()
    {
        RandomizerName = "World Currency Drop Randomizer";
        RandomizerDescription = "Randomizes the quantity of shards dropped from certain walls.";

        eventActiveLimitRegion = new(
            RandomizerName,
            RandomizerEventType.ActiveLimitRegion,
            AccessTools.Method(
                typeof(World_Currency_Drop_Rando),
                nameof(SetCurrency)),
                this);

        eventOnSceneLoad = new(
            RandomizerName,
            RandomizerEventType.OnSceneLoad,
            AccessTools.Method(
                typeof(World_Currency_Drop_Rando),
                nameof(OnSceneLoad)),
                this);

        base.InitRandomizer();

        if (ConsistencySetting == RandomizerConsistencyB.Scene)
        {
            shardChanceChanging = true;
            architectCrestChanging = true;
            UpdateConsistantMultipliers();
        }
    }

    protected override void Register()
    {
        if ((!ShardChanceEnable && !ArchitectChanceEnable) || !coreEnableRandomization)
            return;

        CuteRandoCore.RegisterRandomizer(eventActiveLimitRegion);
        CuteRandoCore.RegisterRandomizer(eventOnSceneLoad);
    }

    protected override void Unregister(bool force = false)
    {
        if (ShardChanceEnable && ArchitectChanceEnable && !force)
            return;

        CuteRandoCore.UnregisterRandomizer(eventActiveLimitRegion);
        CuteRandoCore.UnregisterRandomizer(eventOnSceneLoad);
    }

    // Unused as we don't need
    protected override void OnLoaded() { }

    protected override void OnUnload() { }

#if TESTING // Enable Saving Data

    protected override void ApplySaveData(Dictionary<string, object> savedData)
    {
        if (savedData.TryGetValue(nameof(sceneMultiplier), out object tempDict))
            sceneMultiplier.AddRange(JsonConvert.DeserializeObject<Dictionary<string, float>>(tempDict.ToString()));
        if (savedData.TryGetValue(nameof(sceneACMultiplier), out tempDict))
            sceneACMultiplier.AddRange(JsonConvert.DeserializeObject<Dictionary<string, float>>(tempDict.ToString()));
        if (savedData.TryGetValue(nameof(consistantMultiplier), out tempDict))
            consistantMultiplier = JsonConvert.DeserializeObject<float>(tempDict.ToString());
        if (savedData.TryGetValue(nameof(consistantACMultiplier), out tempDict))
            consistantACMultiplier = JsonConvert.DeserializeObject<float>(tempDict.ToString());
    }

    protected override void SetSaveData(Dictionary<string, object> savedData)
    {
        savedData[nameof(sceneMultiplier)] = sceneMultiplier;
        savedData[nameof(sceneACMultiplier)] = sceneACMultiplier;
        savedData[nameof(consistantMultiplier)] = consistantMultiplier;
        savedData[nameof(consistantACMultiplier)] = consistantACMultiplier;
    }

    protected override void OnSettingsSaved()
    {
        Dictionary<string, object> savedData = Settings.Settings.SaveData.GetSavedData(RandomizerName);

        savedData[nameof(consistantMultiplier)] = consistantMultiplier;
        savedData[nameof(consistantACMultiplier)] = consistantACMultiplier;
    }

#endif

    /// <summary>On <see cref="Scene" /> Load, save current loading <see cref="Scene" /></summary>
    /// <param name="scene">  The new <see cref="Scene" /> that is loading</param>
    /// <param name="_">      The mode that the scene loaded as, discarded</param>
    /// <param name="objects">
    /// The scene objects as a <see cref="HashSet{T}" /> instead of an <see cref="Array" />, discarded
    /// </param>
    private void OnSceneLoad(Scene scene, LoadSceneMode _, HashSet<GameObject> objects)
        => currentScene = scene.name;

    /// <summary>Updates world currency drops with new currency values</summary>
    /// <param name="region">The region to adjust</param>
    /// <exception cref="NotImplementedException">Thrown if there is an unimplemented randomizer type.</exception>
    private void SetCurrency(ICurrencyLimitRegion region)
    {
        if (!coreEnableRandomization || region == null || region.CurrencyType == CurrencyType.Money || (!ArchitectChanceEnable && !ShardChanceEnable))
            return;

        float multiplier;
        float multiplierAC;

        switch (ConsistencySetting)
        {
            case RandomizerConsistencyB.PerSave:
                multiplier = consistantMultiplier;
                multiplierAC = consistantACMultiplier;
                break;

            case RandomizerConsistencyB.Scene:
                if (!sceneMultiplier.TryGetValue(currentScene, out multiplier))
                {
                    multiplier = CuteRandoCore.RandomFloat(ShardChanceMultiplier.AsTuple(), CuteRandoCore.RNGSeed(currentScene));
                    sceneMultiplier[currentScene] = multiplier;
                }

                if (!sceneACMultiplier.TryGetValue(currentScene, out multiplierAC))
                {
                    multiplierAC = CuteRandoCore.RandomFloat(ArchitectCrestMultiplier.AsTuple(), CuteRandoCore.RNGSeed(currentScene));
                    sceneACMultiplier[currentScene] = multiplierAC;
                }

                break;

            case RandomizerConsistencyB.None:
                multiplier = CuteRandoCore.RandomFloat(ShardChanceMultiplier.AsTuple());
                multiplierAC = CuteRandoCore.RandomFloat(ArchitectCrestMultiplier.AsTuple());
                break;

            default:
                throw new NotImplementedException();
        }

        Array dropChances = (Array)CuteRandoCore.TraverseCreator(region, "dropChances").GetValue();
        Traverse architectProbabilities = CuteRandoCore.TraverseCreator(region, "architectProbabilities");
        float[] newArchitectProbabilities = new float[dropChances.Length];

        int i = 0;

        foreach (object o in dropChances)
        {
            float num = (float)CuteRandoCore.TraverseCreator(o, "Probability").GetValue();

            if ((int)CuteRandoCore.TraverseCreator(o, "dropAmount").GetValue() > 0)
            {
                if (ShardChanceEnable)
                {
                    num *= multiplier;
                    CuteRandoCore.TraverseCreator(o, "Probability").SetValue(num);
                }

                if (ArchitectChanceEnable)
                    newArchitectProbabilities[i] = num * multiplierAC;
            }
            else if (ArchitectChanceEnable)
                newArchitectProbabilities[i] = num;

            i++;
        }

        if (ArchitectChanceEnable)
            architectProbabilities.SetValue(newArchitectProbabilities);
    }

    protected override void ResetAllLists()
    {
        shardChanceChanging = true;
        architectCrestChanging = true;
        UpdateConsistantMultipliers();
        sceneMultiplier.Clear();
        sceneACMultiplier.Clear();
    }

    /// <summary>
    /// Reroll the multipliers when called, must have changing bools set to true to change their respective multipliers
    /// </summary>
    private void UpdateConsistantMultipliers()
    {
        if (shardChanceChanging)
            consistantMultiplier = CuteRandoCore.RandomFloat(ShardChanceMultiplier.AsTuple(), CuteRandoCore.RNGSeed(nameof(consistantMultiplier)));

        if (architectCrestChanging)
            consistantACMultiplier = CuteRandoCore.RandomFloat(ArchitectCrestMultiplier.AsTuple(), CuteRandoCore.RNGSeed(nameof(consistantACMultiplier)));

        architectCrestChanging = false;
        shardChanceChanging = false;
    }

    #region Settings

    /// <summary>Setting for how consistant the drop chances are</summary>
    public RandomizerConsistencyB ConsistencySetting
    {
        get => consistencySetting.Value;
        internal set => consistencySetting.Value = value;
    }

    /// <inheritdoc cref="ConsistencySetting" />
    private ConfigEntry<RandomizerConsistencyB> consistencySetting;

    /// <summary>Default setting for how consistant the drop chances are</summary>
    public const RandomizerConsistencyB defaultConsistencySetting = RandomizerConsistencyB.None;

    /// <summary>Randomize shard drop chance from hitting specific walls</summary>
    public bool ShardChanceEnable
    {
        get => shardChanceEnable.Value;
        internal set => shardChanceEnable.Value = value;
    }

    /// <inheritdoc cref="ShardChanceEnable" />
    private ConfigEntry<bool> shardChanceEnable;

    /// <summary>Default choice for wall shard drop chance randomizer</summary>
    public const bool defaultShardChanceEnable = false;

    /// <summary>Percent range for regular shard drop chance multiplier</summary>
    public FloatRange ShardChanceMultiplier
    {
        get => shardChanceMultiplier.Value;
        internal set => shardChanceMultiplier.Value = value;
    }

    /// <inheritdoc cref="ShardChanceMultiplier" />
    private ConfigEntry<FloatRange> shardChanceMultiplier;

    /// <summary>Default percent range for regular shard drop chance multiplier</summary>
    public static readonly FloatRange defaultShardChanceMultiplier = new(1f, 3f);

    /// <summary>Randomize architect crest shard drop chance</summary>
    public bool ArchitectChanceEnable
    {
        get => architectChanceEnable.Value;
        internal set => architectChanceEnable.Value = value;
    }

    /// <inheritdoc cref="ArchitectChanceEnable" />
    private ConfigEntry<bool> architectChanceEnable;

    /// <summary>Default choice for architect crest shard drop chance randomizer</summary>
    public const bool defaultArchitectChanceEnable = false;

    /// <summary>Percent range for architect crest multiplier</summary>
    public FloatRange ArchitectCrestMultiplier
    {
        get => architectCrestMultiplier.Value;
        internal set => architectCrestMultiplier.Value = value;
    }

    /// <inheritdoc cref="ArchitectCrestMultiplier" />
    private ConfigEntry<FloatRange> architectCrestMultiplier;

    /// <summary>Default percent range for architect crest multiplier</summary>
    public static readonly FloatRange defaultArchitectCrestMultiplier = new(1f, 3f);

    /// <summary>Used for determining if we need to update</summary>
    private bool architectCrestChanging = false;

    /// <summary>Used for determining if we need to update</summary>
    private bool shardChanceChanging = false;

    protected override void InitSettings()
    {
        ConfigFile config = Settings.Settings.ConfigFile;

        consistencySetting = config.Bind(
            section: RandomizerName,
            key: "Drop Chance Consistancy",
            defaultValue: defaultConsistencySetting,
            configDescription: new ConfigDescription(
                description: "Sets how consistant the chance for world drops are.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 4
                }));
        shardChanceEnable = config.Bind(
            section: RandomizerName,
            key: "Wall Shard Drop Chance",
            defaultValue: defaultShardChanceEnable,
            configDescription: new ConfigDescription(
                description: "Enable wall shard drop chance multiplier.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 3
                }));
        shardChanceMultiplier = config.Bind(
            section: RandomizerName,
            key: "Drop Chance Multiplier",
            defaultValue: defaultShardChanceMultiplier,
            configDescription: new ConfigDescription(
                description: "Wall shard drop chance multiplier.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 2,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));
        architectChanceEnable = config.Bind(
            section: RandomizerName,
            key: "Architect Shard Drop Chance",
            defaultValue: defaultArchitectChanceEnable,
            configDescription: new ConfigDescription(
                description: "Enable Architect Crest wall shard drop chance multiplier.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 1
                }));
        architectCrestMultiplier = config.Bind(
            section: RandomizerName,
            key: "Architect Crest Multiplier",
            defaultValue: defaultArchitectCrestMultiplier,
            configDescription: new ConfigDescription(
                description: "Architect Crest wall shard multiplier.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 0,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));

        shardChanceEnable.SettingChanged += OnSettingsUpdated;
        architectChanceEnable.SettingChanged += OnSettingsUpdated;
        shardChanceMultiplier.SettingChanged += OnRegularSettingsUpdated;
        architectCrestMultiplier.SettingChanged += OnArchitectSettingsUpdated;

        // Set Setting Menu Button Color
        if (!shardChanceEnable.Value && !architectChanceEnable.Value)
            SettingMenu.UpdateSubMenuColor(shardChanceEnable);
        else
        {
            if (shardChanceEnable.Value)
                SettingMenu.UpdateSubMenuColor(shardChanceEnable);
            else
                SettingMenu.UpdateSubMenuColor(architectChanceEnable);
            Register();
        }
    }

    protected override void OnSettingsUpdated(object sender, EventArgs args)
    {
        if (!shardChanceEnable.Value && !architectChanceEnable.Value)
        {
            Unregister();
            SettingMenu.UpdateSubMenuColor(shardChanceEnable);
        }

        if (shardChanceEnable.Value || architectChanceEnable.Value)
        {
            Register();
            if (shardChanceEnable.Value)
            {
                SettingMenu.UpdateSubMenuColor(shardChanceEnable);
                OnRegularSettingsUpdated(sender, args);
            }
            else
            {
                SettingMenu.UpdateSubMenuColor(architectChanceEnable);
                OnArchitectSettingsUpdated(sender, args);
            }
        }
    }

    /// <summary>Event Hook for when a setting related to the Architect Crest Shards is changed</summary>
    /// <param name="args">The setting that was changed</param>
    private void OnArchitectSettingsUpdated(object _, EventArgs args)
    {
        architectCrestChanging = true;
        UpdateConsistantMultipliers();
        sceneACMultiplier.Clear();
    }

    /// <summary>Event Hook for when a setting related to the Normal Shards is changed</summary>
    /// <param name="args">The setting that was changed</param>
    private void OnRegularSettingsUpdated(object _, EventArgs args)
    {
        shardChanceChanging = true;
        UpdateConsistantMultipliers();
        sceneMultiplier.Clear();
    }
    #endregion Settings
}