using UnityEngine;
using System;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    public GameState CurrentState { get; private set; }
    public event Action<GameState> OnStateChanged; //State変更イベント、UIManagerで使用

    private void Awake()
    {
        Instance = this;
    }

    private void Start() //開始時タイトルへ
    {
        ChangeState(GameState.Title);
    }

    public void ChangeState(GameState next) //GameStateを変更
    {
        if (CurrentState == next) return;

        CurrentState = next;
        Debug.Log($"GameState → {next}");

        OnStateChanged?.Invoke(next); //イベント発行
    }

    public void TogglePause() //Pause/Playing切り替え
    {
        if (CurrentState == GameState.Playing)
            ChangeState(GameState.Paused);
        else if (CurrentState == GameState.Paused)
            ChangeState(GameState.Playing);
    }
}
