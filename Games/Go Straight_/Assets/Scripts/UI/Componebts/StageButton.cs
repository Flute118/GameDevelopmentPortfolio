using UnityEngine;
using TMPro;

public class StageButton : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private StageData _stage;

    public void Setup(StageData stage) //各ステージに進むボタン
    {
        _stage = stage;
        label.text = stage.name;
    }

    public void OnClick()
    {
        GamePresenter.Instance.LoadStage(_stage);
    }
}
