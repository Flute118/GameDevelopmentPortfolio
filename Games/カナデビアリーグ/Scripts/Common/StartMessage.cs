using TMPro;
using UnityEngine;
using DG.Tweening;
using Cysharp.Threading.Tasks;

namespace KanadeviaProject.Flute
{
    public class StartMessageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _messageText;
        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = _messageText.transform.localScale;
        }

        public async UniTask Play(string message, float showTime = 2f) //メッセージ表示
        {
            _messageText.text = message;

            _messageText.transform.localScale = Vector3.zero;
            gameObject.SetActive(true);

            await _messageText.transform
                .DOScale(_baseScale, 0.3f)
                .SetEase(Ease.OutBounce)
                .ToUniTask();

            await UniTask.Delay((int)(showTime * 1000));

            await _messageText.transform
                .DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InExpo)
                .ToUniTask();

            gameObject.SetActive(false);
        }
    }
}
