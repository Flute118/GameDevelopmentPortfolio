using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

public class GamePresenter : MonoBehaviour
{
    public static GamePresenter Instance { get; private set; }

    private StageController stageController; //Stage生成用
    private PlayerMove playerMove; //プレイヤー移動用
    private StageData currentStage; //再読み込みのため現ステージを保存
    public int CurrentStageIndex { get; private set; } //ステージ番号表示用index
    public int CurrentStageMin { get; private set; } //ステージ最小手数

    [SerializeField] private PlayerView playerView;
    [SerializeField] private GridView gridView;
    [SerializeField] private StageData stageData;
    [SerializeField] private Transform stageCenter;
    [SerializeField] private CameraController cameraController;
    
    private bool isMoving = false;
    private int MoveCount; //行動回数
    public int LastMoveCount { get; private set; }
    
    private void Awake()
    {
        Instance = this;
        stageController = new StageController();
        playerMove = new PlayerMove();
    }

    public void LoadStage(StageData stage)
    {
        currentStage = stage;
        CurrentStageIndex = stage.index;
        CurrentStageMin = stage.minimum;
        GameStateManager.Instance.ChangeState(GameState.Playing);

        stageController.Load(stage); //StageDataからStageを生成

        gridView.DisplayArea(stageController.Grid); //移動可能範囲表示
        gridView.DisplayObstacles(stageController.Grid); //障害物表示
        gridView.DisplayGoal(stageController.Goal); //ゴール表示

        var player = stageController.Player; //プレイヤー位置初期化
        var playerPos = player.PlayerPos;
        playerView.SetPosition(playerPos.x, playerPos.y, playerPos.z);

        stageCenter.position = new Vector3( //カメラ設定
            (stage.size - 1) * 0.5f,
            (stage.size - 1) * 0.5f,
            (stage.size - 1) * 0.5f
        );
        cameraController.SetTarget(stageCenter, stage.size);

        MoveCount = 0; //行動回数初期化
    }

    public void ReloadStage() //ステージを再読み込み
    {
        LoadStage(currentStage);
    }

    public void Move(Vector3Int dir)
    {
        if (isMoving) return;
        MoveAsync(dir).Forget();
    }

    private async UniTaskVoid MoveAsync(Vector3Int dir)
    {
        isMoving = true;

        var player = stageController.Player;
        var grid = stageController.Grid;

        var current = player.PlayerPos;
        var next = playerMove.CalculateNextPos(player.PlayerPos, dir, grid); //移動先を決定

        player.SetPosition(next); //プレイヤー位置を更新
        await playerView.MoveAsync(next); //プレイヤー移動描画

        if (current != next) MoveCount++;  //行動回数加算

        CheckGoal();

        isMoving = false;
    }

    private void CheckGoal() //ゴール判定
    {
        if (stageController.Player.PlayerPos != stageController.Goal)
            return;

        LastMoveCount = MoveCount;
        GameStateManager.Instance.ChangeState(GameState.Result);
    }

    public void ResetCamera() //カメラの向きを初期化
    {
        cameraController.AngleReset();
    }
    
    public void BackToTitle() //タイトルへ
    {
        GameStateManager.Instance.ChangeState(GameState.Title);
    }
}
