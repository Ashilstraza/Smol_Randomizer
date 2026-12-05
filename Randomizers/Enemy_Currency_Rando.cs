using System;
using System.Collections.Generic;

using BepInEx.Configuration;

using GlobalSettings;

using HarmonyLib;

#if TESTING

using MonoMod.Utils;

#endif

using Newtonsoft.Json;

using Smol_Randomizer.Settings;

using UnityEngine.SceneManagement;

namespace Smol_Randomizer.Randomizers;

/// <summary>Randomizer for Enemy Currency Drops</summary>
internal class Enemy_Currency_Rando : Rando_Base
{
    /// <summary>We make a singleton of this rando</summary>
    private static readonly Lazy<Enemy_Currency_Rando> instance = new(() => new Enemy_Currency_Rando());

    /// <summary>Externally visible instance of this rando</summary>
    public static Enemy_Currency_Rando Instance => instance.Value;

    /// <summary>Set of <see cref="HealthManager" /> s that we have touched in this <see cref="Scene" />.</summary>
    private readonly HashSet<HealthManager> currentEnemyHealthManagers = [];

    /// <summary>Dictionary of randomized geo sets for a given enemy type</summary>
    private readonly Dictionary<string, RandomizedGeoSet> enemyGeoSets = [];

    /// <summary>Dictionary of randomized geo sets per <see cref="Scene" /> for a given enemy type</summary>
    private readonly Dictionary<string, Dictionary<string, RandomizedGeoSet>> sceneGeoSets = [];

    /// <summary>Dictionary of randomized shards for a given enemy type</summary>
    private readonly Dictionary<string, int> enemyShards = [];

    /// <summary>Dictionary of randomized shards per <see cref="Scene" /> for a given enemy type</summary>
    private readonly Dictionary<string, Dictionary<string, int>> sceneShards = [];

    /// <summary>Small Rosary Value</summary>
    internal static int smallGeoValue = 0; // 1

    /// <summary>Medium Rosary Value</summary>
    internal static int mediumGeoValue = 0; // 5

    /// <summary>Large Rosary Value</summary>
    internal static int largeGeoValue = 0; // 15

    #region Randomizer_Info

    /// <summary>Used for registering this randomizer in the core for when enemies activate</summary>
    private Randomizer_Info eventActiveEnemy;

    /// <summary>Used for registering this randomizer in the core for when a <see cref="Scene" /> loads</summary>
    private Randomizer_Info eventOnFirstSceneFrame;

    #endregion Randomizer_Info

    /// <summary>Constructor for this singleton</summary>
    private Enemy_Currency_Rando() : base()
        => InitRandomizer();

    protected override void InitRandomizer()
    {
        RandomizerName = "Enemy Currency Randomizer";
        RandomizerDescription = "Randomizes the quantity of Rosaries and Shards dropped by enemies.";

        eventActiveEnemy = new(
            RandomizerName,
            RandomizerEventType.ActiveEnemy,
            AccessTools.Method(
                typeof(Enemy_Currency_Rando),
                nameof(SetCurrency)),
            this);
        eventOnFirstSceneFrame = new(
            RandomizerName,
            RandomizerEventType.OnFirstSceneFrame,
            AccessTools.Method(
                typeof(Enemy_Currency_Rando),
                nameof(OnFirstSceneFrame)),
            this);

        smallGeoValue = Gameplay.SmallGeoValue.Value;
        mediumGeoValue = Gameplay.MediumGeoValue.Value;
        largeGeoValue = Gameplay.LargeGeoValue.Value;

        base.InitRandomizer();
    }

    protected override void Register()
    {
        if ((currentRosarySetting.Equals(RandomizeByRangeTypes.Disabled)
                && currentShardSetting.Equals(RandomizeByRangeTypes.Disabled))
            || !coreEnableRandomization)
            return;
        CuteRandoCore.RegisterRandomizer(eventActiveEnemy);
        CuteRandoCore.RegisterRandomizer(eventOnFirstSceneFrame);
    }

    protected override void Unregister(bool force = false)
    {
        if (!currentRosarySetting.Equals(RandomizeByRangeTypes.Disabled)
            && !currentShardSetting.Equals(RandomizeByRangeTypes.Disabled)
            && !force)
            return;
        CuteRandoCore.UnregisterRandomizer(eventActiveEnemy);
        CuteRandoCore.UnregisterRandomizer(eventOnFirstSceneFrame);
    }

    // Unused as we don't need
    protected override void OnLoaded() { }

    protected override void OnUnload() { }

#if TESTING // Enable Saving Data

    protected override void ApplySaveData(Dictionary<string, object> savedData)
    {
        if (savedData.TryGetValue(nameof(enemyGeoSets), out object tempDict))
            enemyGeoSets.AddRange(JsonConvert.DeserializeObject<Dictionary<string, RandomizedGeoSet>>(tempDict.ToString()));
        if (savedData.TryGetValue(nameof(sceneGeoSets), out tempDict))
            sceneGeoSets.AddRange(JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, RandomizedGeoSet>>>(tempDict.ToString()));
        if (savedData.TryGetValue(nameof(enemyShards), out tempDict))
            enemyShards.AddRange(JsonConvert.DeserializeObject<Dictionary<string, int>>(tempDict.ToString()));
        if (savedData.TryGetValue(nameof(sceneShards), out tempDict))
            sceneShards.AddRange(JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, int>>>(tempDict.ToString()));
    }

    protected override void SetSaveData(Dictionary<string, object> savedData)
    {
        savedData[nameof(enemyGeoSets)] = enemyGeoSets;
        savedData[nameof(sceneGeoSets)] = sceneGeoSets;
        savedData[nameof(enemyShards)] = enemyShards;
        savedData[nameof(sceneShards)] = sceneShards;
    }

    // Unneeded for this Randomizer
    protected override void OnSettingsSaved() { }

#endif

    /// <summary>
    /// On First Frame, clean the active <see cref="HealthManager" /> list. This is done on the first frame since some
    /// <see cref="HealthManager" /> s get added before the <see cref="Scene" /> is loaded, and some afterwards.
    /// </summary>
    /// <param name="scene">The <see cref="Scene" /> we are in</param>
    private void OnFirstSceneFrame(Scene scene)
        => currentEnemyHealthManagers.RemoveWhere(x => x == null);

    /// <summary>Updates an enemy with new currency values</summary>
    /// <param name="enemy">The <see cref="HealthManager" /> to adjust values in</param>
    private void SetCurrency(HealthManager enemy)
    {
        if (enemy == null || !Instance.currentEnemyHealthManagers.Add(enemy))
            return;

        if (RosaryRandomizerType != RandomizeByRangeTypes.Disabled)
        {
            RandomizeGeo(enemy, out RandomizedGeoSet? geoSet);

            if (geoSet != null)
            {
                CuteRandoCore.TraverseCreator(enemy, "smallGeoDrops").SetValue(geoSet.SmallGeo);
                CuteRandoCore.TraverseCreator(enemy, "mediumGeoDrops").SetValue(geoSet.MediumGeo);
                CuteRandoCore.TraverseCreator(enemy, "largeGeoDrops").SetValue(geoSet.LargeGeo);
            }
        }

        if (ShardRandomizerType != RandomizeByRangeTypes.Disabled)
            RandomizeShards(enemy);
    }

    /// <summary>Randomizes shards based on consistency settings, followed by randomizer type</summary>
    /// <param name="enemy"><see cref="HealthManager" /> of the enemy</param>
    /// <exception cref="NotImplementedException">Thrown if there is an unimplemented randomizer type.</exception>
    private void RandomizeShards(HealthManager enemy)
    {
        string operatingScene = enemy.gameObject.scene.name;

        Traverse shellShardDropTraverse = CuteRandoCore.TraverseCreator(enemy, "shellShardDrops");
        int initialShellShardDrops = (int)shellShardDropTraverse.GetValue();

        if (initialShellShardDrops == 0 && !ForceDrops)
            return;

        int shards;
        string name = CuteRandoCore.CullName(enemy.name);

        switch (RandomizerConsistency)
        {
            case RandomizerConsistencyA.EnemyType:
                if (!enemyShards.TryGetValue(name, out shards))
                {
                    shards = GetRandoTypeShards(initialShellShardDrops, CuteRandoCore.RNGSeed(name));
                    enemyShards[name] = shards;
                }

                break;

            case RandomizerConsistencyA.Scene:

                if (!sceneShards.TryGetValue(operatingScene, out Dictionary<string, int> shardSet))
                {
                    shards = GetRandoTypeShards(initialShellShardDrops, CuteRandoCore.RNGSeed(name + operatingScene));
                    sceneShards[operatingScene] = new() { { name, shards } };
                }
                else
                {
                    if (!shardSet.TryGetValue(name, out shards))
                    {
                        shards = GetRandoTypeShards(initialShellShardDrops, CuteRandoCore.RNGSeed(name + operatingScene));
                        shardSet[name] = shards;
                    }
                }

                break;

            case RandomizerConsistencyA.None:
                shards = GetRandoTypeShards(initialShellShardDrops);
                break;

            default:
                throw new NotImplementedException();
        }

        shellShardDropTraverse.SetValue(shards);

        // Helper to randomize shards
        int GetRandoTypeShards(int shellShardDrops, int seed = int.MinValue)
        {
            int shards = 0;
            float shardMultiplier;
            if (ShardRandomizerType == RandomizeByRangeTypes.Percent)
            {
                shardMultiplier = (float)CuteRandoCore.RandomFloat(ShardPercentDropRange.AsTuple(), seed);
                shards = (int)Math.Round(shardMultiplier * shellShardDrops);
            }
            else if (ShardRandomizerType == RandomizeByRangeTypes.Value)
                shards = CuteRandoCore.RandomInt(ShardValueDropRange.AsTuple(), seed);
            return shards;
        }
    }

    /// <summary>Randomizes rosaries based on consistancy settings, followed by randomizer type</summary>
    /// <inheritdoc cref="RandomizeShards" />
    /// <param name="geoSet">The geoSet of the enemy we are randomizing</param>
    private void RandomizeGeo(HealthManager enemy, out RandomizedGeoSet? geoSet)
    {
        if (!HasGeoDrops() && !ForceDrops)
        {
            geoSet = null;
            return;
        }

        string name = CuteRandoCore.CullName(enemy.name);

        switch (RandomizerConsistency)
        {
            case RandomizerConsistencyA.EnemyType:
                if (!enemyGeoSets.TryGetValue(name, out geoSet) || geoSet.DefaultValues)
                {
                    geoSet = GetRandoTypeGeo(CuteRandoCore.RNGSeed(name));
                    enemyGeoSets[name] = geoSet;
                }

                break;

            case RandomizerConsistencyA.Scene:
                string operatingScene = enemy.gameObject.scene.name;

                if (!sceneGeoSets.TryGetValue(operatingScene, out Dictionary<string, RandomizedGeoSet> geoSets))
                {
                    geoSet = GetRandoTypeGeo(CuteRandoCore.RNGSeed(name + operatingScene));
                    sceneGeoSets[operatingScene] = new() { { name, geoSet } };
                }
                else
                {
                    if (!geoSets.TryGetValue(name, out geoSet) || geoSet.DefaultValues)
                    {
                        geoSet = GetRandoTypeGeo(CuteRandoCore.RNGSeed(name + operatingScene));
                        geoSets[name] = geoSet;
                    }
                }

                break;

            case RandomizerConsistencyA.None:
                geoSet = GetRandoTypeGeo();
                break;

            default:
                throw new NotImplementedException();
        }

        RandomizedGeoSet GetRandoTypeGeo(int seed = int.MinValue)
        {
            RandomizedGeoSet geoSet = new(enemy);

            if (!geoSet.HasGeoDrops() && !ForceDrops)
                return geoSet;

            if (RosaryRandomizerType == RandomizeByRangeTypes.Percent)
                geoSet.MultiplyGeo(CuteRandoCore.RandomFloat(RosaryPercentDropRange.AsTuple(), seed));
            else if (RosaryRandomizerType == RandomizeByRangeTypes.Value)
                geoSet.SetGeoQuantity(CuteRandoCore.RandomInt(RosaryValueDropRange.AsTuple(), seed));

            return geoSet;
        }

        bool HasGeoDrops()
        {
            if ((int)CuteRandoCore.TraverseCreator(enemy, "smallGeoDrops").GetValue() != 0 ||
            (int)CuteRandoCore.TraverseCreator(enemy, "mediumGeoDrops").GetValue() != 0 ||
            (int)CuteRandoCore.TraverseCreator(enemy, "largeGeoDrops").GetValue() != 0)
                return true;
            else
                return false;
        }
    }

    protected override void ResetAllLists()
    {
        currentEnemyHealthManagers.Clear();
        enemyGeoSets.Clear();
        enemyShards.Clear();
        sceneGeoSets.Clear();
        sceneShards.Clear();
    }

    #region Settings

    /// <summary>Setting for how consistant the currency drops should be</summary>
    public RandomizerConsistencyA RandomizerConsistency
    {
        get => randomizerConsistency.Value;
        internal set => randomizerConsistency.Value = value;
    }

    /// <inheritdoc cref="RandomizerConsistency" />
    private ConfigEntry<RandomizerConsistencyA> randomizerConsistency;

    /// <summary>Default setting for how consistant the currency drops should be</summary>
    public const RandomizerConsistencyA defaultRandomizerConsistency = RandomizerConsistencyA.None;

    public bool ForceDrops
    {
        get => forceDrops.Value;
        internal set => forceDrops.Value = value;
    }
    private ConfigEntry<bool> forceDrops;
    public const bool defaultForceDrops = false;

    /// <summary>Randomize quantity of rosaries dropped</summary>
    public RandomizeByRangeTypes RosaryRandomizerType
    {
        get => rosaryRandomizerType.Value;
        internal set => rosaryRandomizerType.Value = value;
    }

    /// <inheritdoc cref="RosaryRandomizerType" />
    private ConfigEntry<RandomizeByRangeTypes> rosaryRandomizerType;

    /// <summary>Default choice for rosary quantity randomizer</summary>
    public const RandomizeByRangeTypes defaultRosaryRandomizerType = RandomizeByRangeTypes.Disabled;

    /// <summary>Percent range for rosary drops</summary>
    public FloatRange RosaryPercentDropRange
    {
        get => rosaryPercentDropRange.Value;
        internal set => rosaryPercentDropRange.Value = value;
    }

    /// <inheritdoc cref="RosaryPercentDropRange" />
    private ConfigEntry<FloatRange> rosaryPercentDropRange;

    /// <summary>Default percent range for rosary drops</summary>
    public static readonly FloatRange defaultRosaryPercentDropRange = new(0.5f, 2.0f);

    /// <summary>Value range for rosary drops</summary>
    public IntRange RosaryValueDropRange
    {
        get => rosaryValueDropRange.Value;
        internal set => rosaryValueDropRange.Value = value;
    }

    /// <inheritdoc cref="RosaryValueDropRange" />
    private ConfigEntry<IntRange> rosaryValueDropRange;

    /// <summary>Default value range for rosary drops</summary>
    public static readonly IntRange defaultRosaryValueDropRange = new(0, 15);

    /// <summary>Randomize quantity of shards dropped</summary>
    public RandomizeByRangeTypes ShardRandomizerType
    {
        get => shardRandomizerType.Value;
        internal set => shardRandomizerType.Value = value;
    }

    /// <inheritdoc cref="ShardRandomizerType" />
    private ConfigEntry<RandomizeByRangeTypes> shardRandomizerType;

    /// <summary>Default choice for shard quantity randomizer</summary>
    public const RandomizeByRangeTypes defaultShardRandomizerType = RandomizeByRangeTypes.Disabled;

    /// <summary>Percent range for shard drops</summary>
    public FloatRange ShardPercentDropRange
    {
        get => shardPercentDropRange.Value;
        internal set => shardPercentDropRange.Value = value;
    }

    /// <inheritdoc cref="ShardPercentDropRange" />
    private ConfigEntry<FloatRange> shardPercentDropRange;

    /// <summary>Default percent range for shard drops</summary>
    public static readonly FloatRange defaultShardPercentDropRange = new(0.5f, 2.0f);

    /// <summary>Value range for shard drops</summary>
    public IntRange ShardValueDropRange
    {
        get => shardValueDropRange.Value;
        internal set => shardValueDropRange.Value = value;
    }

    /// <inheritdoc cref="ShardValueDropRange" />
    private ConfigEntry<IntRange> shardValueDropRange;

    /// <summary>Default value range for shard drops</summary>
    public static readonly IntRange defaultShardValueDropRange = new(0, 15);

    /// <summary>Current rosary setting, used for determining if we need to update</summary>
    private RandomizeByRangeTypes currentRosarySetting;

    /// <summary>Current shard setting, used for determining of we need to update</summary>
    private RandomizeByRangeTypes currentShardSetting;

    protected override void InitSettings()
    {
        ConfigFile config = Settings.Settings.ConfigFile;

        randomizerConsistency = config.Bind(
            section: RandomizerName,
            key: "Currency Consistancy",
            defaultValue: defaultRandomizerConsistency,
            configDescription: new ConfigDescription(
                description: "Setting for if the drops should be consistent per enemy or room.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 7
                }));
        forceDrops = config.Bind(
            section: RandomizerName,
            key: "Force Drops",
            defaultValue: defaultForceDrops,
            configDescription: new ConfigDescription(
                description: "Forces enemies who would normally not drop currency to do so.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 6
                }));

        rosaryRandomizerType = config.Bind(
            section: RandomizerName,
            key: "Rosary Quantity",
            defaultValue: defaultRosaryRandomizerType,
            configDescription: new ConfigDescription(
                description: "Randomize rosary quantities dropped from enemies.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 5
                }));
        rosaryPercentDropRange = config.Bind(
            section: RandomizerName,
            key: "Rosary Percent Drop Range",
            defaultValue: defaultRosaryPercentDropRange,
            configDescription: new ConfigDescription(
                description: "Randomize the rosary drops as a percentage.",
                acceptableValues: new AcceptableRangeforFloatRange(0f, 3f),
                tags: new ConfigurationManagerAttributes
                {
                    Order = 4,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));
        rosaryValueDropRange = config.Bind(
            section: RandomizerName,
            key: "Rosary Value Drop Range",
            defaultValue: defaultRosaryValueDropRange,
            configDescription: new ConfigDescription(
                description: "Randomize the rosary drops as a flat amount.",
                acceptableValues: new AcceptableRangeforIntRange(0, 100),
                tags: new ConfigurationManagerAttributes
                {
                    Order = 3,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));

        shardRandomizerType = config.Bind(
            section: RandomizerName,
            key: "Shard Quantity",
            defaultValue: defaultShardRandomizerType,
            configDescription: new ConfigDescription(
                description: "Randomize shard quantities dropped from enemies.",
                tags: new ConfigurationManagerAttributes
                {
                    Order = 2
                }));
        shardPercentDropRange = config.Bind(
            section: RandomizerName,
            key: "Shard Percent Drop Range",
            defaultValue: defaultShardPercentDropRange,
            configDescription: new ConfigDescription(
                description: "Randomize the shard drops as a percentage.",
                acceptableValues: new AcceptableRangeforFloatRange(0f, 3f),
                tags: new ConfigurationManagerAttributes
                {
                    Order = 1,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));
        shardValueDropRange = config.Bind(
            section: RandomizerName,
            key: "Shard Value Drop Range",
            defaultValue: defaultShardValueDropRange,
            configDescription: new ConfigDescription(
                description: "Randomize the shard drops as a flat amount.",
                acceptableValues: new AcceptableRangeforIntRange(0, 50),
                tags: new ConfigurationManagerAttributes
                {
                    Order = 0,
                    CustomDrawer = Settings.Settings.RangeDrawer
                }));

        currentRosarySetting = rosaryRandomizerType.Value;

        currentShardSetting = shardRandomizerType.Value;

        rosaryRandomizerType.SettingChanged += OnRosarySettingsUpdated;
        rosaryPercentDropRange.SettingChanged += OnRosarySettingsUpdated;
        rosaryValueDropRange.SettingChanged += OnRosarySettingsUpdated;

        shardRandomizerType.SettingChanged += OnShardSettingsUpdated;
        shardPercentDropRange.SettingChanged += OnShardSettingsUpdated;
        shardValueDropRange.SettingChanged += OnShardSettingsUpdated;

        if (rosaryRandomizerType.Value.Equals(RandomizeByRangeTypes.Disabled) && shardRandomizerType.Value.Equals(RandomizeByRangeTypes.Disabled))
            SettingMenu.UpdateSubMenuColor(rosaryRandomizerType);
        else
        {
            if (!rosaryRandomizerType.Value.Equals(RandomizeByRangeTypes.Disabled))
                SettingMenu.UpdateSubMenuColor(rosaryRandomizerType);
            else
                SettingMenu.UpdateSubMenuColor(shardRandomizerType);
            Register();
        }
    }

    // Unused, using separate ones for rosaries and shards
    protected override void OnSettingsUpdated(object sender, EventArgs args) { }

    /// <summary>Clears the rosary lists if needed</summary>
    /// <param name="args">The setting that was changed</param>
    private void OnRosarySettingsUpdated(object _, EventArgs args)
    {
        if (((SettingChangedEventArgs)args).ChangedSetting.BoxedValue is RandomizeByRangeTypes rvt && !rvt.Equals(currentRosarySetting))
        {
            if (currentShardSetting.Equals(RandomizeByRangeTypes.Disabled))
            {
                if (rvt.Equals(RandomizeByRangeTypes.Disabled) && !currentRosarySetting.Equals(RandomizeByRangeTypes.Disabled))
                {
                    Unregister();
                    SettingMenu.UpdateSubMenuColor(rosaryRandomizerType);
                }

                if (currentRosarySetting.Equals(RandomizeByRangeTypes.Disabled) && !rvt.Equals(RandomizeByRangeTypes.Disabled))
                {
                    Register();
                    SettingMenu.UpdateSubMenuColor(rosaryRandomizerType);
                }
            }

            currentRosarySetting = rvt;
        }

        enemyGeoSets.Clear();
        sceneGeoSets.Clear();
    }

    /// <summary>Clears the shard lists if needed</summary>
    /// <param name="args">The setting that was changed</param>
    private void OnShardSettingsUpdated(object _, EventArgs args)
    {
        if (((SettingChangedEventArgs)args).ChangedSetting.BoxedValue is RandomizeByRangeTypes rvt && !rvt.Equals(currentShardSetting))
        {
            if (currentRosarySetting.Equals(RandomizeByRangeTypes.Disabled))
            {
                if (rvt.Equals(RandomizeByRangeTypes.Disabled) && !currentShardSetting.Equals(RandomizeByRangeTypes.Disabled))
                {
                    Unregister();
                    SettingMenu.UpdateSubMenuColor(shardRandomizerType);
                }

                if (currentShardSetting.Equals(RandomizeByRangeTypes.Disabled) && !rvt.Equals(RandomizeByRangeTypes.Disabled))
                {
                    Register();
                    SettingMenu.UpdateSubMenuColor(shardRandomizerType);
                }
            }

            currentShardSetting = rvt;
        }

        enemyShards.Clear();
        sceneShards.Clear();
    }

    #endregion Settings
}

/// <summary>Record to encapulate an enemies' geo drops</summary>
/// <param name="SmallGeo"> Small geo to drop</param>
/// <param name="MediumGeo">Medium geo to drop</param>
/// <param name="LargeGeo"> Large geo to drop</param>
internal record RandomizedGeoSet
{
    /// <summary>Small geo to drop</summary>
    public int SmallGeo { get; private set; }

    /// <summary>Medium geo to drop</summary>
    public int MediumGeo { get; private set; }

    /// <summary>Large geo to drop</summary>
    public int LargeGeo { get; private set; }

    /// <summary>
    /// <see langword="true" /> if the geo is still the default value and not adjusted, <see langword="false" /> if it
    /// is not
    /// </summary>
    /// <remarks>
    /// The geo quantity may still be the same as default, even if it is <see langword="false" />. This just means it
    /// was adjusted to be the same value.
    /// </remarks>
    public bool DefaultValues { get; private set; } = true;

    /// <inheritdoc cref="RandomizedGeoSet" />
    [JsonConstructor]
    public RandomizedGeoSet(int SmallGeo = 0, int MediumGeo = 0, int LargeGeo = 0)
    {
        this.SmallGeo = SmallGeo;
        this.MediumGeo = MediumGeo;
        this.LargeGeo = LargeGeo;
    }

    /// <summary>Create a new geo set from the given <see cref="HealthManager" /></summary>
    /// <param name="enemy"><see cref="HealthManager" /> to extract the geo amounts from</param>
    public RandomizedGeoSet(HealthManager enemy)
        : this((int)CuteRandoCore.TraverseCreator(enemy, "smallGeoDrops").GetValue(),
              (int)CuteRandoCore.TraverseCreator(enemy, "mediumGeoDrops").GetValue(),
              (int)CuteRandoCore.TraverseCreator(enemy, "largeGeoDrops").GetValue())
    {
    }

    /// <summary>Checks to see if there is any geo to drop</summary>
    /// <returns><see langword="true" /> if there is geo to drop, <see langword="false" /> if none is set to drop</returns>
    public bool HasGeoDrops()
    {
        if (SmallGeo == 0 && MediumGeo == 0 && LargeGeo == 0)
            return false;
        else
            return true;
    }

    /// <summary>Multiplies the held geo amounts by a given <see langword="float" /></summary>
    /// <param name="multiplier">Amount to multiply by</param>
    public void MultiplyGeo(float multiplier)
    {
        SmallGeo = (int)Math.Round(SmallGeo * multiplier);
        MediumGeo = (int)Math.Round(MediumGeo * multiplier);
        LargeGeo = (int)Math.Round(LargeGeo * multiplier);
        DefaultValues = false;
    }

    /// <summary>
    /// Sets the geo amount to drop to the given quantity, automatically separates value into their respective sizes
    /// </summary>
    /// <param name="quantity">Amount of geo</param>
    public void SetGeoQuantity(int quantity)
    {
        LargeGeo = quantity / Enemy_Currency_Rando.largeGeoValue;
        MediumGeo = quantity % Enemy_Currency_Rando.largeGeoValue / Enemy_Currency_Rando.mediumGeoValue;
        SmallGeo = quantity % Enemy_Currency_Rando.largeGeoValue % Enemy_Currency_Rando.mediumGeoValue / Enemy_Currency_Rando.smallGeoValue;
        DefaultValues = false;
    }
}