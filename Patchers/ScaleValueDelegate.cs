using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;

using System;
using System.Linq;

using UnityEngine;
using UnityEngine.SceneManagement;

using static Smol_Randomizer.Randomizers.DelegateValueTarget;
using static Smol_Randomizer.Randomizers.ScaleValueSetting;

namespace Smol_Randomizer.Randomizers;

/// <summary>
/// Creates a <see langword="delegate" /> for patching an <see cref="FsmStateAction" /> to scale parameters within
/// </summary>
public class ScaleValueDelegate
{
    /// <summary>
    /// Creates a <see langword="delegate" /> patch that scales an <see cref="FsmStateAction" /> by the size of the object
    /// </summary>
    /// <param name="setting">A set of settings for adjusting the <see cref="FsmStateAction" /></param>
    /// <returns>A patch that adjusts the <see cref="FsmStateAction" /></returns>
    /// <exception cref="ArgumentException">
    /// Thrown if a setting within the <see cref="ScaleValueSetting" /> is invalid
    /// </exception>
    /// <exception cref="NotImplementedException">
    /// Thrown if the <see cref="ScaleValueSetting.OperatorType" /> has not been implemented yet
    /// </exception>
    public static Action<FsmStateAction, PatchParam> CreateDelegate(ScaleValueSetting setting)
    {
        switch (setting.OperatorType)
        {
            case ScaleValueSetting.TargetType.FloatOperator:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    FloatOperator act = (FloatOperator)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "float1":
                            act.float1.Value *= f;
                            break;

                        case "float2":
                            act.float2.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.FloatTestToBool:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    FloatTestToBool act = (FloatTestToBool)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "float1":
                            act.float1.Value *= f;
                            break;

                        case "float2":
                            act.float2.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.Translate:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    Translate act = (Translate)action;
                    float f = 0;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                        if (setting.IsWithinRange(f))
                            act.x.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                        if (setting.IsWithinRange(f))
                            act.y.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.z);

                        if (setting.IsWithinRange(f))
                            act.z.Value *= f;
                    }

                    if (setting.Target.Target.Contains("vector"))
                    {
                        if (setting.IsWithinRange(setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x))
                        && setting.IsWithinRange(setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y))
                        /*&& !WrongSize(GetAxisFloat(param, DelegateValueTarget.AxisDirections.z))*/) // Ignore Z since it should stay the same typically
                        {
                            act.vector.Value = act.vector.Value.MultiplyElements(param.Obj.transform.GetAbsScale());
                        }
                    }
                };
            case ScaleValueSetting.TargetType.RayCast2dV2:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    RayCast2dV2 act = (RayCast2dV2)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    float? x = null;
                    float? y = null;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        x = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        y = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                    switch (setting.Target.Target)
                    {
                        case "distance":
                            act.distance.Value *= f;
                            break;

                        case "direction":
                            act.direction.Value = new((x ?? 1f) * act.direction.Value.x,
                                                        (y ?? 1f) * act.direction.Value.y);
                            break;

                        case "fromPosition":
                            act.fromPosition.Value = new((x ?? 1f) * act.fromPosition.Value.x,
                                                        (y ?? 1f) * act.fromPosition.Value.y);
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.DistanceWalk:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    DistanceWalk act = (DistanceWalk)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "distance":
                            act.distance.Value *= f;
                            break;

                        case "speed":
                            act.speed.Value *= f;
                            break;

                        case "range":
                            act.range.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.DistanceFly:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    DistanceFly act = (DistanceFly)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "distance":
                            act.distance.Value *= f;
                            break;

                        case "speedMax":
                            act.speedMax.Value *= f;
                            break;

                        case "acceleration":
                            act.acceleration.Value *= f;
                            break;

                        case "height":
                            act.height.Value *= f;
                            break;

                        case "minAboveHero":
                            act.minAboveHero.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.DistanceFlyV2:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    DistanceFlyV2 act = (DistanceFlyV2)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "distance":
                            act.distance.Value *= f;
                            break;

                        case "speedMax":
                            act.speedMax.Value *= f;
                            break;

                        case "acceleration":
                            act.acceleration.Value *= f;
                            break;

                        case "height":
                            act.height.Value *= f;
                            break;

                        case "maxHeight":
                            act.maxHeight.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.FloatAdd:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);

                    if (!setting.IsWithinRange(f))
                        return;

                    ((FloatAdd)action).add.Value *= f;
                };
            case ScaleValueSetting.TargetType.FloatMultiply:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);

                    if (!setting.IsWithinRange(f))
                        return;

                    ((FloatMultiply)action).multiplyBy.Value *= f;
                };
            case ScaleValueSetting.TargetType.Vector2AddXY:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    Vector2AddXY act = (Vector2AddXY)action;
                    float f = 0;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                        if (setting.IsWithinRange(f))
                            act.addX.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                        if (setting.IsWithinRange(f))
                            act.addY.Value *= f;
                    }
                };
            case ScaleValueSetting.TargetType.Vector3AddXYZ:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    Vector3AddXYZ act = (Vector3AddXYZ)action;
                    float f = 0;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                        if (setting.IsWithinRange(f))
                            act.addX.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                        if (setting.IsWithinRange(f))
                            act.addY.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.z);

                        if (setting.IsWithinRange(f))
                            act.addZ.Value *= f;
                    }
                };
            case ScaleValueSetting.TargetType.SetVelocityByScale:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    SetVelocityByScale act = (SetVelocityByScale)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "speed":
                            act.speed.Value *= f;
                            break;

                        case "ySpeed":
                            act.ySpeed.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.RandomFloat:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    RandomFloat act = (RandomFloat)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "min":
                            act.min.Value *= f;
                            break;

                        case "max":
                            act.max.Value *= f;
                            break;

                        case "both":
                            act.min.Value *= f;
                            act.max.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.RandomFloatEither:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    RandomFloatEither act = (RandomFloatEither)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "value1":
                            act.value1.Value *= f;
                            break;

                        case "value2":
                            act.value2.Value *= f;
                            break;

                        case "both":
                            act.value1.Value *= f;
                            act.value2.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.GetGroundPointClampedToEdge:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    GetGroundPointClampedToEdge act = (GetGroundPointClampedToEdge)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "MinJumpDistance":
                            act.MinJumpDistance.Value *= f;
                            break;

                        case "TargetDistance":
                            act.TargetDistance.Value *= f;
                            break;

                        case "ReductionDistance":
                            act.ReductionDistance.Value *= f;
                            break;

                        case "MaxGroundDistance":
                            act.MaxGroundDistance.Value *= f;
                            break;

                        case "GroundRayHeight":
                            act.GroundRayHeight.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.AnimatePositionBy:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    AnimatePositionBy act = (AnimatePositionBy)action;
                    Transform transform = setting.UseParent ? param.Obj.transform.parent : param.Obj.transform;

                    if (!setting.IsWithinRange(transform.GetAbsScaleY()))
                        return;

                    act.shiftBy.Value = act.shiftBy.Value.MultiplyElements(transform.GetAbsScale());
                };
            case ScaleValueSetting.TargetType.AnimatePositionTo:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    AnimatePositionTo act = (AnimatePositionTo)action;
                    Transform transform = setting.UseParent ? param.Obj.transform.parent : param.Obj.transform;

                    if (!setting.IsWithinRange(transform.GetAbsScaleY()))
                        return;

                    act.toValue.Value = act.toValue.Value.MultiplyElements(transform.GetAbsScale());
                };
            case ScaleValueSetting.TargetType.ChaseObjectVertical:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    float f = setting.GetAxisFloat(param);
                    ChaseObjectVertical act = (ChaseObjectVertical)action;

                    if (!setting.IsWithinRange(f))
                        return;

                    switch (setting.Target.Target)
                    {
                        case "acceleration":
                            act.acceleration.Value *= f;
                            break;

                        case "offset":
                            act.offset.Value *= f;
                            break;

                        case "speedMax":
                            act.speedMax.Value *= f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.FlingObjectsFromGlobalPool:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    FlingObjectsFromGlobalPool act = (FlingObjectsFromGlobalPool)action;
                    float? x = null;
                    float? y = null;
                    float? z = null;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        x = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        y = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                        z = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.z);

                    switch (setting.Target.Target)
                    {
                        case "position":
                            act.position.Value = new((x ?? 1f) * act.position.Value.x,
                                                        (y ?? 1f) * act.position.Value.y,
                                                        (z ?? 1f) * act.position.Value.z);
                            break;

                        case "originVariationX":
                            act.originVariationX.Value *= x ?? 1f;
                            break;

                        case "originVariationY":
                            act.originVariationY.Value *= y ?? 1f;
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.SpawnObjectFromGlobalPool:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    SpawnObjectFromGlobalPool act = (SpawnObjectFromGlobalPool)action;
                    float? x = null;
                    float? y = null;
                    float? z = null;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                        x = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                        y = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.z))
                        z = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.z);

                    switch (setting.Target.Target)
                    {
                        case "position":
                            act.position.Value = new((x ?? 1f) * act.position.Value.x,
                                                        (y ?? 1f) * act.position.Value.y,
                                                        (z ?? 1f) * act.position.Value.z);
                            break;

                        case "rotation":
                            act.rotation.Value = new((x ?? 1f) * act.position.Value.x,
                                                        (y ?? 1f) * act.position.Value.y,
                                                        (z ?? 1f) * act.position.Value.z);
                            break;

                        default:
                            throw new ArgumentException($"Invalid Target for {setting.OperatorType.ToString()}: {setting.Target.Target}", nameof(setting.Target.Target));
                    }
                };
            case ScaleValueSetting.TargetType.SetPositionToObject2D:
                return delegate (FsmStateAction action, PatchParam param)
                {
                    if (!setting.MatchesScene(param))
                        return;

                    if (!setting.IsWithinRange(param.Obj.transform.GetAbsScale()))
                        return;

                    SetPositionToObject2D act = (SetPositionToObject2D)action;

                    float f = 0;

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.x);

                        if (setting.IsWithinRange(f))
                            act.xOffset.Value *= f;
                    }

                    if (setting.Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y))
                    {
                        f = setting.GetAxisFloat(param, DelegateValueTarget.AxisDirections.y);

                        if (setting.IsWithinRange(f))
                            act.yOffset.Value *= f;
                    }
                };
            default:
                throw new NotImplementedException();
        }
    }
}

/// <summary>Record containing the settings for adjusting a field within an <see cref="FsmStateAction" /></summary>
/// <inheritdoc cref="BaseDelegateCreator" />
/// <param name="OperatorType">Enum containing the <see cref="Type" /> of <see cref="FsmStateAction" /> to be patched</param>
public record ScaleValueSetting(TargetType OperatorType, DelegateValueTarget? Target = null) : BaseDelegateCreator(Target)
{
    /// <summary>
    /// <see langword="true" /> if the value should scale with the object, <see langword="false" /> if it should stay
    /// the same regardless of scale
    /// <para>Defaults to <see langword="true" /></para>
    /// </summary>
    public bool ScaleWithObject = true;

    /// <summary>
    /// If it should use the parent's scale
    /// <para>Defaults to <see langword="false" /></para>
    /// </summary>
    public bool UseParent = false;

    public override float GetAxisFloat(PatchParam param, DelegateValueTarget.AxisDirections axis = 0)
    {
        float f = Target.GetAxisResult(UseParent ? param.Obj.transform.parent : param.Obj.transform, axis);
        return ScaleWithObject ? f : (f != 0f ? 1f / f : 0f);
    }

    /// <summary>The various types of actions that can be adjusted</summary>
    public enum TargetType
    {
        FloatOperator,
        FloatTestToBool,
        Translate,
        RayCast2dV2,
        DistanceWalk,
        DistanceFly,
        DistanceFlyV2,
        FloatAdd,
        FloatMultiply,
        Vector2AddXY,
        Vector3AddXYZ,
        SetVelocityByScale,
        RandomFloat,
        RandomFloatEither,
        GetGroundPointClampedToEdge,
        AnimatePositionBy,
        AnimatePositionTo,
        ChaseObjectVertical,
        FlingObjectsFromGlobalPool,
        SpawnObjectFromGlobalPool,
        SetPositionToObject2D,
    }
}

/// <summary>Record containing information for targeting the values within an <see cref="FsmStateAction"/>/summary>
/// <param name="Target">The value to be scaled</param> <param name="Axis"> The axis to scale by</param>
public record DelegateValueTarget(AxisDirections Axis = 0, string Target = "")
{
    /// <summary>The axis that can be adjusted</summary>
    [Flags]
    public enum AxisDirections
    {
        x = 1, y = 2, z = 4
    }

    /// <summary>Returns the absolute scale of the axis</summary>
    /// <param name="transform">The <see cref="Transform" /> to get the scale from</param>
    /// <param name="axis">     
    /// Optional: The <see langword="float" /> scale value of the <see cref="AxisDirections" /> to retrieve, defaults to
    /// the currently set <see cref="Axis" />
    /// </param>
    /// <returns>The absolute value of the axis</returns>
    /// <exception cref="ArgumentException">Thrown if <see cref="AxisDirections" /> is null or invalid</exception>
    public float GetAxisResult(Transform transform, AxisDirections axis = 0)
    {
        if (axis == 0)
            axis = Axis;

        switch (axis)
        {
            case AxisDirections.x | AxisDirections.z:
            case AxisDirections.x:
                return transform.GetAbsScaleX();

            case AxisDirections.z:
                return transform.GetAbsScaleZ();

            case AxisDirections.y:
            case AxisDirections.x | AxisDirections.y:
            case AxisDirections.y | AxisDirections.z:
            case AxisDirections.x | AxisDirections.y | AxisDirections.z:
                return transform.GetAbsScaleY();

            default:
                throw new ArgumentException("GetAxisResult failed. Axis was null or invalid?", nameof(AxisDirections));
        }
    }
}

/// <summary>Abstract record for delegate target information</summary>
/// <param name="Target">The <see cref="DelegateValueTarget" /> record to use</param>
public abstract record BaseDelegateCreator(DelegateValueTarget? Target)
{
    /// <summary>The target value field to be adjusted</summary>
    public DelegateValueTarget Target
    {
        get
        {
            if (field == null)
                field = new(0);
            return field;
        }
        init;
    } = Target;

    /// <summary><see cref="Array" /> of <see cref="Scene" /> names that the delegate should only act within</summary>
    public string[] Scenes = [];

    /// <summary>
    /// If only objects with a scale less than one should have the value be scaled
    /// <para>Defaults to <see langword="false" /></para>
    /// </summary>
    public bool OnlyShort = false;

    /// <summary>
    /// If only objects with a scale greater than one should have the value be scaled
    /// <para>Defaults to <see langword="false" /></para>
    /// </summary>
    public bool OnlyTall = false;

    /// <summary>
    /// Checks to see of the <see cref="GameObject" /> passed in by the parameter <see cref="Array" /> is located within
    /// the required <see cref="Scene" />
    /// </summary>
    /// <param name="param">
    /// The param <see cref="Array" /> passed through from the delegate, expected to contain the
    /// <see cref="GameObject" /> at position zero
    /// </param>
    /// <returns>
    /// Returns <see langword="true" /> if either <see cref="Scenes" /> is empty or the <see cref="GameObject" /> is
    /// within one of the <see cref="Scene" /> s, <see langword="false" /> if it is not in one of the
    /// <see cref="Scene" /> s
    /// </returns>
    public bool MatchesScene(PatchParam param)
    {
        GameObject obj = param.Obj;

        if (obj == null)
            return false;

        if (Scenes.IsNullOrEmpty() || Scenes.Contains(obj.scene.name))
            return true;
        else
            return false;
    }

    /// <summary>Check the given <see langword="float" /> against <see cref="OnlyShort" /> and <see cref="OnlyTall" /></summary>
    /// <param name="f">The <see langword="float" /> to check</param>
    /// <returns>
    /// <see langword="true" /> if the <see langword="float" /> is in the correct range, <see langword="false" /> if it
    /// is not
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if both <see cref="OnlyShort" /> and <see cref="OnlyTall" /> are set to <see langword="true" />
    /// </exception>
    public bool IsWithinRange(float f)
    {
        if (OnlyShort && OnlyTall)
            throw new ArgumentException("Both OnlyShort and OnlyTall are set to true.");
        else if (!OnlyShort && !OnlyTall)
            return true;

        if (OnlyShort && (f >= 1f))
            return false;
        else if (OnlyTall && (f <= 1f))
            return false;
        else
            return true;
    }

    /// <summary>Check the given <see cref="Vector2" /> against <see cref="OnlyShort" /> and <see cref="OnlyTall" /></summary>
    /// <param name="f">The <see cref="Vector2" /> to check</param>
    /// <returns>
    /// <see langword="true" /> if the <see cref="Vector2" /> is in the correct range, <see langword="false" /> if it is not
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if both <see cref="OnlyShort" /> and <see cref="OnlyTall" /> are set to <see langword="true" />
    /// </exception>
    public bool IsWithinRange(Vector2 v2)
    {
        if (OnlyShort && OnlyTall)
            throw new ArgumentException("Both OnlyShort and OnlyTall are set to true.");
        else if (!OnlyShort && !OnlyTall)
            return true;

        if (OnlyShort && ((checkX() && v2.x >= 1f) || (checkY() && v2.y >= 1f)))
            return false;
        else if (OnlyTall && ((checkX() && v2.x <= 1f) || (checkY() && v2.y <= 1f)))
            return false;
        else
            return true;

        bool checkX()
        {
            return Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.x);
        }

        bool checkY()
        {
            return Target.Axis.HasFlag(DelegateValueTarget.AxisDirections.y);
        }
    }

    /// <summary>
    /// Check the given <see cref="Vector3" /> against <see cref="OnlyShort" /> and <see cref="OnlyTall" />, Ignores the
    /// Z value
    /// </summary>
    /// <param name="f">The <see cref="Vector3" /> value to check</param>
    /// <returns>
    /// <see langword="true" /> if the <see cref="Vector3" /> is in the correct range, <see langword="false" /> if it is not
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if both <see cref="OnlyShort" /> and <see cref="OnlyTall" /> are set to <see langword="true" />
    /// </exception>
    public bool IsWithinRange(Vector3 v3)
    {
        return IsWithinRange((Vector2)v3);
    }

    /// <summary>Gets the <see langword="float" /> of the given axis</summary>
    /// <param name="param">
    /// The param <see cref="Array" /> passed through from the delegate, expected to contain the
    /// <see cref="GameObject" /> at position zero
    /// </param>
    /// <param name="axis"> The axis to check</param>
    /// <returns>Returns the <see langword="float" /> scale value of the given axis</returns>
    public abstract float GetAxisFloat(PatchParam param, DelegateValueTarget.AxisDirections axis = 0);
}