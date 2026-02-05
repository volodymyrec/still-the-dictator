using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlowManager : MonoBehaviour
{
    public static SceneFlowManager I { get; private set; }

    private SceneContext currentContext;

    private void Awake()
    {
        if (I != null)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        EnterCurrentScene();
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private System.Collections.IEnumerator LoadSceneRoutine(string sceneName)
    {
        if (currentContext != null)
            currentContext.OnExit();

        yield return SceneManager.LoadSceneAsync(sceneName);

        EnterCurrentScene();
    }

    private void EnterCurrentScene()
    {
        currentContext = Object.FindFirstObjectByType<SceneContext>();

        if (currentContext != null)
            currentContext.OnEnter();
    }

}
