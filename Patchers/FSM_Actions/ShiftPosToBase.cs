using System;

using HutongGames.PlayMaker;

using Smol_Randomizer.Settings;

#if TESTING

using DebugDrawing;

#endif

using UnityEngine;

namespace Smol_Randomizer.Patchers.Fsm_Actions;

/// <summary>
/// <see cref="FsmStateAction" /> to shift a <see cref="GameObject" /> to be located at its unscaled base (where it
/// would be if standing on the floor). This does take into account rotation.
/// </summary>
public class ShiftPosToBase : FsmStateAction
{
    /// <summary><see cref="GameObject" /> we are adjusting</summary>
    public FsmOwnerDefault? gameObject;

    /// <summary>Changes the direction the adjustment will take place</summary>
    public float rotateAdjust = 0;

    /// <summary>Alternate size to use if there is no <see cref="Collider" /></summary>
    public Vector2 backupSize = Vector2.zero;

    /// <summary>Original size of the <see cref="GameObject" /></summary>
    public Vector2 originalScale = Vector2.zero;

    /// <summary>Forces the shift to start from a specific coordinate</summary>
    public Vector3 forceStartPos = Vector2.zero;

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

    /// <summary>
    /// Reverses the direction, useful for debugging, ignored unless <see cref="skipRaycast" /> is used or if no surface found
    /// </summary>
    public bool reverse = false;

    /// <summary>Overrides <see cref="adjusted" /> to allow for being called multiple times</summary>
    public bool overrideAdjusted = false;

    /// <summary>
    /// Adjusts the constrains if the min and max are the same value, indicating that it probably is locking an axis
    /// </summary>
    public bool adjustConstrains = true;

    /// <summary><see cref="BoxCollider2D" /> of referenced <see cref="GameObject" /></summary>
    private BoxCollider2D? col;

    /// <summary><see cref="Transform" /> of referenced <see cref="GameObject" /></summary>
    private Transform? transform;

    /// <summary>If the enemy was already adjusted</summary>
    private bool adjusted = false;

    /// <summary>Creates a new <see cref="ShiftPosToBase" /> action with default values</summary>
    public ShiftPosToBase() { }

    /// <summary>Creates a new <see cref="ShiftPosToBase" /> action with the given values</summary>
    /// <param name="gameObject">      <see cref="GameObject" /> we are adjusting</param>
    /// <param name="rotateAdjust">    Changes the direction the adjustment will take place</param>
    /// <param name="backupSize">      Alternate size to use if there is no <see cref="Collider" /></param>
    /// <param name="originalScale">   Original size of the <see cref="GameObject" /></param>
    /// <param name="forceStartPos">   Forces the shift to start from a specific coordinate</param>
    /// <param name="reverseX">        If the X value should be reversed</param>
    /// <param name="reverseY">        If the Y value should be reversed</param>
    /// <param name="skipRaycast">     
    /// If we should skip trying to shift using <see cref="RaycastHit2D" /> and just calculate
    /// </param>
    /// <param name="cancelYVelocity"> Cancels the Y velocity</param>
    /// <param name="magicNumber">     
    /// If the <see cref="GameObject" /> should be shifted by a specific number instead of being calculated from the
    /// size and offset, ignored unless <see cref="skipRaycast" /> is used or if no surface found
    /// </param>
    /// <param name="overrideAdjusted">Overrides <see cref="adjusted" /> to allow for being called multiple times</param>
    /// <param name="adjustConstrains">
    /// Adjusts the constrains if the min and max are the same value, indicating that it probably is locking an axis
    /// </param>
    public ShiftPosToBase(FsmOwnerDefault gameObject,
                            float rotateAdjust = 0f,
                            Vector2? backupSize = null,
                            Vector2? originalScale = null,
                            Vector3? forceStartPos = null,
                            bool reverseX = false,
                            bool reverseY = false,
                            bool skipRaycast = false,
                            bool cancelYVelocity = false,
                            float magicNumber = 0f,
                            bool overrideAdjusted = false,
                            bool adjustConstrains = true)
    {
        this.gameObject = gameObject;
        this.rotateAdjust = rotateAdjust;
        this.backupSize = backupSize ?? Vector2.zero;
        this.originalScale = originalScale ?? Vector2.zero;
        this.forceStartPos = forceStartPos ?? Vector3.zero;
        this.reverseX = reverseX;
        this.reverseY = reverseY;
        this.skipRaycast = skipRaycast;
        this.cancelYVelocity = cancelYVelocity;
        this.magicNumber = magicNumber;
        this.overrideAdjusted = overrideAdjusted;
    }

    /// <summary>Reset this to the default values</summary>
    public override void Reset()
    {
        gameObject = null;
        reverse = false;
        rotateAdjust = 0;
        backupSize = Vector2.zero;
        originalScale = Vector2.zero;
        forceStartPos = Vector3.zero;
        reverseX = false;
        reverseY = false;
        skipRaycast = false;
        cancelYVelocity = true;
        magicNumber = 0f;
        overrideAdjusted = false;
        adjustConstrains = false;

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

    /// <summary>Adjusts the object down to its base</summary>
    private void Adjust()
    {
        if (adjusted && !overrideAdjusted) // prevent multiple calls
        {
            CuteRandoCore.TestingLog($"ShiftPosToBase called multiple times for {base.Fsm.GetOwnerDefaultTarget(gameObject).name}, " +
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

        if (obj == null || transform == null)
        {
            CuteRandoCore.DebugLog($"ShiftPosToBaseSwitch has null options and can not continue. " +
                $"GameObject: {obj} Transform: {transform}",
                DebugLogOptions.Error);
            return;
        }
        if (col == null && backupSize == Vector2.zero)
        {
            CuteRandoCore.DebugLog($"Tried to adjust object without collider. " +
                $"Please check {obj.name} in {obj.scene.name}.",
                DebugLogOptions.Error,
                true);
            return;
        }
        CuteRandoCore.TestingLog($"ShiftPosToBase on {obj.name}, " +
        $"State: {this.Fsm.ActiveStateName}, " +
        $"Frame Count: {Time.frameCount}, " +
        $"Hash Code:{this.GetHashCode()}" +
        $"Scene: {base.Fsm.GetOwnerDefaultTarget(gameObject).scene.name}",
        DebugLogOptions.Message);

        if (magicNumber == float.MinValue)
            magicNumber = 0;

        Shift(obj,
            originalScale,
            rotateAdjust,
            backupSize,
            magicNumber,
            reverse ? !reverseX : reverseX,
            reverse ? !reverseY : reverseY,
            skipRaycast,
            cancelYVelocity,
            col,
            transform,
            forceStartPos,
            adjustConstrains);

        adjusted = true;
    }

    /// <summary>
    /// Shifts a <see cref="GameObject" /> toward its base, will first try to use raycasting to find the surface
    /// </summary>
    /// <param name="obj">             The <see cref="GameObject" /> to shift</param>
    /// <param name="originalScale">   The original scale of the <see cref="GameObject" /> before it was scaled</param>
    /// <param name="rotateAdjust">    Optional: Changes the direction the adjustment will take place</param>
    /// <param name="backupSize">      Optional: Alternate size to use if there is no <see cref="Collider" /></param>
    /// <param name="magicNumber">     Optional: Alternate value used to shift the object</param>
    /// <param name="reverseX">        Optional: Reverses the direction to shift the X value</param>
    /// <param name="reverseY">        Optional: Reverses the direction to shift the Y value</param>
    /// <param name="skipRaycast">     
    /// Optional: Skips using a <see cref="RaycastHit2D" /> to find the ground and instead just calculate
    /// </param>
    /// <param name="cancelYVelocity"> Optional: Cancel the Y Velocity of the object</param>
    /// <param name="collider">        Optional: The <see cref="Collider" /> of the <see cref="GameObject" /> to shift</param>
    /// <param name="transform">       
    /// Optional: The <see cref="Transform" /> of the <see cref="GameObject" /> to shift
    /// </param>
    /// <param name="forceStartPos">   
    /// Optional: A <see cref="Vector3" /> position use instead of the <see cref="GameObject" />'s current position
    /// </param>
    /// <param name="adjustConstrains">
    /// Optional: Adjusts the constrains if the min and max are the same value, indicating that it probably is locking
    /// an axis
    /// </param>
    public static void Shift(
        GameObject obj,
        Vector2 originalScale,
        float rotateAdjust = 0,
        Vector2? backupSize = null,
        float magicNumber = 0,
        bool reverseX = false,
        bool reverseY = false,
        bool skipRaycast = false,
        bool cancelYVelocity = true,
        Collider2D? collider = null,
        Transform? transform = null,
        Vector3? forceStartPos = null,
        bool adjustConstrains = true)
    {
        forceStartPos ??= Vector3.zero;
        collider ??= obj.GetComponent<Collider2D>();
        transform ??= obj.transform;
        Rigidbody2D? rigidbody = obj.GetComponent<Rigidbody2D>();

        if (rigidbody == null)
            cancelYVelocity = false;

        Vector2 altSize = backupSize ?? Vector2.zero;

        if (obj == null || (collider == null && altSize == Vector2.zero) || transform == null)
            return;

        bool xReverse = reverseX;
        bool yReverse = reverseY;
        Vector3 pos = forceStartPos == Vector3.zero ? transform.position : forceStartPos.Value;
        Vector2 offset = collider?.offset ?? Vector2.zero;
        Vector2 scale = transform.localScale;
        Vector2 size;
        float rotationDeg = transform.rotation.eulerAngles.z;
        float sinRotation = Mathf.Sin(rotationDeg * Mathf.Deg2Rad);
        float cosRotation = Mathf.Cos(rotationDeg * Mathf.Deg2Rad);
        float sinRotationAdjusted = Mathf.Sin((rotateAdjust + rotationDeg) * Mathf.Deg2Rad);
        float cosRotationAdjusted = Mathf.Cos((rotateAdjust + rotationDeg) * Mathf.Deg2Rad);
        float yVelocity = 0;

        if (magicNumber == float.MinValue)
            magicNumber = 0f;

        if (collider is BoxCollider2D boxCollider)
            size = boxCollider.size;
        else if (collider == null)
            size = altSize;
        else
            throw new NotImplementedException();

        Vector2 invertedScale = new((1 / originalScale.x.Abs()), (1 / (originalScale.y.Abs())));
        Vector2 calculatedOriginalHalfSize = new(((size.x / 2) * invertedScale.x * cosRotation.Abs())
                                                + ((size.y / 2) * invertedScale.y * sinRotation.Abs()),
                                            ((size.y / 2) * invertedScale.y * cosRotation.Abs())
                                                + ((size.x / 2) * invertedScale.x * sinRotation.Abs()));

        Vector2 calculatedOriginalOffset = ScaleAndRotate(offset, originalScale, cosRotation, sinRotation);

        if (rotationDeg < 315 && rotationDeg > 225 && scale.y > 0)
            xReverse = !xReverse;
        else if (rotationDeg < 135 && rotationDeg > 45 && scale.y > 0)
            xReverse = !xReverse;
        else if (scale.x < 0)
            xReverse = !xReverse;
#if TESTING
        float debugDuration = 60f;
        Primitives.Square(pos + (Vector3)calculatedOriginalOffset, calculatedOriginalHalfSize * 2, Color.grey, duration: debugDuration); // Original position
        Primitives.Circle(pos + (Vector3)calculatedOriginalOffset, 0.05f, color: Color.grey, duration: debugDuration); // Original center
#endif

        if (cancelYVelocity && rigidbody != null)
        {
            yVelocity = rigidbody.linearVelocityY;

            if (yVelocity != 0)
                rigidbody.linearVelocityY = 0;
        }

        if (!skipRaycast)
        {
            Vector2 rayDirection = new(sinRotationAdjusted * -1 * (xReverse ? -1 : 1),
                    cosRotationAdjusted * -1 * (yReverse ? -1 : 1));

            bool hitTerrain = Helper.IsRayHittingNoTriggers(
                pos,
                rayDirection,
                (calculatedOriginalHalfSize.y * 3) * invertedScale.y,
                8448,
                out var closestHit);

            Vector2 rayMove = (calculatedOriginalHalfSize * scale.Abs()) * rayDirection * -1;

#if TESTING
            Vector3 endTestPos = pos + (Vector3)rayDirection * ((calculatedOriginalHalfSize.y * 3) * invertedScale.y);
            Primitives.Circle(pos, 0.06f, color: Color.cyan, duration: debugDuration); // Center of transformation
            Primitives.Arrow(pos, endTestPos, 0.5f, Color.cyan, duration: debugDuration); // Test Raycast

            if (hitTerrain)
            {
                Primitives.Circle(closestHit.centroid, 0.1f, color: Color.green, duration: debugDuration); // Closest hit
                Primitives.Square(closestHit.centroid + rayMove, calculatedOriginalHalfSize * 2 * scale, Color.yellow, duration: debugDuration); // Calcualted new position
            }

            if (!Settings.Settings.UseRaycastBasing)
                goto skipApplyRaycast;
#endif

            if (hitTerrain)
            {
                pos = closestHit.centroid + rayMove - calculatedOriginalOffset * scale.Abs();
                pos.z = transform.position.z;

                transform.position = pos;
                goto adjustConstrains;
            }
        }
#if TESTING
    skipApplyRaycast:
#endif
        pos.x = magicNumber != 0 ? ShiftN(pos.x, scale.x.Abs(), magicNumber, sinRotationAdjusted, xReverse)
            : ShiftN(pos.x, scale.x.Abs(), calculatedOriginalHalfSize.x, offset.x, sinRotationAdjusted, xReverse);
        pos.y = magicNumber != 0 ? ShiftN(pos.y, scale.y.Abs(), magicNumber, cosRotationAdjusted, yReverse)
            : ShiftN(pos.y, scale.y.Abs(), calculatedOriginalHalfSize.y, offset.y, cosRotationAdjusted, yReverse);

#if TESTING
        Vector2 rotatedSize = ScaleAndRotate(size, scale, cosRotation, sinRotation);
        Vector2 rotatedOffset = ScaleAndRotate(offset, scale, cosRotation, sinRotation);
        if ((rotationDeg < 315 && rotationDeg > 225 && scale.y < 0) || (rotationDeg < 135 && rotationDeg > 45 && scale.y < 0))
            xReverse = !xReverse;
        Primitives.Square(pos + (Vector3)(rotatedOffset * new Vector2(xReverse ? -1 : 1, yReverse ? -1 : 1)), rotatedSize, SmolRandomizerMenuBuilder.EPurple, duration: debugDuration);
#endif

        pos.z = transform.position.z;
        transform.position = pos;

    adjustConstrains:

        if (!adjustConstrains)
            return;

        ConstrainPosition constrain = obj.GetComponent<ConstrainPosition>();

        if (constrain == null)
            return;

        if (constrain.constrainX && constrain.xMin == constrain.xMax)
            constrain.xMin = constrain.xMax = pos.x;

        if (constrain.constrainY && constrain.yMin == constrain.yMax)
            constrain.yMin = constrain.yMax = pos.y;

        Vector2 ScaleAndRotate(Vector2 original, Vector2 scale, float cos, float sin)
        {
            return new(original.x * cos * scale.x + original.y * sin * scale.y, original.y * cos * scale.y + original.x * sin * scale.x);
        }
    }

    /// <summary>Shifts the given coordinate value</summary>
    /// <param name="n">       The coordinate value to shift</param>
    /// <param name="scale">   The scale of the <see cref="GameObject" /></param>
    /// <param name="halfSize">The size of the <see cref="GameObject" /></param>
    /// <param name="offset">  The offset of the <see cref="GameObject" /></param>
    /// <param name="rotation">The rotation of the <see cref="GameObject" /></param>
    /// <param name="reverse"> Optional: If the value should be reversed in direction</param>
    /// <returns>The adjusted coordinate value</returns>
    public static float ShiftN(float n,
                                float scale,
                                float halfSize,
                                float offset,
                                float rotation,
                                bool reverse = false)
    {
        float scaledBase = offset * scale - halfSize * scale;
        float enemyBase = offset - halfSize;
#if TESTING
        if (scale != 1f)
            CuteRandoCore.DebugLog($"Calculated Magic Number: {-0.01f * (offset - ((halfSize * (scale + 1)) / (scale - 1)))}", DebugLogOptions.Message); // Thanks Wolfram Alpha
#endif
        return (n + ((enemyBase - scaledBase) * rotation * (reverse ? -1 : 1)));
    }

    /// <summary>Shifts the given coordinate by a specific value that is then scaled, rotated, and possibly reversed</summary>
    /// <param name="n">          The coordinate value to shift</param>
    /// <param name="scale">      The scale of the <see cref="GameObject" /></param>
    /// <param name="magicNumber">The special number to shift the coordinate value by</param>
    /// <param name="rotation">   Optional: The rotation of the <see cref="GameObject" />, defaults to 1f</param>
    /// <param name="reverse">    Optional: If the value should be reversed in direction</param>
    /// <returns>The adjusted coordinate value</returns>
    public static float ShiftN(float n,
                                float scale,
                                float magicNumber,
                                float rotation = 1f,
                                bool reverse = false)
    {
        return (n + (((1 - scale) * 100 * magicNumber) * rotation) * (reverse ? -1 : 1));
    }
}