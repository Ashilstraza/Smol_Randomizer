using HarmonyLib;

using HutongGames.PlayMaker;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;

using System;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

/// <summary>
/// Creates a <see langword="delegate" /> to insert a <see cref="ShiftPosToBase" /><see cref="FsmStateAction" /> into an <see cref="FsmState" />
/// </summary>
public class ShiftToBaseDelegate
{
    /// <summary>Creates a <see langword="delegate" /> for shifting an object toward its base</summary>
    /// <param name="atStart">         
    /// Optional: <see langword="true" /> if <see cref="ShiftPosToBase" /> should be inserted at the start of the <see cref="FsmState" />
    /// </param>
    /// <param name="rotateAdjust">    Optional: Changes the direction the shift should come from in degrees</param>
    /// <param name="backupSize">      
    /// Optional: <see cref="Vector2" /> containing the default size of the object, used when they don't have a <see cref="Collider" />
    /// </param>
    /// <param name="reverseX">        
    /// Optional: <see langword="true" /> if the X direction of the shifting should be reversed
    /// </param>
    /// <param name="reverseY">        
    /// Optional: <see langword="true" /> if the Y direction of the shifting should be reversed
    /// </param>
    /// <param name="magicNumber">     
    /// Optional: <see langword="float" /> value used to shift the object instead of calculating it, is multiplied by
    /// their scale percentage to shift by that value
    /// </param>
    /// <param name="tempInvincible">  
    /// Optional: <see langword="true" /> if the object should be made invincible when loading them, fixes issues where
    /// they die on spawn
    /// </param>
    /// <param name="skipRaycast">     
    /// Optional: <see langword="true" /> if the object should not use raycasting to shift them to their base
    /// </param>
    /// <param name="cancelYVelocity"> 
    /// Optional: <see langword="true" /> if the object's Y velocity should be zeroed out, useful when they are spawned
    /// in with their <see cref="Rigidbody2D.bodyType" /> is set to <see cref="RigidbodyType2D.Dynamic" />
    /// </param>
    /// <param name="overrideAdjusted">
    /// Optional: <see langword="true" /> if the method will be intentionally called multiple times
    /// </param>
    /// <param name="forceStartPos">   
    /// Optional: A <see cref="Vector3" /> to force the shift to start from a specific coordinate
    /// </param>
    /// <returns>The <see langword="delegate" /> for creating a new <see cref="ShiftPosToBase" /><see cref="FsmStateAction" /></returns>
    public static Action<FsmState, PatchParam> CreateDelegate(
        bool atStart = true,
        float rotateAdjust = 0,
        Vector2? backupSize = null,
        bool reverseX = false,
        bool reverseY = false,
        float magicNumber = 0f,
        bool skipRaycast = false,
        bool cancelYVelocity = true,
        bool overrideAdjusted = false,
        Vector3? forceStartPos = null)
    {
        return delegate (FsmState state, PatchParam param)
        {
            FsmStateAction shift = ShiftAction(
                param,
                rotateAdjust,
                backupSize,
                reverseX,
                reverseY,
                magicNumber,
                skipRaycast,
                cancelYVelocity,
                overrideAdjusted,
                forceStartPos);

            if (atStart)
            {
                FsmStateAction[] bassAckwards = [shift];
                state.Actions = bassAckwards.AddRangeToArray(state.Actions);
            }
            else
                state.Actions = state.Actions.AddToArray(shift);
        };
    }

    /// <summary>Creates a <see cref="ShiftPosToBase" /> action with the given parameters</summary>
    /// <inheritdoc cref="CreateDelegate(bool, float, Vector2?, bool, bool, float, bool, bool, bool, Vector3?)" />
    /// <param name="param">The <see cref="PatchParam" /> of the patch</param>
    /// <returns>The <see cref="ShiftPosToBase" /> action</returns>
    public static FsmStateAction ShiftAction(
        PatchParam param,
        float rotateAdjust = 0,
        Vector2? backupSize = null,
        bool reverseX = false,
        bool reverseY = false,
        float magicNumber = 0f,
        bool skipRaycast = false,
        bool cancelYVelocity = true,
        bool overrideAdjusted = false,
        Vector3? forceStartPos = null)
    {
        HealthManager healthManager = param.Obj.GetComponent<HealthManager>();
        Vector3 originalScale = Vector3.one;
        if (healthManager != null && !Enemy_Size_Rando.Instance.currentEnemyHealthManagers.TryGetValue(healthManager, out originalScale))
            originalScale = Vector3.one;

        return new ShiftPosToBase
        {
            gameObject = new(),
            rotateAdjust = rotateAdjust,
            backupSize = backupSize ?? Vector2.zero,
            reverseX = reverseX,
            reverseY = reverseY,
            magicNumber = magicNumber,
            originalScale = originalScale,
            skipRaycast = skipRaycast,
            cancelYVelocity = cancelYVelocity,
            overrideAdjusted = overrideAdjusted,
            forceStartPos = forceStartPos ?? Vector3.zero
        };
    }
}