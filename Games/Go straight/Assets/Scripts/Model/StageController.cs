using UnityEngine;

public class StageController
{
    public GridModel Grid { get; private set; }
    public PlayerModel Player { get; private set; }
    public Vector3Int Goal { get; private set; }
    public StageData CurrentStage { get; private set; }

    public void Load(StageData stage) //StageDataからStageを生成
    {
        CurrentStage = stage;

        Grid = new GridModel(stage.size);
        Player = new PlayerModel(stage.startPos);

        foreach (var pos in stage.obstacles)
            Grid.AddObstacle(pos.x, pos.y, pos.z);

        Goal = stage.goalPos;
    }
}
