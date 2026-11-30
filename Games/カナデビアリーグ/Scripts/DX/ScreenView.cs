using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace KanadeviaProject.Flute
{
    public class ScreenView : MonoBehaviour
    {
        [SerializeField] private Button _uiButton;
        [SerializeField] private RectTransform _paperParent;
        [SerializeField] private RectTransform _paperPrefab;
        [SerializeField] private float _moveDistance = 3f;
        [SerializeField] private float _moveTime = 0.2f;
        [SerializeField] private float _moveDelay = 0.1f;
        [SerializeField] private SEManager _seManager;
        [SerializeField] private AudioClip _buttonSE;
        [SerializeField] private AudioClip _mekuruSE;

        public async void PlayPressed() //ボタン押込表現
        {
            _seManager.PlaySE(_buttonSE);

            var image = _uiButton.image;
            var colors = _uiButton.colors;

            PlaySlideScreen();

            image.color = colors.pressedColor;
            await UniTask.Delay(100);
            image.color = colors.normalColor;
        }

        public void PlaySlideScreen() //押印済み企画書の移動
        {
            _seManager.PlaySE(_mekuruSE);

            var instance = Instantiate(_paperPrefab, _paperParent);
            instance.gameObject.SetActive(true);

            var rect = instance.GetComponent<RectTransform>();
            rect.anchoredPosition = _paperPrefab.anchoredPosition;

            rect.DOAnchorPosX(-_moveDistance, _moveTime)
                .SetDelay(_moveDelay)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    Destroy(instance.gameObject);
                });
        }
    }
}
