using Cysharp.Threading.Tasks;
using UnityEngine;

namespace KanadeviaProject.Flute
{
    /// <summary>
    /// ミニゲーム用のカメラ移動
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera _targetCamera; //移動するカメラ

        [SerializeField] private Transform _targetPoint; //移動する位置

        [SerializeField] private float _moveDuration = 0.5f; //移動時間

        public async UniTask MoveToTargetPoint()
        {
            await MoveCamera(_targetPoint.position, _targetPoint.rotation);
        }

        private async UniTask MoveCamera(Vector3 pos, Quaternion rot) //目標位置まで移動
        {
            float time = 0f;
            Vector3 startPos = _targetCamera.transform.position;
            Quaternion startRot = _targetCamera.transform.rotation;

            while (time < _moveDuration)
            {
                time += Time.deltaTime;
                float t = time / _moveDuration;

                _targetCamera.transform.position = Vector3.Lerp(startPos, pos, t);
                _targetCamera.transform.rotation = Quaternion.Slerp(startRot, rot, t);

                await UniTask.Yield();
            }

            _targetCamera.transform.position = pos;
            _targetCamera.transform.rotation = rot;
        }
    }
}