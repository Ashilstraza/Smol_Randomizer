using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Fsm_Actions;
using Smol_Randomizer.Patchers.Object;
using Smol_Randomizer.Patchers.ScenePatches;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

using Translate = HutongGames.PlayMaker.Actions.Translate;

namespace Smol_Randomizer.Randomizers;

internal partial class Enemy_Size_Rando
{
    /// <summary>List containing various <see cref="PlayMakerFSM" /> patches.</summary>
    private static readonly List<IFsmPatch> enemyFSMPatches = new()
    {
#region Many Places

    #region Pilgrims

        new StatePatch([   // pilgrim_behaviour - Init
                                "Pilgrim 01 Judge Buddy",
                                "Pilgrim StaffWielder",
                                "Pilgrim 01 Song",
                                "Pilgrim 02 Song"],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "pilgrim_behaviour"),

        new StatePatch([   // Control - Init
                                "Pilgrim Hiker",
                                "Pilgrim BellThrower",
                                "Act3 Pilgrim BellThrower",
                                "Pilgrim Moss Spitter",
                                "Pilgrim Fisher Enemy",
                                "Pilgrim 03 Song",
                                "Pilgrim 04 Song",
                                "Song Pilgrim Maestro"],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatch([   // Attack - Init
                                "Pilgrim 05",
                                "Act3 Pilgrim 05",
                                "Pilgrim Stomper Song",
                                "Song Pilgrim 03",
                                "Song Pilgrim 02",
                                "Song Pilgrim 01 wake",
                                "Song Pilgrim 03 wake"],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Attack"),

        new StatePatchSet("Pilgrim 01",
            [new StatePatch("",    // Pilgrim 01 drops from celing in Wanderer Chapel
                "Drop Pause",
                ShiftToBaseDelegate.CreateDelegate(reverseY: true)),
            new StatePatch("",
                "Init",
                ShiftToBaseDelegate.CreateDelegate())
            ],
            fsmName: "pilgrim_behaviour"),

        new StatePatchSet("Pilgrim 02", // Pilgrim 02 exists
            [
            new StatePatch("",
                "Init",
                ShiftToBaseDelegate.CreateDelegate()),
            new StatePatch("",
                "Dormant",
                ShiftToBaseDelegate.CreateDelegate(overrideAdjusted: true)), // TODO: Check
            new StatePatch("", // Fix for squish and scale
                ["Roll Bounce","Attack Bounce"],
                delegate (FsmState state, PatchParam param)
                {
                    FsmFloat yScale = FsmThingCreator.FindOrNewFloat("Y Scale", value: param.Obj.transform.GetScaleY(), fsm: state.Fsm);
                    FsmFloat ySquash = FsmThingCreator.FindOrNewFloat("Y Squash", fsm: state.Fsm);

                    FsmStateAction[] newActionArray = new FsmStateAction[state.Actions.Length + 1];
                    int i = 0;

                    // Iterate over each action to modify or insert
                    foreach(var action in state.Actions)
                    {
                        if(action.GetType().Equals(typeof(GetScale)))
                        {
                            ((GetScale)action).yScale = yScale;

                            newActionArray[i++] = action;
                            newActionArray[i++] = FsmThingCreator.FloatOperator(yScale, 0.8f, FloatOperator.Operation.Multiply, ySquash);
                            continue;
                        }
                        if(action.GetType().Equals (typeof(SetScale)))
                        {
                            ((SetScale)action).y = ySquash;
                        }
                        newActionArray[i++] = action;
                    }

                    state.Actions = newActionArray;
                },
                fsmName: "Attack"),
                new StatePatch("", // Fix for squish and scale
                    ["Reset Scale", "Roll Rev", "Bounce Up"],
                    delegate (FsmState state, PatchParam param)
                    {
                        SetScale setScale = (SetScale)state.Actions.Where(action => action.GetType().Equals(typeof(SetScale))).First();
                        setScale.y = state.Fsm.Variables.FloatVariables.FirstOrDefault(var => var.Name is "Y Scale") ?? param.Obj.transform.GetAbsScaleX();
                    },
                    fsmName: "Attack"),
            ],
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim 03", // Pilgrin 03 is too short and clips under sometimes
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.01f),
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim 04", // Pilgrin 04 has no collider in Wanderer Chapel before ambush
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.1094f, 1.8125f)),
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim Fly", // TODO: Why Start Check over Init?
            "Start Check",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatch("Pilgrim Bellthrower Fly",
            "Wall Cling",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: 0.009856f),
            fsmName: "Control"),

        new StateActionPatch("Song Pilgrim 03",
            "Move Start",
            typeof(RandomFloat),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.x, "both"))),
            fsmName: "Attack"),

        new StatePatch("Song Pilgrim 01",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is "Hang_04_boss") // One in the HHG falls through the floor at minimum size
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f)(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
            },
            fsmName: "Attack"),

        new StatePatch("Pilgrim 03 Understore",
            ["Init", "Dormant"],
            delegate (FsmState state, PatchParam param)
            {
                if(param.SceneName is "Under_10")
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.012f, overrideAdjusted: state.Name is "Dormant" ? true : false)(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(overrideAdjusted: state.Name is "Dormant" ? true : false)(state, param);
            },
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim Staff Understore",
            ["Init", "Falling"],
            delegate (FsmState state, PatchParam param)
            {
                if(param.SceneName is "Under_10")
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.023f)(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
            },
            fsmName: "pilgrim_behaviour"),

        new StateActionPatch("Pilgrim Staff Understore",
            "Jump",
            typeof(RandomFloatEither),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RandomFloatEither, new(DelegateValueTarget.AxisDirections.x, "value1"))),
            fsmName:"Attack"),

    #endregion Pilgrims

        new StatePatch([   // Control - Init
                                // Bone Bottom & Marrow
                                "Bone Crawler",
                                "Bone Goomba",
                                "Bone Goomba Large",
                                // Hunter's March & Far Fields
                                "Bone Hunter",
                                "Bone Hunter Child",
                                "Bone Hunter Tiny",
                                // Docks
                                "Dock Guard Slasher", // Signis
                                "Dock Guard Thrower", // Gron
                                "Dock Charger",
                                // Greymoor
                                "Farmer Scissors",
                                "Crowman",
                                "Crowman Dagger",
                                "Crowman Dagger Juror",
                                // Sinner's Road
                                "Dustroach",
                                "Dustroach Caged",
                                // Blasted Steps & Sands of Karak
                                "Coral Spike Goomba",
                                // Slab
                                "Slab Prisoner Leaper New",
                                "Slab Fly Mid",
                                "Slab Prisoner Fly New",
                                "Slab Fly Large",
                                // Underworks Citadel
                                "Song Reed",
                                "Song Automaton Shield",
                                "Song Automaton 01",
                                "Song Automaton 02",
                                // Abyss
                                "Gloom Beast",
                                "Abyss Crawler Large",
                                // Verdania
                                "Grass Goomba",
                                "Cloverstag",
                                "Cloverstag White Boss",
                                // Many Places
                                "Mite Heavy",
                                "Rosary Thief",
                                "Understore Mite Giant"
                            ],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatch([   // Control - Init - Rotate 180
                                // Shellwood
                                "Shellwood Goomba Flyer",
                                // Many Places
                                "Citadel Bat",],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 180f),
            fsmName: "Control"),

        new StatePatch([   // Behaviour - Init
                                // Deep Docks
                                "Shield Dockworker",
                                "Dock Bomber",
                                // Greymoor
                                "Crow",
                                "Crowman Juror Tiny",
                                "Gnat Giant",
                                // Underworks
                                "Understore Small",
                                // Coral Tower
                                "Coral Goomba M", // Constrain set in Fsm to height after init
                                "Coral Goomba L", // Constrain set in Fsm to height after init
                                "Coral Goomba Large",
                                // Memoriam
                                "MossBone Crawler Fat",
                                ],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName:  "Behaviour"),

        new StatePatch([ // Control - Init - SkipRaycast
                                // Bilewater
                                "Swamp Goomba",
                                // Many Places
                                "Mite",
                                "Rhino",

                                ],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Control"),
        new StatePatch("Bone Thumper", // Thumper in Arborium is under DoNotDestroyOnLoad?!
            "Init",
            ShiftToBaseDelegate.CreateDelegate(overrideAdjusted: true),
            fsmName: "Control"),

        new StateActionPatch("Rhino",
            ["Charge Down", "Charge Up"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StatePatch("Blade Spider",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0145f, skipRaycast: true),
            fsmName: "Behaviour"),

        new StatePatch("Blade Spider Hang",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(reverseY: true, skipRaycast: true),
            fsmName: "Behaviour"),

        new StateActionPatch("Mite Heavy",
            "Set Bot",
            typeof(FloatAdd),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatAdd, new(DelegateValueTarget.AxisDirections.y))),
            fsmName: "Control"),
#endregion Many Places

#region Weavenests

         new StatePatch("Weaver Servitor",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0055f),
            fsmName: "Control"),

         new StatePatch("Weaver Servitor Large",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.022f),
            fsmName: "Control"),
#endregion Weavenests

#region Moss Grotto & Mosshome

        new StatePatch("MossBone Crawler",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Noise Reaction"),

        new StatePatch("Aspid Collector",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.004f, skipRaycast: true),
            fsmName: "Control"),

        new StatePatch("Pilgrim Moss Spitter",
            "Init",
            ShiftVarDelegate.CreateDelegate([new("Min Jump Distance", CallOnce: true)]),
            fsmName: "Control"),

        new StateActionPatch("Mossbone Mother",
            "Swoop",
            typeof(FloatOperator),
            delegate(FsmStateAction action, PatchParam param)
            {
                if(((FloatOperator)action).float1.Name is "Swoop X Speed")
                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float1")){
                        ScaleWithObject = false })(action, param);
            },
            fsmName: "Control"),
#endregion Moss Grotto & Mosshome

#region Bone Bottom & Marrow
        new StatePatch("Bone Beast",
            "Init",
            ShiftVarDelegate.CreateDelegate([  new("Ground Y", -0.03f, true),
                                new("Submerge Y", 0.16f, true)]),
            fsmName: "Control"),

        new FsmPatch("Bone Beast Corpse", // Does not have a HealthManager, patch it via fsm patcher
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                ConstrainPatchDelegate.CreateDelegate(new(){yMin = -0.03f, yMinShift = true }, ["Bone_05_boss"])(param.Obj, param);
            },
            fsmName: "Death"),

        new StatePatch("Skull King",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.025f, skipRaycast: true),
            fsmName: "Behaviour"),

#endregion Bone Bottom & Marrow

#region Wormways

        new StatePatch("Bone Worm", // Burrow height after drop
            "Position",
            ShiftVarDelegate.CreateDelegate([new("Ground Y")]),
            fsmName: "Control"),

        new StatePatch("Crypt Worm", // unburrow point
            ["Static Ready", "Ambush Ready"],
            ShiftToBaseDelegate.CreateDelegate(overrideAdjusted: true), // magic number was -0.004f
            fsmName: "Control"),

        new StatePatch("Roof Crab",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.039928f, reverseY: true),
            fsmName: "Control"),
#endregion Wormways

#region Deep Docks
        new StatePatch("Lace Boss1",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatch("Dock Flyer",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f, skipRaycast: true),
            fsmName: "Behaviour"),

        new StateActionPatchSet("Dock Charger",
            [new("",
                "Clamber Slam",
                typeof(Translate),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y)))),
            new("",
                ["Charge", "Charge Bonk", "Wall Bonk", "Skid"],
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rayCast = (RayCast2dV2)action;

                    rayCast.distance.Value *= param.Obj.transform.GetAbsScaleX();

                    if(rayCast.fromPosition.Value.y == 3f)
                        rayCast.fromPosition.Value = rayCast.fromPosition.Value with { y = rayCast.fromPosition.Value.y * param.Obj.transform.GetAbsScaleY() };
                }),
            new("",
                ["Charge", "Skid"],
                typeof(CheckTargetDirection),
                delegate(FsmStateAction action, PatchParam param)
                {
                    CheckTargetDirection tarDir = (CheckTargetDirection)action;

                    tarDir.selfOffsetY.Value *= param.Obj.transform.GetAbsScaleY();
                })
            ],
            fsmName: "Control"),

        new StatePatchSet("Dock Worker",
            [new("Dock Worker",
                "Init",
                ShiftToBaseDelegate.CreateDelegate(),
                fsmName: "Behaviour"),
            new("Dock Worker",
                "Start Dig",
                delegate(FsmState action, PatchParam param)
                {
                    GameObject enemy = param.Obj;
                    string enemyName = param.ObjName;

                    if ((enemyName is "Dock Worker (1)" && param.SceneName is "Bone_East_03") || // Several workers spawn too close to coals
                        (enemyName is "Dock Worker (5)" && param.SceneName is "Dock_02b") ||
                        (enemyName is "Dock Worker" && param.SceneName is "Dock_03"))
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, skipRaycast: true, magicNumber: -0.01f)(action, param);
                    else
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, skipRaycast: true, magicNumber: -0.02f)(action, param);
                },
                fsmName: "Behaviour"),
            new("Dock Worker", // Signis & Gronn fight intro
                "Idle",
                ShiftToBaseDelegate.CreateDelegate(),
                fsmName: "Control")]),

        new StatePatch("Tar Slug Huge", // Most have placement issues requiring a stack of ifs
            "Init",
            delegate(FsmState action, PatchParam param)
            {
                GameObject enemy = param.Obj;
                string enemyName = param.ObjName;
                float magic = 0f;

                if (param.SceneName is "Dock_11")
                {
                    if(enemyName is "Tar Slug Huge (2)")
                        magic = -0.025f;
                    else if(enemyName   is "Tar Slug Huge (5)"
                                        or "Tar Slug Huge (6)"
                                        or "Tar Slug Huge (7)")
                        magic = -0.02f;
                    else if(enemyName is "Tar Slug Huge (4)")
                        magic = -0.01f;
                }

                ShiftToBaseDelegate.CreateDelegate(magicNumber: magic, skipRaycast: true)(action, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Projectile", // Signis' Staff Throw
            "Launch",
            typeof(FloatMultiply),
            delegate(FsmStateAction action, PatchParam param)
            {
                GameObject projectile = param.Obj;

                if(param.SceneName is not "Dock_09") return;

                FloatMultiply mul = (FloatMultiply)action;
                float additionalDistance = 0f;
                float scale = projectile.transform.GetAbsScaleX();

                if(scale < 1)
                    additionalDistance = (1 - projectile.transform.GetAbsScaleX()) * 26;
                else if(scale > 1)
                    additionalDistance = (1 - projectile.transform.GetAbsScaleX()) * -5;

                mul.multiplyBy.Value = (mul.multiplyBy.Value * (1f / projectile.transform.GetAbsScaleX())) + (additionalDistance * (mul.multiplyBy.Value < 0 ? -1 : 1)) ;
            },
            fsmName: "Control"),

#endregion Deep Docks

#region Hunters March & Far Fields

        new StateActionPatch("Bone Hunter Buzzer",
            "Roost Start",
            typeof(FloatAdd),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatAdd, new(DelegateValueTarget.AxisDirections.x))),
            fsmName: "Control"),

        new StatePatch("Bone Hunter Fly",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f, skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatch(["Bone Hunter Fly", "Bone Hunter Fly Chief"],
            "Dthrust",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Control"),

        new StateActionPatch("Bone Hunter Fly Chief",
            "Charge",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            fsmName: "Control"),

        new StatePatch("Bone Hunter Fly Chief",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(3.7969f, 5.6406f), magicNumber: -0.0312f),
            fsmName: "Control"),

        new StatePatchSet("Hunter Queen Boss",
            [new("",
                "Init",
                ShiftVarDelegate.CreateDelegate([new("Land Y", -0.0233f, true)])),
            new("",
                "BG Dance",
                ShiftToBaseDelegate.CreateDelegate(atStart: false, backupSize: new(1.125f, 4.2813f))),
            ],
            fsmName: "Control"),

        new StateActionPatch("Bone Hunter Trapper",
            "Away",
            typeof(SetPosition),
            ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                MagicNumber = -0.0248f
            }),
            fsmName: "Control"),
#endregion Hunters March & Far Fields

#region Greymoor & Wisp Thicket
        new StateActionPatchSet("Farmer Scissors", // Fixes distance check
            [new("",
                ["Do Step", "Evade", "Snap 1", "Snap 2", "Snap 3", "Rapid Dash"],
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")))),
            new("",
                "Cut Through U",
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rc2dv2 = (RayCast2dV2)action;
                    GameObject enemy = param.Obj;
                    float height = enemy.GetComponent<BoxCollider2D>()?.size.y ?? 2.5837f;

                    float newDistance = (rc2dv2.distance.Value - height) + height * enemy.transform.GetAbsScaleY();
                    rc2dv2.distance.Value = newDistance;
                }),
            new("",
                "Check Up",
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rc2dv2 = (RayCast2dV2)action;

                    if (rc2dv2.distance.Value == 1f) return;

                    BoxCollider2D collider = param.Obj.GetComponent<BoxCollider2D>();

                    float height = collider?.size.y ?? 2.5837f;
                    float offset = collider?.offset.y ?? -0.7453f;
                    float scale = param.Obj.transform.GetAbsScaleY();

                    rc2dv2.fromPosition.Value = rc2dv2.fromPosition.Value with { y = height + offset - ((height + offset) * scale) };
                },
                fsmName: "Cut Check"),
             new("",
                "Check Down",
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rc2dv2 = (RayCast2dV2)action;
                    BoxCollider2D collider = param.Obj.GetComponent<BoxCollider2D>();

                    float height = collider?.size.y ?? 2.5837f;
                    float offset = collider?.offset.y ?? -0.7453f;
                    float scale = param.Obj.transform.GetAbsScaleY();

                    rc2dv2.fromPosition.Value = rc2dv2.fromPosition.Value with { y = height + offset - ((height + offset) * scale) };
                },
                fsmName: "Cut Check"),
            ],
            fsmName: "Control"),

        new StateActionPatch("Farmer Catcher",
            ["Slash Evade?", "Alert", "Evade?", "Slash Lunge?"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Control"),

        new StatePatch("Farmer Catcher",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is not "Greymoor_04")
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0186f, skipRaycast: true)(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Farmer Centipede",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is not "Greymoor_04")
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.6406f, 4.4375f), magicNumber: -0.0332f, skipRaycast: true)(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Farmer Centipede", // Fixes distance check
            "Idle Chase",
            typeof(DistanceWalk),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceWalk, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            fsmName: "Control"),

        new StatePatch("FlyAway Crow",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject crow = param.Obj;

                string name = param.CulledName;

                Instance.RandomizeSize(false, crow.transform);
                AdjustChildren(crow, name);

                ShiftToBaseDelegate.CreateDelegate(backupSize: new(0.99f, 1.3624f), magicNumber: -0.01f)(state, param);
            },
            fsmName: "Control"),

        new FsmPatch(["Crowman Juror Crowd Idle", "Crowman Juror Crowd Rest"],
            delegate (PlayMakerFSM fsm, PatchParam param)
            {
                Instance.RandomizeSize(false, param.Obj.transform);
            },
            fsmName: "Control"),

        new StateActionPatch(["Crowman", "Crowman Juror"], // Fixes scale issues TODO: Juror issues with ground idle and drop looping
            "Start Rest",
            typeof(RandomFloatEither),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RandomFloatEither, new(DelegateValueTarget.AxisDirections.x, "both"))),
            fsmName: "Control"),

        new StatePatch("Crowman Juror",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.2188f, 2.7656f)),
            fsmName: "Control"),

        new StateActionPatch(["Crow", "Crowman Juror Tiny"], // Fix Swoop
            "Swoop Down",
            typeof(FloatOperator),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float1")){
                ScaleWithObject = false }),
            fsmName: "Behaviour"),

        new StateActionPatchSet("Vampire Gnat",
            [new("",
                "Active",
                typeof(FloatOperator),
                delegate(FsmStateAction action, PatchParam param)
                {
                    FloatOperator fo = (FloatOperator)action;

                    if(fo.operation != FloatOperator.Operation.Subtract) return;

                    GameObject enemy = param.Obj;

                    if(enemy.transform.GetAbsScaleY() > 1) return;

                    fo.float2.Value += enemy.GetComponent<BoxCollider2D>().size.y * enemy.transform.GetAbsScaleY();
                },
                fsmName:"Y Control"),
            new("",
                "Charge",
                typeof(FloatMultiply),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatMultiply, new(DelegateValueTarget.AxisDirections.x)))),
            new("",
                "Slash Dive",
                typeof(FloatOperator),
                delegate(FsmStateAction action, PatchParam param)
                {
                    FloatOperator fo = (FloatOperator)action;

                    if (fo.float2.Value !=2 )return;

                    GameObject enemy = param.Obj;

                    if(enemy.transform.GetAbsScaleY() > 1) return;

                    fo.float2.Value += (1-enemy.transform.GetAbsScaleY()) * enemy.GetComponent<BoxCollider2D>().size.y;
                })
            ],
            fsmName: "Control"),

        new StatePatchSet("Mapper Spar NPC",
            [new("",
                "Init",
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.026f)),
            new("",
                "Init",
                ShiftVarDelegate.CreateDelegate([  new("Tele Marker", MagicNumber: -0.026f, ShiftValues: [false, true, false]),
                                    new("Charge Y", MagicNumber: -0.018f)]))
            ],
            fsmName: "Attack Enemies"),

        new StateActionPatchSet("Mapper Spar NPC",
            [new("",
                "Stun Fall",
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")){
                    ScaleWithObject = false
                })),
            new("",
                ["Stun Start", "Stun Fall", "Stun Land"],
                typeof(Translate),
                delegate(FsmStateAction action, PatchParam param)
                {
                    Translate translate = (Translate)action;
                    GameObject shakra = param.Obj;
                    bool reverse = translate.y.Value < 0;

                    translate.y.Value = ShiftPosToBase.ShiftN(translate.y.Value, shakra.transform.GetAbsScaleY(), magicNumber: -0.0133f, reverse: reverse);
                })
            ],
            fsmName: "Attack Enemies"),

        new StatePatch("Farmer Wisp",
            "State",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StateActionPatch("Farmer Wisp",
            "Tele Pos",
            typeof(Vector2AddXY),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Vector2AddXY, new(DelegateValueTarget.AxisDirections.y))),
            fsmName: "Control"),

#endregion Greymoor & Wisp Thicket

#region Bellways

        new StateActionPatch("Bell Goomba",
            ["Set To Ground","Set To Wall L", "Set To Wall R", "Set To Roof"],
            typeof(Translate),
            delegate(FsmStateAction action, PatchParam param)
            {
                GameObject gameObject = param.Obj;
                float halfSize = gameObject.GetComponent<BoxCollider2D>().size.y * gameObject.transform.GetAbsScaleY();
                Translate translate = (Translate)action;

                if(translate.x.Value > 0)
                    translate.x.Value = halfSize;
                else if(translate.x.Value < 0)
                    translate.x.Value = halfSize * -1;
                else if(translate.y.Value > 0)
                    translate.y.Value = halfSize;
                else if(translate.y.Value < 0)
                    translate.y.Value= halfSize * -1;
                else
                    CuteRandoCore.DebugLog("Bell Goomba Translate Patch failed. Translate x and y are both zero?", DebugLogOptions.Error);
            },
            fsmName: "Control"),

        new StateActionPatch("Bell Goomba", // Fixes them getting stuck and vibrating?
            "Surface Dig",
            typeof(CheckXPosition),
            delegate(FsmStateAction action, PatchParam param)
            {
                ((CheckXPosition)action).everyFrame = false;
            },
            fsmName: "Control"),

        new StatePatch("Spinner Boss",
            "Dormant",
            ShiftVarDelegate.CreateDelegate([new("Ground Y", -0.04f, true)]),
            fsmName: "Control"),

        new StateActionPatchSet("Spinner Boss",
            [new("",
                ["Close Pos Low", "Set Scream", "Set Strum Shot", "Set Chase Slam"],
                typeof(RandomFloat),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.y, "both")){
                    MagicNumber = -0.04f})),
            new("",
                ["DashSlash Aim L", "DashSlash Aim R"],
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.04f})),
            new("",
                "Set Scuttle",
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.04f}))
            ],
            fsmName: "Control"),

        new StatePatch("Centipede Control",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                Transform bossScene = param.Obj.transform.parent;
                GameObject head = bossScene.Find("Giant Centipede Head").gameObject;

                GameObject[] bodyParts =
                [bossScene.Find("Giant Centipede Butt").gameObject,
                bossScene.Find("Giant Centipede Roar Head").gameObject,
                bossScene.Find("Coil Charge Ground").gameObject,
                bossScene.Find("Coil Charge Roof").gameObject];

                Vector2 scale = head.transform.GetAbsScale();

                foreach(var part in bodyParts)
                {
                    part.transform.localScale *= scale;
                    AdjustChildren(part, part.name);
                    FixDeathScales(part);
                    if(part.name.StartsWith("Coil Charge"))
                    {
                        part.transform.SetPositionY(ShiftPosToBase.ShiftN(part.transform.GetPositionY(), scale.y, 0.0618f, Mathf.Cos(part.transform.rotation.eulerAngles.z * Mathf.Deg2Rad)));
                        foreach(var coil in part.transform.Find("Coils"))
                        {
                        }
                        part.transform.Find("Drop Bells").localScale *= Vector2.one / scale;
                    }
                    else if(part.name is "Giant Centipede Roar Head")
                    {
                        part.transform.SetPositionY(ShiftPosToBase.ShiftN(part.transform.GetPositionY(), scale.y, -0.0475f));
                    }
                }
            },
            fsmName: "Control"),

        new StatePatch("Giant Centipede Head",
            "Init",
            ShiftVarDelegate.CreateDelegate([  new("Ground Y", -0.0439f),
                                new("Roof Y", 0.0459f)]),
            fsmName: "Control"),

        new StatePatch("Giant Centipede Butt",
            "Init",
            ShiftVarDelegate.CreateDelegate([  new("Ground Y", -0.0329f),
                                new("Roof Y", 0.0344f)]),
            fsmName: "Control"),

#endregion Bellways

#region Shellwood

        new StatePatch("Shellwood Goomba Flyer",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 180f),
            fsmName: "Control"),

        new StatePatch("Shellwood Goomba",
            "Init",
            delegate(FsmState action, PatchParam param)
            {
                GameObject enemy = param.Obj;
                if (param.SceneName is "Shellwood_01" && param.ObjName is "Shellwood Goomba (2)")
                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 180f)(action, param);
                else
                    ShiftToBaseDelegate.CreateDelegate()(action, param);
            },
            fsmName: "Control"),

        new StatePatchSet("Shellwood Gnat",
            [new("",
                "Start Fling Out",
                delegate(FsmState state, PatchParam param)
                {
                    state.Actions = state.Actions.AddToArray(FsmThingCreator.SetIsKinematic2d(new(), true));
                }),
            new("",
                "Fling Out End",
                delegate(FsmState state, PatchParam param)
                {
                    state.Actions = state.Actions.AddToArray(FsmThingCreator.SetIsKinematic2d(new(), false));
                })
            ],
            fsmName: "Control"),

        new StatePatchSet("Bloom Puncher",
            [new("",
                "Init",
                delegate(FsmState action, PatchParam param)
                {
                    GameObject enemy = param.Obj;
                    if (param.SceneName is "Shellwood_10" && param.ObjName is "Bloom Puncher")
                        enemy.transform.position = new(
                            enemy.transform.position.x + 0.5f,
                            enemy.transform.position.y + (0.2f * (enemy.transform.GetAbsScaleY())));

                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f, skipRaycast: true)(action, param);
                }),
            new("",
                "Spawn Head",
                delegate(FsmState state, PatchParam param)
                {
                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length + 1];
                    int j = 0;

                    for(int i = 0;  i < state.Actions.Length; i++){
                        if(state.Actions[i] is FlingObject){
                            newArray[j++] = state.Actions[i];
                            newArray[j++] = FsmThingCreator.SetScale(FsmThingCreator.OwnerDefaultSpecifed(state.Fsm.Variables.FindFsmGameObject("Death Head")),param.Obj.transform.localScale);
                        }
                        else
                            newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                })
            ],
            fsmName: "Control"),

        new StatePatch("Stick Insect Charger", // Shellwood_20 stick insect doesn't start with a collider
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.2031f, 4.4688f)),
            fsmName: "Behaviour Base"),

        new StatePatch("Stick Insect Flyer",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f, magicNumber: -0.005f),
            fsmName: "Control"),

        new StatePatch("Stick Insect",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Behaviour Base"),

        new StatePatch("Splinter Queen",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                ShiftToBaseDelegate.CreateDelegate(magicNumber: 0.01f)(state, param);
                ShiftVarDelegate.CreateDelegate([new("Ground Y", 0.0055f, true)])(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Seth",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.008024f, skipRaycast: true)(state, param);
                ShiftVarDelegate.CreateDelegate([new("Ground Y", -0.02331f, true)])(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Seth",
            "Roar Antic",
            typeof(SetPosition),
            ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.008024f}),
            fsmName: "Control"),

        new FsmPatch("Flower Queen Boss",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var xMax = fsm.FsmVariables.FindFsmFloat("X Max");
                var xMin = fsm.FsmVariables.FindFsmFloat("X Min");
                GameObject nyleth = param.Obj;

                xMax.Value = ShiftPosToBase.ShiftN(xMax.Value, nyleth.transform.GetAbsScaleY(), 0.021f);
                xMin.Value = ShiftPosToBase.ShiftN(xMin.Value, nyleth.transform.GetAbsScaleY(), -0.017f);

                nyleth.transform.SetPositionX(xMin.Value);

                Transform intro = nyleth.transform.parent.Find("Intro Flower Queen");

                intro.SetScale2D(nyleth.transform.localScale);
                intro.SetPositionY(ShiftPosToBase.ShiftN(intro.GetPositionY(), intro.transform.GetAbsScaleY(), -0.0052f));
            },
            fsmName: "Control"),

#endregion Shellwood

#region Blasted Steps
        new StatePatch("Coral Judge", // Has a delay at the start of Init that causes issues, so we have to target something other than Init
            "Check Scale",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatch("Last Judge",
            "Init",
            ShiftVarDelegate.CreateDelegate([new("Ground Y", -0.042f, true)]),
            fsmName: "Control"),

        new StateActionPatchSet("Corpse Last Judge", // TODO death animation issues? Needs more research
            [new("",
                "Fall",
                typeof(CheckYPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.CheckYPosition, new(DelegateValueTarget.AxisDirections.y, "compareTo")){
                    MagicNumber = -0.042f})),
            new("",
                "Land",
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f}))
            ],
            fsmName: "Control"),

        new StateActionPatch("Garmond Black Threaded Fighter",
            "Fire Globs",
            typeof(SpawnObjectFromGlobalPool),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.SpawnObjectFromGlobalPool, new(DelegateValueTarget.AxisDirections.y, "position")){
                OnlyShort = true }),
            fsmName: "Control"),

#endregion Blasted Steps

#region Conch Driller Bosses

        new StatePatch(["Driller A", "Driller B", "Coral Conch Driller Giant Solo"],
                "Init",
                delegate(FsmState state, PatchParam param)
                {
                    GameObject enemy = param.Obj;
                    bool coral_11;

                    if(param.SceneName is "Coral_11")
                        coral_11 = true;
                    else if(enemy.name is "Coral Conch Driller Giant Solo" && param.SceneName is "Coral_27")
                        coral_11 = false;
                    else if(enemy.name is "Driller A" && param.SceneName is "Coral_27")
                    {
                        ShiftVarDelegate.CreateDelegate([new("Charge Y", 0.016f, true)])(state, param);
                        return;
                    }
                    else
                        return;

                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.042f, skipRaycast: true)(state, param);
                    ShiftVarDelegate.CreateDelegate([new("Drill Floor Y", coral_11 ? -0.0413f : -0.0416f, true),
                                    new("Drill Roof Y", coral_11 ? 0.0453f : 0.058f, true),
                                    new("Drill Wall L", coral_11 ? -0.0413f : -0.0329f, true),
                                    new("Drill Wall R", coral_11 ? 0.042f : 0.0365f, true)
                                    ])(state, param);
                },
            fsmName: "Control"),

        new StateActionPatchSet(["Driller A", "Driller B", "Coral Conch Driller Giant Solo", "Driller C"],
            [new("", // Confly 1 & 2
                ["Pos U", "Pos D", "Pos L", "Pos R"],
                typeof(Translate),
                delegate(FsmStateAction action, PatchParam param)
                {
                    GameObject enemy = param.Obj;

                    if(param.SceneName is not "Coral_11" && !(enemy.name is "Coral Conch Driller Giant Solo" && param.SceneName is "Coral_27")) return;

                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.x
                        | DelegateValueTarget.AxisDirections.y)))(action, param);
                }),
            new("", // Confly 1 & 2
                ["Emerge 1 D", "Emerge 1 L", "Emerge 1 R", "Emerge 1 U"],
                typeof(AnimatePositionBy),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy){
                    OnlyTall = true})),
            new("", // Vanilla bugfix for wrong velocity direction, Conchfly 1
                "Emerge 2 D",
                typeof(SetVelocity2d),
                delegate(FsmStateAction action, PatchParam param)
                {
                    SetVelocity2d setVeocity = (SetVelocity2d)action;
                    GameObject enemy = param.Obj;

                    if(param.SceneName is not "Coral_11") return;

                    if(setVeocity.y.Value > 0)
                        setVeocity.y.Value *= -1;
                }),
            new("",
                "Intro R 2", // Conchfly 1
                typeof(AnimatePositionTo),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.AnimatePositionTo, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    Scenes =  ["Coral_11"],
                    MagicNumber = -0.042f})),
            new("",
                "Intro G 2", // Conchfly 1
                typeof(AnimatePositionTo),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.AnimatePositionTo, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    Scenes = ["Coral_11"],
                    MagicNumber = 0.042f})),
            new("",
                ["Intro L", "Intro R"], // Conchfly 2
                typeof(AnimatePositionBy),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f})),
            new("", // Conchfly 2 Adds
                "Set Underground",
                typeof(SetPosition2d),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = 0.042f,
                    OnlyTall = true})),
            new("",
                "M Charge Pos",
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f,
                    OnlyTall = true}))
            ],
            fsmName: "Control"),

        new StatePatch("Coral Conch Driller Roar",
            "Init",
            ShiftVarDelegate.CreateDelegate([new("Top Y", -0.0216f, true), new("Bot Y", 0.0216f, true)]),
            fsmName: "Control"),

        new StateActionPatch("Coral Conch Driller Roar",
            ["Shoot U", "Shoot D"],
            typeof(RayCast2dV2),
            delegate (FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 ray = (RayCast2dV2)action;
                    GameObject enemy = param.Obj;

                    ray.distance.Value *= enemy.transform.GetAbsScaleY() * 2;
                },
            fsmName: "Control"),

        new FsmPatch("Coral Conch Driller BG Intro",
            delegate (PlayMakerFSM fsm, PatchParam param)
            {
                Instance.RandomizeSize(false, param.Obj.transform);
            },
            fsmName: "Control"),

#endregion Conch Driller Bosses

#region Sands of Karak & Coral Tower
        new StatePatch("Coral Conch Driller",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatchSet("Coral Conch Driller",
            [new("",
                ["Aim D", "Antic1 D"],
                typeof(ChaseObjectVertical),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.ChaseObjectVertical, new(DelegateValueTarget.AxisDirections.y, "offset")))),
            new("",
                ["Aim F", "Antic1 L", "Antic2 R"],
                typeof(DistanceFly),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceFly, new(DelegateValueTarget.AxisDirections.y, "distance")))),
            new("",
                ["Drill In D", "Drill In L", "Drill In R"],
                typeof(AnimatePositionBy),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy))),
            new("",
                ["Emerge 1 D", "Emerge 1 L", "Emerge 1 R"],
                typeof(AnimatePositionBy),
                 ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy){
                    OnlyTall = true })),
            new("",
                ["Under D", "Under L", "Under R"],
                typeof(Translate),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.x | DelegateValueTarget.AxisDirections.y)))),
            new("",
                ["Under Aim D", "Under Aim L", "Under Aim R", "Shoot L", "Shoot R", "Shoot D"],
                typeof(RayCast2dV2),
                delegate (FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 ray = (RayCast2dV2)action;
                    GameObject enemy = param.Obj;

                    ray.distance.Value *= enemy.transform.GetAbsScaleY() * 2;
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Coral Brawler",
            [new("",
                ["Stomp Spire", "Wall Spire"],
                typeof(GetScale),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ((GetScale)action).yScale = FsmThingCreator.FindOrNewFloat("Y Scale", fsm: action.Fsm);;
                }),
            new("",
                ["Stomp Spire", "Wall Spire"],
                typeof(SetScale),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ((SetScale)action).y = FsmThingCreator.FindOrNewFloat("Y Scale", fsm: action.Fsm);;
                })
            ],
            fsmName: "Control"),

        new FsmPatch(["Stomp Spire L", "Stomp Spire R"],
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                GameObject obj = param.Obj;
                Transform parent = obj.transform.parent;
                BoxCollider2D parentCol = parent.gameObject.GetComponent<BoxCollider2D>();

                if(parentCol == null) return;

                float f = (obj.transform.localPosition.x.Abs() - parentCol.size.x) * obj.transform.GetAbsLossyScaleX();

                if(param.CulledName is "Stomp Spire L")
                    obj.transform.SetLocalPositionX(-parentCol.bounds.size.x - f);
                else
                    obj.transform.SetLocalPositionX(parentCol.bounds.size.x + f);
            },
            fsmName: "Control"),

        new StateActionPatch("Coral Bubble Brute",
            "Stomp Land",
            typeof(FlingObjectsFromGlobalPool),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FlingObjectsFromGlobalPool, new(DelegateValueTarget.AxisDirections.y, "position"))),
            fsmName: "Control"),

        new FsmPatch("Coral Swimmer Small",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                GameObject enemy = param.Obj;
                if(param.CulledName is not "Jellyfish")
                    return;
                if(enemy.transform.localScale.y != enemy.transform.lossyScale.y)
                {
                    var multiplier = enemy.transform.localScale.DivideElements(enemy.transform.lossyScale);
                    enemy.transform.localScale = enemy.transform.localScale.MultiplyElements(multiplier);
                }
            },
            fsmName: "Control"),

        new FsmPatch("Coral Hunter", // Unused in tower
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                GameObject patchTarget = param.Obj;
                var groundTele = patchTarget.transform.Find("Hunter Tele Ranges/Ground Tele Y");

                groundTele.transform.SetPositionY(ShiftPosToBase.ShiftN(groundTele.transform.GetPositionY(), patchTarget.transform.GetAbsScaleY(), -0.01425f));
            },
            fsmName: "Control"),

        new StatePatch("Coral Hunter",
            "Configure Tele",
            ShiftVarDelegate.CreateDelegate([new("Tele Ground Y", -0.0189f, true)]),
            fsmName: "Control"),

        new StatePatch("Coral Warrior Grey",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.42f, 3.839f), magicNumber: -0.0245f, skipRaycast: true),
            fsmName: "Control"),

#endregion Sands of Karak & Coral Tower

#region Sinner's Road & Mist
        new StatePatch("Dustroach FG",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject dustroach = param.Obj;

                string name = param.CulledName;

                Instance.RandomizeSize(false, dustroach.transform);
                AdjustChildren(dustroach, name);

                ShiftToBaseDelegate.CreateDelegate(backupSize: new(2.6999f, 1.2145f), magicNumber: -0.01f)(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Dustroach",
            "ScrabbleJump Air",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StateActionPatch("Roachfeeder Tall",
            "Watch",
            typeof(DistanceFly),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceFly, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            fsmName:"Control"),

        new StatePatch("Roachkeeper Chef Tiny",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject enemy = param.Obj;

                if(enemy.transform.GetAbsScaleY() >= 1f)
                    return;

                if(enemy.transform.GetAbsScaleY() < 0.8f && !enemy.name.Contains('2'))
                {
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0151f, skipRaycast: true)(state, param);
                    if(enemy.name.Contains('1'))
                        enemy.transform.SetPositionY(enemy.transform.GetPositionY()+1.34f);
                    else
                        enemy.transform.SetPositionY(enemy.transform.GetPositionY()+1.2547f);
                }
                else if(enemy.name.Contains('2'))
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0151f)(state, param);
            },
            fsmName: "Control"),

        new StatePatchSet("Roachkeeper Chef",
            [new("",
                "Slam In",
                delegate(FsmState state, PatchParam param)
                {
                    if(param.Obj.transform.GetAbsScaleX() <= 1f) return;

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;

                    for(int i = 0; i < state.Actions.Length; i++){
                        if(state.Actions[i] is FaceObjectV2)
                            newArray[j++] = FsmThingCreator.SetScale(new(), x: 1f/param.Obj.transform.GetScaleX());

                        newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                }),
            new("",
                "Spawn Blobs 2",
                delegate(FsmState state, PatchParam param)
                {
                    if(param.Obj.transform.GetAbsScaleX() <= 1f) return;

                    FsmStateAction[] bassAckwards = [
                        FsmThingCreator.SetScale(new(), x: param.Obj.transform.GetScaleX())
                        ];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Phantom",
            [new("",
                "G Throw",
                typeof(FloatCompare),
                delegate(FsmStateAction action, PatchParam param)
                {
                    FloatCompare fc = (FloatCompare)action;

                    if(fc.float2.Value == 72.5f)
                        fc.float2.Value = 72.0f;
                    else if(fc.float2.Value == 96.5f)
                        fc.float2.Value = 97.0f;
                }),
            new("",
                "G Pull Wait",
                typeof(FloatCompare),
                delegate(FsmStateAction action, PatchParam param)
                {
                    GameObject phantom = param.Obj;
                    FloatCompare fc = (FloatCompare)action;

                    if(fc.float2.Value == 73.5f)
                        fc.float2.Value = 73.5f - 0.011f * (1-phantom.transform.GetAbsScaleX()) * 100;
                    else if(fc.float2.Value == 95.5f)
                        fc.float2.Value = 95.5f + 0.011f * (1-phantom.transform.GetAbsScaleX()) * 100;
                }),
            new("",
                "G Thunk",
                typeof(FloatClamp),
                delegate(FsmStateAction action, PatchParam param)
                {
                    GameObject phantom = param.Obj;
                    FloatClamp fc = (FloatClamp)action;

                    fc.minValue.Value = 73.5f - 0.011f * (1-phantom.transform.GetAbsScaleX()) * 100;
                    fc.maxValue.Value = 95.5f + 0.011f * (1-phantom.transform.GetAbsScaleX()) * 100;
                }),
            new("",
                ["A Throw", "A Pull Wait"],
                typeof(FloatCompare),
                delegate(FsmStateAction action, PatchParam param)
                {
                    GameObject phantom = param.Obj;
                    FloatCompare fc = (FloatCompare)action;

                    if(fc.float2.Value == 102.58f)
                    {
                        fc.float2.Value = 102.58f + 0.011f * (1-phantom.transform.GetAbsScaleX()) * 100;
                    }
                })
            ],
            fsmName: "Control"),

#endregion Sinner's Road & Mist

#region Bilewater & Putrified Ducts

        new StatePatch(["Swamp Mosquito", "Swamp Mosquito Skinny"],
            "Wall Cling",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f),
            fsmName: "Control"),

        new StateActionPatch("Swamp Muckman",
            ["Stick To Floor", "Stick to Wall R", "Stick to Wall L"],
            typeof(Translate),
            delegate(FsmStateAction action, PatchParam param)
            {
                GameObject gameObject = param.Obj;
                float halfSize = gameObject.GetComponent<BoxCollider2D>().size.y * Math.Abs(gameObject.transform.GetScaleY());
                Translate translate = (Translate)action;

                if(translate.x.Value > 0)
                    translate.x.Value = halfSize;
                else if(translate.x.Value < 0)
                    translate.x.Value = halfSize * -1;
                else if(translate.y.Value > 0)
                    translate.y.Value = halfSize;
                else if(translate.y.Value < 0)
                    translate.y.Value= halfSize * -1;
                else
                    CuteRandoCore.DebugLog("Swamp Mosquito Translate Patch failed. Translate x and y are both zero?", DebugLogOptions.Error);
            },
            fsmName: "Control"),

        new FsmPatch("Swamp Ductsucker",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                GameObject gameObject = param.Obj;

                var teleMin = gameObject.transform.Find("Tele Min");
                var teleMax = gameObject.transform.Find("Tele Max");
                var boundsMin = gameObject.transform.Find("Bounds Min");
                var boundsMax = gameObject.transform.Find("Bounds Max");

                teleMin.SetLocalPositionX(teleMin.localPosition.x / gameObject.transform.GetScaleX());
                teleMax.SetLocalPositionX(teleMax.localPosition.x / gameObject.transform.GetScaleX());
                boundsMin.SetLocalPositionX(boundsMin.localPosition.x / gameObject.transform.GetScaleX());
                boundsMax.SetLocalPositionX(boundsMax.localPosition.x / gameObject.transform.GetScaleX());

                fsm.FsmVariables.FindFsmFloat("Tele Min X").Value = teleMin.position.x;
                fsm.FsmVariables.FindFsmFloat("Tele Max X").Value = teleMax.position.x;
                fsm.FsmVariables.FindFsmFloat("X Pos Min").Value = boundsMin.position.x;
                fsm.FsmVariables.FindFsmFloat("X Pos Max").Value = boundsMax.position.x;
            },
            fsmName: "Control"),

        new StatePatch("Swamp Drifter",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(0.5129f, 1.4362f)),
            fsmName: "Control"),

        /*new StateActionPatch("Tendril",
            "State 2",
            typeof(FloatOperator),
            delegate(FsmStateAction action, PatchStuff param)
            {
                FloatOperator fo = (FloatOperator)action;
                var tendril = param.Obj;

                if(fo.storeResult.Name is ("Collider Height" or "Mid Point Y"))
                    fo.float2.Value *= tendril.transform.parent.GetScaleY();
            },
            fsmName: "Set Colliders"),

        new StatePatch("Tendril",
            "State 2",
            delegate(FsmState state, PatchStuff param)
            {
                FsmStateAction[] actionArray = state.Actions;
                FsmStateAction[] newArray = new FsmStateAction[actionArray.Length + 1];
                var tendril = param.Obj;
                int j = 0;
                float parentHalfScale = tendril.transform.parent.GetScaleY() * 2;
                float newScale = parentHalfScale / (parentHalfScale * parentHalfScale);

                for (int i = 0; i < actionArray.Length; i++)
                {
                    newArray[j++] = actionArray[i];
                    if(actionArray[i] is GetPosition2d gp2d)
                    {
                        if(gp2d.y.Name.Equals("Self Y")){
                            newArray[j++] = new FloatOperator()
                            {
                                float1 = gp2d.y,
                                float2 = -1,
                                operation = FloatOperator.Operation.Multiply,
                                storeResult = gp2d.y,
                                everyFrame = false
                            };
                        }
                    }
                }

                state.Actions = newArray;
            },
            fsmName: "Set Colliders"),

        new StatePatch("Attack Detector",
            "Set Collider",
            delegate(FsmState state, PatchStuff param)
            {
                var attackDetector = param.Obj;

                if (!attackDetector.transform.parent.name.Equals("Tendril"))
                    return;

                var attackDetectiorCollider = attackDetector.GetComponent<BoxCollider2D>();
                attackDetectiorCollider.size = state.Fsm.GetFsmVector2("Box Size").Value;
                attackDetectiorCollider.offset = state.Fsm.GetFsmVector2("Box Offset").Value;

                var x = state.Actions.FirstOrDefault(action => action.GetType() == typeof(GetBoxCollider2DSizeVector)) as GetBoxCollider2DSizeVector;

                if(x != null)
                    x.Enabled = false;
            },
            fsmName: "Detect Attack"),*/

#endregion Bilewater & Putrified Ducts

#region Slab
        new StatePatch("Slab Fly Small",
            "Rest",
            ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 33f, magicNumber: -0.022f),
            fsmName: "Bouncer Control"),

        new FsmPatch("Corpse Slab Fly Broodmaster",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                ConstrainPatchDelegate.CreateDelegate(new(){yMin = -0.0206f, yMinShift = true}, ["Slab_16b"])(param.Obj, param);
            },
            fsmName: "Death"),

        new StateActionPatchSet("Slab Fly Broodmother",
            [new("",
                "Entry Antic",
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    MagicNumber = 0.049f})),
            new("",
                "Burst In",
                typeof(AnimatePositionBy),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    MagicNumber = -0.0425f}))
            ],
            fsmName: "Control"),

        new StatePatch("First Weaver",
            "Init",
            ShiftVarDelegate.CreateDelegate([  new("Ground Y", -0.0317f),
                                new("Tele Y", -0.0317f),
                                new("Slash Y", -0.0317f)]),
            fsmName:"Control"),

        new StateActionPatch("First Weaver",
            "Intro Wave",
            typeof(SetPosition),
            delegate(FsmStateAction action, PatchParam param)
            {
                SetPosition setPos = (SetPosition)action;

                setPos.y = action.Fsm.Variables.FindFsmFloat("Ground Y");
            },
            fsmName: "Control"),

#endregion Slab

#region Mt Fay
        new StatePatch("Pinstress Boss",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                ShiftToBaseDelegate.CreateDelegate(forceStartPos: param.Obj.transform.position)(state, param);
            },
            fsmName: "Control"),

#endregion Mt Fay

#region Citadel
        new StatePatch("Song Reed Grand",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.3594f, 5.8281f)),
            fsmName: "Control"),

        new StateActionPatchSet("Song Reed Grand",
            [new("",
                ["Set Cast", "Set Slash", "Set Jump Attack"],
                typeof(SetFloatValue),
                delegate(FsmStateAction action, PatchParam param)
                {
                    var sfv = (SetFloatValue)action;

                    if(sfv.floatVariable.Name is "Max Distance")
                        sfv.floatValue.Value *= Math.Abs(param.Obj.transform.GetScaleX());
                }),
            new("",
                "Crawl F",
                typeof(FloatOperator),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float2")))),
            new("",
                "Hop",
                typeof(FloatTestToBool),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatTestToBool, new(DelegateValueTarget.AxisDirections.x, "float2")))),
            new("",
                "Stomp Land",
                typeof(Translate),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y))))
            ],
            fsmName: "Control"),

        new StatePatch("Giant Flea Cage",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject beanbag = state.Fsm.Variables.FindFsmGameObject("Parent").Value.transform.Find("Giant Flea").gameObject;
                HealthManager? healthManager = beanbag?.GetComponent<HealthManager>();

                if(beanbag == null || healthManager == null) return;

                Enemy_Size_Rando.Instance.SetSize(healthManager);

                Transform? cage = param.Obj.transform.Find("lamp");
                Transform? cageAttachment = param.Obj.transform.Find("chain/Attach Joint");
                HingeJoint2D? hinge = cageAttachment?.GetComponent<HingeJoint2D>();

                if(cage == null || hinge == null) return;

                cage.SetScale2D(beanbag.transform.GetAbsScale());
                hinge.autoConfigureConnectedAnchor = false;
            },
            fsmName: "Flea Control"),

    #region GMS, Lace 2, and (some) Lost Lace

        new FsmPatchSet("Silk Boss",
            [new("",
                delegate(PlayMakerFSM fsm, PatchParam param)
                {
                    _ = FsmThingCreator.NewFloat("Dash Y", playMakerFSM: fsm);

                    GameObject gms = param.Obj;

                    gms.transform.parent.Find("Silk_Hair").transform.localScale = new Vector3(gms.transform.GetAbsScaleX(), gms.transform.GetAbsScaleY(), 1f);
                },
                fsmName: "Attack Control"),
            new("",
                delegate(PlayMakerFSM fsm, PatchParam param)
                {
                    GameObject gms = param.Obj;

                    var bellStunY = fsm.FsmVariables.FindFsmFloat("Bell Stun Y");
                    bellStunY.Value = ShiftPosToBase.ShiftN(bellStunY.Value, gms.transform.GetAbsScaleY(), -0.05583f);
                },
                fsmName: "Control")
            ]),

        new StatePatchSet("Silk Boss",
            [new("",
                "Dash Attack Antic",
                delegate(FsmState state, PatchParam param)
                {
                    FsmStateAction[] bassAckwards = [new ShiftGMS(param.Obj, state.Fsm.Variables.FindFsmFloat("Dash Y"))];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                }),
            new("",
                "Dash Attack",
                delegate(FsmState state, PatchParam param)
                {
                    FsmStateAction[] bassAckwards = [new ShiftGMS(param.Obj, state.Fsm.Variables.FindFsmFloat("Dash Y"), false)];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                })
            ],
            fsmName: "Attack Control"),

        new StateActionPatchSet("Silk Boss",
            [new("",
                "Dash Attack Antic",
                typeof(AnimateYPositionTo),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ((AnimateYPositionTo)action).ToValue = action.Fsm.Variables.FindFsmFloat("Dash Y");
                },
                fsmName: "Attack Control"),
            new("",
                "Dash Attack",
                typeof(AnimateYPositionTo),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ((AnimateYPositionTo)action).ToValue = action.Fsm.Variables.FindFsmFloat("Dash Y");
                },
                fsmName: "Attack Control"),
            new("",
                "Stagger Fall",
                typeof(AccelerateToY),
                delegate(FsmStateAction action, PatchParam param)
                {
                    var accelerate = (AccelerateToY)action;
                    var gms = param.Obj;

                    if(gms.transform.GetAbsScaleY() <= 1) return;

                    accelerate.targetSpeed.Value *= gms.transform.GetAbsScaleY();
                    accelerate.accelerationFactor.Value *= gms.transform.GetAbsScaleY();
                },
                fsmName: "Phase Control")
            ]),

        new FsmPatch(["Hand L", "Hand R"],
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                GameObject hand = param.Obj;

                Transform[] fingers = [];
                for(int i = 0; i < hand.transform.childCount; i++)
                {
                    var child = hand.transform.GetChild(i);
                    if(child.name.StartsWith("Finger Blade"))
                        fingers = fingers.AddToArray(child);
                }

                foreach(var finger in fingers)
                {
                    var fingerFsm = finger.GetComponents<PlayMakerFSM>().FirstOrDefault(fsm => fsm.FsmName is "Control");
                    var swipeL = fingerFsm.FsmStates.FirstOrDefault(state => state.Name is "Set Swipe L");
                    var swipeR = fingerFsm.FsmStates.FirstOrDefault(state => state.Name is "Set Swipe R");

                    foreach(var action in swipeL.Actions)
                    {
                        if(action is SetFloatValue setFloat && setFloat.floatVariable.Name is "Attack Y Scale")
                        {
                            setFloat.floatValue.Value *= finger.transform.GetAbsLossyScaleY();
                        }
                    }

                    foreach(var action in swipeR.Actions)
                    {
                        if(action is SetFloatValue setFloat && setFloat.floatVariable.Name is "Attack Y Scale")
                        {
                            setFloat.floatValue.Value *= finger.transform.GetAbsLossyScaleY();
                        }
                    }
                }
            },
            fsmName: "Hand Control"),

        new FsmPatch(["Lace Boss2 New", "Lost Lace Boss"],
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var landY = fsm.FsmVariables.FindFsmFloat("Land Y");
                var arenaPlat = fsm.FsmVariables.FindFsmFloat("Arena Plat Bot Y");
                var teleOutFloor = fsm.FsmVariables.FindFsmFloat("Tele Out Floor");

                GameObject lace = param.Obj;

                float newY;
                if(lace.transform.GetAbsScaleY() < 1)
                    newY = ShiftPosToBase.ShiftN(landY.Value, lace.transform.GetAbsScaleY(), -0.0112f);
                else if(lace.transform.GetAbsScaleY() > 1)
                    newY = ShiftPosToBase.ShiftN(landY.Value, lace.transform.GetAbsScaleY(), -0.018f);
                else
                    return;

                float landDifference = newY - landY.Value;

                landY.Value = newY;
                if(arenaPlat != null && landDifference < 0)
                    arenaPlat.Value += landDifference;
                if(teleOutFloor != null && landDifference > 0)
                    teleOutFloor.Value += landDifference;
            },
            fsmName: "Control"),

        new StatePatch("Lace Boss2 New",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject lace = param.Obj;

                if(lace.transform.GetAbsLossyScaleY() < 1)
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0136f)(state,param);
                else if(lace.transform.GetAbsLossyScaleY() > 1)
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.0029f)(state,param);
            },
            fsmName: "Control"),

        new StateActionPatchSet(["Lace Boss2 New", "Lost Lace Boss"],
            [new("",
                "Tele In",
                typeof(SetPosition2d),
                delegate(FsmStateAction action, PatchParam param){
                    GameObject lace = param.Obj;

                    if(lace.transform.GetAbsScaleY() < 1)
                        ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                            MagicNumber = -0.0145f})(action, param);
                    else if(lace.transform.GetAbsScaleY() > 1)
                        ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                            MagicNumber = -0.018f})(action, param);
                }),
            new("",
                ["Downstab", "Idle", "Charge", "Hop Check", "ComboSlash 6", "Vomit Type", "Bullet S Type"],
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x, "distance")))),
            ],
            fsmName: "Control"),
    #endregion GMS, Lace 2, and (some) Lost Lace

    #region Cogwork
        new StatePatch("Song Automaton Fly",
            "Land",
            delegate(FsmState state, PatchParam param)
            {
                FsmStateAction[] actions = state.Actions;
                FsmStateAction[] newActionArray = new FsmStateAction[actions.Length + 1];
                int j = 0;

                for(int i = 0; i < actions.Length; i++)
                {
                    newActionArray[j++] = actions[i];
                    if(actions[i] is SetRotation)
                        newActionArray[j++] = new ShiftVar(new(),"Target Pos","Angle");
                }

                state.Actions = newActionArray;
            },
            fsmName: "Control"),

        new StatePatch("Song Automaton Goomba",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f, skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatch("Song Automaton Goomba",
            "Attack Check",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StateActionPatch(["Song Automaton 01", "Song Automaton 02", "Song Automaton Goomba"],
            ["Do Step S", "Do Step F", "Stepped"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Walk"),

        new StateActionPatch("Song Automaton Shield",
            ["Do Step S", "Do Step F", "Stepped"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Automaton Walk"),

        new StatePatchSet(["Dancer A", "Dancer B"],
            [new("",
                ["Dash v2",
                "Drop Dash",
                "Jump v2",
                "Emerge",
                "Drop To Start",
                "Set To Start Pos",
                "C Primary",
                "C Secondary"],
                delegate(FsmState state, PatchParam param)
                {
                    string variableName;

                    if(state.Name is "C Primary" or "C Secondary")
                        variableName = "Return Pos";
                    else
                        variableName ="Tween Pos";

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;
                    Type checkType;

                    if(state.Name is "Set To Start Pos")
                        checkType = typeof(SetPosition);
                    else
                        checkType = typeof(AnimatePositionTo);

                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        if(state.Actions[i].GetType() == checkType)
                            newArray[j++] = new ShiftVar(new(), variableName, magicNumber: -0.03189f, shiftValues: [false, true, false]);
                        newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                }),
            new("",
                ["Set Eye Beam",
                "Stomp Slash 1",
                "Bow"],
                delegate(FsmState state, PatchParam param)
                {
                    GameObject enemy = param.Obj;
                    HealthManager healthManager = enemy.GetComponent<HealthManager>();
                    Vector3 originalScale = Vector3.one;
                    Vector2 backupSize = new(1.0156f, 3.8281f);
                    if (healthManager != null && !Instance.currentEnemyHealthManagers.TryGetValue(healthManager, out originalScale))
                        originalScale = Vector3.one;

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;

                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        if( i > 1 && state.Actions[i-1] is SetPositionToObject)
                            newArray[j++] = new ShiftPosToBase(new(),
                                backupSize: backupSize,
                                magicNumber: -0.03189f,
                                originalScale: originalScale,
                                skipRaycast: true,
                                overrideAdjusted: true);;
                        newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet(["Dancer A", "Dancer B"],
            [new("",
                "Stun Land",
                typeof(SetPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.03189f })),
            new("",
                "Stun Fall",
                typeof(CheckYPosition),
                ShiftNDelegate.CreateDelegate(new(ShiftNSetting.TargetType.CheckYPosition, new(DelegateValueTarget.AxisDirections.y, "compareTo")){
                    MagicNumber = -0.03189f}))
            ],
            fsmName: "Control"),

    #endregion Cogwork

    #region Whiteward
        new StatePatchSet("Conductor Boss",
            [new("",
                "Init",
                ShiftVarDelegate.CreateDelegate([new("Ground Y", -0.0349f, true)]))
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Conductor Boss",
            [new("",
                "Charge",
                typeof(AnimateFloat),
                delegate(FsmStateAction action, PatchParam param)
                {
                    GameObject enemy = param.Obj;
                    AnimateFloat animate = (AnimateFloat)action;

                    var keys = animate.animCurve.curve.keys;
                    float magicNumber = -0.0349f;

                    for(int i = 0; i < keys.Length; i++)
                    {
                        if(keys[i].value == 7.7f)
                            magicNumber = -0.0283f;
                        else if(keys[i].value == 9.2f)
                            magicNumber = -0.0433f;

                        keys[i].value = ShiftPosToBase.ShiftN(keys[i].value, enemy.transform.GetAbsScaleX(), magicNumber);
                    }

                    animate.animCurve.curve.keys = keys;
                }),
            new("",
                "Charge",
                typeof(FloatMultiply),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.FloatMultiply, new(DelegateValueTarget.AxisDirections.x)){
                    ScaleWithObject = false
                })),
            new("",
                ["Slam L", "Slam R"],
                typeof(SetPosition),
                delegate(FsmStateAction action, PatchParam param)
                {
                    SetPosition setPos = (SetPosition)action;
                    GameObject enemy = param.Obj;

                    float magicNumber = 0.04f;

                    if(setPos.x.Value == 41.7f)
                        magicNumber *= -1f;

                    setPos.x.Value = ShiftPosToBase.ShiftN(setPos.x.Value, enemy.transform.GetAbsScaleX(), magicNumber);
                }),
            new("",
                "Wall Slam",
                typeof(EaseFloat),
                delegate(FsmStateAction action, PatchParam param)
                {
                    EaseFloat ease = (EaseFloat)action;
                    GameObject enemy = param.Obj;

                    ease.toValue.Value = ShiftPosToBase.ShiftN(ease.toValue.Value, enemy.transform.GetAbsScaleX(), -0.0349f);
                    ease.fromValue.Value = ShiftPosToBase.ShiftN(ease.fromValue.Value, enemy.transform.GetAbsScaleX(), -0.0349f);
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet(["Slasher 1", "Slasher 2"],
            [new("",
                "Chase",
                typeof(DistanceFlyV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceFlyV2,
                        new(DelegateValueTarget.AxisDirections.y, "distance")))(action, param);
                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceFlyV2,
                        new(DelegateValueTarget.AxisDirections.y, "height")))(action, param);
                })
            ],
            fsmName: "Control"),

    #endregion Whiteward

    #region High Halls
        // TODO: second sentinel still has attack issues
        new StatePatch("Song Administrator",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                var enemy = param.Obj;
                var enemyName = enemy.name;
                var scene = param.SceneName;
                if ((scene is "Hang_08" && enemyName is "Song Administrator (1)")
                || (scene is "Hang_03" && enemyName is "Song Administrator"))
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f, skipRaycast: true)(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f)(state, param);
            },
            fsmName: "Control"),

         new StatePatch("Song Knight",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

    #endregion High Halls

    #region Library

        new StatePatch("Scholar",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                var enemy = param.Obj;
                var scene = param.SceneName;

                if(scene is "Library_02")
                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f, skipRaycast: true)(state, param);
                else if(scene is "Library_14")
                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 180f, magicNumber: -0.02f, skipRaycast: true)(state, param);
                else
                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 180f, skipRaycast: true)(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Hiding Song Acolyte",
            "Init",
            delegate(FsmState action, PatchParam param)
            {
                GameObject acolyte = param.Obj;

                string name = param.CulledName;

                Instance.RandomizeSize(false, acolyte.transform);
                AdjustChildren(acolyte, name);

                ShiftToBaseDelegate.CreateDelegate(backupSize: new(0.7904f, 2.747f), magicNumber: -0.01f)(action, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Song Scholar Acolyte",
            ["Wait For Ground", "Wall", "Flutter", "Leap Air", "Flutter Down", "Dive"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            fsmName: "Control"),

        new StatePatch("Song Scholar Acolyte",
            "State",
            delegate(FsmState state, PatchParam param)
            {
                var clip = state.Fsm.Variables.FindFsmString("Clip");

                if(clip == null) return;

                GameObject enemy = param.Obj;
                HealthManager healthManager = enemy.GetComponent<HealthManager>();
                Vector3 originalScale = Vector3.one;
                if (healthManager != null && !Instance.currentEnemyHealthManagers.TryGetValue(healthManager, out originalScale))
                    originalScale = Vector3.one;

                ShiftPosToBaseSwitch? shift = new ShiftPosToBaseSwitch
                {
                    gameObject = new(),
                    switchString = clip,
                    originalScale = originalScale,
                    options = new()
                    {
                        {
                            "default",
                            new() { magicNumber = -0.016f }
                        },
                        {
                            "Wall Land",
                            new() { rotateAdjust = 270f, magicNumber = -0.006f }
                        },
                        {
                            "Roof Cling",
                            new() { rotateAdjust = 180f, magicNumber = -0.016f }
                        },
                        {
                            "Fall In",
                            new() { skip = true }
                        }
                    }
                };

                FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                int j = 0;

                for(int i = 0; i < state.Actions.Length; i++)
                {
                    if(state.Actions[i] is StringSwitch)
                        newArray[j++] = shift;
                    newArray[j++] = state.Actions[i];
                }

                state.Actions = newArray;
            },
            fsmName: "Control"),

        new StatePatch(["Trobbio", "Tormented Trobbio"],
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                float magicNumber = -0.03f;

                ShiftToBaseDelegate.CreateDelegate(magicNumber: magicNumber, skipRaycast: true)(state, param);

                state.Actions = state.Actions.AddRangeToArray([
                    new ShiftVar(new(), "Floor Y", magicNumber: magicNumber, callOnce: true),
                    FsmThingCreator.SetScale(FsmThingCreator.OwnerDefaultSpecifed(state.Fsm.Variables.FindFsmGameObject("Trapdoor L")), x: 1f, lateUpdate: true), // Fix graphical issue when Trobbio spawns with a negative x scale
                    FsmThingCreator.SetScale(FsmThingCreator.OwnerDefaultSpecifed(state.Fsm.Variables.FindFsmGameObject("Trapdoor R")), x: -1f, lateUpdate: true) // Fix graphical issue when Trobbio spawns with a negative x scale
                    ]);
            },
            fsmName: "Control"),

        new StateActionPatch(["Trobbio", "Tormented Trobbio"],
            ["Enter 1", "Flurry Shot", "Appear 1"],
            typeof(SetPositionToObject),
            delegate(FsmStateAction action, PatchParam param)
            {
                SetPositionToObject spto = (SetPositionToObject)action;

                if(spto.yOffset.Value != -2.93f)
                    return;

                spto.yOffset.Value = 13.3f - ShiftPosToBase.ShiftN(16.34f, Math.Abs(param.Obj.transform.GetScaleY()), -0.03f);
            },
            fsmName: "Control"),

        new StatePatchSet("Garmond Fighter",
            [new("",
                "Init",
                ShiftToBaseDelegate.CreateDelegate()),
            new("",
                "Stomp Land",
                delegate(FsmState state, PatchParam param)
                {
                    FsmStateAction[] bassAckwards = [FsmThingCreator.SetVelocity2d(new(), Vector2.zero)];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                }),
            new("",
                ["Spike Fling 1"],
                delegate(FsmState state, PatchParam param)
                {
                    FsmStateAction[] newActionArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;

                    for(int i = 0; i < state.Actions.Length; i++) {
                        if(state.Actions[i] is FloatOperator)
                            newActionArray[j++] = new ShiftVar(new(), "Safe Y");
                        newActionArray[j++] = state.Actions[i];
                    }

                    state.Actions = newActionArray;
                })
            ],
            fsmName: "Control"),

    #endregion Library

    #region Memorium
        new StateActionPatch("MossBone Crawler Fat",
            "Charge",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x, "distance")))),

    #endregion Memorium

#endregion Citadel

#region Underworks
        new StateActionPatch("Understore Small",
            ["Attack Pt1", "Flurry 2", "Flurry 8"],
            typeof(SetVelocityByScale),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.SetVelocityByScale, new(DelegateValueTarget.AxisDirections.x, "speed")){
                ScaleWithObject = true}),
            fsmName: "Behaviour"),

        new StatePatchSet("Understore Poker",
            [new("",
                "Rest Wall",
                ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f, magicNumber: -0.004f, skipRaycast: true)),
            new("",
                "Sleep",
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f, skipRaycast: true)),
            new("",
                "Start Work",
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f, skipRaycast: true, overrideAdjusted: true))
            ],
            fsmName:"Control"),
        new StateActionPatchSet("Understore Poker",
            [new("",
                "Position",
                typeof(FloatTestToBool),
                delegate(FsmStateAction action, PatchParam param)
                {
                    FloatTestToBool test = (FloatTestToBool)action;

                    if(test.float2.Value == 5.25f)
                    {
                        test.float2.Value *= Math.Abs(param.Obj.transform.GetScaleX());
                    }
                }),
            new("",
                "Position",
                typeof(DistanceFly),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.DistanceFly, new(DelegateValueTarget.AxisDirections.x, "distance")))),
            ],
            fsmName: "Control"),

        new StatePatchSet("Understore Thrower",
            [new("",
                ["Rest Wall", "Rest Wall Work"],
                ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f, magicNumber: -0.01f, skipRaycast: true)),
            new("",
                "Rest Ground",
                ShiftToBaseDelegate.CreateDelegate(skipRaycast: true))
            ],
            fsmName:"Control"),

        new StatePatchSet("Understore Heavy",
            [new("",
                ["Battle Dormant", "Sleeping", "Start Pray", "Start Work"],
                ShiftToBaseDelegate.CreateDelegate()),
            new("",
                "Drop Wait",
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.01f, skipRaycast: true))
            ],
            fsmName:"Behaviour"),

        new StateActionPatchSet("Understore Heavy",
            [new("",
                "Choice",
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")))),
            new("",
                "Jump",
                typeof(RandomFloat),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.x, "both")))),
            ],
            fsmName: "Behaviour"),

#endregion Underworks

#region Abyss
        new StatePatch("Abyss Crawler",
            "Check",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Fall"),

        new FsmPatch("Gloomfly Cocoon S",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var cocoon = param.Obj;
                var gloomfly = fsm.FsmVariables.FindFsmGameObject("Gloomfly");
                fsm.FsmVariables.FindFsmGameObject("Gloomfly").OnChange += delegate()
                {
                    cocoon.transform.localScale = gloomfly.Value.transform.localScale;
                    Enemy_Size_Rando.AdjustChildren(cocoon, cocoon.name);
                };
                if(gloomfly.Value == null) return;

                cocoon.transform.localScale = gloomfly.Value.transform.localScale;
                Enemy_Size_Rando.AdjustChildren(cocoon, cocoon.name);
            },
            fsmName: "Control"),

        new FsmPatch("Gloomfly Cocoon L",
            delegate(PlayMakerFSM fsm, PatchParam param)
            {
                var cocoon = param.Obj;
                var gloomfly1 = fsm.FsmVariables.FindFsmGameObject("Gloomfly 1");
                var gloomfly2 = fsm.FsmVariables.FindFsmGameObject("Gloomfly 2");
                var gloomfly3 = fsm.FsmVariables.FindFsmGameObject("Gloomfly 3");

                var alertRangeCollider = cocoon.transform.Find("Alert Range").GetComponent<Collider2D>();
                Vector2 alertRangeOffset = alertRangeCollider.offset;
                Vector3 alertPosition = alertRangeCollider.transform.localPosition;
                Vector3 alertScale = alertRangeCollider.transform.localScale;

                Action scaler = delegate()
                {
                    // Revert changes before re-applying. This allows for proper scaling when we have more than one gloomfly.
                    alertRangeCollider.offset = alertRangeOffset;
                    alertRangeCollider.transform.localPosition = alertPosition;
                    alertRangeCollider.transform.localScale = alertScale;

                    Vector3 maxScale = Vector3.zero;

                    if(gloomfly1.Value != null)
                        maxScale = gloomfly1.Value.transform.GetAbsScale();
                    if(gloomfly2.Value != null)
                        maxScale = Math.Abs(gloomfly2.Value.transform.GetScaleX()) > maxScale.x ? gloomfly2.Value.transform.GetAbsScale() : maxScale;
                    if(gloomfly3.Value != null)
                        maxScale = Math.Abs(gloomfly3.Value.transform.GetScaleX()) > maxScale.x ? gloomfly3.Value.transform.GetAbsScale() : maxScale;

                    if(maxScale == Vector3.zero) return;

                    cocoon.transform.localScale =  maxScale.MultiplyElements(cocoon.transform.localScale.normalized);
                    Enemy_Size_Rando.AdjustChildren(cocoon, cocoon.name);
                };

                fsm.FsmVariables.FindFsmGameObject("Gloomfly 1").OnChange += scaler;
                fsm.FsmVariables.FindFsmGameObject("Gloomfly 2").OnChange += scaler;
                fsm.FsmVariables.FindFsmGameObject("Gloomfly 3").OnChange += scaler;

                Vector3 maxScale = Vector3.zero;
                    if(gloomfly1.Value != null)
                        maxScale = gloomfly1.Value.transform.GetAbsScale();
                    if(gloomfly2.Value != null)
                        maxScale = Math.Abs(gloomfly2.Value.transform.GetScaleX()) > maxScale.x ? gloomfly2.Value.transform.GetAbsScale() : maxScale;
                    if(gloomfly3.Value != null)
                        maxScale = Math.Abs(gloomfly3.Value.transform.GetScaleX()) > maxScale.x ? gloomfly3.Value.transform.GetAbsScale() : maxScale;
                    if(maxScale == Vector3.zero) return;
                    cocoon.transform.localScale =  maxScale.MultiplyElements(cocoon.transform.localScale.normalized);
                    Enemy_Size_Rando.AdjustChildren(cocoon, cocoon.name);
            },
            fsmName: "Control"),

        new FsmPatch("Lost Lace Boss", delegate(PlayMakerFSM fsm, PatchParam param)
                {
                    Transform intro = param.Obj.transform.parent.Find("Lost_Lace_appear_emerge");
                    intro.localScale = intro.localScale.MultiplyElements(param.Obj.transform.GetAbsScale());
                    intro.SetPositionY(ShiftPosToBase.ShiftN(intro.GetPositionY(), intro.GetAbsScaleY(), -0.0156f));

                    Transform outro = param.Obj.transform.parent.Find("lace_ending_emerge");
                    outro.localScale = outro.localScale.MultiplyElements(param.Obj.transform.GetAbsScale());
                    outro.SetPositionY(ShiftPosToBase.ShiftN(outro.GetPositionY(), outro.GetAbsScaleY(), -0.0156f));
                }),
#endregion Abyss

#region Verdania
        new StatePatch("Grasshopper Slasher",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.0938f, 2.7656f)),
            fsmName: "Control"),

        new StatePatch("Grasshopper Slasher Crowd",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.Obj.transform.parent.GetAbsScaleY() < 1)
                    ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.0938f, 2.7656f), magicNumber: 0.07f, skipRaycast: true)(state, param);
            },
            fsmName: "Control"),

        new StateActionPatchSet("Grasshopper Slasher Crowd",
            [new("",
                "Init",
                typeof(Vector3AddXYZ),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Vector3AddXYZ, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            new("",
                "Init",
                typeof(Translate),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            ],
            fsmName: "Control"),

        new StatePatch("Grasshopper Slasher Intro",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                GameObject enemy = param.Obj;
                if(enemy.transform.GetAbsScaleY() < 1)
                {
                    if(enemy.name.Contains("3") || enemy.name.Contains("6") || enemy.name.Contains("5")) // Front three
                        ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.0938f, 2.7656f), magicNumber: -0.04f, skipRaycast: true)(state, param);
                    else
                        ShiftToBaseDelegate.CreateDelegate(backupSize: new(1.0938f, 2.7656f), skipRaycast: true)(state, param);
                }
            },
            fsmName: "Control"),

        new StateActionPatchSet("Grasshopper Slasher Intro",
            [new("",
                "Init",
                typeof(Translate),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            new("",
                "Get Up",
                typeof(AnimatePositionBy),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyShort = true}))
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Cloverstag White Boss",
            [new("",
                "Tele In Fall",
                typeof(CheckTargetDirection),
                delegate(FsmStateAction action, PatchParam param)
                {
                    CheckTargetDirection check = (CheckTargetDirection)action;
                    GameObject stag = param.Obj;

                    check.selfOffsetY.Value =  ShiftPosToBase.ShiftN(check.selfOffsetY.Value, stag.transform.GetAbsScaleY(), 0.03f);
                }),
            new("",
                ["Land", "Tele In 1"],
                typeof(SetPositionToObject2D),
                delegate(FsmStateAction action, PatchParam param)
                {
                    SetPositionToObject2D setPos = (SetPositionToObject2D)action;
                    GameObject stag = param.Obj;

                    setPos.yOffset.Value = ShiftPosToBase.ShiftN(setPos.yOffset.Value, stag.transform.GetAbsScaleY(), -0.03f);
                }),
            new("",
                ["Land", "Cast Antic", "Idle", "Cast", "Idle Dmg Response", "JumpAway Antic"], // TC Lilypad hacks patch
                typeof(SetPositionToObject2DV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    SetPositionToObject2DV2 setPos = (SetPositionToObject2DV2)action;
                    GameObject stag = param.Obj;

                    setPos.yOffset.Value = ShiftPosToBase.ShiftN(setPos.yOffset.Value, stag.transform.GetAbsScaleY(), -0.03f);
                })
            ],
            fsmName:"Control"),

#endregion Verdania

#region Sea of Sorrow

    #region Wildlife
        new StatePatch([ // Control - Init
                        "Bay Squid",
                        "Bay Gull Small",
                        "Bay Gull Small Call Variant",
                        "Bay Gull Small Blue Variant"],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StatePatchSet("Bay Prawn",
            [new("", "Feed Wall",
                ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 270f, magicNumber: -0.01223f)),
            new("", "Init Feed Ground",
                ShiftToBaseDelegate.CreateDelegate())
            ],
            fsmName: "Control"),

        new StatePatch("Bay Gull Large",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.017f),
            fsmName: "Control"),

        new StatePatch("Clam Ground",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Behaviour"),

        new StatePatch("Clam Goomba",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is not "Bay_Island_Clam") return;

                if(param.ObjName is "Clam Goomba") return;
                else
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Clam Goomba",
            ["Idle", "Walk"],
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Control"),

    #endregion Wildlife

    #region Bay Fishers
        new StatePatch("Bay Fisher Tall",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is "Bay_Raft")
                    {
                        if(param.ObjName is "Bay Fisher Tall (2)")
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.015f)(state, param);
                        else if(param.ObjName is "Bay Fisher Tall (1)")
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f)(state, param);
                    }
                else
                    ShiftToBaseDelegate.CreateDelegate()(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Bay Fisher Fly",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatchSet("Bay Fisher Fly",
            [new("",
                "Stomp",
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")))),
            new("",
                "Stomp",
                typeof(RayCast2dV2),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x, "fromPosition")))),
            ],
            fsmName: "Control"),

        new StatePatch("Bay Fisher Long",
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StateActionPatch("Bay Fisher Long",
            "Charge",
            typeof(RayCast2dV2),
            ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance"))),
            fsmName: "Control"),
    #endregion Bay Fishers

    #region Pirates
        new StatePatchSet(["Bay Pirate Hookshot", "Bay Pirate Cannon", "Bay Pirate Hook Fly Variant", // We have these three share a bunch of setup and have hammocks
                            "Bay Pirate Hookshot Kelp Variant", "Bay Pirate Cannon Kelp Variant", "Bay Pirate Hook Fly Kelp Variant"], // Green ones have same name but a suffix added
            [new("",
                [   "Rest Work", "Rest Wipe", "Rest Ground", "Rest Wall", "Rest Sleep", "Rest Sit",
                    "Sleep",
                    "Patrol Init",
                    "Bully Init",
                    "Pilot",
                    "Scaffold Hang",
                    "Galleon Idle",
                    "Panic Cry", "Set Panic",
                    "Corpse",
                    "Hook Start Pause",
                    "Messhall"],
                delegate(FsmState state, PatchParam param)
                {
                    if(param.SceneName is "Bay_Fort_05")
                    {
                        if(param.ObjName is "Bay Pirate Hookshot (1)")
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.01f, skipRaycast: true)(state, param);
                        else if(param.ObjName is "Bay Pirate Hook Fly Variant" or "Bay Pirate Hook Fly Variant (1)" or "Bay Pirate Hookshot (2)")
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.012f, skipRaycast: true)(state, param);
                        else if(param.ObjName is "Bay Pirate Cannon")
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f, skipRaycast: true)(state, param);
                        else
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.014f, skipRaycast: true)(state, param);
                    }
                    else
                    {
                        if(state.Name is "Rest Sit")
                        {
                            ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.014f, skipRaycast: true)(state, param);
                        }
                        else
                        {
                            if(param.CulledName is "Bay Pirate Cannon")
                            {
                                if(state.Name is "Rest Wall")
                                    ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 320f, magicNumber: -0.015f)(state, param);
                                else
                                    ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.02f)(state, param);
                            }
                            else
                                ShiftToBaseDelegate.CreateDelegate()(state, param);
                        }
                    }
                }),
            new("",
                "Hammock Sleep",
                delegate(FsmState state, PatchParam param)
                {
                    if(param.Obj.transform.parent == null || !param.Obj.transform.parent.name.Contains("barnacle_hammocks")) return;

                    var children = param.Obj.transform.parent.GetChildren();

                    float scale = param.Obj.transform.GetAbsScaleX();
                    bool scaleFlip = param.Obj.transform.GetScaleX() > 0f;

                    Transform? left = null;
                    Transform? right = null;

                    foreach(var child in children)
                    {
                        if(child == param.Obj.transform)
                            continue;

                        if(child.name.Contains("rope2"))
                            left = child;
                        else if(child.name.Contains("rope1"))
                            right = child;
                    }

                    if(left == null || right == null) return;

                    left.SetLocalPositionX(ShiftPosToBase.ShiftN(left.localPosition.x, scale, scaleFlip ? 0.0217f : 0.018f));
                    right.SetLocalPositionX(ShiftPosToBase.ShiftN(right.localPosition.x, scale, scaleFlip ? -0.018f : -0.0217f));
                }),
            ],
            fsmName: "Control"),

        new StateActionPatchSet(["Bay Pirate Hookshot", "Bay Pirate Hookshot Kelp Variant",
                                    "Bay Pirate Hook Fly Variant", "Bay Pirate Hook Fly Kelp Variant" ],
            [new(["Bay Pirate Hookshot", "Bay Pirate Hookshot Kelp Variant"],
                ["Scuttle", "In Air", "Attack Choice", "Slash", "Wall Cling", "Wall Jump Antic", "Aim Ring To WS"],
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rayCast = (RayCast2dV2)action;

                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y | DelegateValueTarget.AxisDirections.x, "fromPosition")))(action, param);

                    if(rayCast.distance.Value < 3f)
                        ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")))(action, param);
                }),
            new("",
                ["Hook Start Init", "Hook Idle", "Connect To Ring", "Ring Jump Antic", "WS Jump Antic", "Ring Wake Pause"],
                typeof(SetPositionToObject2D),
                ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.SetPositionToObject2D, new(DelegateValueTarget.AxisDirections.y))))
            ],
            fsmName: "Control"),

        new StatePatchSet("Bay Pirate Bomber",
            [new("",
                "Sleep",
                ShiftToBaseDelegate.CreateDelegate()),
            new("",
                "Sit",
                ShiftToBaseDelegate.CreateDelegate(magicNumber: -0.014f, skipRaycast: true)),
            ],
            fsmName: "Control"),

        new StatePatch(["Bay Pirate Crab", "Bay Pirate Crab Kelp Variant"],
            "Init",
            ShiftToBaseDelegate.CreateDelegate(),
            fsmName: "Control"),

        new StateActionPatchSet(["Bay Pirate Crab", "Bay Pirate Crab Kelp Variant"],
            [new("",
                "Roof Impact",
                typeof(GetPosition2d),
                delegate(FsmStateAction action, PatchParam param)
                {
                    ((GetPosition2d)action).everyFrame = true;
                }),
            new("",
                ["Scuttle", "Charge Antic", "Charge", "Leap Up"],
                typeof(RayCast2dV2),
                delegate(FsmStateAction action, PatchParam param)
                {
                    RayCast2dV2 rayCast = (RayCast2dV2)action;

                    ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y | DelegateValueTarget.AxisDirections.x, "fromPosition")))(action, param);

                    if((rayCast.distance.Value < 3f && action.State.Name is not "Charge") || (rayCast.distance.Value < 4f && action.State.Name is "Charge"))
                        ScaleValueDelegate.CreateDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y, "distance")))(action, param);
                })
            ],
            fsmName: "Control"),
    #endregion Pirates

    #region Lifeblood
        new StatePatch("Woodtock Adult",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is "Bay_Island")
                {
                    if(param.ObjName is "Woodtock Adult")
                    {
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.014f)(state, param);
                        return;
                    }
                }
                else if(param.SceneName is "Bay_Island_Basement")
                {
                    if(param.ObjName is "Woodtock Adult (1)")
                    {
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.019f)(state, param);
                        return;
                    }
                }

                ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.017f)(state, param);
            },
            fsmName: "Behaviour"){
        },

        new StatePatch("Woodtock Child",
            "Init",
            delegate(FsmState state, PatchParam param)
            {
                if(param.SceneName is "Bay_Island")
                {
                    if(param.ObjName is "Woodtock Child (7)")
                    {
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.005f, skipRaycast: true)(state, param);
                        return;
                    }
                }
                else if(param.SceneName is "Bay_Island_Basement")
                {
                    if(param.ObjName is "Woodtock Child (1)")
                    {
                        ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.0045f, skipRaycast: true)(state, param);
                        return;
                    }
                }
                ShiftToBaseDelegate.CreateDelegate(rotateAdjust: 90f, magicNumber: -0.0055f, skipRaycast: true)(state, param);
            },
            fsmName: "Behaviour"),

        new StatePatchSet("Head",
            [new("",
                "Init",
                delegate(FsmState state, PatchParam param)
                {
                    var emergeY = state.Fsm.Variables.FindFsmFloat("Emerge Y"); // -3
                    var wallL = state.Fsm.Variables.FindFsmFloat("Wall Pos L");
                    var wallR = state.Fsm.Variables.FindFsmFloat("Wall Pos R");
                    var magicNumber = FsmThingCreator.FindOrNewFloat("Cute_MagicNumber", 0.0639f, state.Fsm);

                    FsmOwnerDefault enemy = FsmThingCreator.OwnerDefaultSpecifed(param.Obj.transform.parent.parent.gameObject);

                    FsmStateAction[] bassAckwards = [
                        new ShiftVar(enemy, fsmMagicNumber: magicNumber, targetVar: emergeY),
                    ];

                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                }),
            new("",
                ["BackCharge Down", "Charge Down"],
                delegate(FsmState state, PatchParam param)
                {
                    AnimateYPositionTo? animateYPos = null;
                    var chargeDepth = FsmThingCreator.FindOrNewFloat("Cute_Charge_Depth", fsm: state.Fsm); // -8.5f
                    var magicNumber = FsmThingCreator.FindOrNewFloat("Cute_MagicNumber", 0.0639f, state.Fsm);
                    FsmOwnerDefault enemy = FsmThingCreator.OwnerDefaultSpecifed(param.Obj.transform.parent.parent.gameObject);

                    int j = 0;
                    FsmStateAction[] newArray = [];

                    for(int i = 0; i<state.Actions.Length; i++)
                    {
                        if(state.Actions[i] is AnimateYPositionTo)
                        {
                            newArray[j++] = new ShiftVar(enemy, targetVar: chargeDepth, fsmMagicNumber: magicNumber);
                        }

                        newArray[j++] = state.Actions[i];
                    }

                    if (animateYPos == null) return;

                    animateYPos.ToValue = chargeDepth;
                })
            ],
            fsmName: "Control"),
    #endregion Lifeblood

    #endregion Sea of Sorrow
    };

    /// <summary>List containing various enemy non-Fsm patches</summary>
    private static readonly List<IObjectPatch> enemyObjectPatches =
    [

        #region Many Places
        new ObjectPatch("Blade Spider",
            ConstrainPatchDelegate.CreateDelegate(new(){xMax = 54.25f}, ["Bay_05"])),
#endregion Many Places

#region Weavenests
#endregion Weavenests

#region Moss Grotto & Mosshome
#endregion Moss Grotto & Mosshome

#region Bone Bottom & Marrow
        new ObjectPatch("Bone Crawler", // One has a bad constrain position, fixed by increasing range and setting Crawler's rayDownFrontPadding higher
            delegate(GameObject patchTarget, PatchParam param)
            {
                if(param.SceneName is "Bone_10" && patchTarget.name is "Bone Crawler (4)"){
                    ConstrainPatchDelegate.CreateDelegate(new(){xMin = 25f, xMax = 45f }, ["Bone_10"])(patchTarget, param);
                    CuteRandoCore.TraverseCreator(patchTarget.GetComponent<Crawler>(), "rayDownFrontPadding").SetValue(3f);
                }
            }),

#endregion Bone Bottom & Marrow

#region Wormways
#endregion Wormways

#region Deep Docks
        new ObjectPatch("Lace Boss1",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = 6.38f}, ["Bone_East_12"])),

#endregion Deep Docks

#region Hunters March & Far Fields
        new ObjectPatch("Bone Hunter",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = 18.385f}, ["Memory_Ant_Queen"])),

        new ObjectPatch("Bone Flyer Giant", // fix arena bounds
            ConstrainPatchDelegate.CreateDelegate(new(){xMin = 39f, xMax=66f}, ["Ant_19"])),

        new ObjectPatch("Hunter Queen Boss",
            ConstrainPatchDelegate.CreateDelegate(new()
                {
                    xMin = -0.002864f, xMinShift = true,
                    xMax = 0.005148f, xMaxShift = true,
                    yMin = -0.02987f, yMinShift = true
                }, ["Memory_Ant_Queen"])),

         new ObjectPatch("Fields Flock Flyer", // Drop Flock Flyers to ground
            delegate(GameObject patchTarget, PatchParam param)
            {
                ShiftPosToBase.Shift(patchTarget, Vector2.one, skipRaycast: true);
            }),

#endregion Hunters March & Far Fields

#region Greymoor & Wisp Thicket
        new ObjectPatch("Mapper Spar NPC",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = 3f},["Greymoor_08_mapper"])),

        new ObjectPatchSet("Farmer Centipede", // Fix emerge point TODO: Still has issues?
            [new("",ConstrainPatchDelegate.CreateDelegate(new(){yMin = 10.5f}, ["Greymoor_04"])),
            new("",
                delegate(GameObject patchTarget, PatchParam param)
                {
                    var digEmerge = patchTarget.transform.Find("Pt DigEmerge");

                    if(digEmerge == null) return;

                    var scaleY = patchTarget.transform.GetAbsScaleY();

                    digEmerge.transform.localPosition = digEmerge.transform.localPosition with { y = digEmerge.transform.localPosition.y * scaleY };
                })
        ]),

        new ObjectPatch("Farmer Scissors",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = 31.5f, yMax = 47f}, ["Greymoor_20c"])),

        new ObjectPatch(["Crowman Juror", "Crowman Dagger Juror", "Crowman Juror Tiny"], // Fix height constrain
            delegate(GameObject patchTarget, PatchParam param)
            {
                if(param.SceneName is "Room_CrowCourt_02") return;

                var constrain = patchTarget.GetComponent<ConstrainPosition>();

                if(constrain == null)
                    return;

                var collider = patchTarget.GetComponent<BoxCollider2D>();
                string name = param.CulledName;
                float height = 0;

                if(collider == null)
                {
                    if(name is "Crowman Juror")
                        height = 2.7656f;
                    else if(name is "Crowman Dagger Juror")
                        height = 2.1786f;
                    else
                        height = 1.0922f;
                }
                else
                    height = collider.size.y;

                constrain.yMin = 20f + (height * patchTarget.transform.GetAbsScaleY()) / 2;
            }),

#endregion Greymoor & Wisp Thicket

#region Bellways
#endregion Bellways

#region Shellwood
        new ObjectPatchSet("Seth",
            [new("",ConstrainPatchDelegate.CreateDelegate(new(){yMin = -0.0115f, yMinShift = true}, ["Shellwood_22"])),
            new("",
                delegate(GameObject seth, PatchParam param)
                {
                    BoxCollider2D aboveRange = seth.transform.Find("Above Range").GetComponent<BoxCollider2D>();
                    BoxCollider2D sethCollider = seth.GetComponent<BoxCollider2D>();
                    float sethHeight = sethCollider.size.y * seth.transform.GetAbsScaleY();
                    if(seth.transform.GetAbsScaleY() < 1f)
                    {
                        aboveRange.size = aboveRange.size with {y = aboveRange.size.y + (sethCollider.size.y - sethHeight) / 4 };
                        aboveRange.offset = aboveRange.offset with {y = aboveRange.offset.y - (sethCollider.size.y - sethHeight) / 4 };
                    }
                })
            ]),

        new ObjectPatch("Pond Skater", // Fix skate height
            delegate(GameObject patchTarget, PatchParam param)
            {
                var collider = patchTarget.GetComponent<BoxCollider2D>();

                if(collider == null) return;

                patchTarget.transform.position = patchTarget.transform.position with
                {
                    y = ShiftPosToBase.ShiftN(
                        patchTarget.transform.position.y,
                        patchTarget.transform.GetScaleY(),
                        collider.size.y / 2,
                        collider.offset.y,
                        Mathf.Cos(Mathf.Deg2Rad * patchTarget.transform.rotation.eulerAngles.z))
                };
            }),

#endregion Shellwood

#region Blasted Steps
        new ObjectPatch("Last Judge",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = -0.042f, yMinShift = true}, ["Coral_Judge_Arena"])),

#endregion Blasted Steps

#region Sands of Karak & Coral Tower
#endregion Sands of Karak & Coral Tower

#region Sinner's Road & Mist
        new ObjectPatchSet("Phantom",
            [
            new("",ConstrainPatchDelegate.CreateDelegate(new(){yMin = 103f },["Organ_01"])),
            new("",
                delegate(GameObject patchTarget, PatchParam param)
                {
                    // Dragoon Damager Height
                    var dragoonDamager = patchTarget.transform.Find("Dragoon Down/Dragoon Down Damager");
                    var dragoonDamagerCollider = dragoonDamager?.GetComponent<BoxCollider2D>();

                    if(dragoonDamagerCollider != null)
                    {
                        var yScale = patchTarget.transform.GetAbsScaleY();

                        dragoonDamager.SetScaleY(1/yScale);
                        AdjustChildPosition(dragoonDamager.GetPositionY(), dragoonDamagerCollider.offset.y, yScale);
                    }

                    // BG Phantom
                    Transform organPhantom = patchTarget.transform.parent.Find("Organ Phantom");

                    organPhantom.localScale = patchTarget.transform.GetAbsScale();
                    organPhantom.position = organPhantom.position with { y = ShiftPosToBase.ShiftN(organPhantom.position.y, Math.Abs(organPhantom.GetScaleY()), -0.0082f) };
                })
            ]),

#endregion Sinner's Road & Mist

#region Bilewater & Putrified Ducts
        new ObjectPatch("Swamp Shaman",
            ConstrainPatchDelegate.CreateDelegate(new(){yMin = -0.0195f, yMinShift = true}, ["Shadow_18"])),

        /*new ObjectPatch("Swamp Goomba", // TC plz...
            delegate (GameObject patchTarget, PatchParam param)
            {
                if(param.SceneName is "Shadow_04")
                {
                    if(patchTarget.name is "Swamp Goomba (1)"){
                        ConstrainPosition constrain = patchTarget.GetComponent<ConstrainPosition>();
                        constrain.constrainX = false;
                    }
                    else if(patchTarget.name is "Swamp Goomba")
                    {
                        KeepWorldPosition kwp = patchTarget.GetComponent<KeepWorldPosition>();
                        kwp.keepX = false;
                    }
                }
            }),*/

        new ObjectPatch("Swamp Drifter", // Drifter to Dragonfly: Same lmao
            delegate(GameObject patchTarget, PatchParam param)
            {
                var waterRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Surface Water Region")).ToArray();
                var spikeRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Spike Collider")).ToArray();
                var rangeTop = patchTarget.transform.Find("Range Top");
                var rangeBot = patchTarget.transform.Find("Range Bot");
                var patchTargetBoxes = patchTarget.transform.Find("Sprite")?.GetComponents<BoxCollider2D>();

                if(spikeRegions == null || rangeTop == null || rangeBot == null || patchTargetBoxes == null) return;

                NearNudge.CheckRegions([rangeTop, rangeBot], patchTargetBoxes, spikeRegions.AddRangeToArray(waterRegions), new Vector2(0f, 1.5f));
            }),

#endregion Bilewater & Putrified Ducts

#region Slab
        new ObjectPatch("First Weaver",
            delegate(GameObject patchTarget, PatchParam param)
        {
            if(param.SceneName is not "Slab_10b") return;

            Transform npc = patchTarget.transform.parent.Find("Shrine First Weaver NPC");

            npc.transform.localScale = patchTarget.transform.localScale;

            npc.transform.SetPositionY(ShiftPosToBase.ShiftN(npc.transform.GetPositionY(), patchTarget.transform.GetAbsScaleY(), -0.0125f));
        }),

#endregion Slab

#region Mt Fay
#endregion Mt Fay

#region Citadel

#region Cradle
#endregion Cradle

#region High Halls
#endregion High Halls

#region Cogwork Core
#endregion Cogwork Core

#region Library
        new ObjectPatch("Garmond Fighter",
            delegate(GameObject patchTarget, PatchParam param)
            {
                var introCol = patchTarget.transform.Find("Citadel Library NPC")?.gameObject.GetComponent<BoxCollider2D>();
                var defeatedCol = patchTarget.transform.Find("Defeated NPC")?.gameObject.GetComponent<BoxCollider2D>();

                if(introCol == null || defeatedCol == null) return;

                introCol.size *=  Vector2.one / patchTarget.transform.GetAbsScale();
                defeatedCol.size *=  Vector2.one / patchTarget.transform.GetAbsScale();

                var body = patchTarget.GetComponent<Rigidbody2D>();

                if(body == null) return;

                body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // fix falling through ground?
            }),

#endregion Library

#endregion Citadel

#region Underworks
#endregion Underworks

#region Abyss
        new ObjectPatch("Lost Lace Boss", ConstrainPatchDelegate.CreateDelegate(new ConstrainDirections
                {
                    yMin = -0.0139f, yMinShift = true,
                    xMax = 0.004f, xMaxShift = true,
                    xMin = -0.004f, xMinShift = true
                }, ["Abyss_Cocoon"])),

#endregion Abyss

#region Verdania
        new ObjectPatch("Hornet Dragonfly", // Fix them from dunking themselves
            delegate(GameObject patchTarget, PatchParam param)
            {
                var waterRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Surface Water Region")).ToArray();
                var spikeRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Spike Collider")).ToArray();
                var nodes = patchTarget.transform.Find("Nodes");
                var patchTargetBox = patchTarget.GetComponent<BoxCollider2D>();

                if(nodes == null || patchTargetBox == null) return;

                NearNudge.CheckRegions(nodes.GetChildren(), [patchTargetBox], spikeRegions.AddRangeToArray(waterRegions), new Vector2(0f, 1.5f));
            }),
#endregion Verdania

#region Sea of Sorrow
        new ObjectPatch("Bay Pirate Hookshot",
            delegate(GameObject patchTarget, PatchParam param)
            {
                var hookGroup = patchTarget.transform.Find("Hook Follow Point/Hook Sorting Group");

                hookGroup.localScale *= 1f / param.Obj.transform.GetAbsScaleX();
            }),

#endregion Sea of Sorrow

    ];

    /// <summary>List containing various scene object patches</summary>
    private static readonly List<ISceneObjectPatch> sceneObjectPatches =
        [new SceneObjectPatch("Coral_Tower_01",
            ["CW_roar_sing0000","Coral_Warrior_break"],
            delegate(GameObject patchTarget, PatchParam param)
            {
                Instance.RandomizeSize(false, patchTarget.transform);

                patchTarget.transform.SetPositionY(ShiftPosToBase.ShiftN(patchTarget.transform.GetPositionY(),patchTarget.transform.GetAbsScaleY(),-0.024f));
            }),

        new SceneObjectPatch("Shadow_18", "Battle Scene", delegate(GameObject patchTarget, PatchParam param)
            {
                var extent = patchTarget.transform.Find("Scene Extent X Max");

                if(extent == null) return;

                extent.SetPositionX(78f);
            }),

        new SceneObjectPatch(["Shadow_10", "Shadow_12", "Shadow_03", "Shadow_21", "Shadow_04b"],
            "Swamp Stalker Control", delegate(GameObject patchTarget, PatchParam param)
            {
                foreach(var child in patchTarget.transform.GetChildren())
                {
                    Instance.RandomizeSize(false, child);
                }
            }),

        new SceneObjectPatch("Clover_04b", "Battle Scene", delegate(GameObject patchTarget, PatchParam param)
            {
                var wave1 = patchTarget.transform.Find("Wave 1");
                foreach(var child in wave1.transform.GetChildren())
                {
                    if(CuteRandoCore.CullName(child.name) == "Grasshopper Slasher Intro")
                        Instance.RandomizeSize(false, child);
                }
            }),

        new SceneObjectPatch("Bone_East_18b", "Group", delegate(GameObject patchTarget, PatchParam param)
            {
                if(patchTarget.name != "Group (3)") return;

                foreach(var child in patchTarget.transform.GetChildren())
                {
                    if(child.name.StartsWith("Group"))
                    {
                        if(child.name == "Group")
                        {
                            GameObject subGroup1 = new("Hornet");
                            GameObject subGroup2 = new("Bone Hunter Fly Chief");
                            var mark = child.transform.Find("trapper_marks_0000_1");

                            subGroup1.transform.SetParent(child);
                            subGroup2.transform.SetParent(child);

                            subGroup1.transform.localPosition = new(-5.495f, -1.015f,0f);
                            subGroup2.transform.localPosition = mark.transform.localPosition;

                            foreach(var subChild in child.transform.GetChildren())
                            {
                                if (!subChild.name.StartsWith("trapper_marks"))
                                    continue;
                                else if(subChild.name is "trapper_marks_0000_1 (4)" or "trapper_marks_0000_1 (7)")
                                    subChild.SetParent(subGroup1.transform, true);
                                else
                                    subChild.SetParent(subGroup2.transform, true);
                            }

                            subGroup1.transform.localScale = HeroController.instance.transform.GetAbsScale();
                            Instance.RandomizeSize(false, subGroup2.transform, maxScale: 1.6f);

                            subGroup1.transform.SetPositionY(ShiftPosToBase.ShiftN(subGroup1.transform.GetPositionY(),subGroup1.transform.GetAbsScaleY(),-0.024f));
                            subGroup2.transform.SetPositionY(ShiftPosToBase.ShiftN(subGroup2.transform.GetPositionY(),subGroup2.transform.GetAbsScaleY(),-0.024f));
                        }
                        else
                        {
                            Instance.RandomizeSize(false, child, maxScale: 1.2f);

                            child.transform.SetPositionY(ShiftPosToBase.ShiftN(child.transform.GetPositionY(),child.transform.GetAbsScaleY(),-0.024f));
                        }
                    }
                }
            }),

        new SceneObjectPatch("Bay_Fort_12", "Bay Smeebug Scene", delegate(GameObject gameObject, PatchParam param)
        {
            Transform grolls = gameObject.transform.Find("Messenger Grolls/Caged Grolls");

            if(grolls == null) return;

            foreach(var groll in grolls.GetChildren())
            {
                Instance.RandomizeSize(false, groll.transform, maxScale: 1.5f);

                groll.transform.SetPositionY(ShiftPosToBase.ShiftN(groll.transform.GetPositionY(),groll.transform.GetAbsScaleY(),-0.01f));
            }
        }),

        new SceneObjectPatch("Bay_Pirate_Intro", "Cutscene Group", delegate(GameObject gameObject, PatchParam param)
        {
            Transform pirates = gameObject.transform.Find("Pirates");

            foreach(var pirate in pirates.GetChildren())
            {
                if(!pirate.name.StartsWith("Bay")) continue;

                string name = CuteRandoCore.CullName(pirate.name, removeSuffix: "Cutscene");
                float magicNumber = 0f;

                switch(name)
                {
                    case "Bay Pirate Hulk":
                        magicNumber = -0.03888f;
                        break;

                    case "Bay Pirate Cannon":
                        magicNumber = -0.01745f;
                        break;

                    case "Bay Pirate Crab":
                        magicNumber = -0.0177f;
                        break;

                    case "Bay Pirate Hookshot":
                        magicNumber = -0.013f;
                        break;

                    default:
                        continue;
                }

                Instance.SetSize(pirate, name);

                pirate.transform.SetPositionY(ShiftPosToBase.ShiftN(pirate.transform.GetPositionY(),pirate.transform.GetAbsScaleY(), magicNumber));
            }
        }),

        new SceneObjectPatch("Bay_Island_Basement_boss", "Boss Scene", delegate(GameObject gameObject, PatchParam param)
        { // The head contains the HealthManager, so we need to readjust things by hand
            Transform body = gameObject.transform.Find("Blue Whale Boss");
            Transform head = gameObject.transform.Find("Blue Whale Boss/Sorting Group/Head");
            float scale = head.GetAbsScaleY();
            head.SetScale2D(Vector2.one);
            body.SetScale2D(new(body.GetScaleX() * scale, scale));
            AdjustChildren(body.gameObject, body.name);
            FixDeathScales(body.gameObject);
        }),
    ];
}