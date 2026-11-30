using UnityEngine;

public class StageSelectUI : MonoBehaviour
{
    [SerializeField] private StageList stageList;
    [SerializeField] private Transform buttonRoot;
    [SerializeField] private GameObject stageButtonPrefab;

    void OnEnable()
    {
        BuildButtons();
    }

    void BuildButtons() //各ステージへ進むボタンを生成
    {
        foreach (Transform c in buttonRoot) //初期化
            Destroy(c.gameObject);

        foreach (var stage in stageList.stages) //ボタン生成
        {
            var go = Instantiate(stageButtonPrefab, buttonRoot);
            go.GetComponent<StageButton>().Setup(stage);
        }
    }

    public void OnBackToTitle() //タイトルへ
    {
        GameStateManager.Instance.ChangeState(GameState.Title);
    }
}
