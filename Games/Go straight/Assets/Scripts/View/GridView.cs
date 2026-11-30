using UnityEngine;
using System.Collections.Generic;

public class GridView : MonoBehaviour
{
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private GameObject goalPrefab;
    [SerializeField] private GameObject areaPrefab;

    private List<GameObject> spawnedObstacles = new List<GameObject>();

    public void Clear() //生成したオブジェクトを一掃
    {
        foreach (var obj in spawnedObstacles)
            Destroy(obj);

        spawnedObstacles.Clear();
    }

    public void DisplayArea(GridModel grid) //移動可能範囲表示
    {
        Clear(); //前ステージのオブジェクトを削除

        var obj = Instantiate(areaPrefab);
        obj.transform.position = Vector3.one * (grid.Size-1)*0.5f;
        obj.transform.localScale = Vector3.one * grid.Size;
        spawnedObstacles.Add(obj);
    }

    public void DisplayObstacles(GridModel grid) //障害物表示
    {
        for (int x = 0; x < grid.Size; x++)
        for (int y = 0; y < grid.Size; y++)
        for (int z = 0; z < grid.Size; z++)
        {
            if (!grid.IsObstacle(x, y, z)) continue;

            var obj = Instantiate(obstaclePrefab);
            obj.transform.position = new Vector3(x, y, z);
            spawnedObstacles.Add(obj);
        }
    }

    public void DisplayGoal(Vector3Int goal) //ゴール表示
    {
        var obj = Instantiate(goalPrefab);
        obj.transform.position = new Vector3(goal.x, goal.y, goal.z);
        spawnedObstacles.Add(obj);
    }
}
