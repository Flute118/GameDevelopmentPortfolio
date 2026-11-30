using UnityEngine;
using TMPro;

public class StageIndexUI : MonoBehaviour
{
    [SerializeField] private TMP_Text stageLabel;

    void Start()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged; //State変更イベントを購読
    }

    void OnDisable()
    {
        if (GameStateManager.Instance != null)
            GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState state) //表示するStage番号を切り替え 表示/非表示はUIManagerで管理
    {
        stageLabel.text = $"Stage{GamePresenter.Instance.CurrentStageIndex}";
    }
}
