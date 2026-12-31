using DebugDrawing;

using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;
using Smol_Randomizer.Patchers.ScenePatches;

using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Smol_Randomizer.Randomizers;

internal partial class Hero_Size_Rando
{
    /// <summary>
    /// List of various scene object patches that needs to be fixed in order to work properly with non-standard Hornets
    /// </summary>
    private static readonly List<ISceneObjectPatch> sceneObjectPatches = new()
    {
        new SceneObjectPatch("Bone_East_15", "bot1", delegate(GameObject gameObject, PatchParam param) // found after falling oob when trying to transition down =')
        {
            if(gameObject.transform.position.x == 94.5f)
                gameObject.transform.position = new(94f, -0.5f, 0);
            else
                CuteRandoCore.DebugLog("Bone East 15 bot1 changed, please check!", DebugLogOptions.Error);
        }),

        new SceneObjectPatch("Song_27", "Pipe_Vent_Hatch", delegate(GameObject gameObject, PatchParam param)
        {
            Transform detector = gameObject.transform.Find("Hero Detector Scene Enter");

            if (detector == null) return;

            detector.position = new Vector3(56.7085f, 18.4582f, 0f);
        }),

        new SceneObjectPatch("Bay_Pirate_Intro", "Cutscene Group", delegate(GameObject gameObject, PatchParam param)
        {
            Transform tiedHornet = gameObject.transform.Find("Hornet Tied Up");

            if(tiedHornet == null) return;

            tiedHornet.SetScale2D(Instance.heroScale);
        }),
    };

    /// <summary>
    /// Dictionary containing the patched actions and the field in them that was adjusted. This is used to update the
    /// values when Hornet's scale gets changed.
    /// </summary>
    private readonly Dictionary<FsmStateAction, object> patchedSceneActions = [];

    /// <summary>List containing the various <see cref="Scene" /> Fsm patches</summary>
    private static readonly List<ISceneFsmPatch> sceneFSMPatches = new()
    {
        new SceneStateActionPatch("Bonetown",
            "Churchkeeper Intro Scene",
            "Wait for Hero Grounded",
            typeof(FloatCompare),
            delegate(FsmStateAction action, PatchParam param)
            {
                FloatCompare fc = (FloatCompare)action;

                var savedObjects = param.SavedObjects;

                Instance.patchedSceneActions.Add(fc, fc.float2.Value);

                if(savedObjects.Count == 0)
                    savedObjects.Add(fc.float2.Value);

                fc.float2.Value = (Instance.heroCollider.bounds.size.y / 2) - (Instance.heroCollider.offset.y * Instance.heroScale.y) + 6.0824f; // 7.65 is default, 6.0 is floor
            },
            delegate(FsmStateAction action, PatchParam param)
            {
                FloatCompare fc = (FloatCompare)action;

                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                if(oldValue == null) return;

                fc.float2.Value = oldValue.Value;
            },
            fsmName: "Control"),
        new SceneStateActionPatch("Greymoor_01",
            "Floor Control Scene",
            "Flip",
            typeof(CheckYPosition),
            delegate(FsmStateAction action, PatchParam param)
            {
                CheckYPosition check = (CheckYPosition)action;

                var savedObjects = param.SavedObjects;

                Instance.patchedSceneActions.Add(check, check.compareTo.Value);

                if(savedObjects.Count == 0)
                    savedObjects.Add(check.compareTo.Value);

                check.compareTo.Value = (Instance.heroCollider.bounds.size.y / 2) - (Instance.heroCollider.offset.y * Instance.heroScale.y) + 4.1324f; // 5.7 is default, 4.0 is floor
            },
            delegate(FsmStateAction action, PatchParam param)
            {
                CheckYPosition check = (CheckYPosition)action;

                float? oldValue = param.SavedObjects.ElementAtOrDefault(0) as float?;

                if(oldValue == null) return;

                check.compareTo.Value = oldValue.Value;
            },
            fsmName: "Control"),
        new SceneStatePatch("Belltown_cutscene",
            "Cinematic Player",
            "Position Hero",
            delegate(FsmState state, PatchParam param)
            {
                FloatMultiply fm = new FloatMultiply()
                {
                    floatVariable = state.Fsm.Variables.FindFsmFloat("Hero Scale X"),
                    multiplyBy = Instance.heroScale.x
                };

                FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                int j = 0;

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is SetScale)
                        newArray[j++] = fm;
                    newArray[j++] = state.Actions[i];
                }

                state.Actions = newArray;
            },
            delegate(FsmState state, PatchParam param)
            {
                FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length-1];
                int j = 0;

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is not FloatMultiply)
                        newArray[j++] = state.Actions[i];
                }

                state.Actions = newArray;
            },
            fsmName: "Cutscene Control"),
        new SceneStatePatch("Belltown",
            "Webbed Hero",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                FsmStateAction[] bassAckwards = [FsmThingCreator.SetScale(FsmThingCreator.OwnerDefaultSpecifed(param.Obj), Instance.heroScale)];
                state.Actions = bassAckwards.AddRangeToArray(state.Actions);
            },
            fsmName:"Web Control"),
    };

    /// <summary>Updates the values within the patched scenes when Hornet's scale changes</summary>
    private static void UpdateScenePatches()
    {
        for (int i = Instance.patchedSceneActions.Count - 1; i >= 0; i--)
        {
            if (Instance.patchedSceneActions.Keys.ElementAt(i) == null)
            {
                Instance.patchedSceneActions.Remove(Instance.patchedSceneActions.Keys.ElementAt(i));
                continue;
            }

            if (Instance.patchedSceneActions.Keys.ElementAt(i) is FloatCompare fc)
            {
                fc.float2.Value = (float)Instance.patchedSceneActions.Values.ElementAt(i) * Instance.heroScale.y;
            }
            else if (Instance.patchedSceneActions.Keys.ElementAt(i) is CheckYPosition check)
            {
                check.compareTo.Value = (float)Instance.patchedSceneActions.Values.ElementAt(i) * Instance.heroScale.y;
            }
            else if (Instance.patchedSceneActions.Keys.ElementAt(i) is FloatMultiply fm)
            {
                fm.multiplyBy.Value = Instance.heroScale.x;
            }
        }
    }

    /// <summary>List containing objects that are being patched in order to update them when Hornet's scale changes</summary>
    private readonly List<FsmStateAction> patchedObjectActions = [];

    /// <summary>
    /// Dictionary containing FsmVariables and their original values that are being patched in order to update them when
    /// Hornet's scale changes
    /// </summary>
    private readonly Dictionary<NamedVariable, object> patchedObjectFsmVariables = [];

    /// <summary>List containing the benches in the current <see cref="Scene" /></summary>
    private readonly List<GameObject> sceneBenches = [];

    /// <summary>
    /// List containing the various <see cref="GameObject" /> Fsm patches that aren't <see cref="Scene" /> specific
    /// </summary>
    private static readonly List<IFsmPatch> objectFSMPatches = new()
    { // TODO: sinners road bench thingy underground when first risen
        new StatePatch(["RestBench", "RestBench_Boat"], // Groal bench has a platform that is on default layer but collider is at ok position
            "Start",
            delegate(FsmState state, PatchParam param)
            {
                var spawnedEffect = state.Fsm.Variables.FindFsmGameObject("Spawned Effect");
                SetScale scale = FsmThingCreator.SetScale(FsmThingCreator.OwnerDefaultSpecifed(spawnedEffect),Instance.heroScale);

                Instance.patchedObjectActions.Add(scale);

                FsmStateAction[] actions = state.Actions;
                FsmStateAction[] newActionArray = new FsmStateAction[actions.Length + 1];
                int j = 0;

                for(int i = 0; i < actions.Length; i++)
                {
                    newActionArray[j++] = actions[i];

                    if(actions[i] is SpawnObjectFromGlobalPool spawn && spawn.spawnPoint.Name is not "Self")
                        newActionArray[j++] = scale;
                }

                state.Actions = newActionArray;

                BoxCollider2D benchCol = param.Obj.GetComponent<BoxCollider2D>();

                Instance.sceneBenches.Add(benchCol.gameObject);

                var savedObjects = param.SavedObjects;

                if(savedObjects.Count == 0)
                    savedObjects.Add(benchCol.offset.y);

                BenchTriggerAdjust(benchCol);
            },
            delegate(FsmState state, PatchParam param)
            {
                FsmStateAction[] actions = [];

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is not SetScale)
                        actions = actions.AddToArray(state.Actions[i]);
                }

                state.Actions = actions;

                BoxCollider2D benchCol = param.Obj.GetComponent<BoxCollider2D>();

                float? oldValue = param.SavedObjects.ElementAtOrDefault(0) as float ?;

                if(oldValue == null) return;

                benchCol.offset = benchCol.offset with { y = oldValue.Value };
            },
            fsmName: "Eva Heal"),

        new FsmPatch(["RestBench", "RestBench_Boat"],
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var adjustVector = fsm.FsmVariables.FindFsmVector3("Adjust Vector");
                GameObject bench = param.Obj;

                if(adjustVector == null)
                {
                    CuteRandoCore.DebugLog($"RestBench has null adjustVector; Scene: {bench.scene.name}", DebugLogOptions.Warning);
                    return;
                }

                Instance.patchedObjectFsmVariables.Add(adjustVector, new Vector3(adjustVector.Value.x, adjustVector.Value.y, adjustVector.Value.z));

                var savedObjects = param.SavedObjects;
                if(savedObjects.Count == 0)
                    savedObjects.Add(adjustVector.Value.y);

                adjustVector.Value = adjustVector.Value with {y = ShiftPosToBase.ShiftN(adjustVector.Value.y, Instance.heroScale.y.Abs(), 0.005f) };
            },
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var adjustVector = fsm.FsmVariables.FindFsmVector3("Adjust Vector");

                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                if(oldValue == null) return;

                adjustVector.Value = adjustVector.Value with { y = oldValue.Value };
            },
            fsmName: "Bench Control"),

        new StatePatch("RestBench_Boat",
            "Do Position",
            delegate(FsmState state, PatchParam param)
            {
                FsmFloat yOffset = state.Fsm.Variables.FloatVariables.FirstOrDefault(var => var.Name is "Cute_YOffset");
                GameObject bench = param.Obj;

                if(yOffset == null)
                    yOffset = FsmThingCreator.NewFloat("Cute_YOffset", fsm: state.Fsm);

                var savedObjects = param.SavedObjects;
                int j = 0;
                FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length + 2];

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is EaseFloat ease)
                    {
                        if(savedObjects.Count == 0)
                            savedObjects.Add(ease.toValue.Value);

                        newArray[j++] = FsmThingCreator.SetFloatValue(yOffset, ease.toValue.Value);
                        newArray[j++] = new ShiftVar(FsmThingCreator.OwnerDefaultSpecifed(Instance.heroTransform.gameObject), magicNumber: -0.01f, targetVar: yOffset);
                        ease.toValue = yOffset;
                    }

                    newArray[j++] = state.Actions[i];
                }

                state.Actions = newArray;
            },
            delegate(FsmState state, PatchParam param)
            {
                var savedObjects = param.SavedObjects;
                int j = 0;
                FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length - 2];
                float? oldValue = (param.SavedObjects).ElementAtOrDefault(0) as float?;

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is ShiftVar)
                        continue;
                    else if(state.Actions[i] is SetFloatValue setFloat && setFloat.floatValue.Value == (oldValue == null ? 0.95f : oldValue.Value))
                        continue;
                    else if(state.Actions[i] is EaseFloat ease)
                    {
                        if(oldValue != null)
                            ease.toValue = oldValue.Value;
                        else
                            ease.toValue = 0.95f;
                    }

                    newArray[j++] = state.Actions[i];
                }

                state.Actions = newArray;
            },
            fsmName: "Custom Hero Positioning"),

        new StateActionPatch("door_arriveByBoat",
            ["Fade Up & Arrive", "Arrive"],
            typeof(SetPositionToObject2DV2),
            delegate(FsmStateAction action, PatchParam param)
            {
                SetPositionToObject2DV2 setPos = (SetPositionToObject2DV2)action;

                setPos.yOffset.Value = ShiftPosToBase.ShiftN(setPos.yOffset.Value, Instance.heroScale.y, -0.01f);
            },
            fsmName: "Arrive By Boat"),

        new StatePatchSet("Crest Get Shrine",
            [new("",
                "Jump Up",
                delegate(FsmState state, PatchParam param)
                {
                    Transform hornetBinding = param.Obj.transform.Find("Crest Get Hornet");

                    FsmVector3 hornetScale = new("Cute_Hornet_Scale");
                    FsmFloat stabX = new("Cute_StabX");
                    FsmFloat stabY = state.Fsm.Variables.FindFsmFloat("Stab Y");
                    FsmFloat stabZ = state.Fsm.Variables.FindFsmFloat("Stab Z");
                    FsmOwnerDefault hornetObj = FsmThingCreator.OwnerDefaultSpecifed(Instance.heroTransform.gameObject);
                    FsmOwnerDefault bindingObj = FsmThingCreator.OwnerDefaultSpecifed(hornetBinding.gameObject);

                    FsmStateAction[] bassAckwards = [
                        FsmThingCreator.FaceDirectionV2(hornetObj, hornetBinding.GetScaleX(), true), // Ensure Hornet is facing right
                        FsmThingCreator.GetScale(hornetObj, hornetScale, space: Space.Self),
                        FsmThingCreator.GetPosition2D(bindingObj, x: stabX),
                        new ShiftVar(hornetObj, magicNumber: 0.0029f, targetVar: stabX),
                        new ShiftVar(hornetObj, magicNumber: -0.0115f, targetVar: stabY),
                        FsmThingCreator.SetScale(bindingObj, hornetScale),
                        FsmThingCreator.AnimateXPositionTo(bindingObj, stabX, time: 0.5f, easeType: EaseFsmAction.EaseType.easeOutCirc)
                    ];

                    Transform hornetInterrupted = param.Obj.transform.Find("Hornet Interrupted");
                    if(hornetInterrupted != null)
                    {
                        FsmOwnerDefault interruptObj = FsmThingCreator.OwnerDefaultSpecifed(hornetInterrupted.gameObject);
                        bassAckwards = bassAckwards.AddRangeToArray([
                            FsmThingCreator.SetScale(interruptObj, hornetScale),
                            FsmThingCreator.SetPosition(interruptObj, x: stabX, y: stabY, z: stabZ),
                        ]);
                    }

                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                }),
            new("",
                "Fade Back",
                delegate(FsmState state, PatchParam param)
                {
                    Transform hornetBinding = param.Obj.transform.Find("Crest Get Hornet");
                    FsmOwnerDefault bindingObj = FsmThingCreator.OwnerDefaultSpecifed(hornetBinding.gameObject);
                    FsmOwnerDefault hornetObj = FsmThingCreator.OwnerDefaultSpecifed(Instance.heroTransform.gameObject);
                    FsmVector3 hornetScale = new("Cute_Hornet_Scale");

                    FsmStateAction[] bassAckwards = [
                        FsmThingCreator.GetScale(hornetObj, hornetScale, space: Space.Self),
                        FsmThingCreator.SetScale(bindingObj, hornetScale),
                    ];

                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                })
            ],
            fsmName: "Control"),

        new StatePatch(["Pirate_Cannon_Cart Variant", "Pirate_Cannon_Mounted"],
            "Fire",
            delegate(FsmState state, PatchParam param)
            {
                Transform dummyHornet = param.Obj.transform.Find("Hornet Dummy");

                FsmOwnerDefault dummyObj = FsmThingCreator.OwnerDefaultSpecifed(dummyHornet.gameObject);
                FsmOwnerDefault hornetObj = FsmThingCreator.OwnerDefaultSpecifed(Instance.heroTransform.gameObject);
                FsmVector3 hornetScale = new("Cute_Hornet_Scale");
                FsmFloat originalFacing = new("Cute_Hornet_Facing");

                FsmStateAction[] bassAckwards = [
                    new GetFacingDirection2D(hornetObj, originalFacing),
                    FsmThingCreator.FaceDirectionV2(hornetObj, dummyHornet.GetScaleX(), true),
                    FsmThingCreator.GetScale(hornetObj, hornetScale, space: Space.Self),
                    FsmThingCreator.SetScale(dummyObj, hornetScale),
                    FsmThingCreator.FaceDirectionV2(hornetObj, originalFacing, true),
                ];

                state.Actions = bassAckwards.AddRangeToArray(state.Actions);
            },
            fsmName: "cannon_control")
    };

    /// <summary>Adjusts the interact trigger on benches to try and match Hornet's height</summary>
    /// <param name="benchCol">The collider of the bench</param>
    private static void BenchTriggerAdjust(Collider2D benchCol)
    {
        Vector3 rayOrigin = new(benchCol.bounds.center.x, benchCol.bounds.max.y + 1f, benchCol.bounds.max.z);

        Helper.IsRayHittingNoTriggers(rayOrigin, Vector2.down, 10f, LAYERMASK, out var closestHit);
#if TESTING
        Primitives.Circle(rayOrigin, 0.06f, color: Color.cyan, duration: 10f); // Raycast origin
        Primitives.Arrow(rayOrigin, rayOrigin with { y = rayOrigin.y - 10f }, 0.5f, closestHit.collider != null ? Color.green : Color.red, duration: 3f); // Raycast
        if (closestHit.collider != null)
            Primitives.Circle(closestHit.collider.transform.position, 0.06f, color: Color.green, duration: 10f); // Raycast origin
#endif

        if (closestHit.collider != null)
            benchCol.offset = benchCol.offset with { y = Instance.heroCollider.bounds.extents.y - ((benchCol.bounds.max.y - closestHit.centroid.y) - benchCol.offset.y) };
    }

    /// <summary>Updates the various patched things to Hornet's new size</summary>
    private static void UpdateObjectFSMPatches()
    {
        for (int i = Instance.patchedObjectActions.Count - 1; i >= 0; i--)
        {
            if (Instance.patchedObjectActions.ElementAt(i) == null)
            {
                Instance.patchedObjectActions.Remove(Instance.patchedObjectActions.ElementAt(i));
                continue;
            }

            if (Instance.patchedObjectActions.ElementAt(i) is SetScale scale)
            {
                scale.vector = Instance.heroScale;
            }
        }

        for (int i = Instance.patchedObjectFsmVariables.Count - 1; i >= 0; i--)
        {
            if (Instance.patchedObjectFsmVariables.Keys.ElementAt(i) == null)
            {
                Instance.patchedObjectFsmVariables.Remove(Instance.patchedObjectFsmVariables.Keys.ElementAt(i));
                continue;
            }

            if (Instance.patchedObjectFsmVariables.Keys.ElementAt(i) is FsmVector3 v3)
            {
                var originalValue = (Vector3)Instance.patchedObjectFsmVariables.Values.ElementAt(i);
                v3.Value = originalValue with { y = ShiftPosToBase.ShiftN(originalValue.y, Instance.heroScale.y.Abs(), 0.005f) };
            }
            else if (Instance.patchedObjectFsmVariables.Keys.ElementAt(i) is FsmFloat f)
            {
                var originalValue = (float)Instance.patchedObjectFsmVariables.Values.ElementAt(i);
                f.Value = ShiftPosToBase.ShiftN(originalValue, Instance.heroScale.y.Abs(), 0.005f);
            }
        }

        for (int i = Instance.sceneBenches.Count - 1; i >= 0; i--)
        {
            if (Instance.sceneBenches.ElementAt(i) == null)
            {
                Instance.sceneBenches.Remove(Instance.sceneBenches.ElementAt(i));
                continue;
            }

            BoxCollider2D benchCol = Instance.sceneBenches[i].GetComponent<BoxCollider2D>();

            BenchTriggerAdjust(benchCol);
        }
    }

    /// <summary>Hook to add a method to the door close triggers on lifts</summary>
    /// <param name="___doorCloseTrigger">
    /// Private Variable: The <see cref="TriggerEnterEvent" /> to add our method to
    /// </param>
    private static void LiftControl_Awake_Postfix(TriggerEnterEvent ___doorCloseTrigger)
    {
        if ((bool)___doorCloseTrigger)
            ___doorCloseTrigger.OnTriggerEntered += delegate
            {
                OnDoorCloseTrigger(___doorCloseTrigger);
            };
    }

    /// <summary>Nudges Hornet's position into the door trigger area so that she doesn't miss the elevator</summary>
    /// <param name="doorCloseTrigger">The <see cref="TriggerEnterEvent" /> that was activated</param>
    private static void OnDoorCloseTrigger(TriggerEnterEvent doorCloseTrigger)
    {
        if (!Instance.HeroSizeRando)
            return;

        var position = Instance.heroTransform.position;
        var width = doorCloseTrigger.GetComponent<BoxCollider2D>().size.x / 3;
        var heroWidth = Instance.heroCollider.size.x / 3;
        Instance.heroTransform.position = position with
        {
            x = position.x > doorCloseTrigger.transform.position.x ? position.x - width - heroWidth : position.x + width + heroWidth
        };
    }

    /// <summary>Dictionary containing the default darkness levels and their <see cref="SetVector3XYZ" /> values</summary>
    private Dictionary<string, float[]> DefaultDarkness = [];

    /// <summary>Scales the darkness vignette size</summary>
    /// <param name="multiplier">The scale of Hornet</param>
    private void ScaleVignette(float multiplier)
    {
        if (vignette == null)
            return;

        float newScale = 1f / multiplier;

        foreach (var state in vignette.FsmStates)
        {
            SetVector3XYZ? idleScale = null;
            SetVector3XYZ? damageScale = null;
            AnimateScaleTo? lanternScale = null; // Saving for posterity, Hornet glows and has no lantern

            switch (state.Name)
            {
                case "Dark -1":
                case "Normal":
                case "Dark 1":
                case "Dark 2":
                case "Dark -1 2":
                case "Normal 2":
                case "Dark 1 2":
                case "Dark 2 2":
                case "Dark 1 Start":
                case "Dark 2 Start":
                case "Lantern Up":
                    foreach (var action in state.Actions)
                    {
                        if (action is SetVector3XYZ setV)
                        {
                            if (setV.vector3Variable.Name is "Idle Scale")
                                idleScale = setV;
                            else if (setV.vector3Variable.Name is "Damage Scale")
                                damageScale = setV;
                        }
                        else if (action is AnimateScaleTo scaleTo)
                        {
                            if (scaleTo.Target.GameObject.Name is "Lantern Glow")
                                lanternScale = scaleTo;
                        }
                    }

                    if (!DefaultDarkness.TryGetValue(state.Name, out var defaultValues))
                        DefaultDarkness.Add(state.Name, [   idleScale?.x.Value ?? 1f,
                                                            damageScale?.x.Value ?? 1f,
                                                            lanternScale?.ToLocalScale.Value.x ?? 1f]);

                    if (idleScale != null)
                        idleScale.x = idleScale.y = idleScale.z = ((defaultValues?[0] ?? idleScale.x.Value) * newScale);

                    if (damageScale != null)
                        damageScale.x = damageScale.y = damageScale.z = ((defaultValues?[1] ?? damageScale.x.Value) * newScale);

                    if (lanternScale != null)
                    {
                        float oldScale = defaultValues?[2] ?? lanternScale.ToLocalScale.Value.x;
                        lanternScale.ToLocalScale.Value = new(oldScale * newScale, oldScale * newScale, oldScale * newScale);
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Hooks the end of OnEnable for a <see cref="CollectableItemPickup" /> to try and increase the size of the Hero
    /// Detector range
    /// </summary>
    /// <param name="__instance">The <see cref="CollectableItemPickup" /></param>
    private static void CollectableItemPickup_OnEnable_Postfix(CollectableItemPickup __instance)
    {
        var detector = __instance.transform.Find("Hero Detector");

        if (detector == null)
            return;

        var collider = detector.gameObject.GetComponent<BoxCollider2D>();

        if (collider == null || collider.size.y == 3f)
            return;

        collider.size = collider.size with { y = 3f };
    }
}