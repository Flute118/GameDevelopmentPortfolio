using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

namespace KanadeviaProject.Flute
{
    public class StampView : MonoBehaviour
    {
        [SerializeField] private GameObject _stamp; //印鑑
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private Transform _pointC;
        [SerializeField] private Transform _pointD;
        [SerializeField] private float _moveDuration = 0.1f;
        [SerializeField] private SEManager _seManager;
        [SerializeField] private AudioClip _stampSE;

        public async void StampSeal() //印鑑を押す動作
        {
            await MoveStamp(_pointB);
            _seManager.PlaySE(_stampSE);
            await MoveStamp(_pointA);
            await UniTask.Delay(100);
            await MoveStamp(_pointC);
            await MoveStamp(_pointD);
            await MoveStamp(_pointC);
            await MoveStamp(_pointA);
            await UniTask.Delay(100);
        }

        private async UniTask MoveStamp(Transform target) //印鑑の移動
        {
            float time = 0f;
            Vector3 start = _stamp.transform.position;
            Vector3 end = target.position;

            while (time < _moveDuration)
            {
                time += Time.deltaTime;
                float t = time / _moveDuration;

                _stamp.transform.position = Vector3.Lerp(start, end, t);

                await UniTask.Yield();
            }

            _stamp.transform.position = end;
        }
    }
}
