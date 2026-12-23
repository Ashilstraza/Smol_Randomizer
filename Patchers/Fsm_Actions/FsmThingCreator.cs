using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using UnityEngine;

namespace Smol_Randomizer.Patchers.Fsm_Actions;

/// <summary>Helps to create <see cref="PlayMakerFSM" /> things without having to do a bunch of extra nonsense.</summary>
public static class FsmThingCreator
{
    /// <summary>Creates a <see cref="FsmOwnerDefault" /> that targets a specific <see cref="GameObject" /></summary>
    /// <param name="gameObject">The <see cref="GameObject" /> to target</param>
    /// <returns>The <see cref="FsmOwnerDefault" /> targeting the <see cref="GameObject" /></returns>
    public static FsmOwnerDefault OwnerDefaultSpecifed(GameObject gameObject)
        => new()
        {
            GameObject = gameObject,
            OwnerOption = OwnerDefaultOption.SpecifyGameObject
        };

    /// <summary>Creates a <see cref="FsmOwnerDefault" /> that targets a specific <see cref="FsmGameObject" /></summary>
    /// <param name="gameObject">The <see cref="FsmGameObject" /> to target</param>
    /// <returns>The <see cref="FsmOwnerDefault" /> targeting the <see cref="FsmGameObject" /></returns>
    public static FsmOwnerDefault OwnerDefaultSpecifed(FsmGameObject gameObject)
        => new()
        {
            GameObject = gameObject,
            OwnerOption = OwnerDefaultOption.SpecifyGameObject
        };

    /// <summary>Creates a new <see cref="FsmFloat" /> with the given values</summary>
    /// <param name="name">        The name of the <see cref="FsmFloat" /> variable</param>
    /// <param name="value">       Optional: The value of the variable, defaults to 0</param>
    /// <param name="fsm">         Optional: The <see cref="Fsm" /> to add the variable into</param>
    /// <param name="playMakerFSM">Optional: The <see cref="PlayMakerFSM" /> to add the variable into</param>
    /// <returns>The new <see cref="FsmFloat" /></returns>
    public static FsmFloat NewFloat(string name, float value = 0f, Fsm? fsm = null, PlayMakerFSM? playMakerFSM = null)
    {
        FsmFloat newFloat = new(name)
        {
            UseVariable = true,
            Value = value
        };

        if (fsm != null)
        {
            fsm.Variables.FloatVariables = fsm.Variables.FloatVariables.AddToArray(newFloat);
            fsm.Variables.AddVariableLookup(newFloat);
        }
        else if (playMakerFSM != null)
        {
            playMakerFSM.FsmVariables.FloatVariables = playMakerFSM.FsmVariables.FloatVariables.AddToArray(newFloat);
            playMakerFSM.FsmVariables.AddVariableLookup(newFloat);
        }

        return newFloat;
    }

    /// <summary>
    /// Tries to find a given <see cref="FsmFloat" />, if one is not found, it creates a new one with that name
    /// </summary>
    /// <returns>The desired <see cref="FsmFloat" /></returns>
    /// <inheritdoc cref="NewFloat(string, float, Fsm?, PlayMakerFSM?)" />
    public static FsmFloat FindOrNewFloat(string name, float value = 0f, Fsm? fsm = null, PlayMakerFSM? playMakerFSM = null)
    {
        FsmFloat? variable = null;

        if (fsm != null)
            variable = fsm.Variables.FindFsmFloat(name);
        else if (playMakerFSM != null)
            variable = playMakerFSM.FsmVariables.FindFsmFloat(name);

        if (variable == null)
            return NewFloat(name, value, fsm, playMakerFSM);

        return variable;
    }

    /// <summary>Creates and empty <see cref="FsmFloat" /> for when a value does not need to be saved or referenced</summary>
    /// <returns>An empty <see cref="FsmFloat" /></returns>
    public static FsmFloat EmptyFloat()
        => new() { UseVariable = true };

    /// <summary>Creates and empty <see cref="FsmVector2" /> for when a value does not need to be saved or referenced</summary>
    /// <returns>An empty <see cref="FsmVector2" /></returns>
    public static FsmVector2 EmptyVector2()
        => new() { UseVariable = true };

    /// <summary>Creates and empty <see cref="FsmVector3" /> for when a value does not need to be saved or referenced</summary>
    /// <returns>An empty <see cref="FsmVector3" /></returns>
    public static FsmVector3 EmptyVector3()
        => new() { UseVariable = true };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.FaceDirectionV2" /> with the given values</summary>
    /// <remarks>Faces a <see cref="GameObject" /> into the given direction</remarks>
    /// <param name="gameObject">       The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="direction">        
    /// The direction the <see cref="GameObject" /> is to face; a value that is negative is left, a value that is
    /// positive is right
    /// </param>
    /// <param name="spriteFacesRight"> Optional: If the sprite by design faces right, defaults to <see langword="false" /></param>
    /// <param name="newAnimationClip"> 
    /// Optional: <see cref="FsmString" /> containing the new animation clip to play if desired
    /// </param>
    /// <param name="storeDuration">    
    /// Optional: <see cref="FsmFloat" /> to store the duration of the animation clip into if desired
    /// </param>
    /// <param name="resetFrame">       
    /// Optional: If the animation clip should start back at frame zero, defaults to <see langword="false" />
    /// </param>
    /// <param name="pauseBetweenTurns">
    /// Optional: <see langword="float" /> value for how long between turns should happen when OnUpdate is called,
    /// defaults to 0
    /// </param>
    /// <param name="everyFrame">       Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.FaceDirectionV2" /></returns>
    public static FaceDirectionV2 FaceDirectionV2(FsmOwnerDefault gameObject,
                                                    FsmFloat direction,
                                                    bool spriteFacesRight = false,
                                                    FsmString? newAnimationClip = null,
                                                    FsmFloat? storeDuration = null,
                                                    bool resetFrame = false,
                                                    float pauseBetweenTurns = 0,
                                                    bool everyFrame = false)
        => new()
        {
            ObjectA = gameObject,
            Direction = direction,
            SpriteFacesRight = spriteFacesRight,
            NewAnimationClip = newAnimationClip ?? new(),
            StoreDuration = storeDuration ?? EmptyFloat(),
            ResetFrame = resetFrame,
            PauseBetweenTurns = pauseBetweenTurns,
            EveryFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.FaceObjectV2" /> with the given values</summary>
    /// <remarks>Faces a <see cref="GameObject" /> toward a given <see cref="GameObject" /></remarks>
    /// <param name="objectA">          The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="objectB">          The <see cref="GameObject" /> that <paramref name="objectA" /> is to face</param>
    /// <param name="spriteFacesRight"> Optional: If the sprite by design faces right, defaults to <see langword="false" /></param>
    /// <param name="playNewAnimation"> Optional: If the object should start a new animation clip, defaults to <see langword="false" /></param>
    /// <param name="newAnimationClip"> 
    /// Optional: <see cref="FsmString" /> containing the new animation clip to play if desired
    /// </param>
    /// <param name="resetFrame">       
    /// Optional: If the animation clip should start back at frame zero, defaults to <see langword="false" />
    /// </param>
    /// <param name="pauseBetweenTurns">
    /// Optional: <see langword="float" /> value for how long between turns should happen when OnUpdate is called,
    /// defaults to 0
    /// </param>
    /// <param name="everyFrame">       Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns></returns>
    public static FaceObjectV2 FaceObjectV2(FsmOwnerDefault objectA,
                                            FsmGameObject objectB,
                                            FsmBool? spriteFacesRight = null,
                                            bool playNewAnimation = false,
                                            FsmString? newAnimationClip = null,
                                            bool resetFrame = false,
                                            bool everyFrame = false,
                                            float pauseBetweenTurns = 0f)
        => new()
        {
            objectA = objectA,
            objectB = objectB,
            spriteFacesRight = spriteFacesRight ?? false,
            playNewAnimation = playNewAnimation,
            newAnimationClip = newAnimationClip,
            resetFrame = resetFrame,
            everyFrame = everyFrame,
            pauseBetweenTurns = pauseBetweenTurns
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.GetScale" /> with the given values</summary>
    /// <remarks>Gets the scale of a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector3" /> to store the <see cref="GameObject" />'s scale into
    /// </param>
    /// <param name="xScale">    Optional: <see cref="FsmFloat" /> to store the x scale into</param>
    /// <param name="yScale">    Optional: <see cref="FsmFloat" /> to store the y scale into</param>
    /// <param name="zScale">    Optional: <see cref="FsmFloat" /> to store the z scale into</param>
    /// <param name="space">     Optional: The reference frame to take the scale from, defaults to <see cref="Space.World" /></param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.GetScale" /></returns>
    public static GetScale GetScale(FsmOwnerDefault gameObject,
                                    FsmVector3? vector = null,
                                    FsmFloat? xScale = null,
                                    FsmFloat? yScale = null,
                                    FsmFloat? zScale = null,
                                    Space space = Space.World,
                                    bool everyFrame = false)
        => new()
        {
            gameObject = gameObject,
            vector = vector ?? EmptyVector3(),
            xScale = xScale ?? EmptyFloat(),
            yScale = yScale ?? EmptyFloat(),
            zScale = zScale ?? EmptyFloat(),
            space = space,
            everyFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetScale" /> with the given values</summary>
    /// <remarks>Sets the scale of a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector3" /> to store the <see cref="GameObject" />'s scale into
    /// </param>
    /// <param name="x">         Optional: <see cref="FsmFloat" /> to store the x scale into</param>
    /// <param name="y">         Optional: <see cref="FsmFloat" /> to store the y scale into</param>
    /// <param name="z">         Optional: <see cref="FsmFloat" /> to store the z scale into</param>
    /// <param name="lateUpdate">
    /// Optional: If the action should run late. The action describes this as:
    /// <para>
    /// "This is useful if you want to override the position of objects that are animated or otherwise positioned in Update."
    /// </para>
    /// </param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetScale" /></returns>
    public static SetScale SetScale(FsmOwnerDefault gameObject,
                                    FsmVector3? vector = null,
                                    FsmFloat? x = null,
                                    FsmFloat? y = null,
                                    FsmFloat? z = null,
                                    bool everyFrame = false,
                                    bool lateUpdate = false)
        => new()
        {
            gameObject = gameObject,
            vector = vector ?? EmptyVector3(),
            x = x ?? EmptyFloat(),
            y = y ?? EmptyFloat(),
            z = z ?? EmptyFloat(),
            everyFrame = everyFrame,
            lateUpdate = lateUpdate
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.GetPosition2D" /> with the given values</summary>
    /// <remarks>Gets the position of a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector2" /> to store the <see cref="GameObject" />'s position into
    /// </param>
    /// <param name="x">         Optional: <see cref="FsmFloat" /> to store the x position into</param>
    /// <param name="y">         Optional: <see cref="FsmFloat" /> to store the y position into</param>
    /// <param name="space">     Optional: The reference frame to take the position from, defaults to <see cref="Space.World" /></param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.GetPosition2D" /></returns>
    public static GetPosition2D GetPosition2D(FsmOwnerDefault gameObject,
                                                FsmVector2? vector = null,
                                                FsmFloat? x = null,
                                                FsmFloat? y = null,
                                                Space space = Space.World,
                                                bool everyFrame = false)
        => new()
        {
            gameObject = gameObject,
            vector = vector ?? EmptyVector2(),
            x = x ?? EmptyFloat(),
            y = y ?? EmptyFloat(),
            space = space,
            everyFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetPosition2D" /> with the given values</summary>
    /// <remarks>Sets the position of a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector2" /> to set the <see cref="GameObject" />'s position to
    /// </param>
    /// <param name="x">         Optional: <see cref="FsmFloat" /> to set the x position to</param>
    /// <param name="y">         Optional: <see cref="FsmFloat" /> to set the y position to</param>
    /// <param name="space">     Optional: The reference frame to set the position from, defaults to <see cref="Space.World" /></param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetPosition2D" /></returns>
    public static SetPosition2D SetPosition2D(FsmOwnerDefault gameObject,
                                                FsmVector2? vector = null,
                                                FsmFloat? x = null,
                                                FsmFloat? y = null,
                                                Space space = Space.World,
                                                bool everyFrame = false)
        => new()
        {
            GameObject = gameObject,
            Vector = vector ?? EmptyVector2(),
            X = x ?? EmptyFloat(),
            Y = y ?? EmptyFloat(),
            Space = space,
            EveryFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetPosition" /> with the given values</summary>
    /// <remarks>GeSetsts the position of a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector3" /> to set the <see cref="GameObject" />'s position to
    /// </param>
    /// <param name="x">         Optional: <see cref="FsmFloat" /> to set the x position to</param>
    /// <param name="y">         Optional: <see cref="FsmFloat" /> to set the y position to</param>
    /// <param name="z">         Optional: <see cref="FsmFloat" /> to set the z position to</param>
    /// <param name="space">     
    /// Optional: Sets the position in local (relative to parent) or world space, defaults to <see cref="Space.World" />
    /// </param>
    /// <param name="lateUpdate">
    /// Optional: If the action should run late. The action describes this as:
    /// <para>
    /// "This is useful if you want to override the position of objects that are animated or otherwise positioned in Update."
    /// </para>
    /// </param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetPosition" /></returns>
    public static SetPosition SetPosition(FsmOwnerDefault gameObject,
                                    FsmVector3? vector = null,
                                    FsmFloat? x = null,
                                    FsmFloat? y = null,
                                    FsmFloat? z = null,
                                    Space space = Space.World,
                                    bool everyFrame = false,
                                    bool lateUpdate = false)
        => new()
        {
            gameObject = gameObject,
            vector = vector ?? EmptyVector3(),
            x = x ?? EmptyFloat(),
            y = y ?? EmptyFloat(),
            z = z ?? EmptyFloat(),
            space = space,
            everyFrame = everyFrame,
            lateUpdate = lateUpdate
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.AnimateXPositionTo" /> with the given values</summary>
    /// <remarks>Animates the position of a <see cref="GameObject" /> to a new x position</remarks>
    /// <param name="gameObject"> The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="ToValue">    The <see cref="FsmFloat" /> to animate to</param>
    /// <param name="localSpace"> 
    /// Optional: If the animation should be done in local space vs world space, defaults to <see langword="false" />
    /// </param>
    /// <param name="time">       
    /// Pseudo-Optional: <see cref="FsmFloat" /> for how long the animation should take in seconds, either this or
    /// <paramref name="speed" /> need to be used
    /// </param>
    /// <param name="speed">      
    /// Pseudo-Optional: <see cref="FsmFloat" /> for the speed that the animation should happen at, either this or
    /// <paramref name="time" /> need to be used
    /// </param>
    /// <param name="delay">      Optional: <see cref="FsmFloat" /> containing the delay before animating</param>
    /// <param name="easeType">   Optional: The easing type, defaults to <see cref="EaseFsmAction.EaseType.linear" /></param>
    /// <param name="reverse">    Optional: If the ease should happen in reverse, defaults to <see langword="false" /></param>
    /// <param name="finishEvent">Optional: An event that should trigger when the animation is completed</param>
    /// <param name="realTime">   
    /// Optional: If the animation should happen regardless if the time scale is at zero, defaults to <see langword="false" />
    /// </param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.AnimateXPositionTo" /></returns>
    public static AnimateXPositionTo AnimateXPositionTo(FsmOwnerDefault gameObject,
                                                        FsmFloat ToValue,
                                                        bool localSpace = false,
                                                        FsmFloat? time = null,
                                                        FsmFloat? speed = null,
                                                        FsmFloat? delay = null,
                                                        EaseFsmAction.EaseType easeType = EaseFsmAction.EaseType.linear,
                                                        FsmBool? reverse = null,
                                                        FsmEvent? finishEvent = null,
                                                        bool realTime = false)
        => new()
        {
            GameObject = gameObject,
            ToValue = ToValue,
            localSpace = localSpace,
            time = time ?? EmptyFloat(),
            speed = speed ?? EmptyFloat(),
            delay = delay ?? EmptyFloat(),
            easeType = easeType,
            reverse = reverse ?? false,
            finishEvent = finishEvent,
            realTime = realTime
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetIsKinematic2d" /> with the given values</summary>
    /// <remarks>Sets the <see cref="Rigidbody2D" /> on a <see cref="GameObject" /> to be kinematic or not</remarks>
    /// <param name="gameObject"> The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="isKinematic">
    /// Optional: If the <see cref="GameObject" /> should be set to kinematic, defaults to <see langword="false" />
    /// </param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetIsKinematic2d" /></returns>
    public static SetIsKinematic2d SetIsKinematic2d(FsmOwnerDefault gameObject,
                                                    FsmBool? isKinematic = null)
        => new()
        {
            gameObject = gameObject,
            isKinematic = isKinematic ?? false
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetVelocity2d" /> with the given values</summary>
    /// <remarks>Sets the velocity of a <see cref="Rigidbody2D" /> on a <see cref="GameObject" /></remarks>
    /// <param name="gameObject">The <see cref="FsmOwnerDefault" /> to target</param>
    /// <param name="vector">    
    /// Optional: <see cref="FsmVector3" /> to set the <see cref="GameObject" />'s velocity to
    /// </param>
    /// <param name="x">         Optional: <see cref="FsmFloat" /> to set the x velocity to</param>
    /// <param name="y">         Optional: <see cref="FsmFloat" /> to set the y velocity to</param>
    /// <param name="everyFrame">Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetVelocity2d" /></returns>
    public static SetVelocity2d SetVelocity2d(FsmOwnerDefault gameObject,
                                                FsmVector2? vector = null,
                                                FsmFloat? x = null,
                                                FsmFloat? y = null,
                                                bool everyFrame = false)
        => new()
        {
            gameObject = gameObject,
            vector = vector ?? EmptyVector2(),
            x = x ?? EmptyFloat(),
            y = y ?? EmptyFloat(),
            everyFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.SetFloatValue" /> with the given values</summary>
    /// <remarks>Sets the value of one <see cref="FsmFloat" /> to the value of another</remarks>
    /// <param name="floatVariable">The <see cref="FsmFloat" /> to set</param>
    /// <param name="floatValue">   The <see cref="FsmFloat" /> to set to</param>
    /// <param name="everyFrame">   Optional: If the action should run every frame, defaults to <see langword="false" /></param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.SetFloatValue" /></returns>
    public static SetFloatValue SetFloatValue(FsmFloat floatVariable, FsmFloat floatValue, bool everyFrame = false)
        => new()
        {
            floatVariable = floatVariable,
            floatValue = floatValue,
            everyFrame = everyFrame
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.FloatOperator" /> with the given values</summary>
    /// <remarks>Takes two <see cref="FsmFloat" /> s and performs an operation on them</remarks>
    /// <param name="float1">     The first <see cref="FsmFloat" /> value</param>
    /// <param name="float2">     The second <see cref="FsmFloat" /> value</param>
    /// <param name="operation">  The <see cref="FloatOperator.Operation" /> to perform on the two values</param>
    /// <param name="storeResult">The <see cref="FsmFloat" /> to store the result into</param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.FloatOperator" /></returns>
    public static FloatOperator FloatOperator(FsmFloat float1,
                                                FsmFloat float2,
                                                FloatOperator.Operation operation,
                                                FsmFloat storeResult)
        => new()
        {
            float1 = float1,
            float2 = float2,
            operation = operation,
            storeResult = storeResult
        };

    /// <summary>Creates a new <see cref="HutongGames.PlayMaker.Actions.Vector3Operator" /> with the given values</summary>
    /// <param name="vector1">    The first <see cref="vector3" /> value</param>
    /// <param name="vector2">    The second <see cref="vector3" /> value</param>
    /// <param name="operation">  The <see cref="Vector3Operator.Vector3Operation" /> to perform on the two values</param>
    /// <param name="storeResult">Pseudo-Optional: The <see cref="FsmVector3" /> to store most results into</param>
    /// <param name="storeFloat"> Pseudo-Optional:The <see cref="FsmFloat" /> to store some of the results into</param>
    /// <returns>The new <see cref="HutongGames.PlayMaker.Actions.Vector3Operator" /></returns>
    public static Vector3Operator Vector3Operator(FsmVector3 vector1, FsmVector3 vector2, Vector3Operator.Vector3Operation operation, FsmVector3? storeResult = null, FsmFloat? storeFloat = null)
        => new()
        {
            vector1 = vector1,
            vector2 = vector2,
            operation = operation,
            storeVector3Result = storeResult,
            storeFloatResult = storeFloat
        };
}