using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class GridCell : MonoBehaviour
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public CellType Type { get; private set; }
        public bool IsPersonLost { get; private set; }

        private GridManager gridManager;
        private MeshRenderer tileRenderer;
        private MeshRenderer wallRenderer;
        private MeshRenderer personRenderer;
        private MeshRenderer exitMarkerRenderer;
        private MeshRenderer fireRenderer;
        private MeshRenderer smokeRenderer;
        private TextMesh exitLabel;
        private GameObject wallVisual;
        private GameObject personVisual;
        private GameObject exitMarkerVisual;
        private GameObject fireVisual;
        private GameObject smokeVisual;
        private float cellSize;
        private float tileThickness;
        private Vector3 baseFireScale;
        private float pulseSeed;

        public Vector3 WorldCenter => transform.position;

        public void Initialize(GridManager manager, int x, int y, float size, float thickness)
        {
            gridManager = manager;
            X = x;
            Y = y;
            cellSize = size;
            tileThickness = thickness;
            pulseSeed = Random.value * 10f;

            name = $"Cell_{X}_{Y}";
            ConfigureCollider();
            CreateVisuals();
            SetType(CellType.Empty);
        }

        public void SetType(CellType type)
        {
            Type = type;
            IsPersonLost = false;
            RefreshVisuals();
        }

        public void IgnitePerson()
        {
            Type = CellType.Fire;
            IsPersonLost = true;
            RefreshVisuals();
        }

        public void RefreshVisuals()
        {
            if (tileRenderer != null && gridManager != null)
            {
                tileRenderer.sharedMaterial = gridManager.GetTileMaterial(this);
            }

            SetActive(wallVisual, Type == CellType.Wall);
            SetActive(personVisual, Type == CellType.Person || IsPersonLost);
            SetActive(exitMarkerVisual, Type == CellType.Exit);
            SetActive(fireVisual, Type == CellType.Fire);
            SetActive(smokeVisual, Type == CellType.Smoke);

            if (wallRenderer != null)
            {
                wallRenderer.sharedMaterial = gridManager.WallMaterial;
            }

            if (personRenderer != null)
            {
                personRenderer.sharedMaterial = IsPersonLost ? gridManager.DangerMaterial : gridManager.PersonMaterial;
            }

            if (exitMarkerRenderer != null)
            {
                exitMarkerRenderer.sharedMaterial = gridManager.ExitMaterial;
            }

            if (fireRenderer != null)
            {
                fireRenderer.sharedMaterial = gridManager.FireMaterial;
            }

            if (smokeRenderer != null)
            {
                smokeRenderer.sharedMaterial = gridManager.SmokeMaterial;
            }
        }

        private void Update()
        {
            if (fireVisual == null || !fireVisual.activeSelf)
            {
                return;
            }

            float pulse = 1f + Mathf.Sin(Time.time * 5f + pulseSeed) * 0.12f;
            fireVisual.transform.localScale = baseFireScale * pulse;
        }

        private void ConfigureCollider()
        {
            BoxCollider cellCollider = GetComponent<BoxCollider>();
            if (cellCollider == null)
            {
                cellCollider = gameObject.AddComponent<BoxCollider>();
            }

            cellCollider.center = new Vector3(0f, tileThickness * 0.5f, 0f);
            cellCollider.size = new Vector3(cellSize * 0.96f, tileThickness, cellSize * 0.96f);
        }

        private void CreateVisuals()
        {
            GameObject tile = CreatePrimitiveChild("Tile", PrimitiveType.Cube);
            tile.transform.localPosition = new Vector3(0f, tileThickness * 0.5f, 0f);
            tile.transform.localScale = new Vector3(cellSize * 0.96f, tileThickness, cellSize * 0.96f);
            tileRenderer = tile.GetComponent<MeshRenderer>();

            wallVisual = CreatePrimitiveChild("Wall", PrimitiveType.Cube);
            wallVisual.transform.localPosition = new Vector3(0f, tileThickness + cellSize * 0.24f, 0f);
            wallVisual.transform.localScale = new Vector3(cellSize * 0.9f, cellSize * 0.48f, cellSize * 0.9f);
            wallRenderer = wallVisual.GetComponent<MeshRenderer>();

            personVisual = CreatePrimitiveChild("Person", PrimitiveType.Capsule);
            personVisual.transform.localPosition = new Vector3(0f, tileThickness + cellSize * 0.22f, 0f);
            personVisual.transform.localScale = new Vector3(cellSize * 0.2f, cellSize * 0.2f, cellSize * 0.2f);
            personRenderer = personVisual.GetComponent<MeshRenderer>();

            exitMarkerVisual = CreatePrimitiveChild("ExitMarker", PrimitiveType.Cylinder);
            exitMarkerVisual.transform.localPosition = new Vector3(0f, tileThickness + cellSize * 0.04f, 0f);
            exitMarkerVisual.transform.localScale = new Vector3(cellSize * 0.36f, cellSize * 0.025f, cellSize * 0.36f);
            exitMarkerRenderer = exitMarkerVisual.GetComponent<MeshRenderer>();

            GameObject labelObject = new GameObject("ExitLabel");
            labelObject.transform.SetParent(exitMarkerVisual.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, cellSize * 0.5f, 0f);
            labelObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            labelObject.transform.localScale = Vector3.one * cellSize * 0.08f;
            exitLabel = labelObject.AddComponent<TextMesh>();
            exitLabel.text = "EXIT";
            exitLabel.anchor = TextAnchor.MiddleCenter;
            exitLabel.alignment = TextAlignment.Center;
            exitLabel.characterSize = 1f;
            exitLabel.color = Color.white;

            fireVisual = CreatePrimitiveChild("Fire", PrimitiveType.Sphere);
            fireVisual.transform.localPosition = new Vector3(0f, tileThickness + cellSize * 0.2f, 0f);
            fireVisual.transform.localScale = new Vector3(cellSize * 0.38f, cellSize * 0.38f, cellSize * 0.38f);
            baseFireScale = fireVisual.transform.localScale;
            fireRenderer = fireVisual.GetComponent<MeshRenderer>();

            smokeVisual = CreatePrimitiveChild("Smoke", PrimitiveType.Sphere);
            smokeVisual.transform.localPosition = new Vector3(0f, tileThickness + cellSize * 0.16f, 0f);
            smokeVisual.transform.localScale = new Vector3(cellSize * 0.5f, cellSize * 0.22f, cellSize * 0.5f);
            smokeRenderer = smokeVisual.GetComponent<MeshRenderer>();
        }

        private GameObject CreatePrimitiveChild(string childName, PrimitiveType primitiveType)
        {
            GameObject child = GameObject.CreatePrimitive(primitiveType);
            child.name = childName;
            child.transform.SetParent(transform, false);

            Collider childCollider = child.GetComponent<Collider>();
            if (childCollider != null)
            {
                Destroy(childCollider);
            }

            return child;
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null && target.activeSelf != active)
            {
                target.SetActive(active);
            }
        }
    }
}
