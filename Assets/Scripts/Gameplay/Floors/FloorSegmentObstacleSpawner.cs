using UnityEngine;

public class FloorSegmentObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject cameraPrefab;

    [Header("Balcony")]
    [SerializeField] private BalconyObstacle balconyObstacle;

    [Header("Rules")]
    [Tooltip("Кожен N-й поверх має рівно одну перешкоду (камера або балкон).")]
    [SerializeField] private int everyNFloors = 3;

    [Range(0f, 1f)]
    [SerializeField] private float cameraChance = 0.5f;

    [Header("Placement")]
    [SerializeField] private float cameraLocalY = 0.3f;

    private int _lastAppliedIndex = int.MinValue;

    private void OnEnable()
    {
        ClearAllImmediate();
        _lastAppliedIndex = int.MinValue;
    }

    public void ApplyForFloorIndex(int floorIndex)
    {
        if (floorIndex <= 0) return;

        if (_lastAppliedIndex == floorIndex) return;
        _lastAppliedIndex = floorIndex;

        ClearAll();

        if (everyNFloors <= 0) return;
        if (floorIndex % everyNFloors != 0) return;

        bool spawnCamera = (Random.value < cameraChance);

        if (spawnCamera)
        {
            if (cameraPrefab != null) SpawnCamera();
            else SpawnBalcony();
        }
        else
        {
            SpawnBalcony();
        }
    }

    private void SpawnBalcony()
    {
        if (balconyObstacle == null) return;

        // NEW: тип балкону випадковий (Left/Center/Right)
        balconyObstacle.RandomizeType();

        balconyObstacle.gameObject.SetActive(true);
        balconyObstacle.Build();
    }

    private void ClearAll()
    {
        var cameras = GetComponentsInChildren<CameraObstacle>(true);
        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
                Destroy(cameras[i].gameObject);
        }

        if (balconyObstacle != null)
            balconyObstacle.gameObject.SetActive(false);
    }

    private void ClearAllImmediate()
    {
        var cameras = GetComponentsInChildren<CameraObstacle>(true);
        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
                DestroyImmediate(cameras[i].gameObject);
        }

        if (balconyObstacle != null)
            balconyObstacle.gameObject.SetActive(false);
    }

    private void SpawnCamera()
    {
        int lane = Random.Range(0, 3);

        var cam = Instantiate(cameraPrefab, transform);
        cam.transform.localRotation = Quaternion.identity;

        int dirSign;
        if (lane == 0) dirSign = 1;
        else if (lane == 2) dirSign = -1;
        else dirSign = (Random.value < 0.5f) ? 1 : -1;

        var floorSR = FindLargestSpriteRenderer(transform);
        var camVisualSR = FindCameraVisualSpriteRenderer(cam.transform);

        Vector3 worldPos = transform.TransformPoint(new Vector3(0f, cameraLocalY, 0f));

        if (floorSR != null && camVisualSR != null)
        {
            Bounds floorB = floorSR.bounds;
            Bounds camB = camVisualSR.bounds;

            float halfW = camB.extents.x;
            float x;

            if (lane == 0) x = floorB.min.x + halfW;
            else if (lane == 2) x = floorB.max.x - halfW;
            else x = floorB.center.x;

            worldPos.x = x;
        }

        cam.transform.position = new Vector3(worldPos.x, worldPos.y, cam.transform.position.z);

        var cameraObstacle = cam.GetComponent<CameraObstacle>();
        if (cameraObstacle != null)
        {
            cameraObstacle.laneIndex = lane;
            cameraObstacle.autoSetDirectionByLane = false;
            cameraObstacle.dirSign = dirSign;
            cameraObstacle.ReapplyDirection();
        }
        else
        {
            FlipChild(cam.transform, "Visual", dirSign);
            FlipChild(cam.transform, "ViewCone", dirSign);
        }
    }

    private static void FlipChild(Transform root, string childName, int dirSign)
    {
        var t = root.Find(childName);
        if (t == null) return;

        var s = t.localScale;
        s.x = Mathf.Abs(s.x) * dirSign;
        t.localScale = s;
    }

    private static SpriteRenderer FindCameraVisualSpriteRenderer(Transform cameraRoot)
    {
        var visual = cameraRoot.Find("Visual");
        if (visual == null) return null;
        return visual.GetComponent<SpriteRenderer>();
    }

    private static SpriteRenderer FindLargestSpriteRenderer(Transform root)
    {
        var srs = root.GetComponentsInChildren<SpriteRenderer>(true);
        SpriteRenderer best = null;
        float bestW = -1f;

        for (int i = 0; i < srs.Length; i++)
        {
            var sr = srs[i];
            float w = sr.bounds.size.x;
            if (w > bestW)
            {
                bestW = w;
                best = sr;
            }
        }

        return best;
    }
}
