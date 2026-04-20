using SafeRouteAR;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SafeRouteAREditor
{
    public static class SafeRouteSceneSetup
    {
        [MenuItem("Tools/SafeRoute AR/Setup Scene")]
        public static void SetupScene()
        {
            EnsureComponentOnNamedObject<ARSession>("AR Session");
            XROrigin xrOrigin = EnsureXROrigin();
            Camera arCamera = EnsureARCamera(xrOrigin);
            EnsureComponent<ARInputManager>(xrOrigin.gameObject);
            ARRaycastManager raycastManager = EnsureComponent<ARRaycastManager>(xrOrigin.gameObject);
            ARPlaneManager planeManager = EnsureComponent<ARPlaneManager>(xrOrigin.gameObject);
            ARAnchorManager anchorManager = EnsureComponent<ARAnchorManager>(xrOrigin.gameObject);
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;

            Canvas canvas = EnsureCanvas();
            EnsureEventSystem();

            GameObject managerObject = GameObject.Find("SafeRouteAR Manager");
            if (managerObject == null)
            {
                managerObject = new GameObject("SafeRouteAR Manager");
            }

            GridManager gridManager = EnsureComponent<GridManager>(managerObject);
            PathVisualizer pathVisualizer = EnsureComponent<PathVisualizer>(managerObject);
            FireSimulator fireSimulator = EnsureComponent<FireSimulator>(managerObject);
            DemoLayoutLoader demoLayoutLoader = EnsureComponent<DemoLayoutLoader>(managerObject);
            EditorFallbackController fallbackController = EnsureComponent<EditorFallbackController>(managerObject);
            ARGridPlacement placement = EnsureComponent<ARGridPlacement>(managerObject);
            InputController inputController = EnsureComponent<InputController>(managerObject);
            SafeRouteUI safeRouteUI = EnsureComponent<SafeRouteUI>(managerObject);

            SetReference(gridManager, "safeRouteUI", safeRouteUI);
            SetReference(gridManager, "fireSimulator", fireSimulator);
            SetReference(gridManager, "pathVisualizer", pathVisualizer);

            SetReference(pathVisualizer, "gridManager", gridManager);
            SetReference(pathVisualizer, "safeRouteUI", safeRouteUI);

            SetReference(fireSimulator, "gridManager", gridManager);
            SetReference(fireSimulator, "pathVisualizer", pathVisualizer);
            SetReference(fireSimulator, "safeRouteUI", safeRouteUI);

            SetReference(demoLayoutLoader, "gridManager", gridManager);
            SetReference(demoLayoutLoader, "fireSimulator", fireSimulator);
            SetReference(demoLayoutLoader, "pathVisualizer", pathVisualizer);
            SetReference(demoLayoutLoader, "safeRouteUI", safeRouteUI);

            SetReference(fallbackController, "gridManager", gridManager);
            SetReference(fallbackController, "safeRouteUI", safeRouteUI);

            SetReference(placement, "raycastManager", raycastManager);
            SetReference(placement, "planeManager", planeManager);
            SetReference(placement, "anchorManager", anchorManager);
            SetReference(placement, "gridManager", gridManager);
            SetReference(placement, "fireSimulator", fireSimulator);
            SetReference(placement, "safeRouteUI", safeRouteUI);

            SetReference(inputController, "inputCamera", arCamera);
            SetReference(inputController, "gridManager", gridManager);
            SetReference(inputController, "arGridPlacement", placement);

            SetReference(safeRouteUI, "targetCanvas", canvas);
            SetReference(safeRouteUI, "gridManager", gridManager);
            SetReference(safeRouteUI, "fireSimulator", fireSimulator);
            SetReference(safeRouteUI, "pathVisualizer", pathVisualizer);
            SetReference(safeRouteUI, "arGridPlacement", placement);
            SetReference(safeRouteUI, "demoLayoutLoader", demoLayoutLoader);
            SetReference(safeRouteUI, "fallbackController", fallbackController);

            Selection.activeGameObject = managerObject;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("SafeRoute AR scene setup complete. Press Play, then scan/tap on Android or press G in the Editor to spawn the fallback grid.");
        }

        private static XROrigin EnsureXROrigin()
        {
            XROrigin origin = Object.FindObjectOfType<XROrigin>();
            if (origin != null)
            {
                return origin;
            }

            GameObject originObject = new GameObject("XR Origin");
            return originObject.AddComponent<XROrigin>();
        }

        private static Camera EnsureARCamera(XROrigin origin)
        {
            Transform cameraOffset = origin.transform.Find("Camera Offset");
            if (cameraOffset == null)
            {
                GameObject offsetObject = new GameObject("Camera Offset");
                offsetObject.transform.SetParent(origin.transform, false);
                cameraOffset = offsetObject.transform;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("AR Camera");
                cameraObject.tag = "MainCamera";
                cameraObject.transform.SetParent(cameraOffset, false);
                cameraObject.transform.localPosition = new Vector3(0f, 1.2f, -1.8f);
                cameraObject.transform.localRotation = Quaternion.Euler(55f, 0f, 0f);
                camera = cameraObject.AddComponent<Camera>();
            }
            else if (camera.transform.parent == null)
            {
                camera.transform.SetParent(cameraOffset, true);
            }

            EnsureComponent<AudioListener>(camera.gameObject);
            EnsureComponent<ARCameraManager>(camera.gameObject);
            EnsureComponent<ARCameraBackground>(camera.gameObject);
            SetReference(origin, "m_Camera", camera);
            SetReference(origin, "m_CameraFloorOffsetObject", cameraOffset.gameObject);
            return camera;
        }

        private static Canvas EnsureCanvas()
        {
            GameObject canvasObject = GameObject.Find("SafeRouteAR Canvas");
            if (canvasObject == null)
            {
                canvasObject = new GameObject("SafeRouteAR Canvas");
            }

            Canvas canvas = EnsureComponent<Canvas>(canvasObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            EnsureComponent<CanvasScaler>(canvasObject);
            EnsureComponent<GraphicRaycaster>(canvasObject);
            return canvas;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static T EnsureComponentOnNamedObject<T>(string name) where T : Component
        {
            GameObject target = GameObject.Find(name);
            if (target == null)
            {
                target = new GameObject(name);
            }

            return EnsureComponent<T>(target);
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static void SetReference(Object target, string propertyName, Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"Could not assign {propertyName} on {target.name}; property was not found.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
