using MovingShpheres.DebugTools;
using MovingShpheres.Input;
using MovingShpheres.Physics;
using MovingShpheres.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MovingShpheres.Editor
{
    public static class PrototypeSceneBuilder
    {
        private const string ExperienceScenePath = "Assets/_Project/Scenes/02_Experience.unity";
        private const string DefaultBowlProfilePath = "Assets/_Project/ScriptableObjects/PhysicsProfiles/DefaultBowlProfile.asset";
        private static readonly Color BowlColor = new Color(0.74f, 0.86f, 0.98f);
        private static readonly Color BowlOuterColor = new Color(0.46f, 0.53f, 0.6f);
        private static readonly Color LabelColor = new Color(0.92f, 0.94f, 0.96f);
        private static readonly Color MarkerRed = new Color(0.95f, 0.16f, 0.12f);
        private static readonly Color MarkerBlue = new Color(0.08f, 0.36f, 0.95f);
        private static readonly Color MarkerYellow = new Color(1f, 0.82f, 0.12f);
        private static readonly Color MarkerGreen = new Color(0.1f, 0.72f, 0.28f);
        private static readonly Color MarkerBlack = new Color(0.02f, 0.02f, 0.025f);

        [MenuItem("Moving Shpheres/Build First Prototype Scene")]
        public static void BuildFirstPrototypeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "02_Experience";

            CreateCamera();
            CreateLight();

            var ball = CreateBall();
            var bowlRoot = CreateBowlTestArea();
            CreateSceneLabel();

            var systems = new GameObject("Prototype Systems");
            var touchInput = systems.AddComponent<BowlTouchInputProvider>();
            var gyroInput = systems.AddComponent<GyroInputProvider>();
            var bowlTiltController = systems.AddComponent<BowlTiltController>();
            var experienceUi = systems.AddComponent<ExperienceUIController>();
            var debugPanel = systems.AddComponent<DebugPanelController>();

            var bowlProfile = GetOrCreateDefaultBowlProfile();
            touchInput.SetCamera(Camera.main);
            touchInput.SetProfile(bowlProfile);
            gyroInput.SetProfile(bowlProfile);

            var bowlTiltRig = bowlTiltController.GetComponent<BowlTiltRig>();
            bowlTiltRig.SetProviders(touchInput, gyroInput);

            SetObject(bowlTiltController, "bowlRoot", bowlRoot.transform);
            bowlTiltController.SetBall(ball);
            bowlTiltController.SetBowlBody(bowlRoot.GetComponent<Rigidbody>());
            bowlTiltController.SetProfile(bowlProfile);
            SetObject(experienceUi, "ball", ball);
            experienceUi.SetBowlTiltController(bowlTiltController);
            SetObject(debugPanel, "bowlTiltController", bowlTiltController);

            CreateCanvas(experienceUi, debugPanel, ball);

            EditorSceneManager.SaveScene(scene, ExperienceScenePath);
            AssetDatabase.Refresh();
            Debug.Log("Moving Shpheres prototype scene created: " + ExperienceScenePath);
        }

        [MenuItem("Moving Shpheres/Add Rotation Markers To Open Scene")]
        public static void AddRotationMarkersToOpenScene()
        {
            var ball = GameObject.Find("Prototype Steel Ball");
            if (ball != null)
            {
                ClearMarkerChildren(ball.transform);
                CreateBallMarkers(ball.transform);
            }

            var bowl = GameObject.Find("Round Ceramic Bowl");
            if (bowl != null)
            {
                ClearMarkerChildren(bowl.transform);
                CreateBowlMarkers(bowl.transform, 3.45f, 2.25f);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Moving Shpheres rotation markers added to the open scene.");
        }

        private static BowlPhysicsProfile GetOrCreateDefaultBowlProfile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<BowlPhysicsProfile>(DefaultBowlProfilePath);
            if (existing != null)
            {
                return existing;
            }

            var profile = ScriptableObject.CreateInstance<BowlPhysicsProfile>();
            AssetDatabase.CreateAsset(profile, DefaultBowlProfilePath);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 10.2f, -8.8f);
            cameraObject.transform.rotation = Quaternion.Euler(58f, 0f, 0f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.orthographic = true;
            camera.orthographicSize = 6.2f;
            cameraObject.AddComponent<AudioListener>();
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
        }

        private static BallPhysicsController CreateBall()
        {
            var ballObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballObject.name = "Prototype Steel Ball";
            ballObject.transform.position = new Vector3(-1.05f, 1.85f, -1.15f);
            ballObject.transform.localScale = Vector3.one * 0.72f;

            var body = ballObject.AddComponent<Rigidbody>();
            body.mass = 1.65f;
            body.linearDamping = 0.055f;
            body.angularDamping = 0.035f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            var ballCollider = ballObject.GetComponent<SphereCollider>();
            if (ballCollider != null)
            {
                ballCollider.sharedMaterial = CreatePhysicsMaterial("Prototype Steel Contact", 0.22f, 0.16f, 0.03f);
            }

            var controller = ballObject.AddComponent<BallPhysicsController>();
            controller.SetInitialMotion(new Vector3(0.35f, 0f, 0.2f), new Vector3(0.08f, 0f, -0.12f));
            CreateBallMarkers(ballObject.transform);
            return controller;
        }

        private static GameObject CreateBowlTestArea()
        {
            const float bowlRadius = 3.45f;
            const float bowlDepth = 2.25f;
            const float rimHeight = 0.72f;

            var root = new GameObject("Bowl Prototype");
            var rootBody = root.AddComponent<Rigidbody>();
            rootBody.isKinematic = true;
            rootBody.interpolation = RigidbodyInterpolation.Interpolate;

            var bowl = new GameObject("Round Ceramic Bowl");
            bowl.transform.SetParent(root.transform, false);

            var mesh = CreateRoundBowlMesh(bowlRadius, bowlDepth, rimHeight, 96, 28, false);
            var meshFilter = bowl.AddComponent<MeshFilter>();
            meshFilter.sharedMesh = mesh;

            var meshRenderer = bowl.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterials = new[]
            {
                CreateMaterial("Prototype Bowl Inner", BowlColor),
                CreateMaterial("Prototype Bowl Outer", BowlOuterColor)
            };

            var meshCollider = bowl.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = CreateRoundBowlMesh(bowlRadius, bowlDepth, rimHeight, 96, 28, true);
            meshCollider.convex = false;
            meshCollider.sharedMaterial = CreatePhysicsMaterial("Prototype Ceramic Contact", 0.28f, 0.18f, 0.01f);
            bowl.AddComponent<BowlSurfaceMarker>();

            CreateBowlMarkers(bowl.transform, bowlRadius, bowlDepth);
            return root;
        }

        private static void CreateSceneLabel()
        {
            var labelObject = new GameObject("Prototype Label");
            labelObject.transform.position = new Vector3(0f, -0.1f, -4.15f);
            labelObject.transform.rotation = Quaternion.Euler(65f, 0f, 0f);

            var text = labelObject.AddComponent<TextMesh>();
            text.text = "Left hold: tilt + circular spin | Right/Q/E: debug spin | Watch marks for roll vs slide";
            text.characterSize = 0.18f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = LabelColor;
        }

        private static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation, Color color)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            if (parent != null)
            {
                cube.transform.SetParent(parent, false);
            }
            cube.transform.position = position;
            cube.transform.rotation = rotation;
            cube.transform.localScale = scale;

            var renderer = cube.GetComponent<Renderer>();
            if (renderer != null)
            {
                var material = new Material(Shader.Find("Standard"));
                material.color = color;
                renderer.sharedMaterial = material;
            }

            return cube;
        }

        private static void CreateBallMarkers(Transform ball)
        {
            CreateSurfaceMarker(ball, "Ball Red North Mark", new Vector3(0f, 0.25f, 1f), 0.24f, MarkerRed);
            CreateSurfaceMarker(ball, "Ball Blue East Mark", new Vector3(1f, 0.1f, 0f), 0.22f, MarkerBlue);
            CreateSurfaceMarker(ball, "Ball Yellow Top Mark", new Vector3(-0.18f, 1f, 0.25f), 0.22f, MarkerYellow);
            CreateStripeMarker(ball, "Ball Black Roll Stripe", new Vector3(0f, 0f, 1f), new Vector3(0.09f, 0.09f, 0.76f), MarkerBlack);
            CreateStripeMarker(ball, "Ball Green Cross Stripe", new Vector3(1f, 0f, 0f), new Vector3(0.72f, 0.08f, 0.08f), MarkerGreen);
        }

        private static void CreateBowlMarkers(Transform bowl, float radius, float depth)
        {
            CreateBowlDot(bowl, "Bowl North Red Mark", 0f, 0.72f, radius, depth, 0.42f, MarkerRed);
            CreateBowlDot(bowl, "Bowl East Blue Mark", 90f, 0.72f, radius, depth, 0.42f, MarkerBlue);
            CreateBowlDot(bowl, "Bowl South Yellow Mark", 180f, 0.72f, radius, depth, 0.42f, MarkerYellow);
            CreateBowlDot(bowl, "Bowl West Green Mark", 270f, 0.72f, radius, depth, 0.42f, MarkerGreen);
            CreateBowlDot(bowl, "Bowl Center Black Mark", 0f, 0.04f, radius, depth, 0.32f, MarkerBlack);
            CreateRimMarker(bowl, "Bowl North Rim Red Post", 0f, radius * 0.92f, MarkerRed);
            CreateRimMarker(bowl, "Bowl East Rim Blue Post", 90f, radius * 0.92f, MarkerBlue);
            CreateRimMarker(bowl, "Bowl South Rim Yellow Post", 180f, radius * 0.92f, MarkerYellow);
            CreateRimMarker(bowl, "Bowl West Rim Green Post", 270f, radius * 0.92f, MarkerGreen);
        }

        private static void CreateSurfaceMarker(Transform parent, string name, Vector3 localDirection, float size, Color color)
        {
            var direction = localDirection.normalized;
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = name;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = direction * 0.62f;
            marker.transform.localScale = Vector3.one * size;
            RemoveCollider(marker);
            SetMarkerMaterial(marker, color);
        }

        private static void CreateStripeMarker(Transform parent, string name, Vector3 localPosition, Vector3 scale, Color color)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = name;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = localPosition.normalized * 0.64f;
            marker.transform.localScale = scale;
            marker.transform.localRotation = Quaternion.identity;
            RemoveCollider(marker);
            SetMarkerMaterial(marker, color);
        }

        private static void CreateBowlDot(
            Transform parent,
            string name,
            float angleDegrees,
            float normalizedRadius,
            float radius,
            float depth,
            float size,
            Color color)
        {
            float angle = angleDegrees * Mathf.Deg2Rad;
            float t = Mathf.Clamp01(normalizedRadius);
            float x = Mathf.Sin(angle) * radius * t;
            float z = Mathf.Cos(angle) * radius * t;
            float y = -depth * (1f - t * t) + 0.045f;

            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = name;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = new Vector3(x, y, z);
            marker.transform.localScale = new Vector3(size, size * 0.45f, size);
            RemoveCollider(marker);
            SetMarkerMaterial(marker, color);
        }

        private static void CreateRimMarker(Transform parent, string name, float angleDegrees, float radius, Color color)
        {
            float angle = angleDegrees * Mathf.Deg2Rad;
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = name;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = new Vector3(Mathf.Sin(angle) * radius, 0.9f, Mathf.Cos(angle) * radius);
            marker.transform.localScale = new Vector3(0.13f, 0.35f, 0.13f);
            RemoveCollider(marker);
            SetMarkerMaterial(marker, color);
        }

        private static void ClearMarkerChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i);
                if (child.name.Contains(" Mark") || child.name.Contains(" Rim "))
                {
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
                }
            }
        }

        private static void RemoveCollider(GameObject gameObject)
        {
            var collider = gameObject.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }
        }

        private static void SetMarkerMaterial(GameObject gameObject, Color color)
        {
            var renderer = gameObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                var material = CreateMaterial(gameObject.name + " Material", color);
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 0.35f);
                renderer.sharedMaterial = material;
            }
        }

        private static Mesh CreateRoundBowlMesh(float radius, float depth, float rimHeight, int segments, int rings, bool doubleSided)
        {
            var vertices = new System.Collections.Generic.List<Vector3>();
            var triangles = new System.Collections.Generic.List<int>();
            var outerTriangles = new System.Collections.Generic.List<int>();

            vertices.Add(new Vector3(0f, -depth, 0f));

            for (int ring = 1; ring <= rings; ring++)
            {
                float t = ring / (float)rings;
                float ringRadius = radius * t;
                float y = -depth * (1f - t * t);

                for (int segment = 0; segment < segments; segment++)
                {
                    float angle = segment * Mathf.PI * 2f / segments;
                    vertices.Add(new Vector3(Mathf.Cos(angle) * ringRadius, y, Mathf.Sin(angle) * ringRadius));
                }
            }

            for (int segment = 0; segment < segments; segment++)
            {
                int nextSegment = (segment + 1) % segments;
                int current = 1 + segment;
                int next = 1 + nextSegment;

                triangles.Add(0);
                triangles.Add(next);
                triangles.Add(current);
            }

            for (int ring = 0; ring < rings - 1; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int nextSegment = (segment + 1) % segments;
                    int current = 1 + ring * segments + segment;
                    int next = 1 + ring * segments + nextSegment;
                    int above = 1 + (ring + 1) * segments + segment;
                    int aboveNext = 1 + (ring + 1) * segments + nextSegment;

                    triangles.Add(current);
                    triangles.Add(next);
                    triangles.Add(above);

                    triangles.Add(next);
                    triangles.Add(aboveNext);
                    triangles.Add(above);
                }
            }

            int rimBottomStart = 1 + (rings - 1) * segments;
            int rimTopStart = vertices.Count;
            for (int segment = 0; segment < segments; segment++)
            {
                float angle = segment * Mathf.PI * 2f / segments;
                vertices.Add(new Vector3(Mathf.Cos(angle) * radius, rimHeight * 0.65f, Mathf.Sin(angle) * radius));
            }

            int lipInnerStart = vertices.Count;
            float lipInnerRadius = radius * 0.88f;
            for (int segment = 0; segment < segments; segment++)
            {
                float angle = segment * Mathf.PI * 2f / segments;
                vertices.Add(new Vector3(Mathf.Cos(angle) * lipInnerRadius, rimHeight, Mathf.Sin(angle) * lipInnerRadius));
            }

            for (int segment = 0; segment < segments; segment++)
            {
                int nextSegment = (segment + 1) % segments;
                int bottom = rimBottomStart + segment;
                int bottomNext = rimBottomStart + nextSegment;
                int top = rimTopStart + segment;
                int topNext = rimTopStart + nextSegment;
                int lip = lipInnerStart + segment;
                int lipNext = lipInnerStart + nextSegment;

                outerTriangles.Add(bottom);
                outerTriangles.Add(top);
                outerTriangles.Add(bottomNext);

                outerTriangles.Add(bottomNext);
                outerTriangles.Add(top);
                outerTriangles.Add(topNext);

                triangles.Add(top);
                triangles.Add(lip);
                triangles.Add(topNext);

                triangles.Add(topNext);
                triangles.Add(lip);
                triangles.Add(lipNext);
            }

            var mesh = new Mesh();
            mesh.name = "Procedural Round Bowl";
            mesh.SetVertices(vertices);
            mesh.subMeshCount = 2;
            if (doubleSided)
            {
                AddReversedTriangles(triangles);
                AddReversedTriangles(outerTriangles);
            }
            mesh.SetTriangles(triangles, 0);
            mesh.SetTriangles(outerTriangles, 1);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddReversedTriangles(System.Collections.Generic.List<int> triangles)
        {
            int originalCount = triangles.Count;
            for (int i = 0; i < originalCount; i += 3)
            {
                triangles.Add(triangles[i]);
                triangles.Add(triangles[i + 2]);
                triangles.Add(triangles[i + 1]);
            }
        }

        private static Material CreateMaterial(string name, Color color)
        {
            var material = new Material(Shader.Find("Standard"));
            material.name = name;
            material.color = color;
            return material;
        }

        private static PhysicsMaterial CreatePhysicsMaterial(string name, float staticFriction, float dynamicFriction, float bounciness)
        {
            var material = new PhysicsMaterial(name)
            {
                staticFriction = staticFriction,
                dynamicFriction = dynamicFriction,
                bounciness = bounciness,
                frictionCombine = PhysicsMaterialCombine.Average,
                bounceCombine = PhysicsMaterialCombine.Minimum
            };
            return material;
        }

        private static void CreateCanvas(
            ExperienceUIController experienceUi,
            DebugPanelController debugPanel,
            BallPhysicsController ball)
        {
            var canvasObject = new GameObject("Prototype Canvas");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();
            CreateEventSystem();

            var resetButton = CreateButton(canvasObject.transform, "Restart Button", "Restart Ball", new Vector2(190f, 58f), new Vector2(24f, -24f));
            UnityEventTools.AddPersistentListener(resetButton.onClick, experienceUi.ResetExperience);
            experienceUi.SetRestartButton(resetButton);

            var modeButton = CreateButton(canvasObject.transform, "Mode Button", "Input Mode", new Vector2(120f, 48f), new Vector2(230f, -24f));
            UnityEventTools.AddPersistentListener(modeButton.onClick, experienceUi.CycleInputMode);

            var speedText = CreateText(canvasObject.transform, "Speed Text", "debug.speed", new Vector2(260f, 28f), new Vector2(24f, -96f));
            var angularText = CreateText(canvasObject.transform, "Angular Velocity Text", "debug.angular_velocity", new Vector2(260f, 28f), new Vector2(24f, -128f));
            var massText = CreateText(canvasObject.transform, "Mass Text", "debug.mass", new Vector2(260f, 28f), new Vector2(24f, -160f));
            var modeText = CreateText(canvasObject.transform, "Mode Text", "experience.mode", new Vector2(260f, 28f), new Vector2(24f, -192f));

            SetObject(debugPanel, "ball", ball);
            SetObject(debugPanel, "speedText", speedText);
            SetObject(debugPanel, "angularVelocityText", angularText);
            SetObject(debugPanel, "massText", massText);
            SetObject(debugPanel, "modeText", modeText);
        }

        private static void CreateEventSystem()
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static Button CreateButton(Transform parent, string name, string labelKey, Vector2 size, Vector2 anchoredPosition)
        {
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);

            var rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.12f, 0.14f, 0.16f, 0.86f);
            var button = buttonObject.AddComponent<Button>();

            var text = CreateText(buttonObject.transform, "Label", labelKey, size, Vector2.zero);
            text.alignment = TextAnchor.MiddleCenter;

            return button;
        }

        private static Text CreateText(Transform parent, string name, string labelKey, Vector2 size, Vector2 anchoredPosition)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            var rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            var text = textObject.AddComponent<Text>();
            text.text = labelKey;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            return text;
        }

        private static void SetObject(Object target, string propertyName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(propertyName).objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
