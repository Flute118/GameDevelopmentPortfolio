using UnityEngine;
using Cysharp.Threading.Tasks;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private Renderer playerRenderer;
    private bool shown = false;

    public void SetPosition(int x, int y, int z) //プレイヤー位置初期化
    {
        transform.position = new Vector3(x, y, z);

        if (!shown) //プレイヤー表示(初回のみ)
        {
            playerRenderer.enabled = true;
            shown = true;
        }
    }

    public async UniTask MoveAsync(Vector3Int gridPos) //プレイヤー移動描画
    {
        Vector3 target = GridToWorld(gridPos);

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            await UniTask.Yield();
        }

        transform.position = target;
    }

    private Vector3 GridToWorld(Vector3Int gridPos) //Vector3IntをVector3に変換
    {
        return new Vector3(gridPos.x, gridPos.y, gridPos.z);
    }
}
