using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text moveCountText;
    [SerializeField] private TMP_Text stageMinText;

    void OnEnable()
    {
        int count = GamePresenter.Instance.LastMoveCount;
        moveCountText.text = $"Moves:{count}"; //ゴール時の行動回数を表示
        stageMinText.text = $"Minimum:{GamePresenter.Instance.CurrentStageMin}"; //最小行動回数を表示
    }

    void Update() //escキーでStageSelectへ
    {
        if (GameStateManager.Instance.CurrentState != GameState.Result)
            return;

        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame)
            GameStateManager.Instance.ChangeState(GameState.StageSelect);
    }

    public void OnRestart() //シーン再読み込みでリスタート
    {
        GamePresenter.Instance.ReloadStage();
    }

    public void OnStageSelect() //StageSelectへ
    {
        GameStateManager.Instance.ChangeState(GameState.StageSelect);
    }

    public void OnTitle() //タイトルへ
    {
        GameStateManager.Instance.ChangeState(GameState.Title);
    }
}
