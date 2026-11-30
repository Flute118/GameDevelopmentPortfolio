using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    void Update() //プレイヤーの操作一覧
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.wKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.forward);
        if (kb.sKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.back);
        if (kb.aKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.left);
        if (kb.dKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.right);
        if (kb.qKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.up);
        if (kb.zKey.wasPressedThisFrame)
            GamePresenter.Instance.Move(Vector3Int.down);

        if (kb.spaceKey.wasPressedThisFrame)
            GamePresenter.Instance.ResetCamera();
    }
}
