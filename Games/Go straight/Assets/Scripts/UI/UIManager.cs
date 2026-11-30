using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject titleUI;
    [SerializeField] private GameObject stageSelectUI;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private GameObject resultUI;
    [SerializeField] private GameObject gameStateIndexUI;

    void Start()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged; //State変更イベントを購読
    }

    void OnDestroy()
    {
        if (GameStateManager.Instance != null)
            GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState state) //現在のGameStateに応じて表示するPanelを決定
    {
        titleUI.SetActive(state == GameState.Title);
        stageSelectUI.SetActive(state == GameState.StageSelect);
        gameUI.SetActive(state == GameState.Playing);
        pauseUI.SetActive(state == GameState.Paused);
        resultUI.SetActive(state == GameState.Result);
        gameStateIndexUI.SetActive(
            state == GameState.Playing ||
            state == GameState.Paused ||
            state == GameState.Result
        );
    }
}
