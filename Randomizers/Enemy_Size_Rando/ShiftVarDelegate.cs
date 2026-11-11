using HarmonyLib;

using HutongGames.PlayMaker;

using Smol_Randomizer.Patchers.FSM_Actions;

using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

internal partial class Enemy_Size_Rando
{
    public static Action<FsmState, object[]> ShiftVarDelegate(ShiftVarSettings[] shiftVarSettings)
    {
        return delegate (FsmState state, object[] param)
        {
            GameObject enemy = (GameObject)param[0];
            FsmStateAction[] newActions = new FsmStateAction[shiftVarSettings.Length];

            for (int i = 0; i < shiftVarSettings.Length; i++)
            {
                newActions[i] = new ShiftVar()
                {
                    gameObject = new() { GameObject = enemy },
                    variableName = shiftVarSettings[i].VariableName,
                    magicNumber = shiftVarSettings[i].MagicNumber,
                    callOnce = shiftVarSettings[i].CallOnce,
                    fullHeight = shiftVarSettings[i].FullHeight,
                    shiftValues = shiftVarSettings[i].ShiftValues
                };
            }

            state.Actions = state.Actions.AddRangeToArray(newActions);
        };
    }
}

public record ShiftVarSettings(string VariableName, float MagicNumber = 0f, bool CallOnce = false, bool FullHeight = false, bool[]? shiftValues = null)
{
    public bool[] ShiftValues
    {
        get
        {
            if (field == null)
                field = [true, true, true];
            return field;
        }
        init;
    } = shiftValues;
}