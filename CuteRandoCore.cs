using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;

using GlobalEnums;

using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Newtonsoft.Json;

using Silksong.DataManager;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Object;
using Smol_Randomizer.Patchers.ScenePatches;
using Smol_Randomizer.Randomizers;
using Smol_Randomizer.Settings;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Smol_Randomizer;

[BepInDependency("org.silksong-modding.modmenu")]
[BepInDependency(DataManagerPlugin.Id)]
[BepInPlugin(GUID, MODNAME, VERSION)]
public class CuteRandoCore : BaseUnityPlugin, IModMenuInterface, IModMenuCustomMenu, IRawSaveDataMod
{
    /// <summary>Mod ID</summary>
    public const string GUID = "ashilstraza.randomizer.cute";

    /// <summary>Mod Name</summary>
    public const string MODNAME = "Smol Randomizer";

    /// <summary>Mod Version</summary>
    public const string VERSION = "0.2.3";

    /// <summary>If we should update the active limit regions after a scene load</summary>
    private bool updateActiveLimitRegions;

    /// <summary>If we should update on next frame</summary>
    private bool updateOnFirstSceneFrame;

    #region Archipelago

    /// <summary>If we are dealing with an Archipelago randomizer</summary>
    public static bool IsArchipelagoRando
    {
        get;
        private set;
    }

    /// <summary>The instance of the Archipelago plugin</summary>
    internal static BaseUnityPlugin? ArchipelagoInstance
    {
        get;
        private set;
    }

    /// <summary>Gets the Room Seed of the Archipelago</summary>
    /// <returns><see langword="string" /> containing the Archipelago Room Seed</returns>
    internal static string? GetArchiRoomSeed()
    {
        if (ArchipelagoInstance != null)
            return (string)Traverse.Create(ArchipelagoInstance).Field("subscribedArchipelago").Property("RoomSeed").GetValue();

        return null;
    }
    #endregion Archipelago

    /// <summary>The current scene loaded</summary>
    public static Scene CurrentScene
    {
        get;
        private set;
    }

    /// <summary>List of all registered randomizer names</summary>
    private static readonly HashSet<string> allRandomizers = [];

    /// <summary>List of all registered randomizer actions</summary>
    private static readonly HashSet<Randomizer_Info> allRandomizerActions = [];

    /// <summary>Mod's directory</summary>
    public static string DataLocation { get; private set; } = "";

    /// <summary>If the mod has save data.</summary>
    public bool HasSaveData => Settings.Settings.SaveData != null;

    /// <summary>If we are testing new things</summary>
    public static bool Testing { get; internal set; }

    /// <summary>If we actually want to randomize</summary>
    internal static bool randomize = true;

    /// <summary>Our reference for <see cref="Harmony" /></summary>
    internal static readonly Harmony harmony = new(GUID);

    /// <summary>The ModMenu settings menu window</summary>
    internal static SettingMenu cuteRandomizerSettingWindow;

    /// <summary>The supplier of RNG when no seed is wanted</summary>
    internal static System.Random noSeedRNG = new();

    /// <summary>Reference to our log source</summary>
    internal static ManualLogSource Log;

    /// <summary>On Startup (no window visible)</summary>
    private void Awake()
    {
        TrySetDataLocation();

        Settings.Settings.Init(Config);

        Log = Logger;

        // Access the instance to initialize each randomizer.
        _ = Enemy_Currency_Rando.Instance;
        _ = World_Currency_Drop_Rando.Instance;
        _ = Enemy_Health_Rando.Instance;
        _ = Enemy_Damage_Rando.Instance;
        _ = Hero_Damage_Rando.Instance;
        _ = Enemy_Size_Rando.Instance;
        _ = Hero_Size_Rando.Instance;
    }

    /// <summary>On Loading (window visible)</summary>
    private void Start()
    {
        TrySetDataLocation();

        // Check to see if we are going to be working with an Archipelago save
        if (Chainloader.PluginInfos.TryGetValue("moriko.silksong.randomizer", out PluginInfo Archipelago))
        {
            IsArchipelagoRando = true;
            ArchipelagoInstance = Archipelago.Instance;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        CurrentScene = SceneManager.GetActiveScene();

        harmony.Patch(
                        AccessTools.Method(typeof(HealthManager), "OnEnable"),
                        postfix: new HarmonyMethod(typeof(CuteRandoCore), nameof(HealthManager_OnEnable_Postfix)));
        harmony.Patch(AccessTools.Method(
                    typeof(Fsm), "Start"),
                        prefix: new HarmonyMethod(typeof(CuteRandoCore), nameof(Fsm_Start_Prefix)));

        foreach (KeyValuePair<string, Action> rando in activeGameStartup)
            rando.Value();
    }

    /// <summary>Grabs the data location if it is available</summary>
    /// <returns><see langword="true" /> if the <see cref="DataLocation" /> field is set</returns>
    private bool TrySetDataLocation()
    {
        if (string.IsNullOrEmpty(DataLocation) && !string.IsNullOrEmpty(Info.Location))
        {
            string checkString = "Ashilstraza-Smol_Randomizer";
            int index = Info.Location.IndexOf("Ashilstraza-Smol_Randomizer");
            DataLocation = Info.Location.Substring(0, index + checkString.Length);
            return true;
        }
        else if (!string.IsNullOrEmpty(DataLocation))
            return true;

        return false;
    }

    /// <summary>On Frame Update</summary>
    private void Update()
    {
        if (GameManager.SilentInstance == null)
            return;

        if (!randomize || (GameManager.instance.sm != null ? GameManager.instance.sm.sceneType : null) != SceneType.GAMEPLAY)
            return;

        if (updateActiveLimitRegions)
        {
            foreach (ICurrencyLimitRegion region in (HashSet<ICurrencyLimitRegion>)Traverse.Create<CurrencyObjectLimitRegion>().Field("_activeRegions").GetValue())
            {
                foreach (KeyValuePair<string, Action<ICurrencyLimitRegion>> randomizer in activeLimitRegions)
                    randomizer.Value(region);
            }

            updateActiveLimitRegions = false;
        }

        if (updateOnFirstSceneFrame)
        {
            foreach (KeyValuePair<string, Action<Scene>> randomizer in activeOnFirstSceneFrame)
                randomizer.Value(CurrentScene);

            updateOnFirstSceneFrame = false;
        }
#if TESTING
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Smol_Randomizer.Patchers.External_Patches.LoadPatches();
        }
#endif
    }

    /// <summary>Update the settings we care about</summary>
    /// <param name="args">The BepInEx setting that was changed</param>
    internal static void UpdateSettings(object _, EventArgs args)
    {
#if TESTING
        Testing = Settings.Settings.TestNewThings;
#endif
        randomize = Settings.Settings.EnableRandomizer;
        if (!randomize)
        {
            SmolRandomizerMenuBuilder.Enabled = SmolRandomizerMenuBuilder.LightGray;
            SmolRandomizerMenuBuilder.Disabled = SmolRandomizerMenuBuilder.LightGray;
        }
        else
            SettingMenu.ChangeColors(Settings.Settings.EnabledRandomizerColors);

        SettingMenu.thisSettingMenu?.UpdateAllSubMenuColors();
    }

    /// <summary>On Scene Transition, get ready to process the new <see cref="Scene" /></summary>
    /// <param name="scene">The new <see cref="Scene" /></param>
    /// <param name="mode"> 
    /// The <see cref="Scene" />'s <see cref="LoadSceneMode" />; We don't really care about it, but still pass it on
    /// </param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!randomize)
            return;

        CurrentScene = scene;
        HashSet<GameObject> objects = scene.GetRootGameObjects().ToHashSet();
        HashSet<GameObject> allSceneObjects = CuteRandoCore.AllObjects(objects);

        foreach (KeyValuePair<string, Action<Scene, LoadSceneMode, HashSet<GameObject>>> randomizer in activeOnSceneLoad)
            randomizer.Value(scene, mode, allSceneObjects);

        updateOnFirstSceneFrame = true;
        updateActiveLimitRegions = true;

        SceneFsmPatches.ApplyPatches(scene, objects);
        SceneObjectCollection.Instance.ApplyPatches(scene, objects);

        ObjectPatchCollection.OnSceneLoaded();
    }

    /// <summary>We be supportin Hot Reload bois!</summary>
    private void OnDestroy()
    {
        // First remove any fsm patches
        SceneFsmPatches.RemovePatches(CurrentScene);
        ObjectFsmPatches.RemovePatches();

        // Remove any object patches
        ObjectPatchCollection.RemovePatches();
        SceneObjectCollection.RemovePatches();

        // Next call each modules' Unload
        foreach (KeyValuePair<string, Action> randomizer in activeOnUnload)
        {
            randomizer.Value();
        }

        // Then Unhook Ourself
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // Finally do Harmony unpatches
        harmony.UnpatchSelf();
    }

    /// <summary>On Application Quit, call anything that cares about that</summary>
    private void OnApplicationQuit()
    {
        foreach (KeyValuePair<string, Action> randomizer in activeGameShutdown)
            randomizer.Value();
    }

    #region Randomizer Harmony Patches

    /// <summary>Patch that hooks the end of OnEnable of objects that have a HealthManager</summary>
    /// <param name="__instance">The <see cref="HealthManager" /> that we may want to adjust</param>
    private static void HealthManager_OnEnable_Postfix(HealthManager __instance)
    {
        if (!randomize)
            return;

        foreach (KeyValuePair<string, Action<HealthManager>> randomizer in activeEnemy)
            randomizer.Value(__instance);

        ObjectPatchCollection.ApplyPatches(__instance.gameObject);
    }

    /// <summary>Patch that hooks the end of OnEnable of damage hero objects</summary>
    /// <param name="__instance">      The hero damager</param>
    /// <param name="___healthManager">
    /// Private Variable: The <see cref="HealthManager" /> of the hero damager if it was an enemy
    /// </param>
    private static void DamageHero_OnEnable_Postfix(DamageHero __instance, HealthManager ___healthManager)
    {
        if (!randomize)
            return;

        foreach (KeyValuePair<string, Action<DamageHero, HealthManager>> randomizer in activeHeroDamager)
            randomizer.Value(__instance, ___healthManager);
    }

    /// <summary>Patch that hooks the begining of the <see cref="Fsm" /> Start method</summary>
    /// <param name="__instance">The instance of the <see cref="Fsm" /></param>
    /// <returns>
    /// Always returns <see langword="true" /> indicating that processing of the method should continue as normal
    /// </returns>
    private static bool Fsm_Start_Prefix(Fsm __instance)
    {
        if (__instance.GameObject == null || __instance.Started)
            return true;

        ObjectFsmPatches.ApplyPatches(__instance.GameObject);

        foreach (var randomizer in activeOnFsmStart)
            randomizer.Value(__instance);

        return true;
    }

    #endregion Randomizer Harmony Patches

    #region File_Import/Export

    /// <summary>Writes the save data for the current save slot.</summary>
    /// <param name="saveFile">The stream for the save file.</param>
    public void WriteSaveData(Stream saveFile)
    {
        RandoPerSaveData.Saving();
        string json = JsonConvert.SerializeObject(Settings.Settings.SaveData, Formatting.Indented);
        using StreamWriter sw = new(saveFile);

        try
        {
            sw.Write(json);
        }
        catch (Exception ex)
        {
            Log.LogError($"Exception encountered, unable to write per-save data for current save slot.\n" + ex.Message);
        }
    }

    /// <summary>Reads the save data for the current slave slot.</summary>
    /// <param name="saveFile">The stream for the save file.</param>
    public void ReadSaveData(Stream? saveFile)
    {
        if (saveFile == null)
        {
            Settings.Settings.SaveData = new();
            return;
        }

        using StreamReader sr = new(saveFile);

        try
        {
            Settings.Settings.SaveData = JsonConvert.DeserializeObject<RandoPerSaveData>(sr.ReadToEnd()) ?? new();
        }
        catch (Exception ex)
        {
            Log.LogError($"Exception encountered, unable to load per-save data for current save slot.\n" + ex.Message);
        }
    }

    /// <summary>
    /// Imports a json file to a <see langword="string" /> for further processing. Will auto append .json extension when
    /// looking for the file.
    /// </summary>
    /// <param name="fileName">    The file's name without extension</param>
    /// <param name="importTarget"><see langword="string" /> to load into</param>
    /// <param name="dataLocation">
    /// <see langword="string" /> of custom location to read data; if not supplied, it will be read from the default
    /// Smol Rando folder
    /// </param>
    public static void ImportJsonFile(string fileName, out string importTarget, string dataLocation = "")
    {
        if (!File.Exists((dataLocation is "" ? DataLocation : dataLocation) + "\\" + fileName + ".json"))
        {
            importTarget = "";
            return;
        }

        try
        {
            importTarget = File.ReadAllText((dataLocation is "" ? DataLocation : dataLocation) + "\\" + fileName + ".json");
        }
        catch (Exception ex)
        {
            Log.LogError($"Exception encountered, unable to import {fileName}.\n" + ex.Message);
            importTarget = "";
        }
    }

    /// <summary>Exports the given <see langword="object" /> to a json file. Will auto append .json extension.</summary>
    /// <param name="fileName">    The file's name without extension</param>
    /// <param name="exportTarget">The <see langword="object" /> to save</param>
    /// <param name="dataLocation">
    /// <see langword="string" /> of custom location to place data; if not supplied, it will be placed in the default
    /// Smol Rando folder
    /// </param>
    public static void ExportJsonFile(string fileName, object exportTarget, string dataLocation = "")
    {
        string json = JsonConvert.SerializeObject(exportTarget, Formatting.Indented);
        try
        {
            File.WriteAllText((dataLocation is "" ? DataLocation : dataLocation) + "\\" + fileName + ".json", json);
        }
        catch (Exception ex)
        {
            Log.LogError($"Exception encountered, unable to export {fileName}.\n" + ex.Message);
        }
    }

    #endregion File_Import/Export

    #region Randomizer_Functions

    /// <summary>Dictionary containing the randomizers that want to update the active <see cref="ICurrencyLimitRegion" /></summary>
    private static readonly Dictionary<string, Action<ICurrencyLimitRegion>> activeLimitRegions = [];

    /// <summary>Dictionary containing the randomizers that want to update on <see cref="Scene" /> load</summary>
    private static readonly Dictionary<string, Action<Scene, LoadSceneMode, HashSet<GameObject>>> activeOnSceneLoad = [];

    /// <summary>Dictionary containing the randomizers that want to update on game startup</summary>
    private static readonly Dictionary<string, Action> activeGameStartup = [];

    /// <summary>Dictionary containing the randomizers that want to update on game shutdown</summary>
    private static readonly Dictionary<string, Action> activeGameShutdown = [];

    /// <summary>Dictionary containing the randomizers that want to update on first frame of a new <see cref="Scene" /></summary>
    private static readonly Dictionary<string, Action<Scene>> activeOnFirstSceneFrame = [];

    /// <summary>Dictionary containing the randomizers that want to update on unload</summary>
    private static readonly Dictionary<string, Action> activeOnUnload = [];

    /// <summary>Dictionary containing the randomizers that want to update when an enemy is enabled</summary>
    private static readonly Dictionary<string, Action<HealthManager>> activeEnemy = [];

    /// <summary>Dictionary containing the randomizers that want to update when the hero is damaged</summary>
    private static readonly Dictionary<string, Action<DamageHero, HealthManager>> activeHeroDamager = [];

    /// <summary>Dictionary containing the randomizers that want to update when an Fsm starts</summary>
    private static readonly Dictionary<string, Action<Fsm>> activeOnFsmStart = [];

    /// <summary>Dictionary containing the descriptions of all the randomizers</summary>
    private static readonly Dictionary<string, string> randomizerDescriptions = [];

    /// <summary>If we have patched <see cref="DamageHero" />'s OnEnable</summary>
    private static bool patchedDamageHero = false;

    /// <summary>Create the custom mod menu</summary>
    /// <returns>the built mod menu</returns>
    public AbstractMenuScreen BuildCustomMenu()
    {
        cuteRandomizerSettingWindow = new(MODNAME);
        return cuteRandomizerSettingWindow;
    }

    /// <summary>Retrieves the description of the given randomizer</summary>
    /// <param name="randoName">The name of the randomizer we want the description for</param>
    /// <returns>The description of the given randomizer, returns an empty string if it was not found</returns>
    public static string GetRandoDescription(string randoName)
    {
        randomizerDescriptions.TryGetValue(randoName, out string description);
        return description;
    }

    /// <summary>Sets the description of the given randomizer</summary>
    /// <param name="randoName">       The name of the randomizer we want to add the description of</param>
    /// <param name="randoDescription">The description of the randomizer</param>
    internal static void AddRandoDescription(string randoName, string randoDescription)
    {
        randomizerDescriptions.Add(randoName, randoDescription);
    }

    /// <summary>Registers a new randomizer to be used.</summary>
    /// <param name="randomizer">
    /// A <see cref="Randomizer_Info" /> object that contains the name of the randomizer, the type, and the method to
    /// call when needed.
    /// </param>
    /// <returns><see langword="true" /> if the randomizer was registered, otherwise <see langword="false" /></returns>
    /// <exception cref="ArgumentNullException">Thrown if the randomizer's info being registered is <see langword="null" /></exception>
    public static bool RegisterRandomizer(Randomizer_Info randomizer)
    {
        if (randomizer == null)
            throw new ArgumentNullException(nameof(randomizer), "Unable to register null as a randomizer.");
        else if (randomizer.Name == null)
            throw new ArgumentException("Randomizer has a null name.", nameof(randomizer.Name));
        else if (randomizer.Method == null)
            throw new ArgumentException("Randomizer has a null action.", nameof(randomizer.Method));

        foreach (Randomizer_Info randoInfo in allRandomizerActions)
        {
            if (randomizer.Method == randoInfo.Method)
            {
                if (randoInfo.RandomizerType.Equals(RandomizerEventType.OnUnload))
                    DebugLog($"Unable to register randomizer action OnUnload: Duplicate action. Safe to ignore if the randomizer was disabled, then reenabled!", DebugLogOptions.Info);
                else
                    DebugLog($"Unable to register randomizer action: Duplicate action.", DebugLogOptions.Error, true);
            }
        }

        if (!allRandomizerActions.Add(randomizer))
            return false;

        if (allRandomizers.Add(randomizer.Name))
            Log.LogInfo($"Registering randomizer: {randomizer.Name}.");

        switch (randomizer.RandomizerType)
        {
            case RandomizerEventType.ActiveHeroDamager:
                activeHeroDamager.Add(
                    randomizer.Name,
                    (Action<DamageHero, HealthManager>)DelegateHelper(
                        typeof(Action<DamageHero, HealthManager>),
                        randomizer.Method,
                        randomizer.Object));

                if (!patchedDamageHero)
                {
                    harmony.Patch(
                        AccessTools.Method(typeof(DamageHero), "OnEnable"),
                        postfix: new HarmonyMethod(typeof(CuteRandoCore), nameof(DamageHero_OnEnable_Postfix)));
                    patchedDamageHero = true;
                }

                break;

            case RandomizerEventType.ActiveEnemy:
                activeEnemy.Add(
                    randomizer.Name,
                    (Action<HealthManager>)DelegateHelper(
                        typeof(Action<HealthManager>),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.ActiveLimitRegion:
                activeLimitRegions.Add(
                    randomizer.Name,
                    (Action<ICurrencyLimitRegion>)DelegateHelper(
                        typeof(Action<ICurrencyLimitRegion>),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.OnSceneLoad:
                activeOnSceneLoad.Add(
                    randomizer.Name,
                    (Action<Scene, LoadSceneMode, HashSet<GameObject>>)DelegateHelper(
                        typeof(Action<Scene, LoadSceneMode, HashSet<GameObject>>),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.OnUnload:
                activeOnUnload.Add(
                    randomizer.Name,
                    (Action)DelegateHelper(
                        typeof(Action),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.OnFirstSceneFrame:
                activeOnFirstSceneFrame.Add(
                    randomizer.Name,
                    (Action<Scene>)DelegateHelper(
                        typeof(Action<Scene>),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.GameStartup:
                activeGameStartup.Add(
                    randomizer.Name,
                    (Action)DelegateHelper(
                        typeof(Action),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.GameShutdown:
                activeGameShutdown.Add(
                    randomizer.Name,
                    (Action)DelegateHelper(
                        typeof(Action),
                        randomizer.Method,
                        randomizer.Object));
                break;

            case RandomizerEventType.FSM_Start:
                activeOnFsmStart.Add(
                    randomizer.Name,
                    (Action<Fsm>)DelegateHelper(
                        typeof(Action<Fsm>),
                        randomizer.Method,
                        randomizer.Object));
                break;

            default:
                Log.LogError("Unimplemented entryType");
                allRandomizerActions.Remove(randomizer);
                return false;
        }

        return true;

        static Delegate DelegateHelper(Type type, MethodInfo methodInfo, object firstArgument)
        {
            return Delegate.CreateDelegate(type: type, method: methodInfo, firstArgument: firstArgument);
        }
    }

    /// <summary>Unregisters a randomizer that was used.</summary>
    /// <param name="randomizer">
    /// A <see cref="Randomizer_Info" /> object that contains the name of the randomizer, the type, and the method to
    /// call when needed.
    /// </param>
    /// <returns><see langword="true" /> if the randomizer was unregistered, otherwise <see langword="false" /></returns>
    /// <exception cref="ArgumentNullException">Thrown if the randomizer's info being unregistered is <see langword="null" /></exception>
    public static bool UnregisterRandomizer(Randomizer_Info randomizer)
    {
        if (randomizer == null)
            throw new ArgumentNullException(nameof(randomizer), "Unable to unregister a null randomizer.");

        if (randomizer.Name == null)
            throw new ArgumentException("Unable to unregister a randomizer with a null name.", nameof(randomizer.Name));

        if (!allRandomizerActions.Remove(randomizer))
            return false;

        Log.LogInfo($"Unregistering randomizer event: {randomizer.RandomizerType} from {randomizer.Name}.");

        switch (randomizer.RandomizerType)
        {
            case RandomizerEventType.ActiveHeroDamager:
                activeHeroDamager.Remove(randomizer.Name);
                break;

            case RandomizerEventType.ActiveEnemy:
                activeEnemy.Remove(randomizer.Name);
                break;

            case RandomizerEventType.ActiveLimitRegion:
                activeLimitRegions.Remove(randomizer.Name);
                break;

            case RandomizerEventType.OnSceneLoad:
                activeOnSceneLoad.Remove(randomizer.Name);
                break;

            case RandomizerEventType.OnUnload:
                Log.LogError("Unable to unregister OnUnload. It is a bad idea, that is why.");
                break;

            case RandomizerEventType.OnFirstSceneFrame:
                activeOnFirstSceneFrame.Remove(randomizer.Name);
                break;

            case RandomizerEventType.GameStartup:
                activeGameStartup.Remove(randomizer.Name);
                break;

            case RandomizerEventType.GameShutdown:
                activeGameShutdown.Remove(randomizer.Name);
                break;

            case RandomizerEventType.FSM_Start:
                activeOnFsmStart.Remove(randomizer.Name);
                break;

            default:
                Log.LogError("Unimplemented entryType");
                return false;
        }

        if (allRandomizerActions.FirstOrDefault(x => x.Name == randomizer.Name) == null)
            allRandomizers.Remove(randomizer.Name);

        return true;
    }

    #endregion Randomizer_Functions

    #region Helper_Functions

    /// <summary>Helper method for grabbing private variables</summary>
    /// <param name="type"> The private field's class.</param>
    /// <param name="field">The private field we want.</param>
    /// <returns>A <see cref="Traverse" /> containing the private field</returns>
    public static Traverse TraverseCreator(object type, string field)
    {
        return Traverse.Create(type).Field(field);
    }

    /// <summary>Helper to simplify using <see cref="Tuple" /> s to get a random <see langword="float" /> value</summary>
    /// <param name="tuple">The <see cref="Tuple" /> to use as min and max <see langword="float" /> values</param>
    /// <param name="seed"> 
    /// The seed to ensure that we are deterministic, if seed is <see cref="int.MinValue" /> then we don't use that.
    /// </param>
    /// <returns>A random <see langword="float" /> between the min and max of the <see cref="Tuple" /></returns>
    public static float RandomFloat((float min, float max) tuple, int seed = int.MinValue)
    {
        return RandomFloat(tuple.min, tuple.max, seed);
    }

    public static int RandomInt((int min, int max) tuple, int seed = int.MinValue)
    {
        return RandomInt(tuple.min, tuple.max, seed);
    }

    /// <summary>Helper to choose a random value</summary>
    /// <param name="min"> Minimum random value, is inclusive</param>
    /// <param name="max"> Maximum random value, is inclusive when seeded, exclusive when it is not.</param>
    /// <param name="seed">
    /// The seed to ensure that we are deterministic, if seed is <see cref="int.MinValue" /> then we don't use that.
    /// </param>
    /// <returns>A random <see langword="float" /> between the min and max</returns>
    public static float RandomFloat(float min, float max, int seed = int.MinValue)
    {
        if (seed > int.MinValue)
        {
            UnityEngine.Random.InitState(seed);
            return UnityEngine.Random.Range(min, max);
        }
        double num = noSeedRNG.NextDouble();
        return (float)((num * (max - min)) + min);
    }

    /// <summary>Helper to choose a random value</summary>
    /// <param name="min"> Minimum random value, is inclusive</param>
    /// <param name="max"> Maximum random value, is inclusive</param>
    /// <param name="seed">
    /// The seed to ensure that we are deterministic, if seed is <see cref="int.MinValue" /> then we don't use that.
    /// </param>
    /// <returns>A random <see langword="int" /> between the min and max</returns>
    public static int RandomInt(int min, int max, int seed = int.MinValue)
    {
        if (seed > int.MinValue)
        {
            UnityEngine.Random.InitState(seed);
            return UnityEngine.Random.Range(min, max + 1); // we want max to be inclusive
        }
        return noSeedRNG.Next(min, max + 1);
    }

    /// <summary>Creates a new save seed</summary>
    /// <returns>A new save seed</returns>
    public static int GetNewSaveSeed() => UnityEngine.Random.Range(int.MinValue + 1, int.MaxValue);

    /// <summary>Inspired by SimpleEnemyRando's GetCode() for getting the <see langword="byte" /> s in a <see langword="string" />.</summary>
    /// <param name="modifier">A <see langword="string" /> to modify the seed.</param>
    /// <returns>A modified seed</returns>
    public static int RNGSeed(string modifier)
    {
        int saveSeed = Settings.Settings.SaveData.SaveSeed;
        foreach (byte b in Encoding.Unicode.GetBytes(modifier))
        {
            saveSeed += (int)b;
        }
        return saveSeed;
    }

    /// <summary>Array of boss names that we want to look for</summary>
    public static readonly string[] bossFilter =
    [
        "Lace Boss1", "Lace Boss2 New", "Lost Lace Boss", // Lace 1,2,3
        "Phantom",
        "Silk Boss", // GMS
        "Bone Beast", // Bell Beast
        "Trobbio", "Tormented Trobbio", // Trobbio 1,2
        "Mapper Spar NPC", // Shakra
        "SG_head", // 4th Chourus
        "Flower Queen Boss", // Nyleth
        "Seth",
        "Dancer A", // Cogwork & Clover Dancers
        "Dancer B", // Cogwork & Clover Dancers
        "Song Knight", // Second Sentinel
        "Coral Conch Driller Giant Solo", // Enraged Conchfly
        "Driller A", // Conchfly Duo
        "Driller B", // Conchfly Duo
        "Last Judge",
        "Splinter Queen", // Sister Splinter
        "Spinner Boss", // Widow
        "Vampire Gnat", // Moorwing
        "Crawfather",
        "Hunter Queen Boss", // Karmelita
        "Skull King", // Skull Tyrant
        "Mossbone Mother", // Moss Mother
        "Swamp Shaman", // Groal
        "Roachkeeper Chef", // Chef Lugoli
        "Slab Fly Broodmother",
        "Garmond Fighter",
        "Coral Warrior Grey", // Watcher at the Edge
        "Cloverstag White Boss", // Palestag
        "Dock Guard Slasher", // Signis
        "Dock Guard Thrower", // Gron
        "Bone Hunter Trapper", // Gurr
        "Zap Core Enemy", // Voltwyrn
        "Pinstress Boss",
        "Giant Centipede", // Bell Eater
        "Conductor Boss", // Unraveled
        "First Weaver",
    ];

    public static readonly string[] enemyFilter =
    [
        "Bay Pirate Hulk",
    ];

    /// <summary>
    /// Checks to see if a given <see cref="GameManager" /> is attached to a boss
    /// <para>Logic based off of the version from SimpleEnemyRando</para>
    /// </summary>
    /// <param name="thing"><see cref="GameManager" /> we want to check</param>
    /// <returns><see langword="true" /> if it is a boss, otherwise <see langword="false" /></returns>
    public static bool IsBoss(GameObject thing)
    {
        // Test if thing is somehow null or it has no death effect (moss mother arena eggs for example)
        if (thing == null || thing.GetComponent<EnemyDeathEffects>() is EnemyDeathEffectsNoEffect)
            return false;

        // Test by enemy name, catching any enemies that were found to be erroniously detected as a possible boss
        foreach (string enemyName in enemyFilter)
            if (thing.name.Equals(enemyName))
                return false;

        // Test by boss name, explicit matching just to ensure that random enemies don't get accidentally marked as
        // bosses just because their name contains a boss' name
        foreach (string bossName in bossFilter)
            if (thing.name.Equals(bossName))
                return true;

        // Test by boss title card
        foreach (PlayMakerFSM fsm in thing.GetComponents<PlayMakerFSM>())
        {
            foreach (FsmState state in fsm.FsmStates)
            {
                if (state?.Actions.Any(action => action is DisplayBossTitle) == true)
                {
                    DebugLog($"Enemy found with Boss Title that was not in either list, {thing.name} in scene {thing.scene.name}", DebugLogOptions.Warning);
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Culls a <see langword="string" /> name to remove any trailing (X)
    /// <para>
    /// Additionally, it removes "[Enemy Rando]" from the begining of a name, allowing for Simple Enemy Rando enemies to
    /// be seen proper
    /// </para>
    /// </summary>
    /// <remarks>
    /// Removes ( and anything after that first. Then removes [Enemy Rando] if it exists. Then removes any given prefix,
    /// and finally removes any given suffix. Additonally, it removes any whitespace after removals.
    /// </remarks>
    /// <param name="name">        The name to cull</param>
    /// <param name="removePrefix">Optional: additional prefix to remove</param>
    /// <param name="removeSuffix">Optional additional suffix to remove</param>
    /// <returns>The culled name</returns>
    public static string CullName(string name, string removePrefix = "", string removeSuffix = "")
    {
        int cullIndex = name.IndexOf('(');
        if (cullIndex > 0)
            name = name[..cullIndex].TrimEnd();

        name = name.Replace("[Enemy Rando]", "").TrimStart();

        if (removePrefix is not "")
            name = name.Replace(removePrefix, "").TrimStart();

        if (removeSuffix is not "")
            name = name.Replace(removeSuffix, "").TrimEnd();

        return name;
    }

    public static HashSet<GameObject> AllObjects(HashSet<GameObject> objects)
    {
        HashSet<GameObject> fullList = [];

        foreach (GameObject obj in objects)
        {
            fullList.Add(obj);

            if (obj.transform.childCount > 0)
                ChildObjects(obj.transform.GetChildren(), 0);
        }

        return fullList;

        void ChildObjects(Transform[] children, int depth)
        {
            foreach (Transform child in children)
            {
                fullList.Add(child.gameObject);

                if (child.childCount > 0 && depth < 21)
                    ChildObjects(child.GetChildren(), depth + 1);
                else if (depth >= 21)
                    CuteRandoCore.DebugLog("Child depth greater than 20!", DebugLogOptions.Error, true);
            }
        }
    }

    /// <summary>
    /// Method for automagically taking a message and outputting it if the specific compiler conditional was met.
    /// </summary>
    /// <param name="message">   The message to output</param>
    /// <param name="level">     The level of debug message (0-4)</param>
    /// <param name="debugBreak">
    /// Optional: <see langword="true" /> if an attached debugger should break at the end of printing the message to the
    /// log. Defaults to <see langword="false" />.
    /// </param>
    [DebuggerHidden]
    [System.Diagnostics.Conditional("TESTING")]
    internal static void TestingLog(string message, DebugLogOptions level, bool debugBreak = false)
        => DebugLog(message, level, Testing);

    /// <inheritdoc cref="TestingLog" />
    /// <exception cref="NotImplementedException">Thrown if an unimplemented log level was used</exception>
    [DebuggerHidden]
    [System.Diagnostics.Conditional("DEBUG")]
    internal static void DebugLog(string message, DebugLogOptions level, bool debugBreak = false)
    {
#if DEBUG
        if ((int)level < Settings.Settings.DebugLevel)
            return;

        switch (level)
        {
            case DebugLogOptions.Info:
                Log.LogInfo(message);
                break;

            case DebugLogOptions.Message:
                Log.LogMessage(message);
                break;

            case DebugLogOptions.Warning:
                Log.LogWarning(message);
                break;

            case DebugLogOptions.Error:
                Log.LogError(message);
                break;

            case DebugLogOptions.Fatal:
                Log.LogFatal(message);
                break;

            default:
                throw new NotImplementedException();
        }

        if (debugBreak && (System.Diagnostics.Debugger.IsAttached))
            System.Diagnostics.Debugger.Break();
#endif
    }

    #endregion Helper_Functions
}

/// <summary>The various levels of debug logging</summary>
public enum DebugLogOptions
{
    Info,
    Message,
    Warning,
    Error,
    Fatal
}

/// <summary>The various types of events to handle for randomizers.</summary>
public enum RandomizerEventType
{
    ActiveEnemy,
    ActiveLimitRegion,
    OnSceneLoad,
    OnFirstSceneFrame,
    GameStartup,
    GameShutdown,
    ActiveHeroDamager,
    OnUnload,
    FSM_Start
}

/// <summary>Contains the information for a randomizer that wants to be added.</summary>
/// <param name="name">          Unique name of the randomizer.</param>
/// <param name="randomizerType">The type of the randomizer.</param>
/// <param name="method">        The method to call to use the randomizer.</param>
public class Randomizer_Info(string name, RandomizerEventType randomizerType, MethodInfo method, object o)
{
    /// <summary>Unique name of the randomizer.</summary>
    public string Name => name;

    /// <summary>The type of the randomizer.</summary>
    public RandomizerEventType RandomizerType => randomizerType;

    /// <summary>The method to call to use the randomizer.</summary>
    public MethodInfo Method => method;

    /// <summary>The first argument of the method being called.</summary>
    public object Object => o;
}