using UnityEngine;

public class BootScene : SceneContext
{
    public override void OnEnter()
    {
        SceneFlowManager.I.LoadScene("MainMenu");
    }
}
