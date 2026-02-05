using UnityEngine;

public class SessionManager : MonoBehaviour
{
    public enum SessionState
    {
        NotStarted,
        Running,
        Ended
    }

    public SessionState State { get; private set; } = SessionState.NotStarted;

    [Header("Refs")]
    public FloorFlowController floorFlow;

    private void Awake()
    {
        if (floorFlow == null)
            floorFlow = Object.FindFirstObjectByType<FloorFlowController>();
    }

    private void Start()
    {
        // для MVP стартуємо одразу
        StartSession();
    }

    private void Update()
    {
        // debug-керування
        if (Input.GetKeyDown(KeyCode.R))
            StartSession();

        if (Input.GetKeyDown(KeyCode.E))
            EndSession();
    }

    public void StartSession()
    {
        if (State == SessionState.Running) return;

        State = SessionState.Running;

        if (floorFlow != null)
            floorFlow.enabled = true;

        Debug.Log("Session START");
    }

    public void EndSession()
    {
        if (State == SessionState.Ended) return;

        State = SessionState.Ended;

        if (floorFlow != null)
            floorFlow.enabled = false;

        Debug.Log("Session END");
    }
}
