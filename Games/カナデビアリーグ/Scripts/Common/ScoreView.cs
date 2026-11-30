using TMPro;
using UniRx;
using UnityEngine;
using DG.Tweening;

namespace KanadeviaProject.Flute
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _beforeScoreText;
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private float _moveY = 10f;
        [SerializeField] private float _duration = 0.1f;
        private Vector3 _initialPos;

        private void Awake()
        {
            _initialPos = _scoreText.rectTransform.localPosition;
        }

        public void Bind(IReadOnlyReactiveProperty<int> score) //スコア表示
        {
            score.Subscribe(x =>
            {
                _beforeScoreText.text = $"Score : <color=#FFFFFF00>{x}</color>";
                _scoreText.text = $"<color=#FFFFFF00>Score : </color>{x}";

                if (x == 0) return;

                var rect = _scoreText.rectTransform;
                rect.DOKill();

                DOTween.Sequence()
                    .Append(rect.DOLocalMoveY(_initialPos.y + _moveY, _duration))
                    .Append(rect.DOLocalMoveY(_initialPos.y, _duration))
                    .SetEase(Ease.OutQuad);
            }).AddTo(this);
        }
    }
}
