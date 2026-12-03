using HutongGames.PlayMaker;

using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Smol_Randomizer.Patchers.FSM_Actions;

public class GetFacingDirection2D : FsmStateAction
{
    public FsmOwnerDefault? gameObject;

    public FsmBool spriteFacesRight = false;

    public FsmFloat? facingDirection;

    public bool everyFrame = false;

    private float xScale = 0f;

    public override void Reset()
    {
        gameObject = null;
        spriteFacesRight = false;
        facingDirection = null;
        everyFrame = false;

        xScale = 0f;
    }

    public override void OnEnter()
    {
        GetFacing();

        if (!everyFrame)
        {
            Finish();
        }
    }

    public override void OnUpdate()
    {
        GetFacing();
    }

    private void GetFacing()
    {
        GameObject obj = this.Fsm.GetOwnerDefaultTarget(gameObject);
        xScale = obj.transform.localScale.x;

        facingDirection?.Value = xScale < 0 ? -1f : 1f;
    }
}