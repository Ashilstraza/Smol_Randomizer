using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;

using System;
using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

/// <summary>Creates a <see langword="delegate" /> for adjusting a <see cref="ConstrainPosition" /> component</summary>
public class ConstrainPatchDelegate
{
    /// <summary>Creates the <see langword="delegate" /> for adjusting a <see cref="ConstrainPosition" /> component</summary>
    /// <param name="directionValues">The directions of the constrain to adjust</param>
    /// <param name="sceneFilter">    <see cref="Array" /> of scenes for the <see langword="delegate" /> to apply to</param>
    /// <returns>The <see langword="delegate" /> for adjusting the <see cref="ConstrainPosition" /></returns>
    public static Action<GameObject, PatchParam> CreateDelegate(ConstrainDirections directionValues, string[] sceneFilter)
    {
        return delegate (GameObject patchTarget, PatchParam param)
        {
            var constrain = patchTarget.GetComponent<ConstrainPosition>();

            if (constrain == null)
                return;

            if (!sceneFilter.Contains(patchTarget.scene.name))
            {
                CuteRandoCore.DebugLog($"Found another constrain on {param.ObjName}! Scene: {patchTarget.scene.name}", DebugLogOptions.Warning);
                return;
            }

            if (directionValues.xMin != null)
                constrain.xMin = directionValues.xMinShiftToBase ? ShiftPosToBase.ShiftN(constrain.xMin,
                                                                                         patchTarget.transform.GetAbsLossyScaleX(),
                                                                                         directionValues.xMin.Value)
                                                                : directionValues.xMin.Value;

            if (directionValues.xMax != null)
                constrain.xMax = directionValues.xMaxShiftToBase ? ShiftPosToBase.ShiftN(constrain.xMax,
                                                                                         patchTarget.transform.GetAbsLossyScaleX(),
                                                                                         directionValues.xMax.Value)
                                                                : directionValues.xMax.Value;

            if (directionValues.yMin != null)
                constrain.yMin = directionValues.yMinShiftToBase ? ShiftPosToBase.ShiftN(constrain.yMin,
                                                                                         patchTarget.transform.GetAbsLossyScaleY(),
                                                                                         directionValues.yMin.Value)
                                                                : directionValues.yMin.Value;

            if (directionValues.yMax != null)
                constrain.yMax = directionValues.xMinShiftToBase ? ShiftPosToBase.ShiftN(constrain.yMax,
                                                                                         patchTarget.transform.GetAbsLossyScaleY(),
                                                                                         directionValues.yMax.Value)
                                                                : directionValues.yMax.Value;
        };
    }
}

/// <summary>
/// Record containing the options for adjusting a <see cref="ConstrainPosition" />
/// <para>Min and Max Entries are <see langword="null" /> by default, ShiftToBase is <see langword="false" /> by default.</para>
/// </summary>
public record ConstrainDirections
{
    /// <summary>
    /// <see langword="float" /> value of either an explicit xMin position, or a magic number for adjusting the original
    /// </summary>
    public float? xMin = null;
    /// <summary>
    /// <see langword="true" /> if the associated value is a magic number for adjusting the original value,
    /// <see langword="false" /> if it is an explicit position
    /// </summary>
    /// <see langword="null" />
    public bool xMinShiftToBase = false;
    /// <summary>
    /// <see langword="float" /> value of either an explicit xMax position, or a magic number for adjusting the original
    /// </summary>
    public float? xMax = null;
    /// <inheritdoc cref="xMinShiftToBase" />
    public bool xMaxShiftToBase = false;
    /// <summary>
    /// <see langword="float" /> value of either an explicit yMin position, or a magic number for adjusting the original
    /// </summary>
    public float? yMin = null;
    /// <inheritdoc cref="xMinShiftToBase" />
    public bool yMinShiftToBase = false;
    /// <summary>
    /// <see langword="float" /> value of either an explicit yMax position, or a magic number for adjusting the original
    /// </summary>
    public float? yMax = null;
    /// <inheritdoc cref="xMinShiftToBase" />
    public bool yMaxShiftToBase = false;
}