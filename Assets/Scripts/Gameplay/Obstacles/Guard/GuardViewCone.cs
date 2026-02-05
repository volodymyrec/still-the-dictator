using UnityEngine;

public class GuardViewCone : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Якщо пусто — знайде child 'ViewCone'.")]
    [SerializeField] private Transform viewConeRoot;

    [Header("Follow")]
    [Tooltip("Локальний офсет конуса відносно охоронця, коли він дивиться ВПРАВО.")]
    [SerializeField] private Vector2 localOffset = new Vector2(0.25f, 0.15f);

    [Header("Direction")]
    [Tooltip("Мінімальний рух по X, щоб вважати, що охоронець реально рухається.")]
    [SerializeField] private float moveThreshold = 0.0005f;

    [Tooltip("Якщо true — беремо напрямок з scale.x охоронця. Якщо false — з руху по X.")]
    [SerializeField] private bool useGuardScaleForDirection = false;

    private float _prevX;
    private int _dirSign = 1; // 1 = вправо, -1 = вліво

    private void Awake()
    {
        if (viewConeRoot == null)
        {
            var t = transform.Find("ViewCone");
            if (t != null) viewConeRoot = t;
        }

        _prevX = transform.position.x;

        // застосувати одразу
        UpdateDirection(force: true);
        Apply();
    }

    private void LateUpdate()
    {
        UpdateDirection(force: false);
        Apply();
    }

    private void UpdateDirection(bool force)
    {
        if (useGuardScaleForDirection)
        {
            int sign = (transform.localScale.x >= 0f) ? 1 : -1;
            if (force || sign != _dirSign) _dirSign = sign;
            return;
        }

        float x = transform.position.x;
        float dx = x - _prevX;
        _prevX = x;

        if (Mathf.Abs(dx) < moveThreshold && !force) return;

        int signFromMove = (dx >= 0f) ? 1 : -1;
        if (force || signFromMove != _dirSign)
            _dirSign = signFromMove;
    }

    private void Apply()
    {
        if (viewConeRoot == null) return;

        // 1) позиція: офсет по X залежить від напрямку
        var p = viewConeRoot.localPosition;
        p.x = localOffset.x * _dirSign;
        p.y = localOffset.y;
        viewConeRoot.localPosition = p;

        // 2) фліп по X (як у камери)
        var s = viewConeRoot.localScale;
        s.x = Mathf.Abs(s.x) * _dirSign;
        viewConeRoot.localScale = s;
    }
}
