using UnityEngine;

public class GuardObstacle : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Optional: child transform that holds the cone object.")]
    [SerializeField] private Transform viewConeRoot;

    private void Awake()
    {
        if (viewConeRoot == null)
            viewConeRoot = transform.Find("ViewCone");
    }

    // Викликається ViewConeDetector один раз при вході (SendMessageUpwards)
    public void OnPlayerDetected()
    {
        // нічого не додаємо щосекунди
        // (Alert додається один раз у ViewConeDetector через AddGuardAlert)
    }

    public void OnPlayerLost()
    {
        // нічого робити не потрібно
    }
}
