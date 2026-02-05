using UnityEngine;

[ExecuteAlways]
public class BalconyObstacle : MonoBehaviour
{
    public enum BalconyType
    {
        Left,
        Center,
        Right
    }

    [Header("Type")]
    [SerializeField] private BalconyType type = BalconyType.Left;

    [Header("References")]
    [SerializeField] private SpriteRenderer floorRenderer;   // стіна/поверх
    [SerializeField] private SpriteRenderer windowLeft;
    [SerializeField] private SpriteRenderer windowCenter;
    [SerializeField] private SpriteRenderer windowRight;

    [SerializeField] private Transform balconyVisual;        // об’єкт зі SpriteRenderer балкону
    [SerializeField] private GuardPatrol guard;              // компонент GuardPatrol на Guard

    [Header("Tuning")]
    [SerializeField] private float gap = 0.08f;

    [Tooltip("Низ балкону = низ стіни + (висота стіни * factor). За умовою = 0.1")]
    [SerializeField] private float balconyYFactorFromBottom = 0.10f;

    [Tooltip("Ширина охоронця як частка ширини балкону. За умовою = 0.2 (1/5).")]
    [SerializeField] private float guardWidthFactor = 0.20f;

    private Vector3 guardBaseScale = Vector3.one;
    private bool guardBaseScaleCached;

    private void Awake() => Build();
    private void OnValidate()
    {
        if (!Application.isPlaying) Build();
    }

    // --- NEW: API для спавнера ---
    public void SetType(BalconyType newType)
    {
        type = newType;
    }

    public void RandomizeType()
    {
        type = (BalconyType)Random.Range(0, 3);
    }

    public void Build()
    {
        if (!floorRenderer || !windowLeft || !windowCenter || !windowRight || !balconyVisual)
            return;

        Bounds B = floorRenderer.bounds;
        Bounds L = windowLeft.bounds;
        Bounds C = windowCenter.bounds;
        Bounds R = windowRight.bounds;

        float leftX, rightX;

        switch (type)
        {
            case BalconyType.Left:
                leftX = B.min.x;
                rightX = C.min.x - gap;
                break;

            case BalconyType.Center:
                leftX = L.max.x + gap;
                rightX = R.min.x - gap;
                break;

            case BalconyType.Right:
                leftX = C.max.x + gap;
                rightX = B.max.x;
                break;

            default:
                leftX = B.min.x;
                rightX = C.min.x - gap;
                break;
        }

        if (rightX < leftX)
        {
            float mid = (leftX + rightX) * 0.5f;
            leftX = mid - 0.01f;
            rightX = mid + 0.01f;
        }

        float balconyWidth = Mathf.Max(0.01f, rightX - leftX);
        float centerX = (leftX + rightX) * 0.5f;

        // ширина по X, висота як у текстурі
        float balconyWorldH = ApplyBalconyWidthOnly(balconyWidth);
        float balconyHalfH = balconyWorldH * 0.5f;

        // Y заданий як "низ балкону"
        float balconyBottomY = B.min.y + B.size.y * balconyYFactorFromBottom;
        float balconyCenterY = balconyBottomY + balconyHalfH;

        // позиція спрайта (центр)
        Vector3 bp = balconyVisual.position;
        balconyVisual.position = new Vector3(centerX, balconyCenterY, bp.z);

        if (guard)
        {
            ScaleGuardToWidth(balconyWidth * guardWidthFactor);

            var guardSR = guard.GetComponent<SpriteRenderer>();
            float guardHalfW = guardSR ? guardSR.bounds.size.x * 0.5f : 0f;
            float guardHalfH = guardSR ? guardSR.bounds.size.y * 0.5f : 0f;

            float balconyTopY = balconyCenterY + balconyHalfH;

            Vector3 gp = guard.transform.position;
            guard.transform.position = new Vector3(centerX, balconyTopY + guardHalfH, gp.z);

            float safeLeft = leftX + guardHalfW;
            float safeRight = rightX - guardHalfW;

            if (safeRight < safeLeft)
                safeLeft = safeRight = centerX;

            guard.Setup(safeLeft, safeRight);
        }
    }

    private float ApplyBalconyWidthOnly(float targetWorldWidth)
    {
        var sr = balconyVisual.GetComponent<SpriteRenderer>();
        if (!sr || !sr.sprite) return 0f;

        float curW = sr.bounds.size.x;
        float curH = sr.bounds.size.y;

        if (curW < 0.0001f) return curH;

        float kx = targetWorldWidth / curW;

        Transform t = balconyVisual;
        t.localScale = new Vector3(t.localScale.x * kx, t.localScale.y, t.localScale.z);

        return sr.bounds.size.y;
    }

    private void ScaleGuardToWidth(float targetWorldWidth)
    {
        var sr = guard.GetComponent<SpriteRenderer>();
        if (!sr || !sr.sprite) return;

        if (!guardBaseScaleCached)
        {
            guardBaseScale = guard.transform.localScale;
            guardBaseScaleCached = true;
        }

        guard.transform.localScale = guardBaseScale;

        float curW = sr.bounds.size.x;
        if (curW < 0.0001f) return;

        float k = targetWorldWidth / curW;
        guard.transform.localScale = guardBaseScale * k;
    }
}
