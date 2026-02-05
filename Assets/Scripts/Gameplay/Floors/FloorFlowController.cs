using System.Collections.Generic;
using UnityEngine;

public class FloorFlowController : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject floorPrefab;

    [Header("Movement")]
    [SerializeField] private float scrollSpeed = 3f;

    [Header("Spawn/Despawn")]
    [Tooltip("Нижня межа, нижче якої ми гарантуємо заповнення поверхами.")]
    [SerializeField] private float fillBottomY = -8f;

    [Tooltip("Верхня межа, вище якої знищуємо поверхи.")]
    [SerializeField] private float despawnY = 8f;

    [Tooltip("Маленький overlap щоб не було щілин через округлення.")]
    [SerializeField] private float verticalOverlap = 0.02f;

    [Header("Count / Length")]
    [Tooltip("0 = infinite. If > 0, generates floorIndex 1..N then stops spawning new floors.")]
    [SerializeField, Min(0)] private int totalFloorsToGenerate = 0;

    [Header("Pixel Snap (optional)")]
    [SerializeField] private bool pixelSnapY = false;
    [SerializeField] private float pixelsPerUnit = 32f;

    private readonly List<GameObject> _floors = new();
    private int _nextFloorIndex = 1;

    // “якір” — де має бути НИЖНІЙ край наступного поверху
    private float _nextSpawnBottomY;
    private bool _initialized;

    private void Awake()
    {
        if (floorPrefab == null)
        {
            Debug.LogError("[FloorFlowController] floorPrefab is not assigned!");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (!_initialized)
        {
            _nextSpawnBottomY = fillBottomY;
            _initialized = true;
        }

        FillUpToTop();
    }

    private void Update()
    {
        float dy = scrollSpeed * Time.deltaTime;

        // 1) рух
        for (int i = 0; i < _floors.Count; i++)
        {
            var t = _floors[i].transform;
            var p = t.position;
            p.y = Snap(p.y + dy);
            t.position = p;
        }

        // 2) despawn зверху
        for (int i = _floors.Count - 1; i >= 0; i--)
        {
            var go = _floors[i];
            if (go == null)
            {
                _floors.RemoveAt(i);
                continue;
            }

            if (go.transform.position.y > despawnY)
            {
                Destroy(go);
                _floors.RemoveAt(i);
            }
        }

        // 3) докидаємо нові знизу, але тільки якщо НЕ досягли ліміту
        FillDownToBottom();
    }

    // ---- Core ----

    private bool CanSpawnMore()
    {
        return totalFloorsToGenerate <= 0 || _nextFloorIndex <= totalFloorsToGenerate;
    }

    private void FillUpToTop()
    {
        float safetyTop = despawnY + 2f;

        int guard = 0;
        while (HighestTopY() < safetyTop && guard++ < 200)
        {
            if (!CanSpawnMore()) break;
            SpawnOneAtNextBottom();
        }
    }

    private void FillDownToBottom()
    {
        // якщо ліміт — і ми вже створили все, то більше не заповнюємо
        if (!CanSpawnMore()) return;

        float lowestBottom = LowestBottomY();
        int guard = 0;

        while (lowestBottom > fillBottomY && guard++ < 200)
        {
            if (!CanSpawnMore()) break;

            SpawnOneAtNextBottom();
            lowestBottom = LowestBottomY();
        }
    }

    private void SpawnOneAtNextBottom()
    {
        var go = Instantiate(floorPrefab, transform);
        go.transform.position = new Vector3(0f, Snap(_nextSpawnBottomY), 0f);

        // bounds беремо ТІЛЬКИ по FloorBody (щоб балкон/камера не впливали)
        Bounds b = GetBoundsPreferFloorBody(go.transform);

        // вирівнюємо, щоб b.min.y == _nextSpawnBottomY
        float delta = _nextSpawnBottomY - b.min.y;
        if (Mathf.Abs(delta) > 0.00001f)
        {
            var p = go.transform.position;
            p.y = Snap(p.y + delta);
            go.transform.position = p;

            b = GetBoundsPreferFloorBody(go.transform);
        }

        // готуємо позицію для наступного “нижнього” поверху
        float height = b.size.y;
        _nextSpawnBottomY = b.min.y - height + verticalOverlap;

        // індекс і перешкоди
        int index = _nextFloorIndex++;
        var seg = go.GetComponent<FloorSegment>();
        if (seg != null) seg.floorIndex = index;

        var spawner = go.GetComponent<FloorSegmentObstacleSpawner>();
        if (spawner != null) spawner.ApplyForFloorIndex(index);

        _floors.Add(go);
    }

    // ---- Bounds helpers ----

    private Bounds GetBoundsPreferFloorBody(Transform root)
    {
        var floorBody = root.Find("FloorBody");
        if (floorBody != null)
        {
            var sr = FindLargestSpriteRenderer(floorBody);
            if (sr != null) return sr.bounds;
        }

        var fallback = FindLargestSpriteRenderer(root);
        if (fallback != null) return fallback.bounds;

        return new Bounds(root.position, Vector3.zero);
    }

    private static SpriteRenderer FindLargestSpriteRenderer(Transform root)
    {
        var srs = root.GetComponentsInChildren<SpriteRenderer>(true);
        SpriteRenderer best = null;
        float bestArea = -1f;

        for (int i = 0; i < srs.Length; i++)
        {
            var b = srs[i].bounds;
            float area = b.size.x * b.size.y;
            if (area > bestArea)
            {
                bestArea = area;
                best = srs[i];
            }
        }

        return best;
    }

    private float HighestTopY()
    {
        float top = float.NegativeInfinity;
        for (int i = 0; i < _floors.Count; i++)
        {
            if (_floors[i] == null) continue;
            var b = GetBoundsPreferFloorBody(_floors[i].transform);
            top = Mathf.Max(top, b.max.y);
        }

        if (_floors.Count == 0) return float.NegativeInfinity;
        return top;
    }

    private float LowestBottomY()
    {
        float bottom = float.PositiveInfinity;
        for (int i = 0; i < _floors.Count; i++)
        {
            if (_floors[i] == null) continue;
            var b = GetBoundsPreferFloorBody(_floors[i].transform);
            bottom = Mathf.Min(bottom, b.min.y);
        }

        if (_floors.Count == 0) return float.PositiveInfinity;
        return bottom;
    }

    private float Snap(float y)
    {
        if (!pixelSnapY) return y;
        if (pixelsPerUnit <= 0.0001f) return y;
        return Mathf.Round(y * pixelsPerUnit) / pixelsPerUnit;
    }

    public void ResetFlow()
    {
        _nextFloorIndex = 1;
        _nextSpawnBottomY = fillBottomY;

        for (int i = _floors.Count - 1; i >= 0; i--)
        {
            if (_floors[i] != null) Destroy(_floors[i]);
        }
        _floors.Clear();

        FillUpToTop();
    }
}
