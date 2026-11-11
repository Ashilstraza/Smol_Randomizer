using HarmonyLib;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using Smol_Randomizer.Patchers;
using Smol_Randomizer.Patchers.Enemy;
using Smol_Randomizer.Patchers.FSM_Actions;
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
    private static readonly List<IFSMPatch> enemyFSMPatches = new()
    {
#region Many Places

    #region Pilgrims

        new StatePatch([   // pilgrim_behaviour - Init
                                "Pilgrim 01 Judge Buddy",
                                "Pilgrim StaffWielder",
                                "Pilgrim 01 Song",
                                "Pilgrim 02 Song"],
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "pilgrim_behaviour"),

        new StatePatch([   // Control - Init
                                "Pilgrim Hiker",
                                "Pilgrim BellThrower",
                                "Pilgrim Moss Spitter",
                                "Pilgrim Fisher Enemy",
                                "Pilgrim 03 Song",
                                "Pilgrim 04 Song",
                                "Song Pilgrim Maestro"],
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "Control"),

        new StatePatch([   // Attack - Init
                                "Pilgrim 05",
                                "Pilgrim Stomper Song",
                                "Song Pilgrim 03"],
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "Attack"),

        new StatePatchSet("Pilgrim 01",
            [new StatePatch("",    // Pilgrim 01 drops from celing in Wanderer Chapel
                "Drop Pause",
                ShiftToBaseDelegate(reverseY: true)),
            new StatePatch("",
                "Init",
                ShiftToBaseDelegate())
            ],
            fsmName: "pilgrim_behaviour"),

        new StatePatchSet("Pilgrim 02", // Pilgrim 02 exists
            [
                new StatePatch("",
                    ["Init", "Dormant"],
                    ShiftToBaseDelegate()),
                new StatePatch("", // Fix for squish and scale
                    ["Roll Bounce","Attack Bounce"],
                    delegate (FsmState state, object[] param)
                    {
                        FsmFloat yScale = state.Fsm.Variables.FloatVariables.FirstOrDefault(var => var.Name.Equals("Y Scale"));
                        FsmFloat ySquash = state.Fsm.Variables.FloatVariables.FirstOrDefault(var => var.Name.Equals("Y Squash"));

                        if(yScale == null){
                            yScale = new("Y Scale")
                                {
                                    UseVariable = true,
                                    Value = ((GameObject)param[0]).transform.GetScaleY()
                                };
                            state.Fsm.Variables.FloatVariables = state.Fsm.Variables.FloatVariables.AddToArray(yScale);
                            state.Fsm.Variables.AddVariableLookup(yScale);
                        }

                        if(ySquash == null)
                        {
                            ySquash = new("Y Squash")
                                {
                                    UseVariable = true
                                };
                            state.Fsm.Variables.FloatVariables = state.Fsm.Variables.FloatVariables.AddToArray(ySquash);
                            state.Fsm.Variables.AddVariableLookup(ySquash);
                        }

                        FsmStateAction[] newActionArray = new FsmStateAction[state.Actions.Length + 1];
                        int i = 0;

                        // Iterate over each action to modify or insert
                        foreach(var action in state.Actions)
                        {
                            if(action.GetType().Equals(typeof(GetScale)))
                            {
                                ((GetScale)action).yScale = yScale;

                                FloatOperator fo = new()
                                {
                                    float1 = yScale,
                                    float2 = 0.8f,
                                    operation = FloatOperator.Operation.Multiply,
                                    storeResult = ySquash
                                };

                                newActionArray[i++] = action;
                                newActionArray[i++] = fo;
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
                    delegate (FsmState state, object[] param)
                    {
                        SetScale setScale = (SetScale)state.Actions.Where(action => action.GetType().Equals(typeof(SetScale))).First();
                        setScale.y = state.Fsm.Variables.FloatVariables.FirstOrDefault(var => var.Name.Equals("Y Scale")) ?? ((GameObject)param[0]).transform.GetAbsScaleX();
                    },
                    fsmName: "Attack"),
            ],
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim 03", // Pilgrin 03 is too short and clips under sometimes
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.01f),
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim 04", // Pilgrin 04 has no collider in Wanderer Chapel before ambush
            "Init",
            ShiftToBaseDelegate(backupSize: new(1.1094f, 1.8125f)),
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim Fly",
            "Start Check",
            ShiftToBaseDelegate(),
            fsmName: "Control"),

        new StatePatch("Pilgrim Bellthrower Fly",
            "Wall Cling",
            ShiftToBaseDelegate(rotateAdjust: 90f, magicNumber: 0.009856f),
            fsmName: "Control"),

        new StateActionPatch("Song Pilgrim 03",
            "Move Start",
            typeof(RandomFloat),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.x, "both"))),
            fsmName: "Attack"),

        new StatePatch("Song Pilgrim 01",
            "Init",
            delegate(FsmState state, object[] param)
            {
                if(((GameObject)param[0]).scene.name.Equals("Hang_04_boss")) // One in the HHG falls through the floor at minimum size
                    ShiftToBaseDelegate(magicNumber: -0.02f)(state, param);
                else
                    ShiftToBaseDelegate()(state, param);
            },
            fsmName: "Attack"),

        new StatePatch("Pilgrim 03 Understore",
            ["Init", "Dormant"],
            delegate (FsmState state, object[] param)
            {
                if(((GameObject)param[0]).scene.name.Equals("Under_10"))
                    ShiftToBaseDelegate(magicNumber: -0.012f)(state, param);
                else
                    ShiftToBaseDelegate()(state, param);
            },
            fsmName: "pilgrim_behaviour"),

        new StatePatch("Pilgrim Staff Understore",
            ["Init", "Falling"],
            delegate (FsmState state, object[] param)
            {
                if(((GameObject)param[0]).scene.name.Equals("Under_10"))
                    ShiftToBaseDelegate(magicNumber: -0.023f)(state, param);
                else
                    ShiftToBaseDelegate()(state, param);
            },
            fsmName: "pilgrim_behaviour"),

        new StateActionPatch("Pilgrim Staff Understore",
            "Jump",
            typeof(RandomFloatEither),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RandomFloatEither, new(DelegateValueTarget.AxisDirections.x, "value1"))),
            fsmName:"Attack"),

    #endregion Pilgrims

        new StatePatch([   // Control - Init
                                // Bone Bottom & Marrow
                                "Bone Crawler",
                                "Bone Goomba",
                                "Bone Goomba Large",
                                "Bone Thumper",
                                // Hunter's March & Far Fields
                                "Bone Hunter",
                                "Bone Hunter Child",
                                "Bone Hunter Tiny",
                                // Greymoor
                                "Farmer Scissors",
                                "Farmer Centipede",
                                "Farmer Catcher",
                                "Mite",
                                "Crowman",
                                "Crowman Dagger",
                                "Crowman Dagger Juror",
                                // Sinner's Road
                                "Dustroach",
                                "Dustroach Caged",
                                // Blasted Steps & Sands of Karak
                                "Coral Spike Goomba",
                                // Bilewater
                                "Swamp Goomba",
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
                                // Many Places
                                "Mite Heavy",
                                "Rosary Thief",
                                "Understore Mite Giant",
                            ],
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "Control"),

        new StatePatch([   // Control - Init - Rotate 180
                                // Shellwood
                                "Shellwood Goomba Flyer",
                                // Many Places
                                "Citadel Bat",],
            "Init",
            ShiftToBaseDelegate(rotateAdjust: 180f),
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
                                "Coral Goomba M", // Constrain set in FSM to height after init
                                "Coral Goomba L", // Constrain set in FSM to height after init
                                ],
            "Init",
            ShiftToBaseDelegate(),
            fsmName:  "Behaviour"),

        new StateActionPatch("Rhino",// TODO: check
            ["Charge Down", "Charge Up"],
            typeof(RayCast2dV2),
             ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StatePatch("Blade Spider",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.014f),
            fsmName: "Behaviour"),

        new StatePatch("Blade Spider Hang",
            "Init",
            ShiftToBaseDelegate(reverseY: true),
            fsmName: "Behaviour"),

        new StateActionPatch("Mite Heavy",
            "Set Bot",
            typeof(FloatAdd),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatAdd, new(DelegateValueTarget.AxisDirections.y))),
            fsmName: "Control"),
#endregion Many Places

#region Weavenests

         new StatePatch("Weaver Servitor",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.0055f),
            fsmName: "Control"),

         new StatePatch("Weaver Servitor Large",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.022f),
            fsmName: "Control"),
#endregion Weavenests

#region Moss Grotto & Mosshome

        new StatePatch("MossBone Crawler",
            "Init",
             ShiftToBaseDelegate(),
            fsmName: "Noise Reaction"),

        new StatePatch("Aspid Collector",
            "Init",
            ShiftToBaseDelegate(rotateAdjust: 90f, magicNumber: -0.004f, skipRaycast: true),
            fsmName: "Control"),

        new StatePatch("Pilgrim Moss Spitter",
            "Init",
            ShiftVarDelegate([new("Min Jump Distance", CallOnce: true)]),
            fsmName: "Control"),

        new StateActionPatch("Mossbone Mother",
            "Swoop",
            typeof(FloatOperator),
            delegate(FsmStateAction action, object[] param)
            {
                if(((FloatOperator)action).float1.Name.Equals("Swoop X Speed"))
                    ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float1")){
                        ScaleWithObject = false })(action, param);
            },
            fsmName: "Control"),
#endregion Moss Grotto & Mosshome

#region Bone Bottom & Marrow
        new StatePatch("Bone Beast",
            "Init",
            ShiftVarDelegate([  new("Ground Y", -0.03f, true),
                                new("Submerge Y", 0.16f, true)]),
            fsmName: "Control"),

        new FSMPatch("Bone Beast Corpse", // Does not have a HealthManager, patch it via fsm patcher
            delegate(PlayMakerFSM fsm, object[] param)
            {
                ConstrainPatchDelegate(new(){yMin = -0.03f, yMinShiftToBase = true }, ["Bone_05_boss"])((GameObject)param[0], [param[1]]);
            },
            fsmName: "Death"),

        new StatePatch("Skull King",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.025f),
            fsmName: "Behaviour"),

#endregion Bone Bottom & Marrow

#region Wormways

        new StatePatch("Bone Worm", // Burrow height after drop
            "Position",
            ShiftVarDelegate([new("Ground Y")]),
            fsmName: "Control"),

        new StatePatch("Crypt Worm", // unburrow point
            ["Static Ready", "Ambush Ready"],
            ShiftToBaseDelegate(magicNumber: -0.004f),
            fsmName: "Control"),

        new StatePatch("Roof Crab",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.039928f, reverseY: true),
            fsmName: "Control"),
#endregion Wormways

#region Deep Docks
        new StatePatch("Dock Flyer",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.015f, skipRaycast: true),
            fsmName: "Behaviour"),

        new StatePatchSet("Dock Worker", // Halt velocity and shift
            [new("Dock Worker",
                "Init",
                ShiftToBaseDelegate(),
                fsmName: "Behaviour"),
            new("Dock Worker",
                "Start Dig",
                delegate(FsmState action, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];

                    if ((enemy.name.Equals("Dock Worker (1)") && enemy.scene.name.Equals("Bone_East_03")) || // Several workers spawn too close to coals
                        (enemy.name.Equals("Dock Worker (5)") && enemy.scene.name.Equals("Dock_02b")) ||
                        (enemy.name.Equals("Dock Worker") && enemy.scene.name.Equals("Dock_03")))
                        ShiftToBaseDelegate(rotateAdjust: 90f, skipRaycast: true, magicNumber: -0.01f)(action, param);
                    else
                        ShiftToBaseDelegate(rotateAdjust: 90f, skipRaycast: true, magicNumber: -0.02f)(action, param);
                },
                fsmName: "Behaviour"),
            new("Dock Worker", // Signis & Gronn fight intro
                "Idle",
                ShiftToBaseDelegate(),
                fsmName: "Control")]),

        new StatePatch("Tar Slug Huge", // Most have placement issues requiring a stack of ifs
            "Init",
            delegate(FsmState action, object[] param)
            {
                GameObject enemy = (GameObject)param[0];
                float magic = 0f;

                if (enemy.scene.name.Equals("Dock_11"))
                {
                    if(enemy.name.Equals("Tar Slug Huge (2)"))
                        magic = -0.025f;
                    else if(enemy.name.Equals("Tar Slug Huge (5)") ||
                            enemy.name.Equals("Tar Slug Huge (6)") ||
                            enemy.name.Equals("Tar Slug Huge (7)"))
                        magic = -0.02f;
                    else if(enemy.name.Equals("Tar Slug Huge (4)"))
                        magic = -0.01f;
                }

                ShiftToBaseDelegate(magicNumber: magic)(action, param);
            },
            fsmName: "Control"),

#endregion Deep Docks

#region Hunters March & Far Fields

        new StateActionPatch("Bone Hunter Buzzer",
            "Roost Start",
            typeof(FloatAdd),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatAdd, new(DelegateValueTarget.AxisDirections.x))),
            fsmName: ""),

        new StatePatch("Bone Hunter Fly",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.015f, skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatch(["Bone Hunter Fly", "Bone Hunter Fly Chief"],
            "Dthrust",
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y))),
            fsmName: "Control"),

        new StateActionPatch("Bone Hunter Fly Chief",
            "Charge",
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x))),
            fsmName: "Control"),

        new StatePatch("Bone Hunter Fly Chief",
            "Init",
            ShiftToBaseDelegate(backupSize: new(3.7969f, 5.6406f), magicNumber: -0.0312f),
            fsmName: "Control"),

        new StatePatchSet("Hunter Queen Boss",
            [new("",
                "Init",
                ShiftVarDelegate([new("Land Y", -0.0233f, true)])),
            new("",
                "BG Dance",
                ShiftToBaseDelegate(atStart: false, backupSize: new(1.125f, 4.2813f))),
            ],
            fsmName: "Control"),

#endregion Hunters March & Far Fields

#region Greymoor
        new StateActionPatch("Farmer Scissors", // Fixes distance check
            "Do Step",
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StateActionPatch("Farmer Scissors", // Cut up end check
            "Cut Through U",
            typeof(RayCast2dV2),
            delegate(FsmStateAction action, object[] param)
            {
                RayCast2dV2 rc2dv2 = (RayCast2dV2)action;
                GameObject enemy = (GameObject)param[0];
                float height = enemy.GetComponent<BoxCollider2D>()?.size.y ?? 2.5837f;

                float newDistance = (rc2dv2.distance.Value - height) + height * enemy.transform.GetAbsScaleY();
                rc2dv2.distance.Value = newDistance;
            },
            fsmName: "Control"),

        new StateActionPatch("Farmer Centipede", // Fixes distance check
            "Idle Chase",
            typeof(DistanceWalk),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.DistanceWalk, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            fsmName: "Control"),

        new StatePatch("FlyAway Crow",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject crow = (GameObject)param[0];

                string name = CuteRandoCore.CullName((string)param[1]);

                Instance.RandomizeSize(false, crow.transform);
                AdjustChildren(crow, name);

                ShiftToBaseDelegate(backupSize: new(0.99f, 1.3624f), magicNumber: -0.01f)(state, param);
            },
            fsmName: "Control"),

        new FSMPatch(["Crowman Juror Crowd Idle", "Crowman Juror Crowd Rest"],
            delegate (PlayMakerFSM fsm, object[] param)
            {
                Instance.RandomizeSize(false, ((GameObject)param[0]).transform);
            },
            fsmName: "Control"),

        new StateActionPatch(["Crowman", "Crowman Juror"], // Fixes scale issues
            "Start Rest",
            typeof(RandomFloatEither),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RandomFloatEither, new(DelegateValueTarget.AxisDirections.x, "both"))),
            fsmName: "Control"),

        new StatePatch("Crowman Juror",
            "Init",
            ShiftToBaseDelegate(backupSize: new(1.2188f, 2.7656f)),
            fsmName: "Control"),

        new StateActionPatch(["Crow", "Crowman Juror Tiny"], // Fix Swoop
            "Swoop Down",
            typeof(FloatOperator),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float1")){
                ScaleWithObject = false }),
            fsmName: "Behaviour"),

        new StateActionPatchSet("Vampire Gnat",
            [new("",
                "Active",
                typeof(FloatOperator),
                delegate(FsmStateAction action, object[] param)
                {
                    FloatOperator fo = (FloatOperator)action;

                    if(fo.operation != FloatOperator.Operation.Subtract) return;

                    GameObject enemy = (GameObject)param[0];

                    if(enemy.transform.GetAbsScaleY() > 1) return;

                    fo.float2.Value += enemy.GetComponent<BoxCollider2D>().size.y * enemy.transform.GetAbsScaleY();
                },
                fsmName:"Y Control"),
            new("",
                "Charge",
                typeof(FloatMultiply),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatMultiply, new(DelegateValueTarget.AxisDirections.x)))),
            new("",
                "Slash Dive",
                typeof(FloatOperator),
                delegate(FsmStateAction action, object[] param)
                {
                    FloatOperator fo = (FloatOperator)action;

                    if (fo.float2.Value !=2 )return;

                    GameObject enemy = (GameObject)param[0];

                    if(enemy.transform.GetAbsScaleY() > 1) return;

                    fo.float2.Value += (1-enemy.transform.GetAbsScaleY()) * enemy.GetComponent<BoxCollider2D>().size.y;
                })
            ],
            fsmName: "Control"),

#endregion Greymoor

#region Wisp Thicket
        new StatePatch("Farmer Wisp",
            "State",
            ShiftToBaseDelegate(),
            fsmName: "Control"),

        new StateActionPatch("Farmer Wisp",
            "Tele Pos",
            typeof(Vector2AddXY),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.Vector2AddXY, new(DelegateValueTarget.AxisDirections.y)){
                ScaleWithObject = false})),

#endregion Wisp Thicket

#region Bellways

        new StateActionPatch("Bell Goomba",
            ["Set To Ground","Set To Wall L", "Set To Wall R", "Set To Roof"],
            typeof(Translate),
            delegate(FsmStateAction action, object[] param)
            {
                GameObject gameObject = (GameObject)param[0];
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
            delegate(FsmStateAction action, object[] param)
            {
                ((CheckXPosition)action).everyFrame = false;
            },
            fsmName: "Control"),

        new StatePatch("Spinner Boss",
            "Dormant",
            ShiftVarDelegate([new("Ground Y", -0.04f, true)]),
            fsmName: "Control"),

        new StateActionPatchSet("Spinner Boss",
            [new("",
                ["Close Pos Low", "Set Scream", "Set Strum Shot", "Set Chase Slam"],
                typeof(RandomFloat),
                ShiftNDelegate(new(ShiftNSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.y, "both")){
                    MagicNumber = -0.04f})),
            new("",
                ["DashSlash Aim L", "DashSlash Aim R"],
                typeof(SetPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.04f})),
            new("",
                "Set Scuttle",
                typeof(SetPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.04f}))
            ],
            fsmName: "Control"),

#endregion Bellways

#region Shellwood

        new StatePatch("Shellwood Goomba Flyer",
            "Init",
            ShiftToBaseDelegate(rotateAdjust: 180f),
            fsmName: "Control"),

        new StatePatch("Shellwood Goomba",
            "Init",
            delegate(FsmState action, object[] param)
            {
                GameObject enemy = (GameObject)param[0];
                if (enemy.scene.name.Equals("Shellwood_01") && enemy.name.Equals("Shellwood Goomba (2)"))
                    ShiftToBaseDelegate(rotateAdjust: 180f)(action, param);
                else
                    ShiftToBaseDelegate()(action, param);
            },
            fsmName: "Control"),

        new StatePatch("Bloom Puncher",
            "Init",
            delegate(FsmState action, object[] param)
            {
                GameObject enemy = (GameObject)param[0];
                if (enemy.scene.name.Equals("Shellwood_10") && enemy.name.Equals("Bloom Puncher"))
                    enemy.transform.position = new(
                        enemy.transform.position.x + 0.5f,
                        enemy.transform.position.y + (0.2f * (enemy.transform.GetAbsScaleY())));

                ShiftToBaseDelegate(rotateAdjust: 270f, skipRaycast: true)(action, param);
            },
            fsmName: "Control"),

        new StatePatch("Stick Insect Charger", // Shellwood_20 stick insect doesn't start with a collider
            "Init",
            ShiftToBaseDelegate(backupSize: new(1.8438f, 1.9375f)),
            fsmName: "Behaviour Base"),

        new StatePatch("Stick Insect Flyer",
            "Init",
            ShiftToBaseDelegate(rotateAdjust: 270f, magicNumber: -0.005f),
            fsmName: "Control"),

        new StatePatch("Stick Insect",
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "Behaviour Base"),

        new StatePatch("Splinter Queen",
            "Init",
            delegate(FsmState state, object[] param)
            {
                ShiftToBaseDelegate(magicNumber: 0.01f)(state, param);
                ShiftVarDelegate([new("Ground Y", 0.0055f, true)])(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Seth",
            "Init",
            delegate(FsmState state, object[] param)
            {
                ShiftToBaseDelegate(magicNumber: -0.008024f, skipRaycast: true)(state, param);
                ShiftVarDelegate([new("Ground Y", -0.02331f, true)])(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Seth",
            "Roar Antic",
            typeof(SetPosition),
            ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.008024f}),
            fsmName: "Control"),

        new FSMPatch("Flower Queen Boss",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                var xMax = fsm.FsmVariables.FindFsmFloat("X Max");
                var xMin = fsm.FsmVariables.FindFsmFloat("X Min");
                GameObject nyleth = (GameObject)param[0];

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
            ShiftToBaseDelegate(),
            fsmName: "Control"),

        new StatePatch("Last Judge",
            "Init",
            ShiftVarDelegate([new("Ground Y", -0.042f, true)]),
            fsmName: "Control"),

        new StateActionPatchSet("Corpse Last Judge",
            [new("",
                "Fall",
                typeof(CheckYPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y, "compareTo")){
                    MagicNumber = -0.042f})),
            new("",
                "Land",
                typeof(SetPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f}))
            ],
            fsmName: "Control"),

#endregion Blasted Steps

#region Conch Driller Bosses

        new StatePatch(["Driller A", "Driller B", "Coral Conch Driller Giant Solo"],
                "Init",
                delegate(FsmState state, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];
                    bool coral_11;

                    if(enemy.scene.name.Equals("Coral_11"))
                        coral_11 = true;
                    else if(enemy.name.Equals("Coral Conch Driller Giant Solo") && enemy.scene.name.Equals("Coral_27"))
                        coral_11 = false;
                    else if(enemy.name.Equals("Driller A") && enemy.scene.name.Equals("Coral_27"))
                    {
                        ShiftVarDelegate([new("Charge Y", 0.016f, true)])(state, param);
                        return;
                    }
                    else
                        return;

                    ShiftToBaseDelegate(magicNumber: -0.042f, skipRaycast: true)(state, param);
                    ShiftVarDelegate([new("Drill Floor Y", coral_11 ? -0.0413f : -0.0416f, true),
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
                delegate(FsmStateAction action, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];

                    if(!enemy.scene.name.Equals("Coral_11") && !(enemy.name.Equals("Coral Conch Driller Giant Solo") && enemy.scene.name.Equals("Coral_27"))) return;

                    ScaleValueDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.x
                        | DelegateValueTarget.AxisDirections.y)))(action, param);
                }),
            new("", // Confly 1 & 2
                ["Emerge 1 D", "Emerge 1 L", "Emerge 1 R", "Emerge 1 U"],
                typeof(AnimatePositionBy),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy){
                    OnlyTall = true})),
            new("", // Vanilla bugfix for wrong velocity direction, Conchfly 1
                "Emerge 2 D",
                typeof(SetVelocity2d),
                delegate(FsmStateAction action, object[] param)
                {
                    SetVelocity2d setVeocity = (SetVelocity2d)action;
                    GameObject enemy = (GameObject)param[0];

                    if(!enemy.scene.name.Equals("Coral_11")) return;

                    if(setVeocity.y.Value > 0)
                        setVeocity.y.Value *= -1;
                }),
            new("",
                "Intro R 2", // Conchfly 1
                typeof(AnimatePositionTo),
                ShiftNDelegate(new(ShiftNSetting.TargetType.AnimatePositionTo, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    Scenes =  ["Coral_11"],
                    MagicNumber = -0.042f})),
            new("",
                "Intro G 2", // Conchfly 1
                typeof(AnimatePositionTo),
                ShiftNDelegate(new(ShiftNSetting.TargetType.AnimatePositionTo, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    Scenes = ["Coral_11"],
                    MagicNumber = 0.042f})),
            new("",
                ["Intro L", "Intro R"], // Conchfly 2
                typeof(AnimatePositionBy),
                ShiftNDelegate(new(ShiftNSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f})),
            new("", // Conchfly 2 Adds
                "Set Underground",
                typeof(SetPosition2d),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = 0.042f,
                    OnlyTall = true})),
            new("",
                "M Charge Pos",
                typeof(SetPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.042f,
                    OnlyTall = true}))
            ],
            fsmName: "Control"),

        new StatePatch("Coral Conch Driller Roar",
            "Init",
            ShiftVarDelegate([new("Top Y", -0.0216f, true), new("Bot Y", 0.0216f, true)]),
            fsmName: "Control"),

        new StateActionPatch("Coral Conch Driller Roar",
            ["Shoot U", "Shoot D"],
            typeof(RayCast2dV2),
            delegate (FsmStateAction action, object[] param)
                {
                    RayCast2dV2 ray = (RayCast2dV2)action;
                    GameObject enemy = (GameObject)param[0];

                    ray.distance.Value *= enemy.transform.GetAbsScaleY() * 2;
                },
            fsmName: "Control"),

        new FSMPatch("Coral Conch Driller BG Intro",
            delegate (PlayMakerFSM fsm, object[] param)
            {
                Instance.RandomizeSize(false, ((GameObject)param[0]).transform);
            },
            fsmName: "Control"),

        #endregion Conch Driller Bosses

#region Sands of Karak & Coral Tower
        new StatePatch("Coral Conch Driller",
            "Init",
            ShiftToBaseDelegate(skipRaycast: true),
            fsmName: "Control"),

        new StateActionPatchSet("Coral Conch Driller",
            [new("",
                ["Aim D", "Antic1 D"],
                typeof(ChaseObjectVertical),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.ChaseObjectVertical, new(DelegateValueTarget.AxisDirections.y, "offset")))),
            new("",
                ["Aim F", "Antic1 L", "Antic2 R"],
                typeof(DistanceFly),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.DistanceFly, new(DelegateValueTarget.AxisDirections.y, "distance")))),
            new("",
                ["Drill In D", "Drill In L", "Drill In R"],
                typeof(AnimatePositionBy),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy))),
            new("",
                ["Emerge 1 D", "Emerge 1 L", "Emerge 1 R"],
                typeof(AnimatePositionBy),
                 ScaleValueDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy){
                    OnlyTall = true })),
            new("",
                ["Under D", "Under L", "Under R"],
                typeof(Translate),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.x | DelegateValueTarget.AxisDirections.y)))),
            new("",
                ["Under Aim D", "Under Aim L", "Under Aim R", "Shoot L", "Shoot R", "Shoot D"],
                typeof(RayCast2dV2),
                delegate (FsmStateAction action, object[] param)
                {
                    RayCast2dV2 ray = (RayCast2dV2)action;
                    GameObject enemy = (GameObject)param[0];

                    ray.distance.Value *= enemy.transform.GetAbsScaleY() * 2;
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Coral Brawler",
            [new("",
                ["Stomp Spire", "Wall Spire"],
                typeof(GetScale),
                delegate(FsmStateAction action, object[] param)
                {
                    var variables = action.Fsm.Variables;
                    FsmFloat yScale = variables.FindFsmFloat("Y Scale");

                    if(yScale == null)
                    {
                        yScale = new("Y Scale")
                        {
                            Value = 0f
                        };

                        variables.FloatVariables = variables.FloatVariables.AddToArray(yScale);
                        variables.AddVariableLookup(yScale);
                    }

                    ((GetScale)action).yScale = yScale;
                }),
            new("",
                ["Stomp Spire", "Wall Spire"],
                typeof(SetScale),
                delegate(FsmStateAction action, object[] param)
                {
                    var variables = action.Fsm.Variables;
                    FsmFloat yScale = variables.FindFsmFloat("Y Scale");

                    if(yScale == null)
                    {
                        yScale = new("Y Scale")
                        {
                            Value = 0f
                        };

                        variables.FloatVariables = variables.FloatVariables.AddToArray(yScale);
                        variables.AddVariableLookup(yScale);
                    }

                    ((SetScale)action).y = yScale;
                })
            ],
            fsmName: "Control"),

        new FSMPatch(["Stomp Spire L", "Stomp Spire R"],
            delegate(PlayMakerFSM fsm, object[] param)
            {
                GameObject obj = (GameObject)param[0];
                Transform parent = obj.transform.parent;
                BoxCollider2D parentCol = parent.gameObject.GetComponent<BoxCollider2D>();

                if(parentCol == null) return;

                float f = (obj.transform.localPosition.x.Abs() - parentCol.size.x) * obj.transform.GetAbsLossyScaleX();

                if((string)param[1] is "Stomp Spire L")
                    obj.transform.SetLocalPositionX(-parentCol.bounds.size.x - f);
                else
                    obj.transform.SetLocalPositionX(parentCol.bounds.size.x + f);
            },
            fsmName: "Control"),

        new StateActionPatch("Coral Bubble Brute",
            "Stomp Land",
            typeof(FlingObjectsFromGlobalPool),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.FlingObjectsFromGlobalPool, new(DelegateValueTarget.AxisDirections.y, "position"))),
            fsmName: "Control"),

        new FSMPatch("Coral Swimmer Small",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                GameObject enemy = (GameObject)param[0];
                if(!CuteRandoCore.CullName(enemy.transform.parent.name).Equals("Jellyfish"))
                    return;
                if(enemy.transform.localScale.y != enemy.transform.lossyScale.y)
                {
                    var multiplier = enemy.transform.localScale.DivideElements(enemy.transform.lossyScale);
                    enemy.transform.localScale = enemy.transform.localScale.MultiplyElements(multiplier);
                }
            },
            fsmName: "Control"),

        new FSMPatch("Coral Hunter", // Unused in tower
            delegate(PlayMakerFSM fsm, object[] param)
            {
                GameObject patchTarget = (GameObject)param[0];
                var groundTele = patchTarget.transform.Find("Hunter Tele Ranges/Ground Tele Y");

                groundTele.transform.SetPositionY(ShiftPosToBase.ShiftN(groundTele.transform.GetPositionY(), patchTarget.transform.GetAbsScaleY(), -0.01425f));
            },
            fsmName: "Control"),

        new StatePatch("Coral Hunter",
            "Configure Tele",
            ShiftVarDelegate([new("Tele Ground Y", -0.0189f, true)]),
            fsmName: "Control"),

#endregion Sands of Karak & Coral Tower

#region Sinner's Road & Mist
        new StatePatch("Dustroach FG",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject dustroach = (GameObject)param[0];

                string name = CuteRandoCore.CullName((string)param[1]);

                Instance.RandomizeSize(false, dustroach.transform);
                AdjustChildren(dustroach, name);

                ShiftToBaseDelegate(backupSize: new(2.6999f, 1.2145f), magicNumber: -0.01f)(state, param);
            },
            fsmName: "Control"),

        new StateActionPatch("Dustroach", // Fixes scale issues
            "ScrabbleJump Air",
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StateActionPatch("Roachfeeder Tall",
            "Watch",
            typeof(DistanceFly),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.DistanceFly, new(DelegateValueTarget.AxisDirections.x, "distance"))),
            /*delegate(FsmStateAction action, object[] param)
            {
                ((DistanceFly)action).distance.Value *= ((GameObject) param[0]).transform.GetAbsScaleX();
            },*/
            fsmName:"Control"),

        new StatePatch("Roachkeeper Chef Tiny",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject enemy = (GameObject)param[0];

                if(enemy.transform.GetAbsScaleY() >= 1f)
                    return;

                if(enemy.transform.GetAbsScaleY() < 0.8f && !enemy.name.Contains('2'))
                {
                    ShiftToBaseDelegate(magicNumber: -0.0151f, skipRaycast: true)(state, param);
                    if(enemy.name.Contains('1'))
                        enemy.transform.SetPositionY(enemy.transform.GetPositionY()+1.34f);
                    else
                        enemy.transform.SetPositionY(enemy.transform.GetPositionY()+1.2547f);
                }
                else if(enemy.name.Contains('2'))
                    ShiftToBaseDelegate()(state, param);
                else
                    ShiftToBaseDelegate(magicNumber: -0.0151f)(state, param);
            },
            fsmName: "Control"),

        new StatePatchSet("Roachkeeper Chef",
            [new("",
                "Slam In",
                delegate(FsmState state, object[] param)
                {
                    var scale = new SetScale()
                    {
                        gameObject = new()
                        {
                            GameObject = (GameObject)param[0]
                        },
                        x = 1f/((GameObject)param[0]).transform.GetAbsScaleX(),
                        y = new(){UseVariable = true},
                        z = new(){UseVariable = true},
                        vector = new(){UseVariable = true}
                    };

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;

                    for(int i = 0; i < state.Actions.Length; i++){
                        if(state.Actions[i] is FaceObjectV2)
                            newArray[j++] = scale;

                        newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                }),
            new("",
                "Spawn Blobs 2",
                delegate(FsmState state, object[] param)
                {
                    var scale = new SetScale()
                    {
                        gameObject = new()
                        {
                            GameObject = (GameObject)param[0]
                        },
                        x = ((GameObject)param[0]).transform.GetAbsScaleX(),
                        y = new(){UseVariable = true},
                        z = new(){UseVariable = true},
                        vector = new(){UseVariable = true}
                    };

                    var face = new FaceObjectV2()
                    {
                        objectA = new(){GameObject = (GameObject)param[0]},
                        objectB = FsmVariables.GlobalVariables.FindFsmGameObject("Hero"),
                        spriteFacesRight = false,
                        playNewAnimation = false,
                        newAnimationClip = "",
                        resetFrame = false,
                        pauseBetweenTurns = 0f
                    };

                    FsmStateAction[] bassAckwards = [scale, face];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                })
            ],
            fsmName: "Control"),

        new StateActionPatchSet("Phantom",
            [new("",
                "G Throw",
                typeof(FloatCompare),
                delegate(FsmStateAction action, object[] param)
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
                delegate(FsmStateAction action, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];
                    FloatCompare fc = (FloatCompare)action;

                    if(fc.float2.Value == 73.5f)
                        fc.float2.Value = 73.5f - 0.011f * (1-enemy.transform.GetAbsScaleX()) * 100;
                    else if(fc.float2.Value == 95.5f)
                        fc.float2.Value = 95.5f + 0.011f * (1-enemy.transform.GetAbsScaleX()) * 100;
                }),
            new("",
                "G Thunk",
                typeof(FloatClamp),
                delegate(FsmStateAction action, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];
                    FloatClamp fc = (FloatClamp)action;

                    fc.minValue.Value = 73.5f - 0.011f * (1-enemy.transform.GetAbsScaleX()) * 100;
                    fc.maxValue.Value = 95.5f + 0.011f * (1-enemy.transform.GetAbsScaleX()) * 100;
                })
            ],
            fsmName: "Control"),

#endregion Sinner's Road & Mist

#region Bilewater & Putrified Ducts
        new StatePatch(["Swamp Mosquito", "Swamp Mosquito Skinny"],
            "Wall Cling",
            ShiftToBaseDelegate(rotateAdjust: 270f),
            fsmName: "Control"),

        new StateActionPatch("Swamp Muckman",
            ["Stick To Floor", "Stick to Wall R", "Stick to Wall L"],
            typeof(Translate),
            delegate(FsmStateAction action, object[] param)
            {
                GameObject gameObject = (GameObject)param[0];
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

        new FSMPatch("Swamp Ductsucker",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                GameObject gameObject = (GameObject)param[0];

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
            }),

        /*new StateActionPatch("Tendril",
            "State 2",
            typeof(FloatOperator),
            delegate(FsmStateAction action, object[] param)
            {
                FloatOperator fo = (FloatOperator)action;
                var tendril = ((GameObject)param[0]);

                if(fo.storeResult.Name is ("Collider Height" or "Mid Point Y"))
                    fo.float2.Value *= tendril.transform.parent.GetScaleY();
            },
            fsmName: "Set Colliders"),

        new StatePatch("Tendril",
            "State 2",
            delegate(FsmState state, object[] param)
            {
                FsmStateAction[] actionArray = state.Actions;
                FsmStateAction[] newArray = new FsmStateAction[actionArray.Length + 1];
                var tendril = ((GameObject)param[0]);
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
            delegate(FsmState state, object[] param)
            {
                var attackDetector = ((GameObject)param[0]);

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
            ShiftToBaseDelegate(rotateAdjust: 33f, magicNumber: -0.022f),
            fsmName: "Bouncer Control"),

        new FSMPatch("Corpse Slab Fly Broodmaster",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                ConstrainPatchDelegate(new(){yMin = -0.0206f, yMinShiftToBase = true}, ["Slab_16b"])((GameObject)param[0], [param[1]]);
            },
            fsmName: "Death"),

        new StateActionPatchSet("Slab Fly Broodmother",
            [new("",
                "Entry Antic",
                typeof(SetPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    MagicNumber = 0.049f})),
            new("",
                "Burst In",
                typeof(AnimatePositionBy),
                ShiftNDelegate(new(ShiftNSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyTall = true,
                    MagicNumber = -0.0425f}))
            ],
            fsmName: "Control"),

        #endregion Slab

#region Citadel
        new StatePatch("Song Reed Grand",
            "Init",
            ShiftToBaseDelegate(backupSize: new(1.3594f, 5.8281f)),
            fsmName: "Control"),

        new StateActionPatchSet("Song Reed Grand",
            [new("",
                ["Set Cast", "Set Slash", "Set Jump Attack"],
                typeof(SetFloatValue),
                delegate(FsmStateAction action, object[] param)
                {
                    var sfv = (SetFloatValue)action;

                    if(sfv.floatVariable.Name.Equals("Max Distance"))
                        sfv.floatValue.Value *= Math.Abs(((GameObject)param[0]).transform.GetScaleX());
                }),
            new("",
                "Crawl F",
                typeof(FloatOperator),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatOperator, new(DelegateValueTarget.AxisDirections.x, "float2")))),
            new("",
                "Hop",
                typeof(FloatTestToBool),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.FloatTestToBool, new(DelegateValueTarget.AxisDirections.x, "float2")))),
            new("",
                "Stomp Land",
                typeof(Translate),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y))))
            ],
            fsmName: "Control"),

        new StatePatch("Giant Flea Cage",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject giantFlea = state.Fsm.Variables.FindFsmGameObject("Parent").Value.transform.Find("Giant Flea").gameObject;
                HealthManager? healthManager = giantFlea?.GetComponent<HealthManager>();

                if(giantFlea == null || healthManager == null) return;

                Enemy_Size_Rando.Instance.SetSize(healthManager);

                Transform? cage = ((GameObject)param[0]).transform.Find("lamp");
                Transform? cageAttachment = ((GameObject)param[0]).transform.Find("chain/Attach Joint");
                HingeJoint2D? hinge = cageAttachment?.GetComponent<HingeJoint2D>();

                if(cage == null || hinge == null) return;

                cage.SetScale2D(giantFlea.transform.GetAbsScale());
                hinge.autoConfigureConnectedAnchor = false;
            },
            fsmName: "Flea Control"),

#region GMS & Lace2

        new FSMPatchSet("Silk Boss",
            [new("",
                delegate(PlayMakerFSM fsm, object[] param)
                {
                    FsmFloat dashY = new("Dash Y")
                    {
                        Value = 0f
                    };

                    fsm.FsmVariables.FloatVariables = fsm.FsmVariables.FloatVariables.AddToArray(dashY);
                    fsm.FsmVariables.AddVariableLookup(dashY);

                    GameObject gms = (GameObject)param[0];

                    gms.transform.parent.Find("Silk_Hair").transform.localScale = new Vector3(gms.transform.GetAbsScaleX(), gms.transform.GetAbsScaleY(), 1f);
                },
                fsmName: "Attack Control"),
            new("",
                delegate(PlayMakerFSM fsm, object[] param)
                {
                    GameObject gms = (GameObject)param[0];

                    var bellStunY = fsm.FsmVariables.FindFsmFloat("Bell Stun Y");
                    bellStunY.Value = ShiftPosToBase.ShiftN(bellStunY.Value, gms.transform.GetAbsScaleY(), -0.05583f);
                },
                fsmName: "Control")
            ]),

        new StatePatchSet("Silk Boss",
            [new("",
                "Dash Attack Antic",
                delegate(FsmState state, object[] param)
                {
                    var dashvar = state.Fsm.Variables.FindFsmFloat("Dash Y");
                    ShiftGMS shift = new(){
                        GMS = (GameObject)param[0],
                        YPosition = dashvar
                    };

                    FsmStateAction[] bassAckwards = [shift];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                }),
            new("",
                "Dash Attack",
                delegate(FsmState state, object[] param)
                {
                    ShiftGMS shift = new(){
                        GMS = (GameObject)param[0],
                        YPosition = state.Fsm.Variables.FindFsmFloat("Dash Y"),
                        Antic = false
                    };

                    FsmStateAction[] bassAckwards = [shift];
                    state.Actions = bassAckwards.AddRangeToArray(state.Actions);
                })
            ],
            fsmName: "Attack Control"),

        new StateActionPatchSet("Silk Boss",
            [new("",
                "Dash Attack Antic",
                typeof(AnimateYPositionTo),
                delegate(FsmStateAction action, object[] param)
                {
                    ((AnimateYPositionTo)action).ToValue = action.Fsm.Variables.FindFsmFloat("Dash Y");
                },
                fsmName: "Attack Control"),
            new("",
                "Dash Attack",
                typeof(AnimateYPositionTo),
                delegate(FsmStateAction action, object[] param)
                {
                    ((AnimateYPositionTo)action).ToValue = action.Fsm.Variables.FindFsmFloat("Dash Y");
                },
                fsmName: "Attack Control"),
            new("",
                "Stagger Fall",
                typeof(AccelerateToY),
                delegate(FsmStateAction action, object[] param)
                {
                    var accelerate = (AccelerateToY)action;
                    var gms = (GameObject)param[0];

                    if(gms.transform.GetAbsScaleY() <= 1) return;

                    accelerate.targetSpeed.Value *= gms.transform.GetAbsScaleY();
                    accelerate.accelerationFactor.Value *= gms.transform.GetAbsScaleY();
                },
                fsmName: "Phase Control")
            ]),

        new FSMPatch(["Hand L", "Hand R"],
            delegate(PlayMakerFSM fsm, object[] param)
            {
                GameObject hand = (GameObject)param[0];

                Transform[] fingers = [];
                for(int i = 0; i < hand.transform.childCount; i++)
                {
                    var child = hand.transform.GetChild(i);
                    if(child.name.StartsWith("Finger Blade"))
                        fingers = fingers.AddToArray(child);
                }

                foreach(var finger in fingers)
                {
                    var fingerFsm = finger.GetComponents<PlayMakerFSM>().FirstOrDefault(fsm => fsm.FsmName.Equals("Control"));
                    var swipeL = fingerFsm.FsmStates.FirstOrDefault(state => state.Name.Equals("Set Swipe L"));
                    var swipeR = fingerFsm.FsmStates.FirstOrDefault(state => state.Name.Equals("Set Swipe R"));

                    foreach(var action in swipeL.Actions)
                    {
                        if(action is SetFloatValue setFloat && setFloat.floatVariable.Name.Equals("Attack Y Scale"))
                        {
                            setFloat.floatValue.Value *= finger.transform.GetAbsLossyScaleY();
                        }
                    }

                    foreach(var action in swipeR.Actions)
                    {
                        if(action is SetFloatValue setFloat && setFloat.floatVariable.Name.Equals("Attack Y Scale"))
                        {
                            setFloat.floatValue.Value *= finger.transform.GetAbsLossyScaleY();
                        }
                    }
                }
            }),

        new FSMPatch("Lace Boss2 New",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                var landY = fsm.FsmVariables.FindFsmFloat("Land Y");
                var arenaPlat = fsm.FsmVariables.FindFsmFloat("Arena Plat Bot Y");
                var teleOutFloor = fsm.FsmVariables.FindFsmFloat("Tele Out Floor");

                GameObject lace = (GameObject)param[0];

                float newY;
                if(lace.transform.GetAbsScaleY() < 1)
                    newY = ShiftPosToBase.ShiftN(landY.Value, lace.transform.GetAbsScaleY(), -0.0112f);
                else if(lace.transform.GetAbsScaleY() > 1)
                    newY = ShiftPosToBase.ShiftN(landY.Value, lace.transform.GetAbsScaleY(), -0.018f);
                else
                    return;

                float landDifference = newY - landY.Value;

                landY.Value = newY;
                if(landDifference < 0)
                    arenaPlat.Value += landDifference;
                if(landDifference > 0)
                    teleOutFloor.Value += landDifference;
            },
            fsmName: "Control"),

        new StatePatch("Lace Boss2 New",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject lace = (GameObject)param[0];

                if(lace.transform.GetAbsLossyScaleY() < 1)
                    ShiftToBaseDelegate(magicNumber: -0.0136f)(state,param);
                else if(lace.transform.GetAbsLossyScaleY() > 1)
                    ShiftToBaseDelegate(magicNumber: -0.0029f)(state,param);
            },
            fsmName: "Control"),

        new StateActionPatchSet("Lace Boss2 New",
            [new("",
                "Tele In",
                typeof(SetPosition2d),
                delegate(FsmStateAction action, object[] param){
                    GameObject lace = (GameObject)param[0];

                    if(lace.transform.GetAbsScaleY() < 1)
                        ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                            MagicNumber = -0.0145f})(action, param);
                    else if(lace.transform.GetAbsScaleY() > 1)
                        ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition2d, new(DelegateValueTarget.AxisDirections.y)){
                            MagicNumber = -0.018f})(action, param);
                }),
            new("",
                ["Downstab", "Idle", "Charge", "Hop Check", "ComboSlash 6"],
                typeof(RayCast2dV2),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.x)))),
            ],
            fsmName: "Control"),
#endregion GMS & Lace2

#region Cogwork
        new StatePatch("Song Automaton Fly",
            "Land",
            delegate(FsmState state, object[] param)
            {
                FsmStateAction[] actions = state.Actions;
                FsmStateAction[] newActionArray = new FsmStateAction[actions.Length + 1];
                int j = 0;

                for(int i = 0; i < actions.Length; i++)
                {
                    newActionArray[j++] = actions[i];
                    if(actions[i].GetType() == typeof(SetRotation))
                    {
                        newActionArray[j++] = new ShiftVar()
                        {
                            gameObject = new()
                            {
                                GameObject = (GameObject)param[0]
                            },
                            variableName = "Target Pos",
                            angleName = "Angle"
                        };
                    }
                }

                state.Actions = newActionArray;
            },
            fsmName: "Control"),

        new StatePatch("Song Automaton Goomba",
            "Init",
            ShiftToBaseDelegate(magicNumber: -0.02f),
            fsmName: "Control"),

        new StateActionPatch("Song Automaton Goomba",
            "Attack Check",
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
            fsmName: "Control"),

        new StateActionPatch(["Song Automaton 01", "Song Automaton 02", "Song Automaton Goomba"],
            ["Do Step S", "Do Step F", "Stepped"],
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
            fsmName: "Walk"),

        new StateActionPatch("Song Automaton Shield",
            ["Do Step S", "Do Step F", "Stepped"],
            typeof(RayCast2dV2),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)){
                        ScaleWithObject = false}),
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
                delegate(FsmState state, object[] param)
                {
                    string variableName;

                    if(state.Name.Equals("C Primary") || state.Name.Equals("C Secondary"))
                        variableName = "Return Pos";
                    else
                        variableName ="Tween Pos";

                    ShiftVar shift = new()
                    {
                        gameObject = new()
                        {
                            GameObject = (GameObject)param[0]
                        },
                        variableName = variableName,
                        magicNumber = -0.03189f,
                        shiftValues = [false, true, false]
                    };

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;
                    Type checkType;

                    if(state.Name.Equals("Set To Start Pos"))
                        checkType = typeof(SetPosition);
                    else
                        checkType = typeof(AnimatePositionTo);

                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        if(state.Actions[i].GetType() == checkType)
                            newArray[j++] = shift;
                        newArray[j++] = state.Actions[i];
                    }

                    state.Actions = newArray;
                }),
            new("",
                ["Set Eye Beam",
                "Stomp Slash 1",
                "Bow"],
                delegate(FsmState state, object[] param)
                {
                    GameObject enemy = (GameObject)param[0];
                    HealthManager healthManager = enemy.GetComponent<HealthManager>();
                    Vector3 originalScale = Vector3.one;
                    Vector2 backupSize = new(1.0156f, 3.8281f);
                    if (healthManager != null && !Instance.currentEnemyHealthManagers.TryGetValue(healthManager, out originalScale))
                        originalScale = Vector3.one;

                    FsmStateAction shift = new ShiftPosToBase
                    {
                        gameObject = new()
                        {
                            GameObject = enemy
                        },
                        backupSize = backupSize,
                        magicNumber = -0.03189f,
                        originalScale = originalScale,
                        skipRaycast = true,
                        overrideAdjusted = true
                    };

                    FsmStateAction[] newArray = new FsmStateAction[state.Actions.Length+1];
                    int j = 0;

                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        if( i > 1 && state.Actions[i-1].GetType() == typeof(SetPositionToObject))
                            newArray[j++] = shift;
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
                ShiftNDelegate(new(ShiftNSetting.TargetType.SetPosition, new(DelegateValueTarget.AxisDirections.y)){
                    MagicNumber = -0.03189f })),
            new("",
                "Stun Fall",
                typeof(CheckYPosition),
                ShiftNDelegate(new(ShiftNSetting.TargetType.CheckYPosition, new(DelegateValueTarget.AxisDirections.y, "compareTo")){
                    MagicNumber = -0.03189f}))
            ],
            fsmName: "Control"),

#endregion Cogwork

#region High Halls

        new StatePatch("Song Administrator",
            "Init",
            delegate(FsmState state, object[] param)
            {
                var enemy = (GameObject)param[0];
                var enemyName = enemy.name;
                var scene = enemy.scene.name;
                if ((scene.Equals("Hang_08") && enemyName.Equals("Song Administrator (1)"))
                || (scene.Equals("Hang_03") && enemyName.Equals("Song Administrator")))
                    ShiftToBaseDelegate(magicNumber: -0.02f, skipRaycast: true)(state, param);
                else
                    ShiftToBaseDelegate(rotateAdjust: 270f)(state, param);
            },
            fsmName: "Control"),

         new StatePatch("Song Knight",
            "Init",
            ShiftToBaseDelegate(),
            fsmName: "Control"),

#endregion High Halls

#region Library

        new StatePatch("Scholar",
            "Init",
            delegate(FsmState state, object[] param)
            {
                var enemy = (GameObject)param[0];
                var scene = enemy.scene.name;

                if(scene.Equals("Library_02"))
                    ShiftToBaseDelegate(magicNumber: -0.015f)(state, param);
                else if(scene.Equals("Library_14"))
                    ShiftToBaseDelegate(rotateAdjust: 180f, magicNumber: -0.02f)(state, param);
                else
                    ShiftToBaseDelegate(rotateAdjust: 180f)(state, param);
            },
            fsmName: "Control"),

        new StatePatch("Hiding Song Acolyte",
            "Init",
            delegate(FsmState action, object[] param)
            {
                GameObject acolyte = (GameObject)param[0];

                string name = CuteRandoCore.CullName((string)param[1]);

                Instance.RandomizeSize(false, acolyte.transform);
                AdjustChildren(acolyte, name);

                ShiftToBaseDelegate(backupSize: new(0.7904f, 2.747f), magicNumber: -0.01f)(action, param);
            },
            fsmName: "Control"),

        new StatePatchSet("Song Scholar Acolyte",
            [new("",
                [   "Voluntary Sing",
                    "Sleep",
                    "Walk Start Frame",
                    "Church BG",
                    "Popup Ready"],
                ShiftToBaseDelegate()),
            new("",
                "Wall Idle",
                ShiftToBaseDelegate(rotateAdjust:270f)),
            new("",
                "Roof Idle",
                ShiftToBaseDelegate(rotateAdjust:180f))
            ],
            fsmName: "Control"),

        new StatePatch(["Trobbio", "Tormented Trobbio"],
            "Init",
            delegate(FsmState state, object[] param)
            {
                float magicNumber = -0.03f;
                ShiftVar shiftFloorY = new()
                {
                    gameObject = new()
                    {
                        GameObject = (GameObject)param[0]
                    },
                    variableName = "Floor Y",
                    magicNumber = magicNumber,
                    callOnce = true
                };

                // Fix graphical issue when Trobbio spawns with a negative x scale
                SetScale setTrapdoorL = new()
                {
                    gameObject = new()
                    {
                        GameObject = state.Fsm.Variables.FindFsmGameObject("Trapdoor L"),
                        OwnerOption = OwnerDefaultOption.SpecifyGameObject
                    },
                    x = 1f,
                    y = new()
                    {
                        UseVariable = true,
                    },
                    z = new()
                    {
                        UseVariable = true,
                    },
                    vector = new()
                    {
                        UseVariable = true,
                    },
                    everyFrame =false,
                    lateUpdate = true
                };

                SetScale setTrapdoorR = new()
                {
                    gameObject = new()
                    {
                        GameObject = state.Fsm.Variables.FindFsmGameObject("Trapdoor R"),
                        OwnerOption = OwnerDefaultOption.SpecifyGameObject
                    },
                    x = -1f,
                    y = new()
                    {
                        UseVariable = true,
                    },
                    z = new()
                    {
                        UseVariable = true,
                    },
                    vector = new()
                    {
                        UseVariable = true,
                    },
                    everyFrame =false,
                    lateUpdate = true
                };

                ShiftToBaseDelegate(magicNumber: magicNumber, skipRaycast: true)(state, param);

                state.Actions = state.Actions.AddRangeToArray([shiftFloorY, setTrapdoorL, setTrapdoorR]);
            },
            fsmName: "Control"),

        new StateActionPatch(["Trobbio", "Tormented Trobbio"],
            ["Enter 1", "Flurry Shot", "Appear 1"],
            typeof(SetPositionToObject),
            delegate(FsmStateAction action, object[] param)
            {
                SetPositionToObject spto = (SetPositionToObject)action;

                if(spto.yOffset.Value != -2.93f)
                    return;

                spto.yOffset.Value = 13.3f - ShiftPosToBase.ShiftN(16.34f, Math.Abs(((GameObject)param[0]).transform.GetScaleY()), -0.03f);
            },
            fsmName: "Control"),

#endregion Library

#endregion Citadel

#region Underworks
        new StateActionPatch("Understore Small",
            ["Attack Pt1", "Flurry 2", "Flurry 8"],
            typeof(SetVelocityByScale),
            ScaleValueDelegate(new(ScaleValueSetting.TargetType.SetVelocityByScale, new(DelegateValueTarget.AxisDirections.x, "speed")){
                ScaleWithObject = true}),
            /*delegate(FsmStateAction action, object[] param)
            {
                SetVelocityByScale scaler = (SetVelocityByScale)action;

                scaler.speed.Value *= Math.Abs(((GameObject)param[0]).transform.GetScaleX());
            })*/
            fsmName: "Behaviour"),

        new StatePatchSet("Understore Poker",
            [new("",
                "Rest Wall",
                ShiftToBaseDelegate(rotateAdjust: 270f, magicNumber: -0.004f, skipRaycast: true)),
            new("",
                ["Start Work", "Sleep"],
                ShiftToBaseDelegate(magicNumber: -0.015f, skipRaycast: true))
            ],
            fsmName:"Control"),
        new StateActionPatchSet("Understore Poker",
            [new("",
                "Position",
                typeof(FloatTestToBool),
                delegate(FsmStateAction action, object[] param)
                {
                    FloatTestToBool test = (FloatTestToBool)action;

                    if(test.float2.Value == 5.25f)
                    {
                        test.float2.Value *= Math.Abs(((GameObject)param[0]).transform.GetScaleX());
                    }
                }),
            new("",
                "Position",
                typeof(DistanceFly),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.SetVelocityByScale, new(DelegateValueTarget.AxisDirections.x, "distance")))),
                /*delegate(FsmStateAction action, object[] param)
                {
                    DistanceFly distanceFly = (DistanceFly)action;

                    distanceFly.distance.Value *= Math.Abs(((GameObject)param[0]).transform.GetScaleX());
                })*/
            ],
            fsmName: "Control"),

        new StatePatchSet("Understore Thrower",
            [new("",
                ["Rest Wall", "Rest Wall Work"],
                ShiftToBaseDelegate(rotateAdjust: 270f, magicNumber: -0.01f, skipRaycast: true)),
            new("",
                "Rest Ground",
                ShiftToBaseDelegate(skipRaycast: true))
            ],
            fsmName:"Control"),

        new StatePatchSet("Understore Heavy",
            [new("",
                ["Battle Dormant", "Sleeping", "Start Pray", "Start Work"],
                ShiftToBaseDelegate()),
            new("",
                "Drop Wait",
                ShiftToBaseDelegate(magicNumber: -0.01f))
            ],
            fsmName:"Behaviour"),

        new StateActionPatchSet("Understore Heavy",
            [new("",
                "Choice",
                typeof(RayCast2dV2),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.RayCast2dV2, new(DelegateValueTarget.AxisDirections.y)))),
            new("",
                "Jump",
                typeof(RandomFloat),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.RandomFloat, new(DelegateValueTarget.AxisDirections.x, "both")))),
                /*delegate(FsmStateAction action, object[] param)
                {
                    RandomFloat randomFloat = (RandomFloat)action;
                    float scale = Math.Abs(((GameObject)param[0]).transform.GetScaleX());

                    randomFloat.min.Value *= scale;
                    randomFloat.max.Value *= scale;
                })*/
            ],
            fsmName: "Behaviour"),

#endregion Underworks

#region Abyss
        new StatePatch("Abyss Crawler",
            "Check",
            ShiftToBaseDelegate(),
            fsmName: "Fall"),

        new FSMPatch("Gloomfly Cocoon S",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                var cocoon = ((GameObject)param[0]);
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

        new FSMPatch("Gloomfly Cocoon L",
            delegate(PlayMakerFSM fsm, object[] param)
            {
                var cocoon = ((GameObject)param[0]);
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
#endregion Abyss

#region Verdania
        new StatePatch("Grasshopper Slasher",
            "Init",
            ShiftToBaseDelegate(backupSize: new(1.0938f, 2.7656f)),
            fsmName: "Control"),

        new StatePatch("Grasshopper Slasher Crowd",
            "Init",
            delegate(FsmState state, object[] param)
            {
                if(((GameObject)param[0]).transform.parent.GetAbsScaleY() < 1)
                    ShiftToBaseDelegate(backupSize: new(1.0938f, 2.7656f), magicNumber: 0.07f, skipRaycast: true)(state, param);
            },
            fsmName: "Control"),

        new StateActionPatchSet("Grasshopper Slasher Crowd",
            [new("",
                "Init",
                typeof(Vector3AddXYZ),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.Vector3AddXYZ, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            new("",
                "Init",
                typeof(Translate),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            ],
            fsmName: "Control"),

        new StatePatch("Grasshopper Slasher Intro",
            "Init",
            delegate(FsmState state, object[] param)
            {
                GameObject enemy = (GameObject)param[0];
                if(enemy.transform.GetAbsScaleY() < 1)
                {
                    if(enemy.name.Contains("3") || enemy.name.Contains("6") || enemy.name.Contains("5")) // Front three
                        ShiftToBaseDelegate(backupSize: new(1.0938f, 2.7656f), magicNumber: -0.04f, skipRaycast: true)(state, param);
                    else
                        ShiftToBaseDelegate(backupSize: new(1.0938f, 2.7656f), skipRaycast: true)(state, param);
                }
            },
            fsmName: "Control"),

        new StateActionPatchSet("Grasshopper Slasher Intro",
            [new("",
                "Init",
                typeof(Translate),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.Translate, new(DelegateValueTarget.AxisDirections.y)){
                    UseParent = true,
                    OnlyShort = true,
                    ScaleWithObject = true})),
            new("",
                "Get Up",
                typeof(AnimatePositionBy),
                ScaleValueDelegate(new(ScaleValueSetting.TargetType.AnimatePositionBy, new(DelegateValueTarget.AxisDirections.y)){
                    OnlyShort = true}))
            ],
            fsmName: "Control"),

#endregion Verdania
    };

    /// <summary>Dictionary containing various enemy non-FSM patches</summary>
    private static readonly List<IEnemyObjectPatch> enemyObjectPatches =
    [
        new EnemyObjectPatch("Bone Hunter",
            ConstrainPatchDelegate(new(){yMin = 18.385f}, ["Memory_Ant_Queen"])),

        new EnemyObjectPatch("Lace Boss1",
            ConstrainPatchDelegate(new(){yMin = 6.38f}, ["Bone_East_12"])),

        new EnemyObjectPatch("Bone Flyer Giant", // fix arena bounds
            ConstrainPatchDelegate(new(){xMin = 39f, xMax=66f}, ["Ant_19"])),

        new EnemyObjectPatch("Hunter Queen Boss",
            ConstrainPatchDelegate(new()
                {xMin = -0.002864f, xMinShiftToBase = true,
                 xMax = 0.005148f, xMaxShiftToBase = true,
                 yMin = -0.02987f, yMinShiftToBase = true
                }, ["Memory_Ant_Queen"])),

        new EnemyObjectPatch("Slab Fly Small Fresh",
            delegate(GameObject patchTarget, object[] param)
            {
                var deathEffects = patchTarget.GetComponent<EnemyDeathEffectsRegular>();

                if(deathEffects == null) return;

                CuteRandoCore.TraverseCreator(deathEffects, "corpseMatchesEnemyScale").SetValue(true);
            }),

        new EnemyObjectPatch("Seth",
            delegate(GameObject seth, object[] param)
            {
                ConstrainPatchDelegate(new(){yMin = -0.0115f, yMinShiftToBase = true}, ["Shellwood_22"])(seth, param);

                BoxCollider2D aboveRange = seth.transform.Find("Above Range").GetComponent<BoxCollider2D>();
                BoxCollider2D sethCollider = seth.GetComponent<BoxCollider2D>();
                float sethHeight = sethCollider.size.y * seth.transform.GetAbsScaleY();
                if(seth.transform.GetAbsScaleY() < 1f)
                {
                    aboveRange.size = aboveRange.size with {y = aboveRange.size.y + (sethCollider.size.y - sethHeight) / 4 };
                    aboveRange.offset = aboveRange.offset with {y = aboveRange.offset.y - (sethCollider.size.y - sethHeight) / 4 };
                }
            }),

        new EnemyObjectPatch("Phantom",
            delegate(GameObject patchTarget, object[] param)
            {
                ConstrainPatchDelegate(new(){yMin = 103f },["Organ_01"])(patchTarget, param);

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
            }),

        new EnemyObjectPatch("Last Judge",
            ConstrainPatchDelegate(new(){yMin = -0.042f, yMinShiftToBase = true}, ["Coral_Judge_Arena"])),

        new EnemyObjectPatch("Farmer Centipede", // Fix emerge point
            delegate(GameObject patchTarget, object[] param)
            {
                var collider = patchTarget.GetComponent<BoxCollider2D>();

                if(collider == null) return;

                var height = collider.size.y;
                var digEmerge = patchTarget.transform.Find("Pt DigEmerge");

                digEmerge.transform.localPosition = digEmerge.transform.localPosition with { y = height * patchTarget.transform.GetAbsScaleY() * -1 };
            }),

        new EnemyObjectPatch(["Crowman Juror", "Crowman Dagger Juror", "Crowman Juror Tiny"], // Fix height constrain
            delegate(GameObject patchTarget, object[] param)
            {
                if(!patchTarget.scene.name.Equals("Room_CrowCourt_02")) return;

                var constrain = patchTarget.GetComponent<ConstrainPosition>();

                if(constrain == null)
                    return;

                var collider = patchTarget.GetComponent<BoxCollider2D>();
                string name = (string)param[0];
                float height = 0;

                if(collider == null)
                {
                    if(name.Equals("Crowman Juror"))
                        height = 2.7656f;
                    else if(name.Equals("Crowman Dagger Juror"))
                        height = 2.1786f;
                    else
                        height = 1.0922f;
                }
                else
                    height = collider.size.y;

                constrain.yMin = 20f + (height * patchTarget.transform.GetAbsScaleY()) / 2;
            }),

        new EnemyObjectPatch("Pond Skater", // Fix skate height
            delegate(GameObject patchTarget, object[] param)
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

        new EnemyObjectPatch("Bone Crawler", // One has a bad constrain position, fixed by increasing range and setting Crawler's rayDownFrontPadding higher
            delegate(GameObject patchTarget, object[] param)
            {
                if(patchTarget.scene.name.Equals("Bone_10") && patchTarget.name.Equals("Bone Crawler (4)")){
                    ConstrainPatchDelegate(new(){xMin = 25f, xMax = 45f }, ["Bone_10"])(patchTarget, param);
                    CuteRandoCore.TraverseCreator(patchTarget.GetComponent<Crawler>(), "rayDownFrontPadding").SetValue(3f);
                }
            }),

        new EnemyObjectPatch("Swamp Goomba", // TC plz...
            delegate (GameObject patchTarget, object[] param)
            {
                if(patchTarget.scene.name.Equals("Shadow_04"))
                {
                    if(patchTarget.name.Equals("Swamp Goomba (1)")){
                        ConstrainPosition constrain = patchTarget.GetComponent<ConstrainPosition>();
                        constrain.constrainX = false;
                    }
                    else if(patchTarget.name.Equals("Swamp Goomba"))
                    {
                        KeepWorldPosition kwp = patchTarget.GetComponent<KeepWorldPosition>();
                        kwp.keepX = false;
                    }
                }
            }),

        new EnemyObjectPatch("Fields Flock Flyer", // Drop Flock Flyers to ground
            delegate(GameObject patchTarget, object[] param)
            {
                ShiftPosToBase.Shift(patchTarget, Vector2.one, skipRaycast: true);
            }),

        new EnemyObjectPatch("Hornet Dragonfly", // Fix them from dunking themselves
            delegate(GameObject patchTarget, object[] param)
            {
                var waterRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Surface Water Region")).ToArray();
                var spikeRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Spike Collider")).ToArray();
                var nodes = patchTarget.transform.Find("Nodes");
                var patchTargetBox = patchTarget.GetComponent<BoxCollider2D>();

                if(nodes == null || patchTargetBox == null) return;

                NearNudge.CheckRegions(nodes.GetChildren(), [patchTargetBox], spikeRegions.AddRangeToArray(waterRegions), new Vector2(0f, 1.5f));
            }),

        new EnemyObjectPatch("Swamp Drifter", // Drifter to Dragonfly: Same lmao
            delegate(GameObject patchTarget, object[] param)
            {
                var waterRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Surface Water Region")).ToArray();
                var spikeRegions = patchTarget.scene.GetRootGameObjects().Where(go => go.name.StartsWith("Spike Collider")).ToArray();
                var rangeTop = patchTarget.transform.Find("Range Top");
                var rangeBot = patchTarget.transform.Find("Range Bot");
                var patchTargetBoxes = patchTarget.transform.Find("Sprite")?.GetComponents<BoxCollider2D>();

                if(spikeRegions == null || rangeTop == null || rangeBot == null || patchTargetBoxes == null) return;

                NearNudge.CheckRegions([rangeTop, rangeBot], patchTargetBoxes, spikeRegions.AddRangeToArray(waterRegions), new Vector2(0f, 1.5f));
            }),
    ];

    private static readonly List<ISceneObjectPatch> sceneObjectPatches =
        [new SceneObjectPatch("Coral_Tower_01",
            ["CW_roar_sing0000","Coral_Warrior_break"],
            delegate(GameObject patchTarget, object[] param)
            {
                Instance.RandomizeSize(false, patchTarget.transform);

                patchTarget.transform.SetPositionY(ShiftPosToBase.ShiftN(patchTarget.transform.GetPositionY(),patchTarget.transform.GetAbsScaleY(),-0.024f));
            }),

        new SceneObjectPatch("Shadow_18",
            "Battle Scene",
            delegate(GameObject patchTarget, object[] param)
            {
                var extent = patchTarget.transform.Find("Scene Extent X Max");

                if(extent == null) return;

                extent.SetPositionX(78f);
            }),

        new SceneObjectPatch(["Shadow_10", "Shadow_12", "Shadow_03", "Shadow_21", "Shadow_04b"],
            "Swamp Stalker Control",
            delegate(GameObject patchTarget, object[] param)
            {
                foreach(var child in patchTarget.transform.GetChildren())
                {
                    Instance.RandomizeSize(false, child);
                }
            }),
        new SceneObjectPatch("Clover_04b",
            "Battle Scene",
            delegate(GameObject patchTarget, object[] param)
            {
                var wave1 = patchTarget.transform.Find("Wave 1");
                foreach(var child in wave1.transform.GetChildren())
                {
                    if(CuteRandoCore.CullName(child.name) == "Grasshopper Slasher Intro")
                        Instance.RandomizeSize(false, child);
                }
            }),
        ];
}