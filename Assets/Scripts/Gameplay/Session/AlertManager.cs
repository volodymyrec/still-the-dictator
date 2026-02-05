using UnityEngine;

public class AlertManager : MonoBehaviour
{
    [Header("Alert (0..1)")]
    [Range(0f, 1f)]
    public float alert01 = 0f;

    [Header("Steps")]
    [SerializeField] private float cameraStep = 0.25f;
    [SerializeField] private float guardStep = 0.50f;

    [Header("Refs")]
    public SessionManager session;

    private bool failed;

    // GUI
    private GUIStyle textStyle;

    private void Awake()
    {
        if (session == null)
            session = Object.FindFirstObjectByType<SessionManager>();

        ResetAlert();

        textStyle = new GUIStyle
        {
            fontSize = 22,
            normal = { textColor = Color.white }
        };
    }

    public void ResetAlert()
    {
        alert01 = 0f;
        failed = false;
    }

    public void AddCameraAlert() => AddAlert(cameraStep);
    public void AddGuardAlert() => AddAlert(guardStep);

    public void AddAlert(float value01)
    {
        if (failed) return;
        if (session == null) return;
        if (session.State != SessionManager.SessionState.Running) return;

        alert01 = Mathf.Clamp01(alert01 + value01);

        if (alert01 >= 1f)
            Fail();
    }

    private void Fail()
    {
        failed = true;
        Debug.Log("FAIL: Alert reached 100%");
        session.EndSession();
    }

    // 🔥 ЄДИНЕ місце для GUI
    private void OnGUI()
    {
        int percent = Mathf.RoundToInt(alert01 * 100f);
        GUI.Label(
            new Rect(Screen.width - 160, 20, 150, 30),
            $"ALERT: {percent}%",
            textStyle
        );
    }
}
