using UnityEngine;

public class CameraObstacle : MonoBehaviour
{
    [Header("Lane")]
    [Tooltip("0 = left, 1 = mid, 2 = right. Set by FloorSegmentObstacleSpawner")]
    public int laneIndex = 1;

    [Header("Direction")]
    [Tooltip("If true: left->right, right->left, mid->random.")]
    public bool autoSetDirectionByLane = true;

    [Tooltip("1 = look right, -1 = look left (used if autoSetDirectionByLane = false)")]
    public int dirSign = 1;

    [Header("References")]
    [Tooltip("Optional: child transform that contains the visual sprite. If empty, will try to find child named 'Visual'.")]
    public Transform visualRoot;

    [Tooltip("Optional: view cone root. If empty, will try to find child named 'ViewCone'.")]
    public Transform viewConeRoot;

    [Header("Alert")]
    [Tooltip("How much alert per second while player is in view")]
    public float alertPerSecond = 0.35f;

    [Tooltip("Reference to AlertManager. If empty, will FindFirstObjectByType in Awake.")]
    public AlertManager alertManager;

    private bool playerDetected;

    private void Awake()
    {
        if (visualRoot == null)
        {
            var v = transform.Find("Visual");
            if (v != null) visualRoot = v;
        }

        if (viewConeRoot == null)
        {
            var t = transform.Find("ViewCone");
            if (t != null) viewConeRoot = t;
        }

        if (alertManager == null)
            alertManager = Object.FindFirstObjectByType<AlertManager>();

        ApplyDirection();
    }

    private void Update()
    {
        if (!playerDetected) return;
        if (alertManager == null) return;

        alertManager.AddAlert(alertPerSecond * Time.deltaTime);
    }

    private void ApplyDirection()
    {
        if (autoSetDirectionByLane)
        {
            if (laneIndex == 0) dirSign = 1;
            else if (laneIndex == 2) dirSign = -1;
            else dirSign = (Random.value < 0.5f) ? 1 : -1;
        }

        ApplyFlipTo(visualRoot, dirSign);
        ApplyFlipTo(viewConeRoot, dirSign);
    }

    public void ReapplyDirection()
    {
        ApplyDirection();
    }

    private static void ApplyFlipTo(Transform target, int sign)
    {
        if (target == null) return;

        var s = target.localScale;
        s.x = Mathf.Abs(s.x) * sign;
        target.localScale = s;
    }

    public void OnPlayerDetected() => playerDetected = true;
    public void OnPlayerLost() => playerDetected = false;
}
