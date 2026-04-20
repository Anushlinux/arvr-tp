using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class ARGridPlacement : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private ARAnchorManager anchorManager;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private FireSimulator fireSimulator;
        [SerializeField] private SafeRouteUI safeRouteUI;
        [SerializeField] private float placementHeightOffset = 0.01f;
        [SerializeField] private bool hidePlanesAfterPlacement = true;

        private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
        private bool waitingForPlacement = true;

        public bool WaitingForPlacement => waitingForPlacement;

        private void Awake()
        {
            ResolveReferences();
        }

        public void ResolveReferences()
        {
            if (raycastManager == null)
            {
                raycastManager = FindObjectOfType<ARRaycastManager>();
            }

            if (planeManager == null)
            {
                planeManager = FindObjectOfType<ARPlaneManager>();
            }

            if (anchorManager == null)
            {
                anchorManager = FindObjectOfType<ARAnchorManager>();
            }

            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
            }

            if (fireSimulator == null)
            {
                fireSimulator = FindObjectOfType<FireSimulator>();
            }

            if (safeRouteUI == null)
            {
                safeRouteUI = FindObjectOfType<SafeRouteUI>();
            }
        }

        private void Start()
        {
            if (planeManager != null)
            {
                planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            }
        }

        public bool TryPlaceGrid(Vector2 screenPosition)
        {
            if (!waitingForPlacement || gridManager == null || raycastManager == null || !raycastManager.enabled)
            {
                return false;
            }

            if (!raycastManager.Raycast(screenPosition, Hits, TrackableType.PlaneWithinPolygon))
            {
                return false;
            }

            foreach (ARRaycastHit hit in Hits)
            {
                if (!IsHorizontalPlane(hit))
                {
                    continue;
                }

                Pose pose = hit.pose;
                Vector3 position = pose.position + pose.up * placementHeightOffset;
                gridManager.CreateGrid(position, pose.rotation);
                AttachAnchorIfAvailable();
                waitingForPlacement = false;

                if (hidePlanesAfterPlacement)
                {
                    SetPlaneVisualization(false);
                }

                safeRouteUI?.SetStatus("Choose a tool and tap cells");
                safeRouteUI?.ClearWarning();
                return true;
            }

            return false;
        }

        public void BeginReposition()
        {
            fireSimulator?.StopAndClearSimulationState();
            gridManager?.ClearGrid();
            waitingForPlacement = true;
            SetPlaneVisualization(true);
            safeRouteUI?.SetStatus("Scan a flat surface and tap to place grid");
            safeRouteUI?.ClearWarning();
        }

        private bool IsHorizontalPlane(ARRaycastHit hit)
        {
            if (planeManager == null)
            {
                return true;
            }

            ARPlane plane = planeManager.GetPlane(hit.trackableId);
            return plane == null || plane.alignment == PlaneAlignment.HorizontalUp || plane.alignment == PlaneAlignment.HorizontalDown;
        }

        private void AttachAnchorIfAvailable()
        {
            if (anchorManager == null || gridManager == null || gridManager.GridRoot == null)
            {
                return;
            }

            if (gridManager.GridRoot.GetComponent<ARAnchor>() == null)
            {
                gridManager.GridRoot.gameObject.AddComponent<ARAnchor>();
            }
        }

        private void SetPlaneVisualization(bool visible)
        {
            if (planeManager == null)
            {
                return;
            }

            planeManager.enabled = visible;
            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane != null)
                {
                    plane.gameObject.SetActive(visible);
                }
            }
        }
    }
}
