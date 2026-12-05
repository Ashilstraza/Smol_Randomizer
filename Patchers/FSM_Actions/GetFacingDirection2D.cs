using HutongGames.PlayMaker;

using UnityEngine;

namespace Smol_Randomizer.Patchers.Fsm_Actions;

/// <summary>Gets the facing direction of the <see cref="GameObject" /> and saves it to the given <see cref="FsmFloat" /></summary>
public class GetFacingDirection2D : FsmStateAction
{
    /// <summary><see cref="GameObject" /> we want the facing direction of</summary>
    public FsmOwnerDefault? gameObject;

    /// <summary>
    /// UNUSED: If <see langword="true" /> if the sprite by default faces right, <see langword="false" /> if by default
    /// it faces left
    /// </summary>
    public FsmBool spriteFacesRight = false;

    /// <summary>The <see cref="FsmFloat" /> to save the direction into</summary>
    public FsmFloat? facingDirection;

    /// <summary><see langword="true" /> if the direction should be updated every frame</summary>
    public bool everyFrame = false;

    /// <summary>Raw <see langword="float" /> value of the scale</summary>
    private float xScale = 0f;

    /// <summary>Reset this to the default values</summary>
    public override void Reset()
    {
        gameObject = null;
        spriteFacesRight = false;
        facingDirection = null;
        everyFrame = false;

        xScale = 0f;
    }

    /// <summary>Call this when an area is entered</summary>
    public override void OnEnter()
    {
        GetFacing();

        if (!everyFrame)
        {
            Finish();
        }
    }

    /// <summary>Call this when an update happens</summary>
    public override void OnUpdate()
    {
        GetFacing();
    }

    /// <summary>Gets the facing direction of the <see cref="GameObject" /></summary>
    private void GetFacing()
    {
        GameObject obj = this.Fsm.GetOwnerDefaultTarget(gameObject);
        xScale = obj.transform.localScale.x;

        facingDirection?.Value = xScale < 0 ? -1f : 1f;
    }
}