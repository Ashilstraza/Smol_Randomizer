using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;

using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

internal partial class Hero_Size_Rando
{
    #region Sprint

    /// <summary>
    /// <see cref="FsmStateAction" /> to squish Hornet's hitbox to allow her to sprint through normal spots when large
    /// </summary>
    private static SetBoxCollider2DSizeVector sprintSquishBox;

    /// <summary>
    /// <see cref="FsmStateAction" /> to unsquish Hornet's hitbox after sprinting through normal spots when large
    /// </summary>
    private static SetBoxCollider2DSizeVector sprintUnsquishBox;

    /// <summary>Set of <see cref="FsmState" /> s to patch <see cref="FsmStateAction" /> s into</summary>
    private static readonly StatePatchSet sprintFSMPatchSet = new(
        "",
        [new StatePatch("",
            ["Dashed", "Start Sprint"],
            delegate (FsmState state, PatchParam param)
            {
                if(sprintSquishBox == null) return;

                FsmStateAction[] bassAckwards = [sprintSquishBox];
                state.Actions = bassAckwards.AddRangeToArray(state.Actions);
            },
            delegate (FsmState state, PatchParam param){
                if(sprintSquishBox == null) return;

                state.Actions = state.Actions.Except([sprintSquishBox]).ToArray();
            }),
        new StatePatch("",
            ["Idle", "Dash Stab Dir"],
            delegate(FsmState state, PatchParam param)
            {
                if(sprintUnsquishBox == null) return;

                FsmStateAction[] bassAckwards = [sprintUnsquishBox];
                state.Actions = bassAckwards.AddRangeToArray(state.Actions);
            },
            delegate(FsmState state, PatchParam param){
                if(sprintUnsquishBox == null) return;

                state.Actions = state.Actions.Except([sprintUnsquishBox]).ToArray();
            })
        ]);

    /// <summary>Patches the Sprint <see cref="PlayMakerFSM" /> to adjust Hornet's hitbox when dashing</summary>
    private void PatchSprintFSM()
    {
        sprintSquishBox = new SetBoxCollider2DSizeVector
        {
            gameObject1 = new FsmOwnerDefault
            {
                GameObject = HeroController.instance.gameObject
            },
        };

        SquishSize(false);

        sprintUnsquishBox = new SetBoxCollider2DSizeVector
        {
            gameObject1 = new FsmOwnerDefault
            {
                GameObject = HeroController.instance.gameObject
            },
            size = new Vector2(defaultColliderSize.x, defaultColliderSize.y),
            offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y)
        };

        sprintFSMPatchSet.ApplyPatches(HeroController.instance.sprintFSM, new(HeroController.instance.gameObject));
    }

    /// <summary>Removes the Sprint <see cref="PlayMakerFSM" /> patches that adjust Hornet's hitbox when dashing</summary>
    private void UnpatchSprintFSM()
    {
        if (sprintFSMPatchSet == null || HeroController.instance?.sprintFSM == null)
            return;

        sprintFSMPatchSet.RemovePatches(HeroController.instance.sprintFSM, new(HeroController.instance.gameObject));
    }

    /// <summary>Patch to listen for if we are air dashing and adjust Hornet's <see cref="BoxCollider2D" /> accordingly</summary>
    private static bool HeroController_HeroDash_Prefix()
    {
        if (Instance.HeroSizeRando)
            Instance.UpdateSprintFSMSizes();
        return true;
    }

    /// <summary>Sets the sprint squish size and offset</summary>
    /// <param name="dashingDown">If Hornet is dashing down</param>
    private void SquishSize(bool dashingDown)
    {
        if (sprintSquishBox == null)
            return;
        if (dashingDown)
        {
            sprintSquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
            sprintSquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
        }
        else
        {
            sprintSquishBox.size = new Vector2(defaultColliderSize.x * 3.1f, defaultColliderSize.y / 1.9f);
            sprintSquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y + -0.494529f);
        }
    }

    /// <summary>Updates the Sprint squish sizes when called</summary>
    private void UpdateSprintFSMSizes()
    {
        if (!PatchHeroFSMs) // Don't change the FSMs
        {
            ResetSprintFSMSizes();
            return;
        }

        if (sprintSquishBox is null || sprintUnsquishBox is null)
            PatchSprintFSM();

        HeroActions inputActions = InputHandler.Instance.inputActions;
        bool dashingDown = inputActions.Down.IsPressed
            && !HeroController.instance.cState.onGround
            && !inputActions.Left.IsPressed
            && !inputActions.Right.IsPressed;

        SquishSize(dashingDown);

        sprintUnsquishBox!.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        sprintUnsquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
    }

    /// <summary>Resets the Sprint squish sizes to default when called</summary>
    private void ResetSprintFSMSizes()
    {
        sprintSquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        sprintSquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
        sprintUnsquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        sprintUnsquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
    }

    /// <summary><see cref="FsmPatch" /> to replace <see cref="GetScale" /> with <see cref="GetFacingDirection2D" /></summary>
    private static readonly FsmPatch getScaleReplacement = new("",
        delegate (PlayMakerFSM fsm, PatchParam param)
        {
            var xScale = fsm.FsmVariables.FindFsmFloat("X Scale");
            var facingDirection = fsm.FsmVariables.FindFsmFloat("Facing Direction");

            for (int j = 0; j < fsm.FsmStates.Length; j++)
                for (int i = 0; i < fsm.FsmStates[j].Actions.Length; i++)
                    if (fsm.FsmStates[j].Actions[i] is GetScale getScale && getScale.xScale.Name is "X Scale" or "Facing Direction")
                    {
                        fsm.FsmStates[j].Actions[i] = new GetFacingDirection2D()
                        {
                            gameObject = new(),
                            facingDirection = getScale.xScale.Name is "X Scale" ? xScale : facingDirection
                        };
                    }
        },
        delegate (PlayMakerFSM fsm, PatchParam param)
        {
            var xScale = fsm.FsmVariables.FindFsmFloat("X Scale");
            var facingDirection = fsm.FsmVariables.FindFsmFloat("Facing Direction");

            for (int j = 0; j < fsm.FsmStates.Length; j++)
                for (int i = 0; i < fsm.FsmStates[j].Actions.Length; i++)
                    if (fsm.FsmStates[j].Actions[i] is GetFacingDirection2D getFacingDirection2D && getFacingDirection2D.facingDirection?.Name is "X Scale" or "Facing Direction")
                        fsm.FsmStates[j].Actions[i] = new GetScale()
                        {
                            gameObject = new(),
                            xScale = getFacingDirection2D.facingDirection?.Name is "X Scale" ? xScale : facingDirection,
                            yScale = new(),
                            zScale = new(),
                            vector = new()
                        };
        });

    /// <summary>
    /// Patches the sprint <see cref="PlayMakerFSM" /> to use <see cref="GetFacingDirection2D" /> instead of <see cref="GetScale" />
    /// </summary>
    private void PatchGetScaleFSM()
    {
        if (getScaleReplacement != null && HeroController.instance?.sprintFSM != null)
            getScaleReplacement.Patch(HeroController.instance.sprintFSM, new(HeroController.instance.gameObject));
    }

    /// <summary>
    /// Removes the patch to the sprint <see cref="PlayMakerFSM" /> that replaces <see cref="GetScale" /> with <see cref="GetFacingDirection2D" />
    /// </summary>
    private void UnpatchGetScaleFSM()
    {
        if (getScaleReplacement?.Unpatch != null && HeroController.instance?.sprintFSM != null)
            getScaleReplacement.Unpatch(HeroController.instance.sprintFSM, new(HeroController.instance.gameObject));
    }
    #endregion Sprint

    #region Harpoon

    /// <summary>Set of <see cref="StateActionPatch" /> es to adjust the harpoon for Hornets of non-standard sizes</summary>
    private static readonly StateActionPatchSet harpoonFSMPatch = new("",
        [new("",
            ["Air Needle R", "Air Needle L", "Kick Up?"],
            typeof(Translate),
            delegate(FsmStateAction action, PatchParam param)
            {
                Translate translate = (Translate)action;

                var savedObjects = param.SavedObjects;

                if (savedObjects.Count == 0)
                    savedObjects.Add(translate.y.Value);
                else
                {
                    float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                    if (oldValue != null){
                        translate.y.Value = Instance.heroScale.y * oldValue.Value;
                        return;
                    }
                }

                translate.y.Value *= Instance.heroScale.y;
            },
            delegate (FsmStateAction action, PatchParam param)
            {
                Translate translate = (Translate)action;

                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                if (oldValue == null) return;

                translate.y.Value = oldValue.Value;
            }),
        new("",
            ["Wall Needle R", "Wall Needle L", "Enemy Needle R", "Enemy Needle L"],
            typeof(SetPosition),
            delegate (FsmStateAction action, PatchParam param)
            {
                SetPosition setPos = (SetPosition)action;

                if(setPos.space == Space.World) return; // We need to target Self

                var savedObjects = param.SavedObjects;

                if (savedObjects.Count == 0)
                    savedObjects.Add(setPos.y.Value);
                else
                {
                    float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                    if (oldValue != null){
                        setPos.y.Value = Instance.heroScale.y * oldValue.Value;
                        return;
                    }
                }

                setPos.y.Value *= Instance.heroScale.y;
            },
            delegate (FsmStateAction action, PatchParam param)
            {
                SetPosition setPos = (SetPosition)action;

                if(setPos.space == Space.World) return; // We need to target Self

                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                if (oldValue == null) return;

                setPos.y.Value = oldValue.Value;
            }),
        new("",
            "Dash",
            typeof(FloatTestToBool),
            delegate (FsmStateAction action, PatchParam param)
            {
                FloatTestToBool test = (FloatTestToBool)action;

                var savedObjects = param.SavedObjects;

                if (savedObjects.Count == 0)
                    savedObjects.Add(test.float2.Value);

                test.float2.Value *= Instance.heroScale.y;
            },
            delegate (FsmStateAction action, PatchParam param)
            {
                FloatTestToBool test = (FloatTestToBool)action;

                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                if (oldValue == null) return;

                test.float2.Value = oldValue.Value;
            })
        ]);

    /// <summary>Patches the Harpoon <see cref="PlayMakerFSM" /></summary>
    private void PatchHarpoonFSM()
        => harpoonFSMPatch.ApplyPatches(HeroController.instance.harpoonDashFSM, new(HeroController.instance.gameObject));

    /// <summary>Unpatches the Harpoon <see cref="PlayMakerFSM" /></summary>
    private void UnpatchHarpoonFSM()
        => harpoonFSMPatch.RemovePatches(HeroController.instance.harpoonDashFSM, new(HeroController.instance.gameObject));
    #endregion Harpoon

    #region Float

    /// <summary>Patch for adjusting the wall bump distance when floating for non-standard sizes</summary>
    private static readonly FsmPatch floatFSMPatch = new("",
        delegate (PlayMakerFSM fsm, PatchParam param)
        {
            var wallBumpDistance = fsm.FsmVariables.FindFsmFloat("Wall Bump Distance");
            if (wallBumpDistance == null)
                return;

            var savedObjects = param.SavedObjects;
            var heroXScale = Instance.heroScale.x.Abs();

            if (savedObjects.Count == 0)
            {
                savedObjects.Add(wallBumpDistance.Value);
            }

            if (heroXScale < 1f)
                wallBumpDistance.Value *= (heroXScale / 1.5f + (1f / 3f));
            else if (heroXScale > 1f)
                wallBumpDistance.Value *= heroXScale;
        },
        delegate (PlayMakerFSM fsm, PatchParam param)
        {
            var wallBumpDistance = fsm.FsmVariables.FindFsmFloat("Wall Bump Distance");
            if (wallBumpDistance == null)
                return;

            float? oldValue = param.SavedObjects.ElementAtOrDefault(0) as float?;

            if (oldValue == null)
                return;

            wallBumpDistance.Value = oldValue.Value;
        },

        fsmName: "Umbrella Float");

    /// <summary>Patches the Float <see cref="PlayMakerFSM" /></summary>
    private void PatchFloatFSM()
        => floatFSMPatch.ApplyPatch(HeroController.instance.umbrellaFSM, new(HeroController.instance.gameObject));

    /// <summary>Unpatches the Float <see cref="PlayMakerFSM" /></summary>
    private void UnpatchFloatFSM()
        => floatFSMPatch.RemovePatch(HeroController.instance.umbrellaFSM, new(HeroController.instance.gameObject));

    #endregion Float

    #region Mantle

    /// <summary>
    /// <see cref="FsmStateAction" /> to squish Hornet's hitbox to allow her to clamber normal spots when large
    /// </summary>
    private static SetBoxCollider2DSizeVector clamberSquishBox;

    /// <summary><see cref="FsmStateAction" /> to unsquish Hornet's hitbox after clambering normal spots when large</summary>
    private static SetBoxCollider2DSizeVector clamberUnsquishBox;

    /// <summary>Set of <see cref="FsmState" /> s to patch <see cref="FsmStateAction" /> s into</summary>
    private static readonly StatePatchSet mantleFSMPatchSet = new(
        "Mantle",
        [new StatePatch("",
            "Vault",
            delegate (FsmState state, PatchParam param)
            {
                state.Actions = state.Actions.AddToArray(clamberSquishBox);
            },
            delegate (FsmState state, PatchParam param)
            {
                state.Actions = state.Actions.Except([clamberSquishBox]).ToArray();
            }),
        new StatePatch("",
            "Idle",
            delegate(FsmState state, PatchParam param)
            {
                state.Actions = state.Actions.AddToArray(clamberUnsquishBox);
            },
            delegate (FsmState state, PatchParam param)
            {
                state.Actions = state.Actions.Except([clamberUnsquishBox]).ToArray();
            })
        ]);

    /// <summary>Patches the Mantle <see cref="PlayMakerFSM" /> to shrink Hornet's hitbox when Clambering</summary>
    private void PatchMantleFSM()
    {
        clamberSquishBox = new SetBoxCollider2DSizeVector
        {
            gameObject1 = new FsmOwnerDefault
            {
                GameObject = HeroController.instance.gameObject
            },
            size = new Vector2(defaultColliderSize.x * 2, defaultColliderSize.y / 2),
            offset = Vector2.down
        };

        clamberUnsquishBox = new SetBoxCollider2DSizeVector
        {
            gameObject1 = new FsmOwnerDefault
            {
                GameObject = HeroController.instance.gameObject
            },
            size = new Vector2(defaultColliderSize.x, defaultColliderSize.y),
            offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y)
        };

        mantleFSMPatchSet.ApplyPatches(HeroController.instance.mantleFSM, new());
    }

    /// <summary>Removes the Mantle patches</summary>
    private void UnpatchMantleFSM()
        => mantleFSMPatchSet.RemovePatches(HeroController.instance.mantleFSM, new());

    /// <summary>Updates the Mantle squish sizes when called</summary>
    private void UpdateMantleFSMSizes()
    {
        if (!PatchHeroFSMs) // Don't change the FSMs
        {
            ResetMantleFSMSizes();
            return;
        }
        clamberSquishBox.size = new Vector2(defaultColliderSize.x * 2, defaultColliderSize.y / 2);
        clamberSquishBox.offset = Vector2.down;
        clamberUnsquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        clamberUnsquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
    }

    /// <summary>Resets the Mantle squish sizes to default when called</summary>
    private void ResetMantleFSMSizes()
    {
        clamberSquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        clamberSquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
        clamberUnsquishBox.size = new Vector2(defaultColliderSize.x, defaultColliderSize.y);
        clamberUnsquishBox.offset = new Vector2(defaultColliderOffset.x, defaultColliderOffset.y);
    }
    #endregion Mantle
}