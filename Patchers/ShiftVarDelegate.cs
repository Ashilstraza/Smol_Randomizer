using HarmonyLib;

using HutongGames.PlayMaker;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;

using System;

namespace Smol_Randomizer.Randomizers;

/// <summary>
/// Creates a <see langword="delegate" /> to insert a <see cref="ShiftVar" /><see cref="FsmStateAction" /> into an <see cref="FsmState" />
/// </summary>
public class ShiftVarDelegate
{
    /// <summary>Creates a <see langword="delegate" /> for shifting a <see cref="NamedVariable" /></summary>
    /// <param name="shiftVarSettings">
    /// The <see cref="ShiftVarSettings" /> that contains the information pertaining to the <see cref="NamedVariable" />
    /// and how to adjust it
    /// </param>
    /// <returns></returns>
    public static Action<FsmState, PatchParam> CreateDelegate(ShiftVarSettings[] shiftVarSettings)
    {
        return delegate (FsmState state, PatchParam param)
        {
            FsmStateAction[] newActions = new FsmStateAction[shiftVarSettings.Length];

            for (int i = 0; i < shiftVarSettings.Length; i++)
            {
                newActions[i] = new ShiftVar()
                {
                    gameObject = new(),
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

/// <summary>Record containing the information pertaining to a <see cref="NamedVariable"/> and how to adjust
/// it</summary> <param name="VariableName">The name of the <see cref="NamedVariable"/></param> <param
/// name="MagicNumber">A <see langword="float" /> value used to shift the object instead of calculating it, is
/// multiplied by their scale percentage to shift by that value <param name="CallOnce"><see langword="true"/> if the
/// action should only happen once, <see langword="false"/> if it should happen each time the action happens, defaults
/// to <see langword="false"/></param> <param name="FullHeight"><see langword="true"/> if the variable should be shifted
/// by the full height of the object</param> <param name="ShiftValues"><see cref="Array"> of three <see
/// langword="bool"/> values; x, y, and z. These indicate which axis should be affected.</param>
public record ShiftVarSettings(string VariableName, float MagicNumber = 0f, bool CallOnce = false, bool FullHeight = false, bool[]? ShiftValues = null)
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
    } = ShiftValues;
}