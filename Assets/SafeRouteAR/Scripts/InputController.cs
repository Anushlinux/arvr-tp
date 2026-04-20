using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class InputController : MonoBehaviour
    {
        [SerializeField] private Camera inputCamera;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private ARGridPlacement arGridPlacement;
        [SerializeField] private LayerMask cellLayerMask = ~0;
        [SerializeField] private bool enableMouseInput = true;

        private void Awake()
        {
            ResolveReferences();
        }

        public void ResolveReferences()
        {
            if (inputCamera == null)
            {
                inputCamera = Camera.main;
            }

            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
            }

            if (arGridPlacement == null)
            {
                arGridPlacement = FindObjectOfType<ARGridPlacement>();
            }
        }

        private void Update()
        {
            HandleTouchInput();

            if (enableMouseInput && Input.touchCount == 0)
            {
                HandleMouseInput();
            }
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 0)
            {
                return;
            }

            Touch touch = Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began || IsPointerOverUI(touch.fingerId, touch.position))
            {
                return;
            }

            HandleScreenTap(touch.position);
        }

        private void HandleMouseInput()
        {
            if (!Input.GetMouseButtonDown(0) || IsPointerOverUI(-1, Input.mousePosition))
            {
                return;
            }

            HandleScreenTap(Input.mousePosition);
        }

        private void HandleScreenTap(Vector2 screenPosition)
        {
            if (gridManager != null && gridManager.HasGrid && TryEditCell(screenPosition))
            {
                return;
            }

            arGridPlacement?.TryPlaceGrid(screenPosition);
        }

        private bool TryEditCell(Vector2 screenPosition)
        {
            Camera activeCamera = inputCamera != null ? inputCamera : Camera.main;
            if (activeCamera == null)
            {
                return false;
            }

            Ray ray = activeCamera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f, cellLayerMask))
            {
                return false;
            }

            GridCell cell = hit.collider.GetComponentInParent<GridCell>();
            if (cell == null)
            {
                return false;
            }

            return gridManager.TrySetCellType(cell, gridManager.SelectedTool);
        }

        private static bool IsPointerOverUI(int pointerId, Vector2 screenPosition)
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            if (pointerId >= 0
                ? EventSystem.current.IsPointerOverGameObject(pointerId)
                : EventSystem.current.IsPointerOverGameObject())
            {
                return true;
            }

            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = screenPosition
            };
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            return results.Count > 0;
        }
    }
}
