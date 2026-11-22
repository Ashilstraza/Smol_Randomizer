using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.FSM_Actions;

using System;

using UnityEngine;

using static Smol_Randomizer.Randomizers.ShiftNSetting;

namespace Smol_Randomizer.Randomizers;

internal partial class Enemy_Size_Rando
{
    public static Action<FsmStateAction, PatchStuff> ShiftNDelegate(ShiftNSetting setting)
    {
        switch (setting.ShiftNType)
        {
            case ShiftNSetting.TargetType.SetPosition:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    SetPosition act = (SetPosition)action;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        act.x = ShiftPosToBase.ShiftN(act.x.Value, setting.GetAxisFloat(param), setting.MagicNumber);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        act.y = ShiftPosToBase.ShiftN(act.y.Value, setting.GetAxisFloat(param), setting.MagicNumber);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                        act.z = ShiftPosToBase.ShiftN(act.z.Value, setting.GetAxisFloat(param), setting.MagicNumber);

                    if (setting.Target.Target.Contains("vector"))
                    {
                        act.vector.Value = new(ShiftPosToBase.ShiftN(act.x.Value, setting.GetAxisFloat(param), setting.MagicNumber),
                            ShiftPosToBase.ShiftN(act.y.Value, setting.GetAxisFloat(param), setting.MagicNumber),
                            act.z.Value);
                    }
                };
            case ShiftNSetting.TargetType.SetPosition2D:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    SetPosition2D act = (SetPosition2D)action;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        act.X = ShiftPosToBase.ShiftN(act.X.Value, setting.GetAxisFloat(param), setting.MagicNumber);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        act.Y = ShiftPosToBase.ShiftN(act.Y.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                };
            case ShiftNSetting.TargetType.SetPosition2d: // Not a typo
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    SetPosition2d act = (SetPosition2d)action;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        act.x = ShiftPosToBase.ShiftN(act.x.Value, setting.GetAxisFloat(param), setting.MagicNumber);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        act.y = ShiftPosToBase.ShiftN(act.y.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                };
            case ShiftNSetting.TargetType.RandomFloat:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    RandomFloat act = (RandomFloat)action;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "min":
                            act.min.Value = ShiftPosToBase.ShiftN(act.min.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        case "max":
                            act.max.Value = ShiftPosToBase.ShiftN(act.max.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        case "both":
                            act.min.Value = ShiftPosToBase.ShiftN(act.min.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            act.max.Value = ShiftPosToBase.ShiftN(act.max.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.ShiftNType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ShiftNSetting.TargetType.CheckYPosition:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    CheckYPosition act = (CheckYPosition)action;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "compareTo":
                            act.compareTo.Value = ShiftPosToBase.ShiftN(act.compareTo.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        case "compareToOffset":
                            act.compareToOffset.Value = ShiftPosToBase.ShiftN(act.compareToOffset.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        case "tolerance":
                            act.tolerance.Value = ShiftPosToBase.ShiftN(act.tolerance.Value, setting.GetAxisFloat(param), setting.MagicNumber);
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.ShiftNType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ShiftNSetting.TargetType.AnimatePositionTo:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    AnimatePositionTo act = (AnimatePositionTo)action;
                    Vector3 v3 = act.toValue.Value;
                    float x, y, z = 1f;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        x = ShiftPosToBase.ShiftN(v3.x, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        x = v3.x;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        y = ShiftPosToBase.ShiftN(v3.y, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        y = v3.y;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                        z = ShiftPosToBase.ShiftN(v3.z, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        z = v3.z;

                    act.toValue.Value = new(x, y, z);
                };
            case ShiftNSetting.TargetType.AnimatePositionBy:
                return delegate (FsmStateAction action, PatchStuff param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    AnimatePositionBy act = (AnimatePositionBy)action;
                    Vector3 v3 = act.shiftBy.Value;
                    float x, y, z = 1f;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        x = ShiftPosToBase.ShiftN(v3.x, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        x = v3.x;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        y = ShiftPosToBase.ShiftN(v3.y, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        y = v3.y;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                        z = ShiftPosToBase.ShiftN(v3.z, setting.GetAxisFloat(param), setting.MagicNumber);
                    else
                        z = v3.z;

                    act.shiftBy.Value = new(x, y, z);
                };
            default:
                throw new NotImplementedException();
        }
    }
}

public record ShiftNSetting(TargetType ShiftNType, DelegateValueTarget? Target = null) : BaseDelegateCreator(Target)
{
    public Vector2 BackupColliderSize;
    public Vector2 BackupColliderOffset;
    public float MagicNumber;

    public override float GetAxisFloat(PatchStuff param, DelegateValueTarget.AxisDirections axis = 0)
        => Target.GetAxisResult(param.Obj.transform, axis);

    public enum TargetType
    {
        SetPosition,
        SetPosition2D,
        SetPosition2d,
        RandomFloat,
        CheckYPosition,
        AnimatePositionTo,
        AnimatePositionBy
    }
}