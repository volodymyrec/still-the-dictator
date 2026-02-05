using UnityEngine;

public class GuardObstacle : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Child transform that holds the cone object (with collider + mesh).")]
    [SerializeField] private Transform viewConeRoot;

    [Header("Alert")]
    [Tooltip("How much alert per second while player is in view")]
    [SerializeField] private float alertPerSecond = 0.35f;

    [Tooltip("Reference to AlertManager. If empty, will FindFirstObjectByType in Awake.")]
    [SerializeField] private AlertManager alertManager;

    private bool playerDetected;

    private void Awake()
    {
        if (viewConeRoot == null)
        {
            var t = transform.Find("ViewCone");
            if (t != null) viewConeRoot = t;
        }

        if (alertManager == null)
            alertManager = Object.FindFirstObjectByType<AlertManager>();

        // НІЧОГО не прив'язуємо через SetOwner.
        // GuardViewConeDetector сам викликає OnPlayerDetected / OnPlayerLost через SendMessageUpwards.
    }

    private void Update()
    {
        if (!playerDetected) return;
        if (alertManager == null) return;

        alertManager.AddAlert(alertPerSecond * Time.deltaTime);
    }

    public void OnPlayerDetected() => playerDetected = true;
    public void OnPlayerLost() => playerDetected = false;
}
