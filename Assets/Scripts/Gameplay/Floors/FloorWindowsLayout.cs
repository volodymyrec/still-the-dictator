using UnityEngine;

[ExecuteAlways]
public class FloorWindowsLayout : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer floorRenderer;   // спрайт стіни/поверху
    [SerializeField] private Transform windowsRoot;          // контейнер Windows
    [SerializeField] private SpriteRenderer windowLeft;
    [SerializeField] private SpriteRenderer windowCenter;
    [SerializeField] private SpriteRenderer windowRight;

    [Header("Sizing")]
    [Range(0.1f, 1f)]
    [SerializeField] private float windowHeightFactor = 0.6667f; // 2/3 від поверху

    [Header("Layout")]
    [Range(0f, 0.49f)]
    [SerializeField] private float sideMarginFactor = 0.12f; // відступ від країв поверху (у % ширини)

    [SerializeField] private float yOffset = 0f; // якщо треба підняти/опустити вікна на стіні

    private void Reset()
    {
        // Автопідхват, якщо ти забудеш проставити вручну
        if (!floorRenderer) floorRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnValidate() => Apply();
    private void Awake() => Apply();

    public void Apply()
    {
        if (!floorRenderer || !windowsRoot || !windowLeft || !windowCenter || !windowRight)
            return;

        // 1) Bounds поверху у WORLD
        Bounds floorB = floorRenderer.bounds;
        float floorW = floorB.size.x;
        float floorH = floorB.size.y;

        // 2) Цільова висота вікна = 2/3 висоти поверху
        float targetWindowH = floorH * windowHeightFactor;

        // 3) Масштаб вікон (uniform), щоб мати targetWindowH у WORLD
        ApplyUniformWorldHeight(windowLeft, targetWindowH);
        ApplyUniformWorldHeight(windowCenter, targetWindowH);
        ApplyUniformWorldHeight(windowRight, targetWindowH);

        // 4) Позиції: центральне по центру поверху.
        // Доступна ширина (щоб не липло до країв)
        float margin = floorW * sideMarginFactor;
        float availableW = Mathf.Max(0.01f, floorW - margin * 2f);

        // Розкладаємо по центрах: Left = -step, Center = 0, Right = +step
        // step = 1/3 доступної ширини
        float step = availableW / 3f;

        Vector3 centerWorld = new Vector3(floorB.center.x, floorB.center.y + yOffset, windowCenter.transform.position.z);

        SetWorldPosition(windowCenter.transform, centerWorld);
        SetWorldPosition(windowLeft.transform, new Vector3(centerWorld.x - step, centerWorld.y, centerWorld.z));
        SetWorldPosition(windowRight.transform, new Vector3(centerWorld.x + step, centerWorld.y, centerWorld.z));
    }

    private void ApplyUniformWorldHeight(SpriteRenderer sr, float targetWorldHeight)
    {
        if (!sr || !sr.sprite) return;

        // поточна висота спрайта в WORLD
        float currentWorldH = sr.bounds.size.y;
        if (currentWorldH <= 0.0001f) return;

        float k = targetWorldHeight / currentWorldH;

        // uniform scale
        Transform t = sr.transform;
        t.localScale = new Vector3(t.localScale.x * k, t.localScale.y * k, t.localScale.z);
    }

    private void SetWorldPosition(Transform t, Vector3 worldPos)
    {
        // якщо вікна під windowsRoot — ставимо через world, Unity сама перерахує local
        t.position = worldPos;
    }
}
