using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GuardViewConeDetector : MonoBehaviour
{
    public AlertManager alert;
    public string playerTag = "Player";

    private int insideCount;

    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        if (alert == null)
            alert = Object.FindFirstObjectByType<AlertManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        insideCount++;
        if (insideCount != 1) return;

        if (alert != null)
            alert.AddGuardAlert();

        SendMessageUpwards("OnPlayerDetected", SendMessageOptions.DontRequireReceiver);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        insideCount = Mathf.Max(insideCount - 1, 0);
        if (insideCount != 0) return;

        SendMessageUpwards("OnPlayerLost", SendMessageOptions.DontRequireReceiver);
    }
}
