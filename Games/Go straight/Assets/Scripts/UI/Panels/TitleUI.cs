using UnityEngine;
using UnityEngine.InputSystem;

public class TitleUI : MonoBehaviour
{
    void Update()
    {
        var kb = Keyboard.current; //任意のキーで
        if (kb == null) return;
        if (kb.anyKey.wasPressedThisFrame)
            GoStageSelect();

        var mouse = Mouse.current; //マウス左クリックで
        if (mouse == null) return;
        if (mouse.leftButton.wasPressedThisFrame)
            GoStageSelect();
    }

    private void GoStageSelect() //StageSelectへ
    {
        GameStateManager.Instance.ChangeState(GameState.StageSelect);
    }
}
