using System.Collections.Generic;
using BunkerEscape.Core;
using BunkerEscape.Gameplay;
using BunkerEscape.Gameplay.Interactables;
using BunkerEscape.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BunkerEscape.Editor
{
    public static class BunkerZoneBuilder
    {
        private const string FbxModular = "Assets/Models/COL_Bunker_Modular.fbx";
        private const string FbxBlast = "Assets/Models/COL_BlastDoor_Entry.fbx";
        private const string FbxBulkhead = "Assets/Models/COL_BulkheadDoor_Inner.fbx";
        private const string FbxGate = "Assets/Models/COL_SecurityGate_Mesh.fbx";
        private const string FbxHatch = "Assets/Models/COL_OverheadHatch.fbx";
        private const string FbxLadder = "Assets/Models/COL_AluminumLadder.fbx";
        private const string FbxLighting = "Assets/Models/COL_Props_Lighting.fbx";
        private const string FbxP1 = "Assets/Models/COL_Puzzle1_FusePower.fbx";
        private const string FbxP2 = "Assets/Models/COL_Puzzle2_ValveManifold.fbx";
        private const string FbxP3 = "Assets/Models/COL_Puzzle3_DialLock.fbx";
        private const string FbxP4A = "Assets/Models/COL_Puzzle4_WheelPartA.fbx";
        private const string FbxP4B = "Assets/Models/COL_Puzzle4_WheelPartB.fbx";
        private const string FbxP4Repaired = "Assets/Models/COL_Puzzle4_RepairedWheel.fbx";
        private const string FbxP4Props = "Assets/Models/COL_Puzzle4_WorkbenchProps.fbx";
        private const string FbxAtmo = "Assets/Models/COL_Props_Atmosphere.fbx";
        private const string FbxFather = "Assets/Models/Char_Father.fbx";
        private const string FbxDaughter = "Assets/Models/Char_Daughter.fbx";

        public static void BuildGameplayWorld(
            Dictionary<string, Material> mats,
            GameplayHUDController hudCtrl,
            NoteOverlayController noteCtrl,
            InventoryUIController invCtrl,
            DialLockUIController dialCtrl,
            PauseMenuController pauseCtrl)
        {
            var worldRoot = new GameObject("BunkerWorld").transform;

            // Player spawn = Shot 9 Mother POV at f=960: (-0.45, 0.0, 2.65), Eye Y = 1.48, Facing North (Yaw=0, Pitch=+1.5 deg), 46 deg FOV
            var playerGo = new GameObject("Player_Mother");
            playerGo.transform.position = new Vector3(-0.45f, 0.0f, 2.65f);
            var cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.65f;
            cc.radius = 0.28f;
            cc.center = new Vector3(0f, 0.85f, 0f);
            cc.stepOffset = 0.3f;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(playerGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.48f, 0f);
            camGo.transform.localRotation = Quaternion.Euler(1.5f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 46f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 80f;
            camGo.AddComponent<AudioListener>();
            var urpCam = camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;

            var inv = playerGo.AddComponent<PlayerInventory>();
            var fpc = playerGo.AddComponent<FirstPersonController>();
            fpc.ConfigureReferences(cam);
            var interactor = playerGo.AddComponent<PlayerInteractor>();
            var heldItem = BuildFirstPersonHeldItemRig(playerGo, camGo.transform, inv, mats);

            var volGo = new GameObject("Global Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.profile = BunkerAssetFactory.CreateVolumeProfile("BunkerGameplayProfile", false);

            var halluGo = new GameObject("HallucinationController");
            var hallu = halluGo.AddComponent<HallucinationController>();

            interactor.Configure(fpc, inv, hudCtrl, invCtrl, noteCtrl, pauseCtrl, dialCtrl, hallu, heldItem);

            // =========================================================================
            // ZONE 1 — ENTRY AIRLOCK & DRY ALCOVE (X: -3..+3, Z: 0..5, Y: 0)
            // =========================================================================
            var z1 = new GameObject("Zone1_EntryAirlock").transform;
            z1.SetParent(worldRoot, false);

            // Floors & Ceiling (seamless Z = -0.3 .. 5.3)
            var z1fw = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Tile", z1, new Vector3(-1f, -0.1f, 2.5f), Vector3.zero, mats["ConcreteWet"], true, "Z1_Floor_W");
            z1fw.transform.localScale = new Vector3(1f, 1f, 1.4f);
            var z1fe = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Tile", z1, new Vector3(2.0f, -0.1f, 2.5f), Vector3.zero, mats["ConcreteWet"], true, "Z1_Floor_E");
            z1fe.transform.localScale = new Vector3(1f, 1f, 1.4f);
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_Slab", z1, new Vector3(-1f, 3.55f, 2.5f), Vector3.zero, mats["ConcreteWet"], false, "Z1_Ceil_W").transform.localScale = new Vector3(1f, 1f, 1.4f);
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_Slab", z1, new Vector3(2.0f, 3.55f, 2.5f), Vector3.zero, mats["ConcreteWet"], false, "Z1_Ceil_E").transform.localScale = new Vector3(1f, 1f, 1.4f);

            // Outer Perimeter Walls (X = -3, X = +3.2, Z = 0 South, Z = 5 North doorway)
            PlaceColliderWall(z1, "Z1_Wall_West", new Vector3(-3.0f, 1.75f, 2.5f), new Vector3(0.35f, 3.5f, 5.2f), mats["ConcreteWet"]);
            PlaceColliderWall(z1, "Z1_Wall_East", new Vector3(3.15f, 1.75f, 2.5f), new Vector3(0.35f, 3.5f, 5.2f), mats["ConcreteWet"]);
            // South wall with blast door frame at X=0, Z=0 (flush overlap + header + steel backing to eliminate any corner slits)
            PlaceColliderWall(z1, "Z1_Wall_South_W", new Vector3(-1.88f, 1.75f, -0.05f), new Vector3(2.64f, 3.55f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z1, "Z1_Wall_South_E", new Vector3(1.88f, 1.75f, -0.05f), new Vector3(2.64f, 3.55f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z1, "Z1_Wall_South_Hdr", new Vector3(0f, 3.06f, -0.05f), new Vector3(1.35f, 1.06f, 0.35f), mats["ConcreteHazard"]);
            PlaceColliderWall(z1, "Z1_Wall_South_Back", new Vector3(0f, 1.35f, -0.15f), new Vector3(1.40f, 2.75f, 0.12f), mats["SteelDark"]);
            // North wall with Doorway A opening centered at X=-0.5, Z=5.0
            PlaceColliderWall(z1, "Z1_Wall_North_W", new Vector3(-2.25f, 1.75f, 5.0f), new Vector3(2.0f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z1, "Z1_Wall_North_E", new Vector3(1.9f, 1.75f, 5.0f), new Vector3(3.3f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z1, "Z1_Wall_North_Hdr", new Vector3(-0.5f, 2.90f, 5.0f), new Vector3(1.6f, 1.25f, 0.35f), mats["ConcreteHazard"]);

            // Alcove divider pillars matching Shot 9
            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Pillar_Column", z1, new Vector3(1.05f, 0f, 0.95f), Vector3.zero, mats["ConcreteHazard"], true, "Z1_Pillar_S"), 0f);
            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Pillar_Column", z1, new Vector3(1.05f, 0f, 4.10f), Vector3.zero, mats["ConcreteHazard"], true, "Z1_Pillar_N"), 0f);

            // Sealed Outward Blast Door (South Wall behind Mother)
            var blastFrame = BunkerAssetFactory.SpawnSubMesh(FbxBlast, "BlastDoor_Frame", z1, new Vector3(0f, 0f, 0.0f), Vector3.zero, mats["KitFrame"], true, "Z1_BlastDoor_Frame");
            BunkerAssetFactory.PlaceBottomAt(blastFrame, 0f);
            var blastLeaf = BunkerAssetFactory.SpawnSubMesh(FbxBlast, "BlastDoor_Leaf", z1, new Vector3(0f, 0f, 0.06f), Vector3.zero, mats["KitDoor"], true, "Z1_BlastDoor_Leaf");
            BunkerAssetFactory.PlaceBottomAt(blastLeaf, 0.03f);
            var blastGasket = BunkerAssetFactory.SpawnSubMesh(FbxBlast, "BlastDoor_RubberGasket", z1, new Vector3(0f, 0f, 0.04f), Vector3.zero, mats["RubberBlack"], false, "Z1_BlastDoor_Gasket");
            BunkerAssetFactory.PlaceBottomAt(blastGasket, 0.02f);
            var blastWheel = BunkerAssetFactory.SpawnSubMesh(FbxBlast, "BlastDoor_Wheel", z1, new Vector3(0f, 0f, 0.14f), Vector3.zero, mats["KitWheel"], false, "Z1_BlastDoor_Wheel");
            BunkerAssetFactory.AlignCenterXYTo(blastWheel, blastLeaf);
            var seepage = GameObject.CreatePrimitive(PrimitiveType.Quad);
            seepage.name = "Door_WaterSeepage";
            seepage.transform.SetParent(z1, false);
            seepage.transform.localPosition = new Vector3(0f, 0.015f, 0.42f);
            seepage.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            seepage.transform.localScale = new Vector3(1.3f, 0.8f, 1f);
            seepage.GetComponent<Renderer>().sharedMaterial = mats["WaterFlood"];
            var blastDlg = blastLeaf.AddComponent<DialogueInteractable>();
            blastDlg.Configure(
                "Inspect Sealed Blast Door",
                new[] { "Water pressure outside has pinned the blast door tight against the gasket. It won't budge — we need another way out." },
                "water_groan");

            // Bulkhead Door A (North Wall, ahead of Shot 9 Mother POV)
            var doorAFrame = BunkerAssetFactory.SpawnSubMesh(FbxBulkhead, "BulkheadDoor_Frame", z1, new Vector3(-0.50f, 0f, 4.92f), Vector3.zero, mats["SteelDark"], false, "DoorA_Frame");
            BunkerAssetFactory.PlaceBottomAt(doorAFrame, 0f);
            var doorAHinge = new GameObject("DoorA_Hinge").transform;
            doorAHinge.SetParent(z1, false);
            doorAHinge.localPosition = new Vector3(-1.10f, 0f, 4.92f);
            var doorALeaf = BunkerAssetFactory.SpawnSubMesh(FbxBulkhead, "BulkheadDoor_Leaf", doorAHinge, Vector3.zero, Vector3.zero, mats["KitDoor"], true, "DoorA_Leaf");
            doorALeaf.transform.localScale = new Vector3(1.06f, 1.06f, 1f);
            BunkerAssetFactory.PlaceBottomAt(doorALeaf, 0.02f);
            BunkerAssetFactory.AlignCenterXYTo(doorALeaf, doorAFrame);
            var doorABlocker = doorALeaf.GetComponentInChildren<Collider>();
            var doorALedObj = BunkerAssetFactory.SpawnSubMesh(FbxBulkhead, "BulkheadDoor_StatusLED", z1, new Vector3(-0.50f, 2.25f, 4.74f), Vector3.zero, mats["RedLED"], false, "DoorA_LED");
            var doorALedLight = CreatePointLight(z1, "Light_DoorA_LED", new Vector3(-0.50f, 2.25f, 4.65f), RetroPalette.AccentAlert, 2.4f, 4.0f);

            // Overhead Bulkhead Lights (mounted flush against Y=3.55 ceiling, glass dome hanging down)
            BunkerAssetFactory.SpawnSubMesh(FbxLighting, "BulkheadLight_Base", z1, new Vector3(-0.20f, 3.55f, 1.55f), new Vector3(180f, 0f, 0f), mats["KitLightBase"], false, "Z1_Light_Airlock");
            BunkerAssetFactory.SpawnSubMesh(FbxLighting, "BulkheadLight_Glass", z1, new Vector3(-0.20f, 3.55f, 1.55f), new Vector3(180f, 0f, 0f), mats["KitLightGlass"], false, "Z1_Light_Airlock_Glass");
            var lgtAirlock = CreatePointLight(z1, "Light_Int_Airlock", new Vector3(-0.20f, 3.15f, 1.55f), RetroPalette.FluorescentSick, 7.5f, 9.0f);

            BunkerAssetFactory.SpawnSubMesh(FbxLighting, "BulkheadLight_Base", z1, new Vector3(0.65f, 3.55f, 3.35f), new Vector3(180f, 0f, 0f), mats["KitLightBase"], false, "Z1_Light_North");
            BunkerAssetFactory.SpawnSubMesh(FbxLighting, "BulkheadLight_Glass", z1, new Vector3(0.65f, 3.55f, 3.35f), new Vector3(180f, 0f, 0f), mats["KitLightGlass"], false, "Z1_Light_North_Glass");
            var lgtNorth = CreatePointLight(z1, "Light_Int_North", new Vector3(0.65f, 3.15f, 3.35f), RetroPalette.FluorescentSick, 6.5f, 8.5f);

            // Zone 1 Exhaust Fan (mounted on West side wall above Fuse Box; starts DEAD -> CO2 rising)
            var z1Fan = BuildVentilationFan("Z1_VentFan", z1, new Vector3(-2.76f, 2.82f, 3.10f), new Vector3(0f, -90f, 0f), false, mats);

            // West Wall: Supply Shelf + Red Fuse + Power Notice + Auxiliary Fuse Box
            var shelf = BunkerAssetFactory.SpawnSubMesh(FbxAtmo, "Prop_SupplyShelf", z1, new Vector3(-2.55f, 0f, 1.55f), new Vector3(0f, 90f, 0f), mats["SteelDark"], false, "Z1_SupplyShelf");
            BunkerAssetFactory.PlaceBottomAt(shelf, 0f);
            AddHollowMeshCollider(shelf);
            var redFuseObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Red", z1, new Vector3(-2.42f, 1.39f, 1.65f), new Vector3(90f, 0f, 25f), mats["SteelRed"], true, "Pickup_RedFuse");
            BunkerAssetFactory.PlaceBottomAt(redFuseObj, 1.39f);
            AddPickupSphere(redFuseObj);
            redFuseObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.RedFuse);

            // Blank UV-ink paper glued onto the North side panel of the Supply Shelf (revealed live by Father's UV torch)
            var shelfPaperObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_PowerNotice", z1, new Vector3(-2.55f, 1.24f, 2.156f), Vector3.zero, mats["UVPaperBlank"], true, "Z1_ShelfUVPaper");
            shelfPaperObj.transform.localScale = new Vector3(0.95f, 0.95f, 1f);
            AddPickupSphere(shelfPaperObj, 0.30f);

            var shelfTapeTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shelfTapeTop.name = "Z1_ShelfUVPaper_TapeTop";
            shelfTapeTop.transform.SetParent(shelfPaperObj.transform, false);
            shelfTapeTop.transform.localPosition = new Vector3(0f, 0.22f, 0.004f);
            shelfTapeTop.transform.localScale = new Vector3(0.11f, 0.025f, 0.008f);
            Object.DestroyImmediate(shelfTapeTop.GetComponent<Collider>());
            shelfTapeTop.GetComponent<Renderer>().sharedMaterial = mats["BandageCloth"];

            var shelfPaperInkObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_PowerNotice", shelfPaperObj.transform, new Vector3(0f, 0f, 0.003f), Vector3.zero, mats["UVPaperInk"], false, "Z1_ShelfUVPaper_Ink");
            var texUvBlank = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_UVPaper_Blank.png");
            var texUvRevealed = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_UVPaper_Revealed.png");
            shelfPaperObj.AddComponent<UVPaperRevealable>().Configure(
                shelfPaperInkObj.GetComponent<MeshRenderer>(),
                heldItem,
                camGo.transform,
                texUvBlank,
                texUvRevealed,
                "Auxiliary Bus Log");

            // Openable East-facing Fuse Panel with interior dark backboard, 3 selectable bays (Left=I, Center=II, Right=III), and enclosed lever
            var fuseBody = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_FuseBox_Body", z1, new Vector3(-2.68f, 1.05f, 3.10f), new Vector3(0f, 90f, 0f), mats["SteelOlive"], false, "Z1_FuseBox");
            fuseBody.transform.localScale = Vector3.one * 1.22f;
            var closedCol = fuseBody.AddComponent<BoxCollider>();
            closedCol.center = new Vector3(0f, 0.49f, 0.03f);
            closedCol.size = new Vector3(0.70f, 0.98f, 0.31f);

            var bayBack = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bayBack.name = "Z1_FuseBayBackboard";
            bayBack.transform.SetParent(fuseBody.transform, false);
            bayBack.transform.localPosition = new Vector3(0f, 0.49f, 0.028f);
            bayBack.transform.localScale = new Vector3(0.56f, 0.72f, 0.02f);
            Object.DestroyImmediate(bayBack.GetComponent<Collider>());
            bayBack.GetComponent<Renderer>().sharedMaterial = mats["SteelDark"];

            var fuseDoorPivot = new GameObject("Z1_FuseDoorHinge").transform;
            fuseDoorPivot.SetParent(fuseBody.transform, false);
            fuseDoorPivot.localPosition = new Vector3(0.325f, 0.08f, 0.155f);
            var fuseDoor = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_FuseBox_Door", fuseDoorPivot, Vector3.zero, Vector3.zero, mats["SteelDark"], false, "Z1_FuseBox_Door");

            var bayColliders = new Collider[3];
            var bayBlues = new GameObject[3];
            var bayReds = new GameObject[3];
            var bayYellows = new GameObject[3];
            float[] bayLocalX = { 0.17f, 0.0f, -0.17f }; // Looking West: +X_local = Left (South), -X_local = Right (North)
            for (int b = 0; b < 3; b++)
            {
                var bayGo = new GameObject($"FuseBay_{b}");
                bayGo.transform.SetParent(fuseBody.transform, false);
                bayGo.transform.localPosition = new Vector3(bayLocalX[b], 0.62f, 0.062f);
                var bc = bayGo.AddComponent<BoxCollider>();
                bc.size = new Vector3(0.13f, 0.25f, 0.16f);
                bc.isTrigger = true;
                bayColliders[b] = bc;

                // Top & bottom metallic socket cradle clips so empty vs seated bays are unmistakably readable
                var topClip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                topClip.transform.SetParent(bayGo.transform, false);
                topClip.transform.localPosition = new Vector3(0f, 0.105f, -0.01f);
                topClip.transform.localScale = new Vector3(0.065f, 0.022f, 0.045f);
                Object.DestroyImmediate(topClip.GetComponent<Collider>());
                topClip.GetComponent<Renderer>().sharedMaterial = mats["KitLadder"];

                var botClip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                botClip.transform.SetParent(bayGo.transform, false);
                botClip.transform.localPosition = new Vector3(0f, -0.105f, -0.01f);
                botClip.transform.localScale = new Vector3(0.065f, 0.022f, 0.045f);
                Object.DestroyImmediate(botClip.GetComponent<Collider>());
                botClip.GetComponent<Renderer>().sharedMaterial = mats["KitLadder"];

                bayBlues[b] = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Blue", bayGo.transform, Vector3.zero, Vector3.zero, mats["PipeBlue"], false, $"Bay{b}_Blue");
                bayReds[b] = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Red", bayGo.transform, Vector3.zero, Vector3.zero, mats["SteelRed"], false, $"Bay{b}_Red");
                bayYellows[b] = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Yellow", bayGo.transform, Vector3.zero, Vector3.zero, mats["PipeYellow"], false, $"Bay{b}_Yellow");
                bayGo.AddComponent<FuseSocketInteractable>();
            }

            var leverObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_BreakerLever", fuseBody.transform, new Vector3(-0.18f, 0.28f, 0.045f), new Vector3(135f, 0f, 0f), mats["SteelRed"], false, "Fuse_BreakerLever");
            leverObj.transform.localScale = Vector3.one * 0.56f;
            var leverCol = leverObj.AddComponent<BoxCollider>();
            leverCol.center = new Vector3(0f, 0.14f, 0f);
            leverCol.size = new Vector3(0.24f, 0.36f, 0.24f);
            leverCol.isTrigger = true;
            var breakerInteract = leverObj.AddComponent<FuseBreakerInteractable>();

            // East Dry Alcove (Shot 9 exact tableau!): Father + Leg Bandage + Kneeling Daughter + Props + Yellow Fuse
            var father = BunkerAssetFactory.SpawnWholeFbx(FbxFather, z1, new Vector3(2.60f, 0f, 2.58f), new Vector3(0f, -90f, 0f), mats["CharFather"], "Alcove_Father");
            foreach (var r in father.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name.Contains("Bandage")) r.sharedMaterial = mats["BandageCloth"];
            }
            PoseCharacterSeated(father.transform);
            father.AddComponent<BoxCollider>().size = new Vector3(0.85f, 1.15f, 0.85f);
            father.AddComponent<DialogueInteractable>().Configure(
                "Talk to Father",
                new[] {
                    "Father: \"My ankle's pinned bad, hon... the Zone 1 fan's dead and CO2 is climbing fast. Get that breaker fixed so the air clears.\"",
                    "Father: \"My flashlight rolled over by the first-aid kit if you need it.\""
                });

            var daughter = BunkerAssetFactory.SpawnWholeFbx(FbxDaughter, z1, new Vector3(1.98f, 0f, 3.12f), new Vector3(0f, 130f, 0f), mats["CharDaughter"], "Alcove_Daughter");
            PoseCharacterKneeling(daughter.transform);
            daughter.AddComponent<BoxCollider>().size = new Vector3(0.70f, 1.0f, 0.70f);
            daughter.AddComponent<DialogueInteractable>().Configure(
                "Check on Daughter",
                new[] {
                    "Daughter: \"Mom, the CO2 light by the door is already in the yellow! Please fix the fuses and switch the fan back on!\"",
                    "Daughter: \"I'll stay right here with Dad and keep pressure on his leg.\""
                });

            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh(FbxAtmo, "Prop_BandageRoll", z1, new Vector3(2.02f, 0.10f, 2.52f), Vector3.zero, mats["BandageCloth"], false, "Alcove_BandageRoll"), 0.10f);
            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh(FbxAtmo, "Prop_FirstAidKit", z1, new Vector3(1.66f, 0.10f, 2.94f), new Vector3(0f, 25f, 0f), mats["FirstAid"], false, "Alcove_FirstAidKit"), 0.10f);
            var uvTorchObj = BunkerAssetFactory.SpawnSubMesh(FbxAtmo, "Prop_PocketFlashlight", z1, new Vector3(1.44f, 0.10f, 2.66f), new Vector3(0f, 55f, 0f), mats["SteelDark"], true, "Pickup_UVFlashlight");
            uvTorchObj.transform.localScale = Vector3.one * 1.45f;
            BunkerAssetFactory.PlaceBottomAt(uvTorchObj, 0.10f);
            AddPickupSphere(uvTorchObj, 0.28f);
            uvTorchObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.UVFlashlight);
            CreatePointLight(z1, "Light_Alcove_Flashlight", new Vector3(1.85f, 0.55f, 2.45f), new Color(1.0f, 0.85f, 0.62f, 1f), 4.8f, 5.5f);

            var blueFuseObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Blue", z1, new Vector3(-1.18f, 0.10f, 0.64f), new Vector3(90f, -35f, 0f), mats["PipeBlue"], true, "Pickup_BlueFuse");
            blueFuseObj.transform.localScale = Vector3.one * 1.35f;
            BunkerAssetFactory.PlaceBottomAt(blueFuseObj, 0.10f);
            AddPickupSphere(blueFuseObj, 0.28f);
            blueFuseObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.BlueFuse);

            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_StorageCrate", z1, new Vector3(2.35f, 0f, 0.78f), Vector3.zero, mats["SteelOlive"], true, "Alcove_SupplyCrate"), 0.0f);
            var yellowFuseObj = BunkerAssetFactory.SpawnSubMesh(FbxP1, "Puzzle1_Fuse_Yellow", z1, new Vector3(2.25f, 0.75f, 0.82f), new Vector3(90f, 35f, 0f), mats["PipeYellow"], true, "Pickup_YellowFuse");
            BunkerAssetFactory.PlaceBottomAt(yellowFuseObj, 0.75f);
            AddPickupSphere(yellowFuseObj, 0.28f);
            yellowFuseObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.YellowFuse);

            // =========================================================================
            // ZONE 2 — PUMP & FILTRATION CHAMBER (X: -3..+3, Z: 5..11.5, Y: 0)
            // =========================================================================
            var z2 = new GameObject("Zone2_PumpChamber").transform;
            z2.SetParent(worldRoot, false);

            // Continuous Zone 2 floor coverage (X: -3..+3.5, Z: 5..13.2) so there are zero pit traps
            PlaceColliderWall(z2, "Z2_SumpBottom", new Vector3(0f, -0.95f, 8.8f), new Vector3(6.8f, 0.25f, 8.4f), mats["ConcreteWet"]);
            var z2gw = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Grate", z2, new Vector3(-1f, -0.05f, 8.0f), Vector3.zero, mats["SteelGrate"], true, "Z2_Grate_W");
            z2gw.transform.localScale = new Vector3(1f, 1f, 1.5f);
            var z2ge = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Grate", z2, new Vector3(1.5f, -0.05f, 8.0f), Vector3.zero, mats["SteelGrate"], true, "Z2_Grate_E");
            z2ge.transform.localScale = new Vector3(1f, 1f, 1.5f);
            var z2fl = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Tile", z2, new Vector3(0f, -0.1f, 11.8f), Vector3.zero, mats["ConcreteWet"], true, "Z2_Floor_Ladder");
            z2fl.transform.localScale = new Vector3(1.65f, 1f, 0.7f);
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_Slab", z2, new Vector3(-1f, 3.55f, 7.2f), Vector3.zero, mats["ConcreteWet"], false, "Z2_Ceil_1");
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_Slab", z2, new Vector3(1.5f, 3.55f, 7.2f), Vector3.zero, mats["ConcreteWet"], false, "Z2_Ceil_2");

            PlaceColliderWall(z2, "Z2_Wall_West", new Vector3(-3.0f, 1.75f, 9.0f), new Vector3(0.35f, 3.5f, 8.2f), mats["ConcreteWet"]);
            PlaceColliderWall(z2, "Z2_Wall_East", new Vector3(3.15f, 1.75f, 9.0f), new Vector3(0.35f, 3.5f, 8.2f), mats["ConcreteWet"]);
            PlaceColliderWall(z2, "Z2_Wall_North", new Vector3(0.0f, 1.75f, 13.0f), new Vector3(6.5f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z2, "Z2_Wall_DoorB_W", new Vector3(-2.1f, 1.75f, 10.8f), new Vector3(2.0f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z2, "Z2_Wall_DoorB_E", new Vector3(1.8f, 1.75f, 10.8f), new Vector3(3.0f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z2, "Z2_Wall_DoorB_Hdr", new Vector3(-0.40f, 2.90f, 10.8f), new Vector3(1.6f, 1.25f, 0.35f), mats["ConcreteHazard"]);

            var z2LightObj = CreatePointLight(z2, "Light_Zone2_Pump", new Vector3(0f, 3.1f, 7.8f), RetroPalette.FluorescentSick, 7.0f, 11.0f).gameObject;
            z2LightObj.SetActive(false);

            BuildVentilationFan("Z2_VentFan", z2, new Vector3(2.91f, 2.75f, 8.00f), new Vector3(0f, 90f, 0f), true, mats);

            // Solid walkway apron + weathered floor stain clue facing Door B: Left=2 bars, Center=3 bars, Right=1 bar
            var walkwayPlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            walkwayPlate.name = "Z2_WalkwayPlate";
            walkwayPlate.transform.SetParent(z2, false);
            walkwayPlate.transform.localPosition = new Vector3(-0.35f, 0.09f, 9.10f);
            walkwayPlate.transform.localScale = new Vector3(2.35f, 0.03f, 1.35f);
            Object.DestroyImmediate(walkwayPlate.GetComponent<Collider>());
            walkwayPlate.GetComponent<Renderer>().sharedMaterial = mats["ConcreteWet"];

            var stainQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            stainQuad.name = "Z2_FloorStainClue";
            stainQuad.transform.SetParent(z2, false);
            stainQuad.transform.localPosition = new Vector3(-0.35f, 0.109f, 9.10f);
            stainQuad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            stainQuad.transform.localScale = new Vector3(2.10f, 1.05f, 1f);
            Object.DestroyImmediate(stainQuad.GetComponent<Collider>());
            stainQuad.GetComponent<Renderer>().sharedMaterial = mats["Z2FloorStain"];

            // 3-Valve Bar-Meter Manifold on West Wall (1=Role B, 2=Role C, 3=Role A)
            BunkerAssetFactory.SpawnSubMesh(FbxP2, "Puzzle2_ManifoldPipes", z2, new Vector3(-2.68f, 1.45f, 8.0f), new Vector3(0f, -90f, 0f), mats["SteelDark"], false, "Z2_ManifoldPipes");
            var manifold = new GameObject("ValveManifoldController").AddComponent<ValveManifoldController>();
            manifold.transform.SetParent(z2, false);

            var valves = new SteamValveInteractable[3];
            string[] vNames = { "Valve 1", "Valve 2", "Valve 3" };
            int[] initSteps = { 0, 1, 1 };    // All 3 start wrong (White, Yellow, Yellow)
            int[] targetSteps = { 1, 2, 0 };  // Goals: V1=Yellow(2), V2=Red(3), V3=White(1)
            for (int i = 0; i < 3; i++)
            {
                float zOff = 7.1f + i * 0.9f;
                var meterHousing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                meterHousing.name = $"Z2_BarMeter_{i}";
                meterHousing.transform.SetParent(z2, false);
                meterHousing.transform.localPosition = new Vector3(-2.66f, 1.66f, zOff);
                meterHousing.transform.localScale = new Vector3(0.06f, 0.38f, 0.22f);
                Object.DestroyImmediate(meterHousing.GetComponent<Collider>());
                meterHousing.GetComponent<Renderer>().sharedMaterial = mats["SteelDark"];

                var barSegs = new Renderer[3];
                float[] segY = { -0.29f, 0.0f, 0.29f };
                for (int s = 0; s < 3; s++)
                {
                    var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    seg.name = $"BarSeg_{s}";
                    seg.transform.SetParent(meterHousing.transform, false);
                    seg.transform.localPosition = new Vector3(0.45f, segY[s], 0f);
                    seg.transform.localScale = new Vector3(0.32f, 0.21f, 0.72f);
                    Object.DestroyImmediate(seg.GetComponent<Collider>());
                    var segRend = seg.GetComponent<Renderer>();
                    if (s <= initSteps[i])
                    {
                        segRend.sharedMaterial = s == 0 ? mats["MeterBarWhite"] : mats["MeterBarYellow"];
                    }
                    else
                    {
                        segRend.sharedMaterial = mats["MeterBarDim"];
                    }
                    barSegs[s] = segRend;
                }

                var wheel = BunkerAssetFactory.SpawnSubMesh(FbxP2, $"Puzzle2_ValveWheel_{(char)('A' + i)}", z2, new Vector3(-2.55f, 1.32f, zOff), new Vector3(0f, 90f, 0f), mats["SteelRed"], true);
                var sv = wheel.AddComponent<SteamValveInteractable>();
                sv.Configure(manifold, vNames[i], wheel.transform, barSegs, initSteps[i], targetSteps[i]);
                valves[i] = sv;
            }
            // Coupling rules: Valve 3 (Role A) -> V1(+1), V2(+2); Valve 1 (Role B) -> V2(+2); Valve 2 (Role C) -> independent
            valves[2].SetCouplings(new[] { valves[0], valves[1] }, new[] { 1, 2 });
            valves[0].SetCouplings(new[] { valves[1] }, new[] { 2 });
            valves[1].SetCouplings(new SteamValveInteractable[0], new int[0]);

            // Door B + Steam Barrier
            var doorBFrame = BunkerAssetFactory.SpawnSubMesh(FbxBulkhead, "BulkheadDoor_Frame", z2, new Vector3(-0.50f, 0f, 10.80f), Vector3.zero, mats["SteelDark"], false, "DoorB_Frame");
            BunkerAssetFactory.PlaceBottomAt(doorBFrame, 0f);
            var doorBHinge = new GameObject("DoorB_Hinge").transform;
            doorBHinge.SetParent(z2, false);
            doorBHinge.localPosition = new Vector3(-1.10f, 0f, 10.80f);
            var doorBLeaf = BunkerAssetFactory.SpawnSubMesh(FbxBulkhead, "BulkheadDoor_Leaf", doorBHinge, Vector3.zero, Vector3.zero, mats["KitDoor"], true, "DoorB_Leaf");
            doorBLeaf.transform.localScale = new Vector3(1.06f, 1.06f, 1f);
            BunkerAssetFactory.PlaceBottomAt(doorBLeaf, 0.02f);
            BunkerAssetFactory.AlignCenterXYTo(doorBLeaf, doorBFrame);
            var doorBCol = doorBLeaf.GetComponentInChildren<Collider>();

            var steamVis = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            steamVis.name = "SteamJet_Barrier";
            steamVis.transform.SetParent(z2, false);
            steamVis.transform.localPosition = new Vector3(-0.50f, 1.35f, 10.35f);
            steamVis.transform.localScale = new Vector3(0.45f, 1.35f, 0.45f);
            steamVis.GetComponent<Renderer>().sharedMaterial = mats["SteamJet"];
            var steamCol = steamVis.GetComponent<Collider>();
            steamVis.AddComponent<DialogueInteractable>().Configure("Inspect Scalding Steam Jet", new[] { "Scalding steam is venting across Door B." });

            manifold.Configure(valves, steamVis, steamCol, doorBHinge, doorBCol);

            // 5m Aluminum Ladder in real vertical shaft spanning Z=11.55..13.00 (interactable bottom-up and top-down)
            var ladderObj = BunkerAssetFactory.SpawnSubMesh(FbxLadder, "Aluminum_Ladder_5m", z2, new Vector3(-0.50f, 0f, 12.68f), Vector3.zero, mats["KitLadder"], false, "Z2_Ladder5m");
            BunkerAssetFactory.PlaceBottomAt(ladderObj, 0f);
            var ladderTrig = ladderObj.AddComponent<BoxCollider>();
            ladderTrig.isTrigger = true;
            ladderTrig.center = new Vector3(0f, 2.5f, 0f);
            ladderTrig.size = new Vector3(0.95f, 5.2f, 0.90f);
            ladderObj.AddComponent<LadderInteractable>().ConfigureTwoWay(
                new Vector3(-0.50f, 0.10f, 12.05f),
                new Vector3(-0.50f, 3.72f, 12.05f),
                new Vector3(-0.50f, 3.72f, 10.90f),
                new Vector3(-0.50f, 0.10f, 11.45f),
                0f, 180f, 180f, 2.0f);

            // Daughter silhouette hallucination at top of ladder (Level 2)
            var silhouette = BunkerAssetFactory.SpawnSubMesh(FbxDaughter, "Char_Daughter", z2, new Vector3(-0.50f, 3.6f, 10.9f), new Vector3(0f, 180f, 0f), mats["Silhouette"], false, "Daughter_Silhouette");

            // Connect Puzzle 1 FuseBox now that DoorA + Z2 lights exist
            var fuseComp = fuseBody.AddComponent<FuseBoxInteractable>();
            fuseComp.Configure(
                fuseDoorPivot,
                closedCol,
                bayColliders,
                leverCol,
                bayBlues,
                bayReds,
                bayYellows,
                leverObj.transform,
                doorAHinge,
                doorABlocker,
                doorALedObj.GetComponentInChildren<Renderer>(),
                doorALedLight,
                new[] { z2LightObj });
            for (int b = 0; b < 3; b++)
            {
                bayColliders[b].GetComponent<FuseSocketInteractable>().Configure(fuseComp, b);
            }
            breakerInteract.Configure(fuseComp);

            // Door-side Mini LCD & 6-Bar CO2 Safety Interlock beside Bulkhead Door A
            BuildZone1Co2Monitor(z1, z1Fan, fuseComp, mats);

            // =========================================================================
            // ZONE 3 — UPPER MAINTENANCE MEZZANINE (X: -3..+3, Z: 5..13.0 with real Ladder Shaft, Y: 3.5)
            // =========================================================================
            var z3 = new GameObject("Zone3_Mezzanine").transform;
            z3.SetParent(worldRoot, false);

            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Grate", z3, new Vector3(-1f, 3.50f, 7.0f), Vector3.zero, mats["SteelGrate"], true, "Z3_Grate_W");
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Tile", z3, new Vector3(1.2f, 3.50f, 7.0f), Vector3.zero, mats["ConcreteWet"], true, "Z3_Floor_E");
            var z3Landing = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Tile", z3, new Vector3(0f, 3.50f, 10.25f), Vector3.zero, mats["ConcreteWet"], true, "Z3_Floor_Landing");
            z3Landing.transform.localScale = new Vector3(1.65f, 1f, 0.65f);

            // Side decks & safety guard rails framing real ladder shaft opening (X = -1.14 .. +0.13, Z = 11.55 .. 13.0)
            PlaceColliderWall(z3, "Z3_ShaftDeck_W", new Vector3(-2.12f, 3.60f, 12.28f), new Vector3(1.96f, 0.20f, 1.48f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_ShaftDeck_E", new Vector3(1.62f, 3.60f, 12.28f), new Vector3(2.98f, 0.20f, 1.48f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_ShaftRail_W", new Vector3(-1.14f, 4.15f, 12.28f), new Vector3(0.08f, 0.90f, 1.42f), mats["SteelDark"]);
            PlaceColliderWall(z3, "Z3_ShaftRail_E", new Vector3(0.13f, 4.15f, 12.28f), new Vector3(0.08f, 0.90f, 1.42f), mats["SteelDark"]);

            var z3Ceil = BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_Slab", z3, new Vector3(0f, 7.05f, 9.0f), Vector3.zero, mats["ConcreteWet"], false, "Z3_Ceil");
            z3Ceil.transform.localScale = new Vector3(1.65f, 1f, 2.15f);
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Catwalk_Railing", z3, new Vector3(0f, 4.10f, 5.15f), Vector3.zero, mats["SteelDark"], true, "Z3_Railing_S");

            PlaceColliderWall(z3, "Z3_Wall_West", new Vector3(-3.0f, 5.25f, 9.0f), new Vector3(0.35f, 3.5f, 8.2f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_Wall_North", new Vector3(0.0f, 5.25f, 13.00f), new Vector3(6.2f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_Wall_South", new Vector3(0.0f, 5.25f, 5.0f), new Vector3(6.2f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_Wall_East_S", new Vector3(3.05f, 5.25f, 6.15f), new Vector3(0.35f, 3.5f, 2.30f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_Wall_East_N", new Vector3(3.05f, 5.25f, 10.90f), new Vector3(0.35f, 3.5f, 4.40f), mats["ConcreteWet"]);
            PlaceColliderWall(z3, "Z3_Wall_East_Hdr", new Vector3(3.05f, 6.42f, 8.0f), new Vector3(0.35f, 1.38f, 2.2f), mats["ConcreteHazard"]);
            CreatePointLight(z3, "Light_Zone3", new Vector3(0f, 6.6f, 8.2f), RetroPalette.FluorescentSick, 7.5f, 10.0f);
            BuildVentilationFan("Z3_VentFan", z3, new Vector3(1.65f, 6.20f, 12.76f), Vector3.zero, true, mats);

            // West Wall Colored Pipes + Color Stripes + Close-Range UV-Hidden Stencil Numbers (7, 4, 1) facing East (+X)
            BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_ColoredPipes", z3, new Vector3(-2.74f, 5.45f, 8.0f), new Vector3(0f, 90f, 0f), mats["PipeBlue"], false, "Z3_ColoredPipes");
            var stencilSpecs = new (string sub, float z, Material baseMat, Material inkMat, string goName)[]
            {
                ("Puzzle3_StencilPlate_7", 6.9f, mats["Stencil7"], mats["Stencil7UVInk"], "Z3_Stencil_7"),
                ("Puzzle3_StencilPlate_4", 8.0f, mats["Stencil4"], mats["Stencil4UVInk"], "Z3_Stencil_4"),
                ("Puzzle3_StencilPlate_1", 9.1f, mats["Stencil1"], mats["Stencil1UVInk"], "Z3_Stencil_1")
            };
            foreach (var sp in stencilSpecs)
            {
                var plate = BunkerAssetFactory.SpawnSubMesh(FbxP3, sp.sub, z3, new Vector3(-2.79f, 4.75f, sp.z), new Vector3(0f, 90f, 0f), sp.baseMat, false, sp.goName);
                SetupZone3StencilUv(plate, sp.sub, sp.inkMat, heldItem, camGo.transform);
            }

            // Maintenance Desk + Blank UV-Ink Cipher Clipboard Note
            var desk = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_MaintenanceDesk", z3, new Vector3(1.85f, 3.5f, 10.45f), new Vector3(0f, 180f, 0f), mats["SteelOlive"], true, "Z3_Desk");
            BunkerAssetFactory.PlaceBottomAt(desk, 3.5f);
            var clipObj = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_ClipboardNote", z3, new Vector3(1.85f, 4.30f, 10.35f), new Vector3(0f, 15f, 0f), mats["UVPaperBlank"], true, "Z3_Clipboard");
            BunkerAssetFactory.PlaceBottomAt(clipObj, 4.30f);
            EnsureNoteColliderThickness(clipObj);
            SetupZone3ClipboardUv(clipObj, mats["UVPaperBlank"], mats["SteelDark"], mats["Z3ClipboardUVInk"], heldItem, camGo.transform);

            // Security Gate C + 3-Wheel Combination Lock on East Partition (X = 3.05, Doorway Z = 7.30 .. 8.70)
            var gateObj = BunkerAssetFactory.SpawnSubMesh(FbxGate, "SecurityGate_Mesh", z3, new Vector3(3.05f, 3.5f, 7.28f), new Vector3(0f, 90f, 0f), mats["WireMesh"], false, "SecurityGate_C");
            BunkerAssetFactory.PlaceBottomAt(gateObj, 3.5f);
            var gateCol = gateObj.AddComponent<BoxCollider>();
            gateCol.center = new Vector3(-0.725f, 1.15f, 0f);
            gateCol.size = new Vector3(1.48f, 2.30f, 0.24f);
            var lockBody = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_LockBody", z3, new Vector3(2.90f, 4.85f, 8.0f), new Vector3(0f, -90f, 0f), mats["SteelDark"], true, "DialLock_Padlock");
            AddPickupSphere(lockBody, 0.26f);
            var d0 = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_Drum_0", lockBody.transform, new Vector3(0.03f, -0.02f, 0.03f), Vector3.zero, mats["SignDial"], false);
            var d1 = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_Drum_1", lockBody.transform, new Vector3(0.0f, -0.02f, 0.03f), Vector3.zero, mats["SignDial"], false);
            var d2 = BunkerAssetFactory.SpawnSubMesh(FbxP3, "Puzzle3_Drum_2", lockBody.transform, new Vector3(-0.03f, -0.02f, 0.03f), Vector3.zero, mats["SignDial"], false);

            var lockFocus = new GameObject("DialLockFocusAnchor").transform;
            lockFocus.SetParent(z3, false);
            lockFocus.localPosition = new Vector3(2.25f, 4.90f, 8.0f);
            lockFocus.localRotation = Quaternion.Euler(5f, 90f, 0f);

            var dialLock = lockBody.AddComponent<DialLockInteractable>();
            dialLock.Configure(lockFocus, gateObj.transform, gateCol, lockBody, new[] { 6, 8, 3 });
            dialCtrl.RegisterDrumMeshes(new[] { d0.transform, d1.transform, d2.transform });

            // =========================================================================
            // ZONE 4 — UPPER ESCAPE HATCH CHAMBER (X: 3.1..8.5, Z: 5..11.4, Y: 3.5)
            // =========================================================================
            var z4 = new GameObject("Zone4_EscapeHatchChamber").transform;
            z4.SetParent(worldRoot, false);

            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Floor_Grate", z4, new Vector3(5.8f, 3.50f, 8.2f), Vector3.zero, mats["SteelGrate"], true, "Z4_FloorGrate").transform.localScale = new Vector3(1.5f, 1f, 1.7f);
            BunkerAssetFactory.SpawnSubMesh(FbxModular, "Bunker_Ceiling_HatchCut", z4, new Vector3(5.8f, 7.05f, 8.2f), Vector3.zero, mats["ConcreteWet"], false, "Z4_Ceiling_HatchCut").transform.localScale = new Vector3(1.5f, 1f, 1.7f);

            PlaceColliderWall(z4, "Z4_Wall_East", new Vector3(8.5f, 5.25f, 8.2f), new Vector3(0.35f, 3.5f, 6.8f), mats["ConcreteWet"]);
            PlaceColliderWall(z4, "Z4_Wall_North", new Vector3(5.8f, 5.25f, 11.4f), new Vector3(5.6f, 3.5f, 0.35f), mats["ConcreteWet"]);
            PlaceColliderWall(z4, "Z4_Wall_South", new Vector3(5.8f, 5.25f, 5.0f), new Vector3(5.6f, 3.5f, 0.35f), mats["ConcreteWet"]);

            var z4AlertLight = CreatePointLight(z4, "Light_Zone4_Alert", new Vector3(5.6f, 6.6f, 8.0f), RetroPalette.FluorescentSick, 7.5f, 10.0f);
            var redAlertLight = CreatePointLight(z4, "Light_Zone4_RedPulse", new Vector3(5.6f, 6.3f, 8.0f), RetroPalette.AccentAlert, 0f, 9.0f);
            BuildVentilationFan("Z4_VentFan", z4, new Vector3(8.26f, 6.20f, 6.40f), new Vector3(0f, 90f, 0f), true, mats);

            // Overhead Watertight Hatch with rim hinge on North edge (wheel & spindle attached rigidly to hinged lid)
            BunkerAssetFactory.SpawnSubMesh(FbxHatch, "OverheadHatch_CoamingFrame", z4, new Vector3(5.6f, 6.90f, 8.0f), Vector3.zero, mats["KitFrame"], false, "Z4_HatchCoaming");
            var hatchHinge = new GameObject("Z4_HatchHinge").transform;
            hatchHinge.SetParent(z4, false);
            hatchHinge.localPosition = new Vector3(5.6f, 7.04f, 8.64f);
            hatchHinge.localRotation = Quaternion.identity;

            var hatchLid = BunkerAssetFactory.SpawnSubMesh(FbxHatch, "OverheadHatch_Lid", hatchHinge, new Vector3(0f, -0.09f, -0.64f), Vector3.zero, mats["KitDoor"], false, "Z4_HatchLid");
            var spindle = BunkerAssetFactory.SpawnSubMesh(FbxHatch, "OverheadHatch_BareSpindle", hatchHinge, new Vector3(0f, -0.32f, -0.64f), Vector3.zero, mats["SteelDark"], true, "Z4_HatchSpindle");
            var spindleTrigger = spindle.AddComponent<BoxCollider>();
            spindleTrigger.center = new Vector3(0f, 0.22f, 0f);
            spindleTrigger.size = new Vector3(0.95f, 0.35f, 0.95f);
            spindleTrigger.isTrigger = true;
            var repairedWheelVis = BunkerAssetFactory.SpawnSubMesh(FbxP4Repaired, "Puzzle4_RepairedWheel", hatchHinge, new Vector3(0f, -0.20f, -0.64f), Vector3.zero, mats["KitWheel"], false, "Z4_MountedWheel");

            // Center Hatch A-Frame Ladder Placement Spot (required before overhead spindle can be reached)
            var centerSpot = new GameObject("Z4_HatchCenterSpot");
            centerSpot.transform.SetParent(z4, false);
            centerSpot.transform.localPosition = new Vector3(5.60f, 3.50f, 8.00f);
            var centerTrig = centerSpot.AddComponent<BoxCollider>();
            centerTrig.center = new Vector3(0f, 0.48f, 0f);
            centerTrig.size = new Vector3(1.35f, 0.95f, 1.35f);
            centerTrig.isTrigger = true;
            var centerPlacedVis = BuildAFrameDoubleLadder("Z4_PlacedDoubleLadder", centerSpot.transform, mats);
            centerPlacedVis.SetActive(false);
            var centerPlacement = centerSpot.AddComponent<Zone4LadderPlacement>();
            centerPlacement.Configure(centerPlacedVis, centerTrig);

            var hatchComp = spindle.AddComponent<EscapeHatchInteractable>();
            hatchComp.Configure(repairedWheelVis, hatchHinge, centerPlacement);

            // Side-wall 1-sided ladder station against North wall -> combine Zone 2 ladder + Steel Wire to make A-frame ladder
            var asmStation = new GameObject("Z4_LadderAssembly");
            asmStation.transform.SetParent(z4, false);
            asmStation.transform.localPosition = new Vector3(4.45f, 3.50f, 10.55f);
            var asmTrig = asmStation.AddComponent<BoxCollider>();
            asmTrig.center = new Vector3(0f, 1.1f, 0.15f);
            asmTrig.size = new Vector3(1.05f, 2.2f, 1.25f);
            asmTrig.isTrigger = true;

            var asmRoot = new GameObject("Z4_AssemblyRoot");
            asmRoot.transform.SetParent(asmStation.transform, false);
            var wallLadderB = BunkerAssetFactory.SpawnSubMesh(FbxLadder, "Aluminum_Ladder_HatchStub", asmRoot.transform, new Vector3(0f, 0f, 0.58f), new Vector3(-16f, 0f, 0f), mats["KitLadder"], false, "Z4_SideLadder_B");
            var wallLadderA = BunkerAssetFactory.SpawnSubMesh(FbxLadder, "Aluminum_Ladder_HatchStub", asmRoot.transform, new Vector3(0f, 0f, -0.58f), new Vector3(16f, 0f, 0f), mats["KitLadder"], false, "Z4_SideLadder_A");
            wallLadderA.SetActive(false);
            var wireTie = BuildApexWireTie("Z4_AssemblyWireTie", asmRoot.transform, mats["SteelDark"]);
            wireTie.SetActive(false);
            asmStation.AddComponent<Zone4LadderAssembly>().Configure(wallLadderA, wireTie, asmRoot);

            var plaque = BunkerAssetFactory.SpawnSubMesh(FbxAtmo, "Prop_HatchInstructionPlaque", z4, new Vector3(8.30f, 5.15f, 8.0f), new Vector3(0f, -90f, 0f), mats["SignPlaque"], true, "Z4_HatchPlaque");
            EnsureNoteColliderThickness(plaque);
            plaque.AddComponent<ReadableNoteInteractable>().Configure(
                "Read Hatch Inspection Plaque",
                "OVERHEAD ESCAPE HATCH — OUT OF SERVICE",
                new[] { AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_Sign_HatchPlaque.png") },
                new[] { "ENGRAVED PLAQUE" });

            // NE Corner Storage Crate hiding Item A: Detached Hatch Handwheel
            var cornerCrate = BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_StorageCrate", z4, new Vector3(7.55f, 3.5f, 10.35f), new Vector3(0f, 22f, 0f), mats["SteelOlive"], true, "Z4_CornerCrate");
            BunkerAssetFactory.PlaceBottomAt(cornerCrate, 3.5f);
            var handwheelObj = BunkerAssetFactory.SpawnSubMesh(FbxP4A, "Puzzle4_DetachedWheel", z4, new Vector3(8.05f, 3.5f, 9.65f), new Vector3(0f, -35f, 12f), mats["SteelRed"], true, "Pickup_DetachedWheel");
            BunkerAssetFactory.PlaceBottomAt(handwheelObj, 3.5f);
            AddPickupSphere(handwheelObj);
            handwheelObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.DetachedHandwheel);

            // South Wall Workbench + Mounted Red Wall Toolbox hiding Item B: Steel Locking Pin
            var wbObj = BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_Workbench", z4, new Vector3(5.80f, 3.5f, 5.70f), Vector3.zero, mats["WoodWorkbench"], true, "Z4_Workbench");
            BunkerAssetFactory.PlaceBottomAt(wbObj, 3.5f);
            BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_WorkbenchMat", z4, new Vector3(5.80f, 4.545f, 5.70f), Vector3.zero, mats["SignWorkbenchMat"], false, "Z4_WorkbenchMat");
            wbObj.AddComponent<WorkbenchInteractable>();

            // Coiled Steel Wire on top of Workbench
            var wirePickup = BuildSteelWirePickup("Pickup_SteelWire", z4, new Vector3(5.32f, 4.55f, 5.65f), mats["SteelDark"]);
            AddPickupSphere(wirePickup, 0.25f);
            wirePickup.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.SteelWire);

            var tbBody = BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_WallToolbox_Body", z4, new Vector3(7.45f, 4.95f, 5.25f), Vector3.zero, mats["SteelRed"], true, "Z4_WallToolbox");
            var tbLid = BunkerAssetFactory.SpawnSubMesh(FbxP4Props, "Puzzle4_WallToolbox_Lid", tbBody.transform, new Vector3(0f, 0.14f, 0.10f), Vector3.zero, mats["SteelRed"], false, "Z4_ToolboxLid");
            var pinObj = BunkerAssetFactory.SpawnSubMesh(FbxP4B, "Puzzle4_LockingPin", tbBody.transform, new Vector3(0f, 0.02f, 0.14f), new Vector3(0f, 20f, 0f), mats["SteelDark"], true, "Pickup_LockingPin");
            AddPickupSphere(pinObj);
            pinObj.AddComponent<PickupItemInteractable>().Configure(InventoryItemId.LockingPin);
            var tbComp = tbBody.AddComponent<ToolboxInteractable>();
            tbComp.Configure(tbLid.transform, tbBody.GetComponentInChildren<Collider>(), pinObj);

            // Rising Floodwater Plane spanning Zone 2/4
            var waterPlane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            waterPlane.name = "RisingFloodWater";
            waterPlane.transform.SetParent(worldRoot, false);
            waterPlane.transform.position = new Vector3(2.5f, -1.6f, 8.2f);
            waterPlane.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            waterPlane.transform.localScale = new Vector3(14f, 12f, 1f);
            Object.DestroyImmediate(waterPlane.GetComponent<Collider>());
            waterPlane.GetComponent<Renderer>().sharedMaterial = mats["WaterFlood"];

            hallu.Configure(vol, silhouette, waterPlane.transform, new[] { z4AlertLight, redAlertLight }, cam);

            // Zone Bootstrap (Shot 9 -> Zone 1 arrival fade + ambience + subtitle + flicker)
            var bootGo = new GameObject("BunkerZoneBootstrap");
            var boot = bootGo.AddComponent<BunkerZoneBootstrap>();
            boot.Configure(
                fpc,
                interactor,
                hudCtrl,
                new[] { lgtAirlock, lgtNorth },
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/06_water_pressure_groan.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/07_fluorescent_hum_alcove.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/05_blastdoor_slam_impact.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/04_footsteps_sprint.wav"),
                heldItem);
        }

        private static FirstPersonHeldItem BuildFirstPersonHeldItemRig(
            GameObject playerGo,
            Transform camTransform,
            PlayerInventory inv,
            Dictionary<string, Material> mats)
        {
            var rigRoot = new GameObject("HeldItemRig").transform;
            rigRoot.SetParent(camTransform, false);
            rigRoot.localPosition = new Vector3(0.25f, -0.20f, 0.45f);
            rigRoot.localRotation = Quaternion.identity;

            var armRoot = new GameObject("HeldRightArm").transform;
            armRoot.SetParent(rigRoot, false);
            armRoot.localPosition = new Vector3(0.06f, -0.05f, 0.08f);
            armRoot.localEulerAngles = new Vector3(-28f, -18f, 10f);

            var sleeve = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sleeve.name = "ArmSleeve";
            sleeve.transform.SetParent(armRoot, false);
            sleeve.transform.localPosition = new Vector3(0f, 0f, -0.05f);
            sleeve.transform.localScale = new Vector3(0.095f, 0.095f, 0.22f);
            Object.DestroyImmediate(sleeve.GetComponent<Collider>());
            var sleeveRend = sleeve.GetComponent<Renderer>();
            sleeveRend.sharedMaterial = mats["MotherSleeve"];
            sleeveRend.shadowCastingMode = ShadowCastingMode.Off;

            var hand = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hand.name = "ArmHand";
            hand.transform.SetParent(armRoot, false);
            hand.transform.localPosition = new Vector3(0f, 0f, 0.09f);
            hand.transform.localScale = new Vector3(0.085f, 0.085f, 0.10f);
            Object.DestroyImmediate(hand.GetComponent<Collider>());
            var handRend = hand.GetComponent<Renderer>();
            handRend.sharedMaterial = mats["MotherSkin"];
            handRend.shadowCastingMode = ShadowCastingMode.Off;

            var grip = new GameObject("ItemGripPoint").transform;
            grip.SetParent(rigRoot, false);
            grip.localPosition = new Vector3(-0.02f, 0.045f, 0.04f);
            grip.localRotation = Quaternion.identity;

            GameObject visRed = SpawnHeldVisual(FbxP1, "Puzzle1_Fuse_Red", "Held_RedFuse", grip, new Vector3(52f, -24f, 20f), 1.25f, mats["SteelRed"]);
            GameObject visYellow = SpawnHeldVisual(FbxP1, "Puzzle1_Fuse_Yellow", "Held_YellowFuse", grip, new Vector3(52f, -24f, 20f), 1.25f, mats["PipeYellow"]);
            GameObject visBlue = SpawnHeldVisual(FbxP1, "Puzzle1_Fuse_Blue", "Held_BlueFuse", grip, new Vector3(52f, -24f, 20f), 1.25f, mats["PipeBlue"]);
            GameObject visWheel = SpawnHeldVisual(FbxP4A, "Puzzle4_DetachedWheel", "Held_DetachedWheel", grip, new Vector3(55f, -35f, 15f), 0.36f, mats["SteelRed"]);
            GameObject visPin = SpawnHeldVisual(FbxP4B, "Puzzle4_LockingPin", "Held_LockingPin", grip, new Vector3(32f, -32f, 24f), 1.05f, mats["SteelDark"]);
            GameObject visRepaired = SpawnHeldVisual(FbxP4Repaired, "Puzzle4_RepairedWheel", "Held_RepairedWheel", grip, new Vector3(55f, -35f, 15f), 0.36f, mats["KitWheel"]);
            GameObject visAuxLog = SpawnHeldVisual(FbxP1, "Puzzle1_PowerNotice", "Held_AuxBusLog", grip, new Vector3(-28f, 165f, 8f), 0.48f, mats["SignNotice"]);
            GameObject visUvTorch = SpawnHeldVisual(FbxAtmo, "Prop_PocketFlashlight", "Held_UVFlashlight", grip, new Vector3(6f, -12f, 0f), 1.35f, mats["SteelDark"]);
            GameObject visSingleLadder = SpawnHeldVisual(FbxLadder, "Aluminum_Ladder_HatchStub", "Held_SingleLadder", grip, new Vector3(18f, -22f, 12f), 0.14f, mats["KitLadder"]);
            GameObject visWire = BuildHeldWireVisual(grip, mats["SteelDark"]);
            GameObject visDoubleLadder = BuildHeldDoubleLadderVisual(grip, mats);

            var uvSpotGo = new GameObject("UVFlashlightSpot");
            uvSpotGo.transform.SetParent(camTransform, false);
            uvSpotGo.transform.localPosition = new Vector3(0.16f, -0.10f, 0.25f);
            uvSpotGo.transform.localRotation = Quaternion.identity;
            var uvSpot = uvSpotGo.AddComponent<Light>();
            uvSpot.type = LightType.Spot;
            uvSpot.color = new Color(0.64f, 0.34f, 1.0f, 1f);
            uvSpot.intensity = 24f;
            uvSpot.range = 6.5f;
            uvSpot.spotAngle = 44f;
            uvSpot.innerSpotAngle = 22f;
            uvSpot.enabled = false;

            var fillLight = CreatePointLight(rigRoot, "HeldItemFillLight", new Vector3(-0.10f, 0.22f, -0.10f), new Color(1f, 0.94f, 0.85f, 1f), 0.24f, 1.0f);

            var held = playerGo.AddComponent<FirstPersonHeldItem>();
            held.Configure(inv, rigRoot, armRoot.gameObject, visRed, visYellow, visBlue, visWheel, visPin, visRepaired, fillLight, visAuxLog, visUvTorch, uvSpot, visSingleLadder, visWire, visDoubleLadder);
            return held;
        }

        private static GameObject BuildAFrameDoubleLadder(string name, Transform parent, Dictionary<string, Material> mats)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            BunkerAssetFactory.SpawnSubMesh(FbxLadder, "Aluminum_Ladder_HatchStub", root.transform, new Vector3(0f, 0f, -0.58f), new Vector3(16f, 0f, 0f), mats["KitLadder"], false, name + "_LegS");
            BunkerAssetFactory.SpawnSubMesh(FbxLadder, "Aluminum_Ladder_HatchStub", root.transform, new Vector3(0f, 0f, 0.58f), new Vector3(-16f, 0f, 0f), mats["KitLadder"], false, name + "_LegN");
            BuildApexWireTie(name + "_Wire", root.transform, mats["SteelDark"]);
            return root;
        }

        private static GameObject BuildApexWireTie(string name, Transform parent, Material wireMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            float[] railX = { -0.35f, 0.35f };
            for (int i = 0; i < railX.Length; i++)
            {
                var band = GameObject.CreatePrimitive(PrimitiveType.Cube);
                band.name = $"{name}_Band_{i}";
                band.transform.SetParent(root.transform, false);
                band.transform.localPosition = new Vector3(railX[i], 2.04f, 0f);
                band.transform.localScale = new Vector3(0.14f, 0.14f, 0.22f);
                Object.DestroyImmediate(band.GetComponent<Collider>());
                band.GetComponent<Renderer>().sharedMaterial = wireMat;
            }
            return root;
        }

        private static GameObject BuildSteelWirePickup(string name, Transform parent, Vector3 pos, Material wireMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = pos;
            for (int i = 0; i < 2; i++)
            {
                var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = $"{name}_Coil_{i}";
                ring.transform.SetParent(root.transform, false);
                ring.transform.localPosition = new Vector3(0f, 0.014f + i * 0.024f, 0f);
                ring.transform.localScale = i == 0 ? new Vector3(0.22f, 0.014f, 0.22f) : new Vector3(0.17f, 0.012f, 0.17f);
                Object.DestroyImmediate(ring.GetComponent<Collider>());
                ring.GetComponent<Renderer>().sharedMaterial = wireMat;
            }
            var strap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strap.name = $"{name}_Strap";
            strap.transform.SetParent(root.transform, false);
            strap.transform.localPosition = new Vector3(0.08f, 0.026f, 0f);
            strap.transform.localScale = new Vector3(0.05f, 0.05f, 0.03f);
            Object.DestroyImmediate(strap.GetComponent<Collider>());
            strap.GetComponent<Renderer>().sharedMaterial = wireMat;
            return root;
        }

        private static GameObject BuildHeldWireVisual(Transform grip, Material wireMat)
        {
            var holder = new GameObject("Held_SteelWire");
            holder.transform.SetParent(grip, false);
            var coil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coil.name = "Held_SteelWire_Coil";
            coil.transform.SetParent(holder.transform, false);
            coil.transform.localEulerAngles = new Vector3(52f, -20f, 15f);
            coil.transform.localScale = new Vector3(0.13f, 0.025f, 0.13f);
            Object.DestroyImmediate(coil.GetComponent<Collider>());
            var r = coil.GetComponent<Renderer>();
            r.sharedMaterial = wireMat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            holder.SetActive(false);
            return holder;
        }

        private static GameObject BuildHeldDoubleLadderVisual(Transform grip, Dictionary<string, Material> mats)
        {
            var holder = new GameObject("Held_DoubleLadder");
            holder.transform.SetParent(grip, false);
            holder.transform.localEulerAngles = new Vector3(16f, -25f, 10f);
            var sub = BuildAFrameDoubleLadder("Held_AFrame_Inner", holder.transform, mats);
            sub.transform.localScale = Vector3.one * 0.12f;
            sub.transform.localPosition = new Vector3(0f, -0.12f, 0f);
            foreach (var r in sub.GetComponentsInChildren<Renderer>(true))
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
            holder.SetActive(false);
            return holder;
        }

        private static GameObject SpawnHeldVisual(
            string fbxPath,
            string subName,
            string visualName,
            Transform gripParent,
            Vector3 localEuler,
            float uniformScale,
            Material mat)
        {
            var holder = new GameObject(visualName);
            holder.transform.SetParent(gripParent, false);
            holder.transform.localPosition = Vector3.zero;
            holder.transform.localRotation = Quaternion.identity;

            var meshObj = BunkerAssetFactory.SpawnSubMesh(fbxPath, subName, holder.transform, Vector3.zero, localEuler, mat, false, subName + "_Mesh");
            meshObj.transform.localScale = Vector3.one * uniformScale;
            foreach (var col in meshObj.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(col);
            }
            var renderers = meshObj.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
                meshObj.transform.position += holder.transform.position - b.center;
            }

            holder.SetActive(false);
            return holder;
        }

        private static void PlaceColliderWall(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = pos;
            wall.transform.localScale = size;
            wall.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void AddHollowMeshCollider(GameObject obj)
        {
            if (obj == null) return;
            foreach (var mf in obj.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.GetComponent<Collider>() == null)
                {
                    var mc = mf.gameObject.AddComponent<MeshCollider>();
                    mc.convex = false;
                }
            }
        }

        private static void AddPickupSphere(GameObject obj, float radius = 0.24f)
        {
            if (obj == null) return;
            var sc = obj.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = radius;
        }

        private static void EnsureNoteColliderThickness(GameObject obj, float minThickness = 0.15f)
        {
            if (obj == null) return;
            foreach (var bc in obj.GetComponentsInChildren<BoxCollider>(true))
            {
                Vector3 sz = bc.size;
                bc.size = new Vector3(
                    Mathf.Max(sz.x, minThickness),
                    Mathf.Max(sz.y, minThickness),
                    Mathf.Max(sz.z, minThickness));
            }
        }

        private static Light CreatePointLight(Transform parent, string name, Vector3 pos, Color col, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var lgt = go.AddComponent<Light>();
            lgt.type = LightType.Point;
            lgt.color = col;
            lgt.intensity = intensity;
            lgt.range = range;
            return lgt;
        }

        private static void PoseCharacterSeated(Transform root)
        {
            Transform hips = BunkerAssetFactory.FindDeepChild(root, "Hips");
            if (hips != null) hips.position += Vector3.down * 0.72f;

            Vector3 f = root.forward;
            Vector3 u = Vector3.up;
            Vector3 d = Vector3.down;
            BunkerAssetFactory.PoseCharacterArmsDown(root);
            BunkerAssetFactory.PointBoneDir(root, "Spine", "Chest", (u * 0.92f - f * 0.35f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "UpperLeg.L", "LowerLeg.L", (f * 0.96f + u * 0.14f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerLeg.L", "Foot.L", (f * 0.45f + d * 0.89f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "UpperLeg.R", "LowerLeg.R", (f * 0.98f + u * 0.08f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerLeg.R", "Foot.R", (f * 0.88f + d * 0.47f).normalized);
        }

        private static void PoseCharacterKneeling(Transform root)
        {
            Transform hips = BunkerAssetFactory.FindDeepChild(root, "Hips");
            if (hips != null) hips.position += Vector3.down * 0.34f;

            Vector3 f = root.forward;
            Vector3 u = Vector3.up;
            Vector3 d = Vector3.down;
            Vector3 r = root.right;
            BunkerAssetFactory.PointBoneDir(root, "Spine", "Chest", (u * 0.90f + f * 0.40f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "UpperLeg.L", "LowerLeg.L", (f * 0.72f + d * 0.69f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerLeg.L", "Foot.L", (-f * 0.85f + d * 0.52f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "UpperLeg.R", "LowerLeg.R", (f * 0.82f + d * 0.57f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerLeg.R", "Foot.R", (-f * 0.85f + d * 0.52f).normalized);
            // Reaching forward gently as if tending the bandage
            BunkerAssetFactory.PointBoneDir(root, "UpperArm.L", "LowerArm.L", (d * 0.60f + f * 0.75f - r * 0.15f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerArm.L", "Hand.L", (d * 0.25f + f * 0.95f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "UpperArm.R", "LowerArm.R", (d * 0.60f + f * 0.75f + r * 0.15f).normalized);
            BunkerAssetFactory.PointBoneDir(root, "LowerArm.R", "Hand.R", (d * 0.25f + f * 0.95f).normalized);
        }

        public static VentilationFan BuildVentilationFan(
            string fanName,
            Transform parent,
            Vector3 localPos,
            Vector3 localEuler,
            bool startRunning,
            Dictionary<string, Material> mats)
        {
            var root = new GameObject(fanName);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localRotation = Quaternion.Euler(localEuler);

            Material steelMat = mats["SteelDark"];
            Material bladeMat = mats.TryGetValue("KitLadder", out var km) ? km : mats["SteelOlive"];

            void MakePart(string pName, PrimitiveType type, Vector3 pos, Vector3 scale, Vector3 rot, Material mat, Transform partParent)
            {
                var go = GameObject.CreatePrimitive(type);
                go.name = pName;
                go.transform.SetParent(partParent, false);
                go.transform.localPosition = pos;
                go.transform.localRotation = Quaternion.Euler(rot);
                go.transform.localScale = scale;
                Object.DestroyImmediate(go.GetComponent<Collider>());
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }

            // Duct backplate + 4 frame sides (front faces local -Z)
            MakePart("Fan_DuctBack", PrimitiveType.Cube, new Vector3(0f, 0f, 0.055f), new Vector3(0.84f, 0.84f, 0.03f), Vector3.zero, mats["MeterBarDim"], root.transform);
            MakePart("Frame_Top", PrimitiveType.Cube, new Vector3(0f, 0.42f, 0f), new Vector3(0.92f, 0.08f, 0.14f), Vector3.zero, steelMat, root.transform);
            MakePart("Frame_Bottom", PrimitiveType.Cube, new Vector3(0f, -0.42f, 0f), new Vector3(0.92f, 0.08f, 0.14f), Vector3.zero, steelMat, root.transform);
            MakePart("Frame_Left", PrimitiveType.Cube, new Vector3(-0.42f, 0f, 0f), new Vector3(0.08f, 0.76f, 0.14f), Vector3.zero, steelMat, root.transform);
            MakePart("Frame_Right", PrimitiveType.Cube, new Vector3(0.42f, 0f, 0f), new Vector3(0.08f, 0.76f, 0.14f), Vector3.zero, steelMat, root.transform);

            // Rotating hub + 7 rounded pitched blades
            var pivot = new GameObject("BladePivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(0f, 0f, -0.005f);
            MakePart("Fan_Hub", PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.18f, 0.045f, 0.18f), new Vector3(90f, 0f, 0f), steelMat, pivot);
            const int bladeCount = 7;
            for (int i = 0; i < bladeCount; i++)
            {
                var arm = new GameObject($"BladeArm_{i}").transform;
                arm.SetParent(pivot, false);
                arm.localRotation = Quaternion.Euler(0f, 0f, i * (360f / bladeCount));

                var bladeHolder = new GameObject($"BladePitch_{i}").transform;
                bladeHolder.SetParent(arm, false);
                bladeHolder.localPosition = new Vector3(0f, 0.21f, 0f);
                bladeHolder.localRotation = Quaternion.Euler(0f, 24f, 0f);

                MakePart($"Fan_Blade_{i}", PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.145f, 0.009f, 0.30f), new Vector3(90f, 0f, 0f), bladeMat, bladeHolder);
            }

            // Protective front grate bars + status LED
            MakePart("Grate_H", PrimitiveType.Cube, new Vector3(0f, 0f, -0.06f), new Vector3(0.78f, 0.024f, 0.016f), Vector3.zero, steelMat, root.transform);
            MakePart("Grate_V", PrimitiveType.Cube, new Vector3(0f, 0f, -0.06f), new Vector3(0.024f, 0.78f, 0.016f), Vector3.zero, steelMat, root.transform);

            var ledGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ledGo.name = "Fan_StatusLED";
            ledGo.transform.SetParent(root.transform, false);
            ledGo.transform.localPosition = new Vector3(0.37f, -0.37f, -0.068f);
            ledGo.transform.localScale = new Vector3(0.055f, 0.055f, 0.024f);
            Object.DestroyImmediate(ledGo.GetComponent<Collider>());
            var ledRend = ledGo.GetComponent<Renderer>();
            ledRend.sharedMaterial = startRunning && mats.TryGetValue("MeterBarGreen", out var gMat) ? gMat : mats["RedLED"];

            var fan = root.AddComponent<VentilationFan>();
            fan.Configure(pivot, startRunning, ledRend, Vector3.forward);
            return fan;
        }

        public static Zone1Co2System BuildZone1Co2Monitor(
            Transform z1,
            VentilationFan z1Fan,
            FuseBoxInteractable fuseComp,
            Dictionary<string, Material> mats)
        {
            var panel = new GameObject("Z1_CO2_MonitorPanel");
            panel.transform.SetParent(z1, false);
            panel.transform.localPosition = new Vector3(-1.66f, 1.48f, 4.795f);
            panel.transform.localRotation = Quaternion.identity;

            void MakeCube(string cName, Vector3 pos, Vector3 scale, Material mat)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = cName;
                go.transform.SetParent(panel.transform, false);
                go.transform.localPosition = pos;
                go.transform.localScale = scale;
                Object.DestroyImmediate(go.GetComponent<Collider>());
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }

            // Cabinet + recessed indicator track
            MakeCube("Monitor_Cabinet", Vector3.zero, new Vector3(0.58f, 0.48f, 0.06f), mats["SteelDark"]);
            MakeCube("Monitor_BarSlot", new Vector3(0.175f, 0f, -0.032f), new Vector3(0.135f, 0.39f, 0.012f), mats["MeterBarDim"]);

            // Red warning lamp above mini LCD + subtle local red glow
            var warnLamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            warnLamp.name = "CO2_WarningLamp";
            warnLamp.transform.SetParent(panel.transform, false);
            warnLamp.transform.localPosition = new Vector3(-0.085f, 0.175f, -0.038f);
            warnLamp.transform.localScale = new Vector3(0.08f, 0.036f, 0.022f);
            Object.DestroyImmediate(warnLamp.GetComponent<Collider>());
            var warnRend = warnLamp.GetComponent<Renderer>();
            warnRend.sharedMaterial = mats["RedLED"];

            var warnLight = CreatePointLight(panel.transform, "CO2_WarningLight", new Vector3(-0.085f, 0.175f, -0.10f), RetroPalette.AccentAlert, 1.4f, 2.2f);

            // World-Space Mini LCD Canvas facing -Z toward player
            var canvasGo = new GameObject("CO2_MiniLCD_Canvas");
            canvasGo.transform.SetParent(panel.transform, false);
            canvasGo.transform.localPosition = new Vector3(-0.085f, -0.025f, -0.034f);
            canvasGo.transform.localScale = Vector3.one * 0.00105f;
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var cRt = canvasGo.GetComponent<RectTransform>();
            cRt.sizeDelta = new Vector2(310f, 240f);

            var bgGo = new GameObject("LCD_Background", typeof(RectTransform));
            bgGo.transform.SetParent(canvasGo.transform, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.14f, 0.03f, 0.03f, 1f);
            bgImg.raycastTarget = false;

            BunkerAssetFactory.CreateTmp(bgRt, "LCD_Header", "Z1 AIR / CO2", 24f, new Color(0.80f, 0.82f, 0.80f, 1f), TextAlignmentOptions.Center,
                new Vector2(0f, 0.76f), new Vector2(1f, 0.96f), Vector2.zero, Vector2.zero, FontStyles.Bold);
            var statusTxt = BunkerAssetFactory.CreateTmp(bgRt, "LCD_Status", "HIGH CO2", 42f, new Color(0.95f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center,
                new Vector2(0f, 0.48f), new Vector2(1f, 0.76f), Vector2.zero, Vector2.zero, FontStyles.Bold);
            var ppmTxt = BunkerAssetFactory.CreateTmp(bgRt, "LCD_PPM", "2725 PPM", 34f, Color.white, TextAlignmentOptions.Center,
                new Vector2(0f, 0.24f), new Vector2(1f, 0.48f), Vector2.zero, Vector2.zero, FontStyles.Bold);
            var doorTxt = BunkerAssetFactory.CreateTmp(bgRt, "LCD_Door", "DOOR LOCKED", 26f, new Color(0.95f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center,
                new Vector2(0f, 0.04f), new Vector2(1f, 0.24f), Vector2.zero, Vector2.zero, FontStyles.Bold);

            // 6 vertical stacked indicator bars (0=bottom Green .. 5=top Red; starts at 3/6 yellow)
            var barRends = new Renderer[6];
            Material greenMat = mats.TryGetValue("MeterBarGreen", out var gm) ? gm : mats["MeterBarYellow"];
            for (int i = 0; i < 6; i++)
            {
                float y = -0.140f + i * 0.056f;
                var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bar.name = $"CO2_Bar_{i}";
                bar.transform.SetParent(panel.transform, false);
                bar.transform.localPosition = new Vector3(0.175f, y, -0.040f);
                bar.transform.localScale = new Vector3(0.105f, 0.036f, 0.018f);
                Object.DestroyImmediate(bar.GetComponent<Collider>());
                var br = bar.GetComponent<Renderer>();
                if (i <= 1) br.sharedMaterial = greenMat;
                else if (i == 2) br.sharedMaterial = mats["MeterBarYellow"];
                else br.sharedMaterial = mats["MeterBarDim"];
                barRends[i] = br;
            }

            var sys = panel.AddComponent<Zone1Co2System>();
            sys.Configure(z1Fan, fuseComp, barRends, warnRend, warnLight, statusTxt, ppmTxt, doorTxt, bgImg);
            fuseComp.SetCo2System(sys);
            return sys;
        }

        public static void SetupZone3StencilUv(
            GameObject plate,
            string subName,
            Material inkMat,
            FirstPersonHeldItem heldItem,
            Transform camTransform)
        {
            if (plate == null) return;
            var oldInk = plate.transform.Find(plate.name + "_UVInk");
            if (oldInk != null) Object.DestroyImmediate(oldInk.gameObject);

            var inkObj = BunkerAssetFactory.SpawnSubMesh(FbxP3, subName, plate.transform, new Vector3(0f, 0f, 0.004f), Vector3.zero, inkMat, false, plate.name + "_UVInk");
            var existingUv = plate.GetComponent<UVPaperRevealable>() ?? plate.AddComponent<UVPaperRevealable>();
            existingUv.ConfigureSurfaceOnly(inkObj.GetComponent<MeshRenderer>(), heldItem, camTransform, 2.0f, 22f);
        }

        public static void SetupZone3ClipboardUv(
            GameObject clipObj,
            Material blankMat,
            Material steelMat,
            Material clipInkMat,
            FirstPersonHeldItem heldItem,
            Transform camTransform)
        {
            if (clipObj == null) return;
            var mr = clipObj.GetComponent<MeshRenderer>();
            if (mr != null && blankMat != null)
            {
                int slotCount = mr.sharedMaterials.Length;
                var newMats = new Material[slotCount];
                newMats[0] = blankMat;
                for (int i = 1; i < slotCount; i++) newMats[i] = steelMat != null ? steelMat : blankMat;
                mr.sharedMaterials = newMats;
            }

            var oldNote = clipObj.GetComponent<ReadableNoteInteractable>();
            if (oldNote != null) Object.DestroyImmediate(oldNote);

            var oldInk = clipObj.transform.Find("Z3_Clipboard_UVInk");
            if (oldInk != null) Object.DestroyImmediate(oldInk.gameObject);

            var inkQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            inkQuad.name = "Z3_Clipboard_UVInk";
            inkQuad.transform.SetParent(clipObj.transform, false);
            inkQuad.transform.localPosition = new Vector3(0f, 0.0165f, 0.018f);
            inkQuad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            inkQuad.transform.localScale = new Vector3(0.21f, 0.27f, 1f);
            Object.DestroyImmediate(inkQuad.GetComponent<Collider>());
            var inkRend = inkQuad.GetComponent<MeshRenderer>();
            inkRend.sharedMaterial = clipInkMat;

            var texBlank = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_UVPaper_Blank.png");
            var texFront = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_Z3Clipboard_Revealed_Front.png");
            var texBack = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_Z3Clipboard_Revealed_Back.png");

            var uvComp = clipObj.GetComponent<UVPaperRevealable>() ?? clipObj.AddComponent<UVPaperRevealable>();
            uvComp.ConfigureMultiPage(
                inkRend,
                heldItem,
                camTransform,
                texBlank,
                new[] { texFront, texBack },
                new[] { "FRONT (1 / 2)", "BACK (2 / 2)" },
                "SHIFT LOG #19 — GATE C RE-KEYED",
                "[E] Examine Clipboard Paper",
                2.2f,
                24f);
        }
    }
}
