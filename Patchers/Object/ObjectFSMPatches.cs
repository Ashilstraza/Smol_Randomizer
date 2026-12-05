using HutongGames.PlayMaker;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Patchers.Object;

/// <summary>Handles patching <see cref="GameObject" /><see cref="PlayMakerFSM" /> s</summary>
internal class ObjectFsmPatches
{
    /// <summary>Class for containing a set of <see cref="ObjectStateAction" /> patches</summary>
    public class ObjectStateAction : FsmPatchCollections_Base<StateActionPatch, StateActionPatchSet, FsmStateAction>;

    /// <summary>Class for containing a set of <see cref="ObjectState" /> patches</summary>
    public class ObjectState : FsmPatchCollections_Base<StatePatch, StatePatchSet, FsmState>;

    /// <summary>Class for containing a set of <see cref="PlayMakerFSM" /> patches</summary>
    public class ObjectFsms : FsmPatchCollections_Base<FsmPatch, FsmPatchSet, PlayMakerFSM>;

    /// <summary>A set of <see cref="ObjectStateAction" /> patches</summary>
    public static readonly ObjectStateAction objectStateAction = new();

    /// <summary>As set of <see cref="ObjectState" /> patches</summary>
    public static readonly ObjectState objectState = new();

    public static readonly ObjectFsms objectFSMPatches = new();

    /// <summary>Set of patched objects</summary>
    internal static HashSet<GameObject> patchedObjects = [];

    /// <summary>Called when the scene loads to clear out unloaded objects</summary>
    internal static void OnSceneLoaded()
=> patchedObjects.RemoveWhere(obj => obj == null);

    /// <summary>Registers a collection of patches</summary>
    /// <param name="objectPatchCollection">The collection of patches to add</param>
    public static void RegisterPatchCollection(List<IFsmPatch> objectPatchCollection)
    {
        int stateActionPatches = 0;
        int statePatches = 0;
        int fsmPatches = 0;

        foreach (var patch in objectPatchCollection)
        {
            if (patch is StateActionPatch or StateActionPatchSet)
                stateActionPatches += objectStateAction.RegisterPatchInCollection(patch.Name, patch);
            else if (patch is StatePatchSet or StatePatch)
                statePatches += objectState.RegisterPatchInCollection(patch.Name, patch);
            else if (patch is FsmPatchSet or FsmPatch)
                fsmPatches += objectFSMPatches.RegisterPatchInCollection(patch.Name, patch);
            else
                CuteRandoCore.DebugLog($"Register patch called with invalid patch type, Name: {patch.Name}, Type: {patch.GetType()}", DebugLogOptions.Error, true);
        }

        CuteRandoCore.Log.LogInfo($"Registered {stateActionPatches} Object State Action Patches, {statePatches} Object State Patches, and {fsmPatches} Object Fsm Patches");
    }

    /// <summary>Unregisters a collection of patches</summary>
    /// <param name="objectPatchCollection">The collection of patches to remove</param>
    public static void UnregisterPatchCollection(List<IFsmPatch> objectPatchCollection)
    {
        int stateActionPatches = 0;
        int statePatches = 0;
        int fsmPatches = 0;

        RemovePatchesFromObjects(objectPatchCollection);

        foreach (var patch in objectPatchCollection)
        {
            if (patch is StateActionPatch or StateActionPatchSet)
                stateActionPatches += objectStateAction.UnregisterPatchInCollection(patch.Name, patch);
            else if (patch is StatePatch or StatePatchSet)
                statePatches += objectState.UnregisterPatchInCollection(patch.Name, patch);
            else if (patch is FsmPatchSet or FsmPatch)
                fsmPatches += objectFSMPatches.UnregisterPatchInCollection(patch.Name, patch);
            else
                CuteRandoCore.DebugLog($"Unregister patch called with invalid patch type, Name: {patch.Name}, Type: {patch.GetType()}", DebugLogOptions.Error, true);
        }

        CuteRandoCore.Log.LogInfo($"Unregistered {stateActionPatches} Object State Action Patches, {statePatches} Object State Patches, and {fsmPatches} Object Fsm Patches");
    }

    /// <summary>Registers a patch and overwrites any existing ones with the new one</summary>
    /// <param name="patch">The patch to add</param>
    /// <returns>If the patch was added</returns>
    public static bool OverwritePatch(IFsmPatch patch)
    {
        if (patch is StateActionPatch actionPatch)
        {
            objectStateAction.Patches.TryGetValue(actionPatch.Name, out var patchSet);

            var oldPatch = patchSet?.Where(p => p.FsmName.Equals(actionPatch.FsmName)
                                                && p.Name.Equals(actionPatch.Name)
                                                && p.TypeString.Equals(actionPatch.TypeString)).FirstOrDefault();
            if (oldPatch != null && patchSet != null)
            {
                patchSet.Remove(oldPatch);
                patchSet.Add(actionPatch);
                return true;
            }

            oldPatch = patchSet?.Where(p => p.FsmName.Equals(actionPatch.FsmName)
                                                && p.NameArray.Contains(actionPatch.Name)
                                                && p.TypeString.Equals(actionPatch.TypeString)).FirstOrDefault();

            if (oldPatch != null && patchSet != null)
            {
                oldPatch.NameArray = oldPatch.NameArray.Except([actionPatch.Name]).ToArray();
                patchSet.Add(actionPatch);
                return true;
            }
        }
        else if (patch is StatePatch statePatch)
        {
            objectState.Patches.TryGetValue(statePatch.Name, out var patchSet);

            var oldPatch = patchSet?.Where(p => p.FsmName.Equals(statePatch.FsmName)
                                                && p.Name.Equals(statePatch.Name)).FirstOrDefault();
            if (oldPatch != null && patchSet != null)
            {
                patchSet.Remove(oldPatch);
                patchSet.Add(statePatch);
                return true;
            }

            oldPatch = patchSet?.Where(p => p.FsmName.Equals(statePatch.FsmName)
                                                && p.NameArray.Contains(statePatch.Name)).FirstOrDefault();

            if (oldPatch != null && patchSet != null)
            {
                oldPatch.NameArray = oldPatch.NameArray.Except([statePatch.Name]).ToArray();
                patchSet.Add(statePatch);
                return true;
            }
        }
        else if (patch is FsmPatch)
            throw new NotImplementedException();
        else
            CuteRandoCore.DebugLog($"Overwrite patch called with invalid patch type; Name: {patch.Name}, Enemy Name: {patch.Name}, Type: {patch.GetType()}", DebugLogOptions.Error, true);
        return false;
    }

    /// <summary>Apply the various object patches</summary>
    /// <param name="obj">The object to patch</param>
    internal static void ApplyPatches(GameObject obj)
    {
        {
            if (patchedObjects.Contains(obj))
            {
                CuteRandoCore.TestingLog($"Object attempted to patch again; Name: {obj.name}", DebugLogOptions.Message, true);
                return; // Don't reapply patches
            }

            string objName = CuteRandoCore.CullName(obj.name);

            bool patched = false;

            patched = patched | objectFSMPatches.ApplyPatches(objName, obj);
            patched = patched | objectState.ApplyPatches(objName, obj);
            patched = patched | objectStateAction.ApplyPatches(objName, obj);

            if (patched)
                patchedObjects.Add(obj);
        }
    }

    /// <summary>Called to remove all object patches</summary>
    internal static void RemovePatches()
    {
        for (int i = patchedObjects.Count - 1; i >= 0; i--)
        {
            RemovePatches(patchedObjects.ElementAt(i));
        }
    }

    /// <summary>Remove the various object patches</summary>
    /// <param name="obj">The object to unpatch</param>
    internal static void RemovePatches(GameObject obj)
    {
        if (obj == null)
            return;

        string enemyName = obj.name;

        if (!objectStateAction.PatchedObjects.ContainsKey(enemyName) && !objectState.PatchedObjects.ContainsKey(enemyName))
            return;

        bool unpatched = false;

        unpatched = unpatched | objectStateAction.RemovePatches(enemyName, obj);
        unpatched = unpatched | objectState.RemovePatches(enemyName, obj);
        unpatched = unpatched | objectFSMPatches.RemovePatches(enemyName, obj);

        if (unpatched)
            patchedObjects.Remove(obj);
    }

    /// <summary>Removes all patches from a given list from objects</summary>
    /// <param name="objectPatchCollection">List of patches to remove</param>
    private static void RemovePatchesFromObjects(List<IFsmPatch> objectPatchCollection)
    {
        foreach (var obj in patchedObjects)
        {
            if (obj == null)
                continue;

            foreach (var patch in objectPatchCollection)
            {
                if (patch.Name == "" && patch.NameArray.Length > 0)
                {
                    bool found = false;

                    foreach (var name in patch.NameArray)
                        if (CuteRandoCore.CullName(obj.name) == patch.Name)
                            found = true;

                    if (!found)
                        continue;
                }
                else if (CuteRandoCore.CullName(obj.name) != patch.Name)
                    continue;

                if (patch is StateActionPatch stateActionPatch)
                {
                    stateActionPatch.RemovePatch(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj, savedObjects: stateActionPatch.SavedObjects));
                }
                else if (patch is StateActionPatchSet stateActionPatchSet)
                {
                    stateActionPatchSet.RemovePatches(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj));
                }
                else if (patch is StatePatch statePatch)
                {
                    statePatch.RemovePatch(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj, savedObjects: statePatch.SavedObjects));
                }
                else if (patch is StatePatchSet statePatchSet)
                {
                    statePatchSet.RemovePatches(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj));
                }
                else if (patch is FsmPatch fsmPatch)
                {
                    fsmPatch.RemovePatch(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj, savedObjects: fsmPatch.SavedObjects));
                }
                else if (patch is FsmPatchSet fsmPatchSet)
                {
                    fsmPatchSet.RemovePatches(obj.gameObject.GetComponents<PlayMakerFSM>(), new(obj));
                }
                else
                    CuteRandoCore.DebugLog($"RemovePatches called with invalid patch type, Name: {patch.Name}, Type: {patch.GetType()}", DebugLogOptions.Error, true);
            }
        }
    }
}