using UnityEngine;
using UnityEngine.InputSystem;

public class PauseUI : MonoBehaviour
{
    public void OnResumeButton() //Pause/Playing切り替え
    {
        GameStateManager.Instance.TogglePause();
    }

    public void OnRestartButton() //シーン再読み込みでリスタート
    {
        GamePresenter.Instance.ReloadStage();
    }

    public void OnTitleButton() //タイトルへ
    {
        GameStateManager.Instance.ChangeState(GameState.Title);
    }

    public void OnStageSelectButton() //タイトルへ
    {
        GameStateManager.Instance.ChangeState(GameState.StageSelect);
    }
}
