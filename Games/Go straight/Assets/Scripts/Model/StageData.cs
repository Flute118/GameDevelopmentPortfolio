using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData")]
public class StageData : ScriptableObject
{
    public int index;
    public int size;
    public Vector3Int startPos;
    public Vector3Int goalPos;
    public Vector3Int[] obstacles;
    public int minimum;
}