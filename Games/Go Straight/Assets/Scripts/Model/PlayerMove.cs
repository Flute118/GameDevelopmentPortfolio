using UnityEngine;

public class PlayerMove
{
    public Vector3Int CalculateNextPos(Vector3Int current, Vector3Int dir, GridModel grid) //移動先を決定
    {
        var next = current;

        while (true) //障害物にぶつかるまで移動先を更新
        {
            var candidate = next + dir;
            if (grid.IsObstacle(candidate.x, candidate.y, candidate.z))
                break;

            next = candidate;
        }

        return next;
    }
}
