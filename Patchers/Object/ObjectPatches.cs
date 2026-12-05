using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Patchers.Object;

/// <summary>Class for containing a set of object patches</summary>
public class ObjectPatchCollection : ObjectPatchCollection_Base<ObjectPatch, ObjectPatchSet, GameObject, GameObject>
{
    /// <summary>Make a singleton of this class</summary>
    private static readonly Lazy<ObjectPatchCollection> instance = new(() => new ObjectPatchCollection());

    /// <summary>A set of object patches</summary>
    public static ObjectPatchCollection Instance => instance.Value;

    /// <summary>Set of patched <see cref="GameObject" /> s</summary>
    private HashSet<GameObject> patchedObjects = [];

    /// <summary>Called when the scene loads to clear out unloaded objects</summary>
    internal static void OnSceneLoaded()
    {
        Instance.patchedObjects.RemoveWhere(enemy => enemy == null);
    }

    /// <summary>Apply the various object patches</summary>
    /// <param name="obj">The <see cref="GameObject" /> to patch</param>
    internal static void ApplyPatches(GameObject obj)
    {
        if (obj == null)
            return;

        string objName = CuteRandoCore.CullName(obj.name);

        if (!Instance.PatchedObjects.ContainsKey(objName))
            return;

        Instance.ApplyPatches(objName, obj);

        Instance.patchedObjects.Add(obj);
    }

    /// <summary>Called to remove all object patches</summary>
    internal static void RemovePatches()
    {
        for (int i = Instance.patchedObjects.Count - 1; i >= 0; i--)
            RemovePatches(Instance.patchedObjects.ElementAt(i));
    }

    /// <summary>Remove the various object patches</summary>
    /// <param name="enemy">The <see cref="GameObject" /> to unpatch</param>
    internal static void RemovePatches(GameObject enemy)
    {
        if (enemy == null)
            return;

        if (!Instance.PatchedObjects.ContainsKey(enemy.name))
            return;

        Instance.RemovePatches(enemy.name, enemy);

        Instance.patchedObjects.Remove(enemy);
    }

    /// <summary>Register a collection of patches</summary>
    /// <param name="patchCollection">A list containing the patches to register</param>
    /// <returns>The number of patches registered</returns>
    public static void RegisterPatchCollection(List<IObjectPatch> patchCollection)
    {
        int patchTotal = 0;

        foreach (var patch in patchCollection)
        {
            if (patch.Name is "")
            {
                if (patch.NameArray.Length == 0)
                {
                    CuteRandoCore.DebugLog("Object Patch has empty name and no name array, skipping registering patch.", DebugLogOptions.Error, true);
                    continue;
                }

                foreach (var name in patch.NameArray)
                    patchTotal += Instance.RegisterPatchInCollection(name, patch);
            }
            else
                patchTotal += Instance.RegisterPatchInCollection(patch.Name, patch);
        }

        CuteRandoCore.Log.LogInfo($"Registered {patchTotal} Object Patches");
    }

    /// <summary>Unregister a collection of patches</summary>
    /// <param name="patchCollection">A list containing the patches to unregister</param>
    /// <returns>The number of patches unregistered</returns>
    public static void UnregisterPatchCollection(List<IObjectPatch> patchCollection)
    {
        int patchTotal = 0;

        foreach (var patch in patchCollection)
        {
            if (patch.Name is "")
            {
                if (patch.NameArray.Length == 0)
                {
                    CuteRandoCore.DebugLog("Object Patch has empty name and no name array, skipping unregistering patch.", DebugLogOptions.Error, true);
                    continue;
                }

                foreach (var name in patch.NameArray)
                    patchTotal += Instance.UnregisterPatchInCollection(name, patch);
            }
            else
                patchTotal += Instance.UnregisterPatchInCollection(patch.Name, patch);
        }

        CuteRandoCore.Log.LogInfo($"Unregistered {patchTotal} Object Patches");
    }
}

/// <summary>Set of patches for <see cref="GameObject" /> s</summary>
/// <param name="objectName"> Name of the object to patch</param>
/// <param name="patches">    Set of patches to apply to the object</param>
/// <param name="objectNames">Names of the objects to patch</param>
public class ObjectPatchSet : ObjectPatchSet_Base<ObjectPatch, GameObject, GameObject>, IObjectPatchSet
{
    /// <inheritdoc cref="ObjectPatchSet" />
    public ObjectPatchSet(string objectName, List<ObjectPatch> patches)
        : base(objectName, patches)
        => PopulateChildFields();

    /// <inheritdoc cref="ObjectPatchSet" />
    public ObjectPatchSet(string[] objectNames, List<ObjectPatch> patches)
        : this("", patches)
    {
        NameArray = objectNames;

        PopulateChildFields();
    }

    internal override void PopulateChildFields()
    {
        foreach (var patch in Patches)
        {
            if (patch.Name is "")
                patch.Name = Name;
            if (patch.NameArray is null or [])
                patch.NameArray = NameArray;
        }
    }

    public override object Clone()
    {
        List<ObjectPatch> newList = [];

        foreach (var patch in Patches)
            newList.Add(patch);

        if (NameArray.Length > 0)
            return new ObjectPatchSet(NameArray, newList);
        return new ObjectPatchSet(Name, newList);
    }
}

/// <summary>Patch for an <see cref="GameObject" /></summary>
/// <param name="objectName">Name of the object to patch</param>
/// <param name="patch">     The patch for the object</param>
/// <param name="unpatch">   Optional unpatcher for undoing the changes</param>
public class ObjectPatch(string objectName, Action<GameObject, PatchParam> patch, Action<GameObject, PatchParam>? unpatch = null)
        : ObjectPatch_Base<GameObject, GameObject>(objectName, patch, unpatch), IObjectPatch
{
    /// <inheritdoc cref="ObjectPatch" />
    /// <param name="objectNames"><see cref="Array" /> of names for enemies to patch</param>
    public ObjectPatch(string[] objectNames, Action<GameObject, PatchParam> patch, Action<GameObject, PatchParam>? unpatch = null)
        : this("", patch, unpatch)
    {
        NameArray = objectNames;
    }

    public override void ApplyPatch(GameObject[] patchTargets, PatchParam param)
    {
        foreach (var target in patchTargets)
        {
            ApplyPatch(target, param);
        }
    }

    public override void ApplyPatch(GameObject patchTarget, PatchParam param)
    {
        if (param.Obj == null)
            param = new(patchTarget, patchTarget.scene, SavedObjects);

        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Patch(patchTarget, param);
    }

    public override void RemovePatch(GameObject[] patchTargets, PatchParam param)
    {
        foreach (var target in patchTargets)
        {
            RemovePatch(target, param);
        }
    }

    public override void RemovePatch(GameObject patchTarget, PatchParam param)
    {
        if (Unpatch == null)
            return;

        if (param.Obj == null)
            param = new(patchTarget, patchTarget.scene, SavedObjects);

        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Unpatch(patchTarget, param);
    }

    public override object Clone()
    {
        if (NameArray.Length > 0)
            return new ObjectPatch(NameArray, (Action<GameObject, PatchParam>)Patch.Clone(), (Action<GameObject, PatchParam>?)Unpatch?.Clone());
        return new ObjectPatch(Name, (Action<GameObject, PatchParam>)Patch.Clone(), (Action<GameObject, PatchParam>?)Unpatch?.Clone());
    }
}

/// <summary>Marks a patch as an Enemy Object Patch</summary>
public interface IObjectPatch : ISmolPatch;

/// <summary>Marks a patch set as an Enemy Object Patch Set</summary>
public interface IObjectPatchSet : IObjectPatch, ISmolPatchSet;