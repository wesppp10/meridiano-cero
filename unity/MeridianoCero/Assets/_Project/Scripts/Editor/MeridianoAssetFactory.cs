#if UNITY_EDITOR
using System.Collections.Generic;
using MeridianoCero.Core;
using MeridianoCero.Data;
using MeridianoCero.Enemies;
using MeridianoCero.Player;
using MeridianoCero.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MeridianoCero.Editor
{
    /// <summary>
    /// Generador de un clic para arrancar inmediatamente en Unity 6:
    /// crea SO_Movement_Default, los 5 WeaponDataSO base y la escena Gym_Movement.unity.
    /// </summary>
    public static class MeridianoAssetFactory
    {
        private const string SoFolder = "Assets/_Project/ScriptableObjects";
        private const string ScenePath = "Assets/_Project/Scenes/Gym_Movement.unity";

        [MenuItem("Meridiano Cero/Setup/Crear Assets Base y Escena Graybox")]
        public static void CreateStarterAssetsAndGym()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder(SoFolder);
            EnsureFolder("Assets/_Project/Scenes");

            MovementConfigSO movementSo = CreateOrLoadMovementConfig();
            WeaponDataSO punzo = CreateOrLoadWeapon("SO_Weapon_PunzoI", WeaponId.PunzoI, "Punzó-I", 22f, 4.5f, 8, 1, 0.5f, 1.15f, false, 0, "Clavo Guía");
            WeaponDataSO bramador = CreateOrLoadWeapon("SO_Weapon_Bramador", WeaponId.Bramador, "Bramador", 90f, 1.1f, 4, 10, 4.2f, 1.55f, false, 1, "Descarga de Retroceso");
            CreateOrLoadWeapon("SO_Weapon_AgujaVII", WeaponId.AgujaVII, "Aguja-VII", 75f, 1.6f, 5, 1, 0.1f, 1.65f, false, 2, "Hilo de Huso");
            CreateOrLoadWeapon("SO_Weapon_Diapason", WeaponId.Diapason, "Diapasón", 45f, 2.2f, 4, 1, 0.4f, 1.35f, false, 3, "Llamada de Retorno");
            CreateOrLoadWeapon("SO_Weapon_CrisolSolar", WeaponId.CrisolSolar, "Crisol Solar", 65f, 1.0f, 3, 1, 0.3f, 1.85f, false, 2, "Detonación de Prisma");

            BuildGymScene(movementSo, punzo, bramador);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Meridiano Cero] Assets base y escena Gym_Movement.unity creados correctamente.");
        }

        private static MovementConfigSO CreateOrLoadMovementConfig()
        {
            string path = $"{SoFolder}/SO_Movement_Default.asset";
            MovementConfigSO existing = AssetDatabase.LoadAssetAtPath<MovementConfigSO>(path);
            if (existing != null) return existing;

            MovementConfigSO so = ScriptableObject.CreateInstance<MovementConfigSO>();
            AssetDatabase.CreateAsset(so, path);
            return so;
        }

        private static WeaponDataSO CreateOrLoadWeapon(
            string fileName,
            WeaponId id,
            string displayName,
            float dmg,
            float rate,
            int mag,
            int pellets,
            float spread,
            float reload,
            bool auto,
            int unlockAct,
            string altName)
        {
            string path = $"{SoFolder}/{fileName}.asset";
            WeaponDataSO existing = AssetDatabase.LoadAssetAtPath<WeaponDataSO>(path);
            if (existing != null) return existing;

            WeaponDataSO so = ScriptableObject.CreateInstance<WeaponDataSO>();
            so.weaponId = id;
            so.displayName = displayName;
            so.baseDamage = dmg;
            so.fireRate = rate;
            so.magazineSize = mag;
            so.pelletsPerShot = pellets;
            so.spreadDegrees = spread;
            so.reloadDuration = reload;
            so.isAutomatic = auto;
            so.unlockAct = unlockAct;
            so.altFireName = altName;
            AssetDatabase.CreateAsset(so, path);
            return so;
        }

        private static void BuildGymScene(MovementConfigSO movementSo, WeaponDataSO punzo, WeaponDataSO bramador)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Suelo alabastro principal
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Gym_Floor_Alabaster";
            floor.transform.position = new Vector3(0f, -0.5f, 20f);
            floor.transform.localScale = new Vector3(44f, 1f, 80f);
            floor.layer = 7;

            // Rampa Coil-Slide (22 grados)
            GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = "Gym_Ramp_CoilSlide";
            ramp.transform.position = new Vector3(-8f, 2.2f, 12f);
            ramp.transform.rotation = Quaternion.Euler(22f, 0f, 0f);
            ramp.transform.localScale = new Vector3(6f, 0.5f, 16f);
            ramp.layer = 7;

            // Corredor paralelo Wall-Skim (placas de latón)
            CreateBox("Gym_WallRun_Left", new Vector3(6f, 3.2f, 22f), new Vector3(0.5f, 5f, 16f), 8);
            CreateBox("Gym_WallRun_Right", new Vector3(14f, 3.2f, 28f), new Vector3(0.5f, 5f, 16f), 8);

            // 3 nodos Pendulum Tether suspendidos
            CreateNode("PendulumNode_01", new Vector3(0f, 8.5f, 18f));
            CreateNode("PendulumNode_02", new Vector3(0f, 10.0f, 32f));
            CreateNode("PendulumNode_03", new Vector3(0f, 12.0f, 46f));

            // 4 maniquíes de prueba (EnemyBase)
            for (int i = 0; i < 4; i++)
            {
                GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                dummy.name = $"Dummy_Automaton_{i + 1}";
                dummy.transform.position = new Vector3(-9f + i * 6f, 1f, 34f);
                dummy.layer = 10;
                dummy.AddComponent<EnemyBase>();
            }

            // Jugador Vesper_Player completo
            GameObject player = new GameObject("Vesper_Player");
            player.transform.position = new Vector3(0f, 0.1f, 0f);
            player.layer = 6;

            var cc = player.AddComponent<CharacterController>();
            cc.height = movementSo.standingHeight;
            cc.radius = movementSo.capsuleRadius;
            cc.center = Vector3.up * (movementSo.standingHeight * 0.5f);

            var progression = player.AddComponent<ProgressionState>();
            SetBoolField(progression, "unlockAllForTesting", true);

            var cadence = player.AddComponent<CadenceSystem>();
            var motor = player.AddComponent<PlayerMotor>();

            GameObject camPivot = new GameObject("CameraPivot");
            camPivot.transform.SetParent(player.transform, false);
            camPivot.transform.localPosition = new Vector3(0f, movementSo.standingHeight - 0.15f, 0f);

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            mainCam.transform.SetParent(camPivot.transform, false);
            mainCam.transform.localPosition = Vector3.zero;
            mainCam.transform.localRotation = Quaternion.identity;

            var lookCam = camPivot.AddComponent<PlayerLookCamera>();
            SetObjectField(lookCam, "motor", motor);
            SetObjectField(lookCam, "playerBody", player.transform);
            SetObjectField(lookCam, "targetCamera", mainCam);

            SetObjectField(motor, "config", movementSo);
            SetObjectField(motor, "cameraPivot", camPivot.transform);
            SetObjectField(motor, "progression", progression);
            SetLayerMaskField(motor, "groundMask", (1 << 7) | (1 << 14));
            SetLayerMaskField(motor, "wallRunMask", 1 << 8);

            var tether = player.AddComponent<PendulumTether>();
            SetObjectField(tether, "motor", motor);
            SetObjectField(tether, "aimCamera", mainCam.transform);
            SetObjectField(tether, "progression", progression);
            SetLayerMaskField(tether, "nodeMask", 1 << 9);

            var rewind = player.AddComponent<RewindBlink>();
            SetObjectField(rewind, "motor", motor);
            SetObjectField(rewind, "lookCamera", lookCam);
            SetObjectField(rewind, "progression", progression);
            SetLayerMaskField(rewind, "enemyProjectileMask", 1 << 13);

            var stasis = player.AddComponent<StasisStrike>();
            SetObjectField(stasis, "aimCamera", mainCam.transform);
            SetObjectField(stasis, "progression", progression);
            SetLayerMaskField(stasis, "targetMask", (1 << 10) | (1 << 13));

            var slam = player.AddComponent<ResonanceSlam>();
            SetObjectField(slam, "motor", motor);
            SetObjectField(slam, "progression", progression);
            SetLayerMaskField(slam, "enemyMask", 1 << 10);

            var weaponController = player.AddComponent<WeaponController>();
            SetObjectField(weaponController, "progression", progression);

            LayerMask hitMask = (1 << 7) | (1 << 8) | (1 << 10) | (1 << 11);
            var w1Obj = new GameObject("Weapon_PunzoI");
            w1Obj.transform.SetParent(camPivot.transform, false);
            var w1 = w1Obj.AddComponent<HitscanWeapon>();
            w1.Configure(punzo, mainCam, lookCam, motor, cadence, hitMask);

            var w2Obj = new GameObject("Weapon_Bramador");
            w2Obj.transform.SetParent(camPivot.transform, false);
            var w2 = w2Obj.AddComponent<HitscanWeapon>();
            w2.Configure(bramador, mainCam, lookCam, motor, cadence, hitMask);

            weaponController.SetWeapons(new List<WeaponBase> { w1, w2 });

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void CreateBox(string name, Vector3 pos, Vector3 scale, int layer)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.layer = layer;
        }

        private static void CreateNode(string name, Vector3 pos)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.1f;
            go.layer = 9;
            Collider c = go.GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int idx = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, idx), path.Substring(idx + 1));
        }

        private static void SetObjectField(Object target, string fieldName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetBoolField(Object target, string fieldName, bool value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.boolValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetLayerMaskField(Object target, string fieldName, int value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.intValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
#endif
