using UnityEngine;

public class PlayerModel
{
    public Vector3Int PlayerPos { get; private set; }

    public PlayerModel(Vector3Int startPos)
    {
        PlayerPos = startPos; //初期位置
    }

    public void SetPosition(Vector3Int pos) //プレイヤー位置更新
    {
        PlayerPos = pos;
    }
}
