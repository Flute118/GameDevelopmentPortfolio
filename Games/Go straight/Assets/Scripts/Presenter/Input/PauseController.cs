using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    void Update() //Pause/Playing切り替え
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing &&
            GameStateManager.Instance.CurrentState != GameState.Paused)
            return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
            GameStateManager.Instance.TogglePause();
    }
}
