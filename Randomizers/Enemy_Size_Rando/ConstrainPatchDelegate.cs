using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.FSM_Actions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

internal partial class Enemy_Size_Rando
{
    public static Action<GameObject, object[]> ConstrainPatchDelegate(ConstrainDirections directionValues, string[] roomFilter)
    {
        return delegate (GameObject patchTarget, object[] param)
        {
            var constrain = patchTarget.GetComponent<ConstrainPosition>();

            if (constrain == null) return;

            if (!roomFilter.Contains(patchTarget.scene.name))
            {
                CuteRandoCore.DebugLog($"Found another constrain on {(string)param[0]}! Scene: {patchTarget.scene.name}", DebugLogOptions.Warning);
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

public record ConstrainDirections
{
    public float? xMin = null;
    public bool xMinShiftToBase = false;
    public float? xMax = null;
    public bool xMaxShiftToBase = false;
    public float? yMin = null;
    public bool yMinShiftToBase = false;
    public float? yMax = null;
    public bool yMaxShiftToBase = false;
}