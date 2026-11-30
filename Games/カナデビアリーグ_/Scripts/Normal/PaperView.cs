using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

namespace KanadeviaProject.Flute
{
    public class PaperView : MonoBehaviour
    {
        [SerializeField] private Transform _paperParentA; //右から
        [SerializeField] private GameObject _paperPrefabA;
        [SerializeField] private Transform _targetPointA; //中央へ
        [SerializeField] private Transform _paperParentB; //中央から
        [SerializeField] private GameObject _paperPrefabB;
        [SerializeField] private Transform _targetPointB; //左へ
        [SerializeField] private Transform _tempTargetPoint; //いったん浮かせる位置
        [SerializeField] private GameObject _destroyPaperA;
        [SerializeField] private GameObject _destroyPaperB;
        [SerializeField] private float _moveDuration = 0.2f;
        [SerializeField] private SEManager _seManager;
        [SerializeField] private AudioClip _mekuruSE;

        public async void ChangePaper() //書類の切り替え
        {
            await UniTask.Delay(200);

            Destroy(_destroyPaperA);

            GameObject newPaperB = Instantiate(_paperPrefabB, _paperParentB);
            newPaperB.transform.position = _paperPrefabB.transform.position;
            newPaperB.SetActive(true);
            _seManager.PlaySE(_mekuruSE);
            await MovePaper(newPaperB, _tempTargetPoint); //紙を左へ
            await MovePaper(newPaperB, _targetPointB);

            Destroy(_destroyPaperB);

            GameObject newPaperA = Instantiate(_paperPrefabA, _paperParentA);
            newPaperA.transform.position = _paperPrefabA.transform.position;
            newPaperA.SetActive(true);
            _seManager.PlaySE(_mekuruSE);
            await MovePaper(newPaperA, _tempTargetPoint); //紙を中央へ
            await MovePaper(newPaperA, _targetPointA);

            _destroyPaperA = newPaperA;
            _destroyPaperB = newPaperB;
        }

        private async UniTask MovePaper(GameObject prefab, Transform target) //書類の移動
        {
            float time = 0f;
            Vector3 start = prefab.transform.position;
            Vector3 end = target.position;

            while (time < _moveDuration)
            {
                time += Time.deltaTime;
                float t = time / _moveDuration;

                prefab.transform.position = Vector3.Lerp(start, end, t);

                await UniTask.Yield();
            }

            prefab.transform.position = end;
        }
    }
}
