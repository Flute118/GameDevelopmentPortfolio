using System;

public class GridModel
{
    public int Size { get; }
    private int[,,] field;

    public GridModel(int size)
    {
        Size = size;
        field = new int[size, size, size];
    }

    public bool InRange(int x, int y, int z)  //移動可能範囲
        => x >= 0 && x < Size && y >= 0 && y < Size && z >= 0 && z < Size;

    public bool IsObstacle(int x, int y, int z) //障害物判定
        => InRange(x, y, z) == false || field[x, y, z] == 1;

    public void AddObstacle(int x, int y, int z) //障害物追加
    {
        if (InRange(x, y, z)) field[x, y, z] = 1;
    }
}
