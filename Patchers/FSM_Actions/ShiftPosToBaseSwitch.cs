using HutongGames.PlayMaker;

using System.Collections.Generic;

using UnityEngine;

namespace Smol_Randomizer.Patchers.Fsm_Actions;

public class ShiftPosToBaseSwitch : FsmStateAction
{
    /// <summary><see cref="GameObject" /> we are adjusting</summary>
    public FsmOwnerDefault? gameObject;

    /// <summary>The string that controls the switch</summary>
    public FsmString? switchString;

    /// <summary>Alternate size to use if there is no <see cref="Collider" /></summary>
    public Vector2 backupSize = Vector2.zero;

    /// <summary>Original size of the object</summary>
    public Vector2 originalScale = Vector2.zero;

    /// <summary>Dictionary containing the various options to use depending on the switch statement</summary>
    public Dictionary<string, Options>? options;

    /// <summary>
    /// Reverses the direction, useful for debugging, ignored unless <see cref="skipRaycast" /> is used or if no surface found
    /// </summary>
    public bool reverse = false;

    /// <summary>Overrides <see cref="adjusted" /> to allow for being called multiple times</summary>
    public bool overrideAdjusted = false;

    /// <summary><see cref="BoxCollider2D" /> of referenced <see cref="GameObject" /></summary>
    private BoxCollider2D? col;

    /// <summary><see cref="Transform" /> of referenced <see cref="GameObject" /></summary>
    private Transform? transform;

    /// <summary>If the enemy was already adjusted</summary>
    private bool adjusted = false;

    /// <summary>Reset this to the default values</summary>
    public override void Reset()
    {
        gameObject = null;
        switchString = null;
        backupSize = Vector2.zero;
        originalScale = Vector2.zero;
        options = null;
        reverse = false;
        overrideAdjusted = false;

        col = null;
        transform = null;
        adjusted = false;
    }

    /// <summary>Call this when an area is entered</summary>
    public override void OnEnter()
    {
        Adjust();
        Finish();
    }

    /// <summary>Call this when an update happens</summary>
    public override void OnUpdate()
    {
        Adjust();
    }

    /// <summary>Shifts the position of the object depending on a</summary>
    private void Adjust()
    {
        if (adjusted && !overrideAdjusted) // prevent multiple calls
        {
            CuteRandoCore.TestingLog($"ShiftPosToBaseSwitch called multiple times for {base.Fsm.GetOwnerDefaultTarget(gameObject).name}, " +
                $"State: {this.Fsm.ActiveStateName}, " +
                $"Current Frame Count: {Time.frameCount}, " +
                $"Hash Code:{this.GetHashCode()},  " +
                $"Scene: {base.Fsm.GetOwnerDefaultTarget(gameObject).scene.name}",
                DebugLogOptions.Message);
            return;
        }

        GameObject obj = base.Fsm.GetOwnerDefaultTarget(gameObject);

        if (obj != null && col == null)
            col = obj.GetComponent<BoxCollider2D>();
        if (obj != null && transform == null)
            transform = obj.transform;

        if (obj == null || transform == null || switchString == null || options == null)
        {
            CuteRandoCore.DebugLog($"ShiftPosToBaseSwitch has null options and can not continue. " +
                $"GameObject: {obj} Transform: {transform} SwitchString: {switchString} Options: {options}",
                DebugLogOptions.Error);
            return;
        }
        if (col == null && backupSize == Vector2.zero)
        {
            CuteRandoCore.DebugLog($"Tried to adjust enemy without collider. " +
                $"Please check {obj.name} in {obj.scene.name}.",
                DebugLogOptions.Error,
                true);
            return;
        }

        CuteRandoCore.TestingLog($"ShiftPosToBaseSwitch on {obj.name}, " +
        $"State: {this.Fsm.ActiveStateName}, " +
        $"Frame Count: {Time.frameCount}, " +
        $"Hash Code:{this.GetHashCode()}" +
        $"Scene: {base.Fsm.GetOwnerDefaultTarget(gameObject).scene.name}",
        DebugLogOptions.Message);

        if (!options.TryGetValue(switchString.Value, out Options option))
            if (!options.TryGetValue("default", out option))
            {
                CuteRandoCore.DebugLog("ShiftPosToBaseSwitch failed to find a default option, please have one available to choose.", DebugLogOptions.Error);
                return;
            }

        if (option.skip)
            return;

        ShiftPosToBase.Shift(
            obj,
            originalScale,
            option.rotateAdjust,
            backupSize,
            option.magicNumber,
            reverse ? !option.reverseX : option.reverseY,
            reverse ? !option.reverseY : option.reverseY,
            option.skipRaycast,
            option.cancelYVelocity,
            col,
            transform);
    }

    public class Options
    {
        /// <summary>Changes the direction the adjustment will take place</summary>
        public float rotateAdjust = 0;

        /// <summary>If the X value should be reversed</summary>
        public bool reverseX = false;

        /// <summary>If the Y value should be reversed</summary>
        public bool reverseY = false;

        /// <summary>If we should skip trying to shift using <see cref="RaycastHit2D" /> and just calculate</summary>
        public bool skipRaycast = false;

        /// <summary>Cancels the Y velocity</summary>
        public bool cancelYVelocity = true;

        /// <summary>
        /// If the <see cref="GameObject" /> should be shifted by a specific number instead of being calculated from the
        /// size and offset, ignored unless <see cref="skipRaycast" /> is used or if no surface found
        /// </summary>
        public float magicNumber = 0f;

        /// <summary><see langword="true"/ > if the object should not be shifted, <see langword="false"/ > if it should
        /// be shifted <para>Defaults to <see langword="false"/ ></para></summary>
        public bool skip = false;
    }
}