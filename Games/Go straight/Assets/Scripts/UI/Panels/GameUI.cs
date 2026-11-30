using UnityEngine;
using UnityEngine.InputSystem;

public class GameUI : MonoBehaviour
{
    public void OnPauseButton() //Pause/Playing切り替え
    {
        GameStateManager.Instance.TogglePause();
    }
}
