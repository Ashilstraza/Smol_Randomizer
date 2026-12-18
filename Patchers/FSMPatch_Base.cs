using BepInEx;

using HutongGames.PlayMaker;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Patchers;

#region Fsm State

/// <inheritdoc cref="StatePatch_Base"/>
/// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
/// <param name="stateNames"><see cref="Array" /> of <see cref="FsmState" /> names to be patched</param>
public class StatePatch(string objectName, string stateName, Action<FsmState, PatchParam> patch, Action<FsmState, PatchParam>? unpatch = null, string fsmName = "")
    : StatePatch_Base(objectName, stateName, patch, unpatch, fsmName)
{
    /// <inheritdoc cref="StatePatch"/>
    public StatePatch(string objectName, string[] stateNames, Action<FsmState, PatchParam> patch, Action<FsmState, PatchParam>? unpatch = null, string fsmName = "")
        : this(objectName, "", patch, unpatch, fsmName)
    {
        StateArray = stateNames;
    }

    /// <inheritdoc cref="StatePatch" />
    public StatePatch(string[] objectNames, string stateName, Action<FsmState, PatchParam> patch, Action<FsmState, PatchParam>? unpatch = null, string fsmName = "")
        : this("", stateName, patch, unpatch, fsmName)
    {
        NameArray = objectNames;
    }

    /// <inheritdoc cref="StatePatch" />
    public StatePatch(string[] objectNames, string[] stateNames, Action<FsmState, PatchParam> patch, Action<FsmState, PatchParam>? unpatch = null, string fsmName = "")
        : this("", "", patch, unpatch, fsmName)
    {
        StateArray = stateNames;
        NameArray = objectNames;
    }

    public override object Clone()
    {
        if (NameArray.Length > 0 && StateArray.Length > 0)
            return new StatePatch(NameArray, StateArray, (Action<FsmState, PatchParam>)Patch.Clone(), (Action<FsmState, PatchParam>?)Unpatch?.Clone(), FsmName);
        else if (NameArray.Length > 0)
            return new StatePatch(NameArray, State, (Action<FsmState, PatchParam>)Patch.Clone(), (Action<FsmState, PatchParam>?)Unpatch?.Clone(), FsmName);
        else if (StateArray.Length > 0)
            return new StatePatch(Name, StateArray, (Action<FsmState, PatchParam>)Patch.Clone(), (Action<FsmState, PatchParam>?)Unpatch?.Clone(), FsmName);
        else
            return new StatePatch(Name, State, (Action<FsmState, PatchParam>)Patch.Clone(), (Action<FsmState, PatchParam>?)Unpatch?.Clone(), FsmName);
    }
}

/// <inheritdoc cref="StatePatchSet_Base{StatePatch}"/>
public class StatePatchSet : StatePatchSet_Base<StatePatch>
{
    /// <inheritdoc cref="StatePatchSet"/>
    public StatePatchSet(string objectName, List<StatePatch> patches, string fsmName = "")
        : base(objectName, patches, fsmName)
        => PopulateChildFields();

    /// <inheritdoc cref="StatePatchSet"/>
    /// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
    public StatePatchSet(string[] objectNames, List<StatePatch> patches, string fsmName = "")
        : this("", patches, fsmName)
    {
        NameArray = objectNames;

        PopulateChildFields();
    }

    public override object Clone()
    {
        List<StatePatch> newList = [];

        foreach (var patch in Patches)
            newList.Add(patch);

        if (NameArray.Length > 0)
            return new StatePatchSet(NameArray, newList, FsmName);
        return new StatePatchSet(Name, newList, FsmName);
    }
}

/// <summary>Contains a patch for a <see cref="FsmState" /></summary>
/// <inheritdoc cref="FsmPatch_Base{FsmStateAction}"/>
/// <param name="stateName">Name of the <see cref="FsmState" /> to patch</param>
public abstract class StatePatch_Base(string objectName, string stateName, Action<FsmState, PatchParam> patch, Action<FsmState, PatchParam>? unpatch = null, string fsmName = "")
    : FsmPatch_Base<FsmState>(objectName, stateName, patch, unpatch, fsmName)
{
    public override void ApplyPatch(FsmState state, PatchParam param)
    {
        if (state == null)
        {
            CuteRandoCore.DebugLog($"Patch on {(Name is "" ? param.ObjName : Name)} for {(State == null ? "Null" : State)} was called with a null state, patch won't be applied.", DebugLogOptions.Error, true);
            return;
        }
        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Patch(state, param);
    }

    public override void RemovePatch(FsmState state, PatchParam param)
    {
        if (Unpatch == null)
            return;

        if (state == null)
        {
            CuteRandoCore.DebugLog($"Unpatch on {(Name is "" ? param.ObjName : Name)} for {(State == null ? "Null" : State)} was called with a null state, patch won't be removed.", DebugLogOptions.Error, true);
            return;
        }
        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Unpatch(state, param);
    }
}

/// <summary>Contains a set of State Fsm patches for an object</summary>
/// /// <inheritdoc cref="FsmPatchSet_Base{PatchType, FsmState}"/>
public abstract class StatePatchSet_Base<PatchType>(string objectName, List<PatchType> patches, string fsmName = "")
    : FsmPatchSet_Base<PatchType, FsmState>(objectName, patches, fsmName)
    where PatchType : StatePatch_Base;

#endregion Fsm State

#region Fsm State Action

/// <inheritdoc cref="StateActionPatch_Base"/>
/// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
/// <param name="stateNames"><see cref="Array" /> of <see cref="FsmState" /> names to be patched</param>
public class StateActionPatch(string objectName, string stateName, Type actionType, Action<FsmStateAction, PatchParam> patch, Action<FsmStateAction, PatchParam>? unpatch = null, string fsmName = "")
    : StateActionPatch_Base(objectName, stateName, actionType, patch, unpatch, fsmName)
{
    /// <inheritdoc cref="StateActionPatch" />
    public StateActionPatch(string objectName, string[] stateNames, Type actionType, Action<FsmStateAction, PatchParam> patch, Action<FsmStateAction, PatchParam>? unpatch = null, string fsmName = "")
        : this(objectName, "", actionType, patch, unpatch, fsmName)
    {
        StateArray = stateNames;
    }

    /// <inheritdoc cref="StateActionPatch" />
    public StateActionPatch(string[] objectNames, string stateName, Type actionType, Action<FsmStateAction, PatchParam> patch, Action<FsmStateAction, PatchParam>? unpatch = null, string fsmName = "")
        : this("", stateName, actionType, patch, unpatch, fsmName)
    {
        NameArray = objectNames;
    }

    /// <inheritdoc cref="StateActionPatch" />
    public StateActionPatch(string[] objectNames, string[] stateNames, Type actionType, Action<FsmStateAction, PatchParam> patch, Action<FsmStateAction, PatchParam>? unpatch = null, string fsmName = "")
        : this("", "", actionType, patch, unpatch, fsmName)
    {
        StateArray = stateNames;
        NameArray = objectNames;
    }

    public override object Clone()
    {
        if (NameArray.Length > 0 && StateArray.Length > 0)
            return new StateActionPatch(NameArray, StateArray, Type, (Action<FsmStateAction, PatchParam>)Patch.Clone(), (Action<FsmStateAction, PatchParam>?)Unpatch?.Clone(), FsmName);
        else if (NameArray.Length > 0)
            return new StateActionPatch(NameArray, State, Type, (Action<FsmStateAction, PatchParam>)Patch.Clone(), (Action<FsmStateAction, PatchParam>?)Unpatch?.Clone(), FsmName);
        else if (StateArray.Length > 0)
            return new StateActionPatch(Name, StateArray, Type, (Action<FsmStateAction, PatchParam>)Patch.Clone(), (Action<FsmStateAction, PatchParam>?)Unpatch?.Clone(), FsmName);
        else
            return new StateActionPatch(Name, State, Type, (Action<FsmStateAction, PatchParam>)Patch.Clone(), (Action<FsmStateAction, PatchParam>?)Unpatch?.Clone(), FsmName);
    }
}

/// <inheritdoc cref="StateActionPatchSet_Base{StateActionPatch}" />
public class StateActionPatchSet : StateActionPatchSet_Base<StateActionPatch>
{
    /// <inheritdoc cref="StateActionPatchSet"/>
    public StateActionPatchSet(string objectName, List<StateActionPatch> patches, string fsmName = "") : base(objectName, patches, fsmName)
        => PopulateChildFields();

    /// <inheritdoc cref="StateActionPatchSet"/>
    /// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
    public StateActionPatchSet(string[] objectNames, List<StateActionPatch> patches, string fsmName = "")
        : this("", patches, fsmName)
    {
        NameArray = objectNames;

        PopulateChildFields();
    }

    public override object Clone()
    {
        List<StateActionPatch> newList = [];

        foreach (var patch in Patches)
            newList.Add(patch);

        if (NameArray.Length > 0)
            return new StateActionPatchSet(NameArray, newList, FsmName);
        return new StateActionPatchSet(Name, newList, FsmName);
    }
}

/// <summary>Contains a patch for an <see cref="FsmStateAction" /> in an <see cref="FsmState" /></summary>
/// <inheritdoc cref="FsmPatch_Base{FsmStateAction}"/>
/// <param name="stateName"> Name of the <see cref="FsmState" /> to patch</param>
/// <param name="actionType">The <see cref="Type" /> of <see cref="FsmStateAction" /> being patched</param>
public abstract class StateActionPatch_Base(string objectName, string stateName, Type actionType, Action<FsmStateAction, PatchParam> patch, Action<FsmStateAction, PatchParam>? unpatch = null, string fsmName = "")
    : FsmPatch_Base<FsmStateAction>(objectName, stateName, patch, unpatch, fsmName), IFsmActionPatch
{
    public Type Type => actionType;

    public string TypeString => Type.ToString();

    public override void ApplyPatch(FsmState state, PatchParam param)
    {
        if (state == null)
        {
            CuteRandoCore.DebugLog($"Patch on {(Name is "" ? param.ObjName : Name)} for {(State is "" ? param.State : State)} was called with a null state, patch won't be applied.", DebugLogOptions.Error, true);
            return;
        }

        bool typeFound = false;

        foreach (FsmStateAction action in state.Actions)
        {
            if (action.GetType().ToString().Equals(TypeString))
            {
                if (param.SavedObjects == null)
                    param.SavedObjects = SavedObjects;

                Patch(action, param);
                typeFound = true;
            }
        }

        if (!typeFound)
            CuteRandoCore.DebugLog($"Patch on {(Name is "" ? param.ObjName : Name)} for {(State is "" ? param.State : State)} failed; Type: {TypeString}, FsmName: {FsmName}", DebugLogOptions.Warning);
    }

    public override void RemovePatch(FsmState state, PatchParam param)
    {
        if (Unpatch == null)
            return;

        if (state == null)
        {
            CuteRandoCore.DebugLog($"Unpatch on {(Name is "" ? param.ObjName : Name)} for {(State is "" ? param.State : State)} was called with a null state, patch won't be removed.", DebugLogOptions.Error, true);
            return;
        }

        bool typeFound = false;

        foreach (FsmStateAction action in state.Actions)
        {
            if (action.GetType().ToString().Equals(TypeString))
            {
                if (param.SavedObjects == null)
                    param.SavedObjects = SavedObjects;

                Unpatch(action, param);
                typeFound = true;
            }
        }

        if (!typeFound)
            CuteRandoCore.DebugLog($"Unpatch on {(Name is "" ? param.ObjName : Name)} for {(State is "" ? param.State : State)} failed; Type: {TypeString}, FsmName: {FsmName}", DebugLogOptions.Warning);
    }
}

/// <summary>Contains a set of state action patches for an object</summary>
/// <inheritdoc cref="FsmPatchSet_Base{PatchType, FsmStateAction}"/>
public abstract class StateActionPatchSet_Base<PatchType>(string objectName, List<PatchType> patches, string fsmName = "")
    : FsmPatchSet_Base<PatchType, FsmStateAction>(objectName, patches, fsmName)
    where PatchType : StateActionPatch_Base;

#endregion Fsm State Action

#region Fsm Patch

/// <summary>Patches a <see cref="GameObject" />'s <see cref="PlayMakerFSM" /></summary>
/// <inheritdoc cref="FsmPatch_Base{PlayMakerFSM}"/>
public class FsmPatch(string objectName, Action<PlayMakerFSM, PatchParam> patch, Action<PlayMakerFSM, PatchParam>? unpatch = null, string fsmName = "")
    : FsmPatch_Base<PlayMakerFSM>(objectName, "Fsm", patch, unpatch, fsmName)
{
    /// <inheritdoc cref="FsmPatch"/>
    /// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
    public FsmPatch(string[] objectNames, Action<PlayMakerFSM, PatchParam> patch, Action<PlayMakerFSM, PatchParam>? unpatch = null, string fsmName = "")
        : this("", patch, unpatch, fsmName)
    {
        NameArray = objectNames;
    }

    /// <summary>Dummy array for unused states</summary>
    private string[] states = [];

    /// <summary>Dummy field because interface requires it</summary>
    public override string[] StateArray { get => states; set => _ = value; }

    public override void ApplyPatch(PlayMakerFSM fsm, PatchParam param)
    {
        if (fsm == null)
        {
            CuteRandoCore.DebugLog($"Patch on {(Name is "" ? param.ObjName : Name)} for Fsm was called with a null Fsm, patch won't be applied.", DebugLogOptions.Error, true);
            return;
        }

        if (param.Obj == null)
            param = new(fsm.gameObject, fsm.gameObject.scene, SavedObjects);

        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Patch(fsm, param);
    }

    public override void RemovePatch(PlayMakerFSM fsm, PatchParam param)
    {
        if (Unpatch == null)
            return;

        if (fsm == null)
        {
            CuteRandoCore.DebugLog($"Unpatch on {(Name is "" ? param.ObjName : Name)} for Fsm was called with a null Fsm, patch won't be removed.", DebugLogOptions.Error, true);
            return;
        }

        if (param.Obj == null)
            param = new(fsm.gameObject, fsm.gameObject.scene, SavedObjects);

        if (param.SavedObjects == null)
            param.SavedObjects = SavedObjects;

        Unpatch(fsm, param);
    }

    public override object Clone()
    {
        if (NameArray.Length > 0)
            return new FsmPatch(NameArray, (Action<PlayMakerFSM, PatchParam>)Patch.Clone(), (Action<PlayMakerFSM, PatchParam>?)Unpatch?.Clone(), FsmName);
        else
            return new FsmPatch(NameArray, (Action<PlayMakerFSM, PatchParam>)Patch.Clone(), (Action<PlayMakerFSM, PatchParam>?)Unpatch?.Clone(), FsmName);
    }

#pragma warning disable CS0809 // Obsolete member overrides non-obsolete member
    [Obsolete("FSMPatch does not operate on FsmStates", true)]
    public override void ApplyPatch(FsmState state, PatchParam param)
    {
        throw new NotImplementedException("FSMPatch does not operate on FsmStates");
    }

    [Obsolete("FSMPatch does not operate on FsmStates", true)]
    public override void RemovePatch(FsmState state, PatchParam param)
    {
        throw new NotImplementedException("FSMPatch does not operate on FsmStates");
    }
#pragma warning restore CS0809 // Obsolete member overrides non-obsolete member
}

/// <summary>Contains a set of <see cref="FsmPatch"/>es</summary>
public class FsmPatchSet : FsmPatchSet_Base<FsmPatch, PlayMakerFSM>
{
    /// <inheritdoc cref="FsmPatchSet"/>
    /// <inheritdoc cref="FsmPatch_Base{FSMPatch}"/>
    /// <inheritdoc cref="ObjectPatchSet_Base{PatchType, PlayMakerFSM, PatchTarget}"/>
    public FsmPatchSet(string objectName, List<FsmPatch> patches, string fsmName = "") : base(objectName, patches, fsmName)
        => PopulateChildFields();

    /// <inheritdoc cref="FsmPatchSet"/>
    /// <inheritdoc cref="FsmPatch_Base{FSMPatch}"/>
    /// <inheritdoc cref="ObjectPatchSet_Base{PatchType, PlayMakerFSM, PatchTarget}"/>
    /// <param name="objectNames"><see cref="Array" /> of <see cref="GameObject" /> names to patch</param>
    public FsmPatchSet(string[] objectNames, List<FsmPatch> patches, string fsmName = "")
        : this("", patches, fsmName)
    {
        NameArray = objectNames;

        PopulateChildFields();
    }

    public override object Clone()
    {
        List<FsmPatch> newList = [];

        foreach (var patch in Patches)
            newList.Add(patch);

        if (NameArray.Length > 0)
            return new FsmPatchSet(NameArray, newList, FsmName);
        return new FsmPatchSet(Name, newList, FsmName);
    }
}

/// <summary>Abstract class for containing an Fsm patch</summary>
/// <inheritdoc cref="ObjectPatch_Base{PatchTarget, PlayMakerFSM}"/>
/// <typeparam name="PatchTarget">The type of Fsm part this is patching</typeparam>
/// <param name="state">        The name of the Fsm part being patched</param>
/// <param name="fsmName">        Optional: Name of the <see cref="PlayMakerFSM" /> to patch, the first found
/// <see cref="PlayMakerFSM" /> is used if not provided</param>
public abstract class FsmPatch_Base<PatchTarget>(string objectName, string state, Action<PatchTarget, PatchParam> patch, Action<PatchTarget, PatchParam>? unpatch = null, string fsmName = "")
    : ObjectPatch_Base<PatchTarget, PlayMakerFSM>(objectName, patch, unpatch), IFsmPatch, IFsmState
{
    public string FsmName { get => fsmName; set => fsmName = value; }
    public string State { get => state; set => state = value; }
    public virtual string[] StateArray { get; set; } = [];

    /// <summary>Patches a <see cref="PlayMakerFSM" /></summary>
    /// <param name="fsmArray"><see cref="Array" /> that contains the <see cref="PlayMakerFSM" /> to patch</param>
    /// <param name="param">   An <see cref="Array" /> of arguments the patcher may want</param>
    public override void ApplyPatch(PlayMakerFSM[] fsmArray, PatchParam param)
    {
        var fsm = fsmArray.FirstOrDefault(obj => obj.FsmName.Equals(FsmName));

        if (FsmName.IsNullOrWhiteSpace())
            CuteRandoCore.DebugLog($"No Fsm Name provided for patch on {(Name is "" ? param.ObjName : Name)} for {(StateArray.Length > 0 ? StateArray : State)}! Defaulting to first Fsm found.", DebugLogOptions.Warning, true);

        if (fsm != null && State is "Init" && !InitialStateOk(fsm.ActiveStateName))
            CuteRandoCore.DebugLog($"Attempting to patch Init on {(Name is "" ? param.ObjName : Name)} when the active state is {fsm.ActiveStateName}", DebugLogOptions.Warning);

        ApplyPatch(fsm ?? fsmArray[0], param);
    }

    /// <inheritdoc cref="ApplyPatch"/>
    /// <param name="fsm">The <see cref="PlayMakerFSM" /> to patch</param>
    public override void ApplyPatch(PlayMakerFSM fsm, PatchParam param)
    {
        if (fsm == null)
        {
            CuteRandoCore.DebugLog($"Patch on {(Name is "" ? param.ObjName : Name)} for {State} was called with a null Fsm, patch won't be applied.", DebugLogOptions.Error, true);
            return;
        }

        if (StateArray.Length > 0)
        {
            foreach (string stateName in StateArray)
            {
                param.State = stateName;

                ApplyPatch(fsm.FsmStates.FirstOrDefault(state => state.Name.Equals(stateName)), param);
            }
        }
        else
            ApplyPatch(fsm.FsmStates.FirstOrDefault(state => state.Name.Equals(State)), param);
    }

    /// <summary>Patches an <see cref="FsmState" /></summary>
    /// <param name="state">The <see cref="FsmState" /> to patch</param>
    /// <param name="param">An <see cref="Array" /> of arguments the patcher may want</param>
    public abstract void ApplyPatch(FsmState state, PatchParam param);

    /// <summary>Removes patches from a <see cref="PlayMakerFSM" /></summary>
    /// <param name="fsmArray"><see cref="Array" /> that contains the <see cref="PlayMakerFSM" /> to remove patches from</param>
    /// <param name="param">   An <see cref="Array" /> of arguments the unpatcher may want</param>
    public override void RemovePatch(PlayMakerFSM[] fsmArray, PatchParam param)
    {
        if (Unpatch == null)
            return;

        var fsm = fsmArray.FirstOrDefault(obj => obj.FsmName.Equals(FsmName));

        if (FsmName.IsNullOrWhiteSpace())
            CuteRandoCore.DebugLog($"No Fsm Name provided for unpatch on {(Name is "" ? param.ObjName : Name)} for {(StateArray.Length > 0 ? StateArray : State)}! Defaulting to first Fsm found.", DebugLogOptions.Warning, true);

        RemovePatch(fsm ?? fsmArray[0], param);
    }

    /// <inheritdoc cref="RemovePatch"/>
    /// <param name="fsm">The <see cref="PlayMakerFSM" /> to remove patches from</param>
    public override void RemovePatch(PlayMakerFSM fsm, PatchParam param)
    {
        if (Unpatch == null)
            return;

        if (fsm == null)
        {
            CuteRandoCore.DebugLog($"Unpatch on {(Name is "" ? param.ObjName : Name)} for {State} was called with a null Fsm, patch won't be applied.", DebugLogOptions.Error, true);
            return;
        }

        if (StateArray.Length > 0)
        {
            foreach (string stateName in NameArray)
            {
                param.State = stateName;

                RemovePatch(fsm.FsmStates.FirstOrDefault(state => state.Name.Equals(stateName)), param);
            }
        }
        else
            RemovePatch(fsm.FsmStates.FirstOrDefault(state => state.Name.Equals(State)), param);
    }

    /// <summary>Removes patches from an <see cref="FsmState" /></summary>
    /// <param name="state">The <see cref="FsmState" /> to remove patches from</param>
    /// <param name="param">An <see cref="Array" /> of arguments the unpatcher may want</param>
    public abstract void RemovePatch(FsmState state, PatchParam param);

    /// <summary>Checks to see if the initial <see cref="PlayMakerFSM"/> <see cref="FsmState" /> is the same or before the <see cref="FsmState" /> that is to be patched</summary>
    /// <remarks>This just checks a switch statement for known states that are at the very start of most <see cref="PlayMakerFSM"/>s</remarks>
    /// <param name="activeStateName">The active <see cref="FsmState" /></param>
    /// <returns><see langword="true"/> If the initial <see cref="FsmState" /> is before or the same state, <see langword="false"/> if it is not and the patch will possibly not be encountered</returns>
    protected bool InitialStateOk(string activeStateName)
    {
        switch (activeStateName)
        {
            case "Init":
            case "Pause":
            case "RetreatAway Range?":
            case "Configure Tele":
            case "Pre Init":
            case "Sleep Collider":
            case "Init Pause":
                return true;
            default:
                return false;
        }
    }
}

/// <summary>Abstract class for containing a set of Fsm Patches</summary>
/// <inheritdoc cref="ObjectPatchSet_Base{PatchType, PlayMakerFSM, PatchTarget}"/>
/// <typeparam name="PatchType">  The type of Fsm Patch</typeparam>
/// <typeparam name="PatchTarget">The type of Fsm Object this is patching</typeparam>
/// <param name="objectName">     The name of the enemy being patched</param>
/// <param name="fsmName">   Optional: Name of the <see cref="PlayMakerFSM" /> to patch, the first found
/// <see cref="PlayMakerFSM" /> is used if not provided</param>
public abstract class FsmPatchSet_Base<PatchType, PatchTarget>(string objectName, List<PatchType> patches, string fsmName = "")
    : ObjectPatchSet_Base<PatchType, PlayMakerFSM, PatchTarget>(objectName, patches), IFsmPatchSet
    where PatchType : FsmPatch_Base<PatchTarget>
{
    public string FsmName { get => fsmName; set => fsmName = value; }

    internal override void PopulateChildFields()
    {
        foreach (var patch in Patches)
        {
            if (patch.FsmName is "")
                patch.FsmName = FsmName;
            if (patch.Name is "")
                patch.Name = Name;
            if (patch.NameArray is null or [])
                patch.NameArray = NameArray;
        }
    }
}

/// <summary>Abstract class for Enemy Fsm Patch Collections</summary>
/// <typeparam name="PatchType">   The type of Fsm Patch</typeparam>
/// <typeparam name="PatchSetType">The type of Fsm Patch Set</typeparam>
/// <typeparam name="PatchTarget"> The type of Fsm Object we are targeting (<see cref="FsmStateAction"/>
/// or <see cref="FsmState">)</typeparam>
public abstract class FsmPatchCollections_Base<PatchType, PatchSetType, PatchTarget>
    : ObjectPatchCollection_Base<PatchType, PatchSetType, PlayMakerFSM, PatchTarget>
    where PatchType : FsmPatch_Base<PatchTarget>, IFsmPatch
    where PatchSetType : FsmPatchSet_Base<PatchType, PatchTarget>, IFsmPatchSet
{
    /// <summary>Applies the registered patches.</summary>
    /// <param name="objectName">  Name of the enemy to patch</param>
    /// <param name="enemyObject">The <see cref="GameObject" /> of the enemy to patch</param>
    public bool ApplyPatches(string objectName, GameObject enemyObject)
    {
        if (Patches.TryGetValue(objectName, out HashSet<PatchType> patchSet))
        {
            foreach (var setPatch in patchSet)
            {
                setPatch.ApplyPatch(enemyObject.GetComponents<PlayMakerFSM>(), new(enemyObject, savedObjects: setPatch.SavedObjects));
            }

            return true;
        }

        return false;
    }

    /// <summary>Removes the registered patches.</summary>
    /// <param name="objectName">  Name of the enemy to unpatch</param>
    /// <param name="enemyObject">The <see cref="GameObject" /> of the enemy to unpatch</param>
    public bool RemovePatches(string objectName, GameObject enemyObject)
    {
        if (Patches.TryGetValue(objectName, out HashSet<PatchType> patchSet))
        {
            foreach (var setPatch in patchSet)
            {
                if (enemyObject == null)
                    continue;
                setPatch.RemovePatch(enemyObject.GetComponents<PlayMakerFSM>(), new(enemyObject, savedObjects: setPatch.SavedObjects));

                return true;
            }
        }

        return false;
    }
}

#endregion Fsm Patch

/// <summary>Marks a patch as an Fsm Patch</summary>
public interface IFsmPatch : ISmolPatch
{
    /// <summary>The name of the <see cref="PlayMakerFSM" /> the patch is for</summary>
    public string FsmName { get; set; }
}

/// <summary>Marks a patch set as an Fsm Patch Set</summary>
public interface IFsmPatchSet : IFsmPatch, ISmolPatchSet;

/// <summary>Marks a patch as an Fsm Action Patch</summary>
public interface IFsmActionPatch : IFsmPatch, IFsmState
{
    /// <summary>The <see cref="System.Type" /> of the action the patch is for</summary>
    public Type Type { get; }

    /// <summary>The <see cref="System.Type" /> of the action the patch is for as a <see langword="string" /></summary>
    public string TypeString => Type.ToString();
}

/// <summary>Marks a patch as an Fsm State Patch</summary>
public interface IFsmState
{
    /// <summary>The name of the Fsm part being patched</summary>
    public string State { get; set; }

    /// <summary>An <see cref="Array"/> of states that this Fsm patch is to apply to</summary>
    public string[] StateArray { get; set; }
}