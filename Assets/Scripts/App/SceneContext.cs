using UnityEngine;

public class SceneContext : MonoBehaviour
{
    [Header("Scene")]
    public SceneType sceneType;

    public virtual void OnEnter()
    {
        // викликається при вході в сцену
    }

    public virtual void OnExit()
    {
        // викликається перед виходом зі сцени
    }
}
