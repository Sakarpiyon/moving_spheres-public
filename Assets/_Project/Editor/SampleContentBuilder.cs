using MovingShpheres.Balls;
using MovingShpheres.Physics;
using MovingShpheres.Surfaces;
using UnityEditor;
using UnityEngine;

namespace MovingShpheres.Editor
{
    public static class SampleContentBuilder
    {
        private const string BallPhysicsProfilePath = "Assets/_Project/ScriptableObjects/PhysicsProfiles/DefaultBallPhysicsProfile.asset";
        private const string GlassMarblePrefabPath = "Assets/_Project/Prefabs/Balls/GlassMarble.prefab";
        private const string GlassMarbleDefinitionPath = "Assets/_Project/ScriptableObjects/Balls/GlassMarble.asset";
        private const string CeramicBowlPrefabPath = "Assets/_Project/Prefabs/Surfaces/CeramicBowl.prefab";
        private const string CeramicBowlDefinitionPath = "Assets/_Project/ScriptableObjects/Surfaces/CeramicBowl.asset";
        private const string BallProfileDatabasePath = "Assets/_Project/ScriptableObjects/Balls/BallProfileDatabase.asset";
        private const string SurfaceProfileDatabasePath = "Assets/_Project/ScriptableObjects/Surfaces/SurfaceProfileDatabase.asset";
        private const string GlassMarbleMaterialPath = "Assets/_Project/Art/Materials/SampleGlassMarble.mat";
        private const string GlassMarblePhysicsMaterialPath = "Assets/_Project/Art/Materials/SampleGlassMarbleContact.physicMaterial";
        private const string CeramicBowlMaterialPath = "Assets/_Project/Art/Materials/SampleCeramicBowl.mat";
        private const string CeramicBowlPhysicsMaterialPath = "Assets/_Project/Art/Materials/SampleCeramicBowlContact.physicMaterial";

        [MenuItem("Moving Shpheres/Generate Sample Ball And Surface Content")]
        public static void GenerateSampleContent()
        {
            var ballProfile = GetOrCreateAsset<PhysicsProfile>(BallPhysicsProfilePath);

            var ballPrefab = GetOrCreateGlassMarblePrefab();
            var ballDefinition = GetOrCreateAsset<BallDefinition>(GlassMarbleDefinitionPath);
            ballDefinition.id = "glass_marble";
            ballDefinition.localizationKey = "ball.glass_marble";
            ballDefinition.prefab = ballPrefab;
            ballDefinition.unlockState = BallUnlockState.Free;
            ballDefinition.physicsProfile = ballProfile;
            EditorUtility.SetDirty(ballDefinition);

            var surfacePrefab = GetOrCreateCeramicBowlPrefab();
            var surfaceDefinition = GetOrCreateAsset<SurfaceDefinition>(CeramicBowlDefinitionPath);
            surfaceDefinition.id = "ceramic_bowl";
            surfaceDefinition.localizationKey = "surface.ceramic_bowl";
            surfaceDefinition.prefab = surfacePrefab;
            surfaceDefinition.unlockState = SurfaceUnlockState.Free;
            var surfaceRenderer = surfacePrefab.GetComponent<Renderer>();
            surfaceDefinition.visualMaterial = surfaceRenderer != null ? surfaceRenderer.sharedMaterial : null;
            var surfaceCollider = surfacePrefab.GetComponent<MeshCollider>();
            surfaceDefinition.physicsMaterial = surfaceCollider != null ? surfaceCollider.sharedMaterial : null;
            EditorUtility.SetDirty(surfaceDefinition);

            var ballDatabase = GetOrCreateAsset<BallProfileDatabase>(BallProfileDatabasePath);
            SetArrayField(ballDatabase, "balls", new Object[] { ballDefinition });

            var surfaceDatabase = GetOrCreateAsset<SurfaceProfileDatabase>(SurfaceProfileDatabasePath);
            SetArrayField(surfaceDatabase, "surfaces", new Object[] { surfaceDefinition });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Moving Shpheres sample ball/surface content generated.");
        }

        private static GameObject GetOrCreateGlassMarblePrefab()
        {
            var instance = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            instance.name = "Glass Marble";
            instance.transform.localScale = Vector3.one * 0.35f;

            var body = instance.AddComponent<Rigidbody>();
            body.mass = 0.25f;
            body.linearDamping = 0.03f;
            body.angularDamping = 0.02f;

            var sphereCollider = instance.GetComponent<SphereCollider>();
            if (sphereCollider != null)
            {
                sphereCollider.sharedMaterial = GetOrCreatePhysicsMaterialAsset(GlassMarblePhysicsMaterialPath, "Sample Glass Contact", 0.15f, 0.1f, 0.2f);
            }

            var renderer = instance.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = GetOrCreateMaterialAsset(GlassMarbleMaterialPath, "Sample Glass Marble Material", new Color(0.82f, 0.92f, 0.95f, 0.55f));
            }

            instance.AddComponent<BallPhysicsController>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, GlassMarblePrefabPath);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static GameObject GetOrCreateCeramicBowlPrefab()
        {
            var instance = GameObject.CreatePrimitive(PrimitiveType.Plane);
            instance.name = "Ceramic Bowl";
            instance.transform.localScale = Vector3.one * 0.4f;

            var meshCollider = instance.GetComponent<MeshCollider>();
            if (meshCollider != null)
            {
                meshCollider.sharedMaterial = GetOrCreatePhysicsMaterialAsset(CeramicBowlPhysicsMaterialPath, "Sample Ceramic Contact", 0.28f, 0.18f, 0.01f);
            }

            var renderer = instance.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = GetOrCreateMaterialAsset(CeramicBowlMaterialPath, "Sample Ceramic Bowl Material", new Color(0.74f, 0.86f, 0.98f));
            }

            instance.AddComponent<BowlSurfaceMarker>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, CeramicBowlPrefabPath);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void SetArrayField(Object target, string propertyName, Object[] values)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(propertyName);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static Material GetOrCreateMaterialAsset(string path, string name, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                material.name = name;
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static PhysicsMaterial GetOrCreatePhysicsMaterialAsset(string path, string name, float staticFriction, float dynamicFriction, float bounciness)
        {
            var physicsMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (physicsMaterial == null)
            {
                physicsMaterial = new PhysicsMaterial(name);
                AssetDatabase.CreateAsset(physicsMaterial, path);
            }

            physicsMaterial.staticFriction = staticFriction;
            physicsMaterial.dynamicFriction = dynamicFriction;
            physicsMaterial.bounciness = bounciness;
            physicsMaterial.frictionCombine = PhysicsMaterialCombine.Average;
            physicsMaterial.bounceCombine = PhysicsMaterialCombine.Minimum;
            EditorUtility.SetDirty(physicsMaterial);
            return physicsMaterial;
        }
    }
}
