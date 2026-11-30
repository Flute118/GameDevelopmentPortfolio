using UnityEngine;
using TMPro;
using DG.Tweening;

public class TitleBlink : MonoBehaviour
{
    [SerializeField] private TMP_Text blinkText;
    [SerializeField] private float duration = 0.8f;

    private Tween blinkTween;

    void OnEnable()
    {
        StartBlink();
    }

    void OnDisable()
    {
        blinkTween?.Kill();
    }

    void StartBlink()
    {
        blinkText.alpha = 1f;

        blinkTween = blinkText //DOTweenで文字を点滅
            .DOFade(0f, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }
}
