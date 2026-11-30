using UnityEngine;
using DG.Tweening;

public class FloatObject : MonoBehaviour
{
    [SerializeField] private float floatHeight = 0.5f;
    [SerializeField] private float duration = 3f;
    [SerializeField] private bool startUp = true; //trueで開始時上方向へ
    private Vector3 basePos;
    private Tween floatTween;

    void Start()
    {
        basePos = transform.position;

        float dir = startUp ? 1f : -1f; //オブジェクトが最初に揺れる方向
        float startOffset = startUp ? 0f : 1f;
        transform.position = basePos - Vector3.up * dir * floatHeight;;

        floatTween = transform //DOTweenでオブジェクトを揺らす
            .DOMoveY(basePos.y + dir * floatHeight, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    void OnDestroy()
    {
        floatTween?.Kill();
    }
}
