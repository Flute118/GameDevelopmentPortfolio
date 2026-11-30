using Cysharp.Threading.Tasks;
using KanadeviaProject.GameCores.MainSystems;
using PerfectBackParkerRev.Utilities;
using UniRx;
using UnityEngine;

using UnityEngine.InputSystem;
using System;

using Pottery.Significant;

namespace KanadeviaProject.Flute
{
    /// <summary>
    /// 印鑑押し(DX)ミニゲームファサード
    /// </summary>
    public class FluteMiniGameSystemFacade1 : MonoBehaviour, IMiniGameSystemFacade
    {
        //-----ここに操作用ジョイコンあります！！-----
        public Joycon AssignedJoycon; //割り当てられたジョイコン

        [SerializeField] private FluteMiniGamePlayerInputReceiver1 _playerInputReceiver;
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private ScoreView _scoreView;
        private ScoreModel _scoreModel;
        private FluteMiniGamePresenter1 _presenter;
        [SerializeField] private StartMessageView _startMessageView;
        [SerializeField] private TimerView _timerView;

        //ミニゲーム開始
        public void StartMiniGameSystem(Joycon assignedJoycon)
        {
            //割り当てられたジョイコンを保持
            AssignedJoycon = assignedJoycon;

            MyLogger.Log($"<color=yellow>印鑑押し(DX)ミニゲームを開始します</color>", gameObject);

            //ミニゲーム用の処理を起動
            AwakeFluteMiniGameSystem();
        }


        //ミニゲーム終了
        //デバッグの関係でSubjectを直接公開する形にしてます
        public Subject<int> OnFinishMiniGameSystem { get; } = new();






        //----------以下、ミニゲーム用の処理----------
        private async void AwakeFluteMiniGameSystem()
        {
            _scoreModel = new ScoreModel();
            _presenter = new FluteMiniGamePresenter1(_scoreModel);
            _scoreView.Bind(_presenter.Score);

            float _timeLimit = 30f; //時間制限
            _timerView.SetTime(_timeLimit);

            await UniTask.WhenAll(
                _startMessageView.Play("ボタンをおせ!!"),
                _cameraController.MoveToTargetPoint() //カメラ移動
            );

            _playerInputReceiver.Init(AssignedJoycon);
            var c = _playerInputReceiver.GetComponent<FluteMiniGamePlayerController1>();
            c.Inject(_presenter);

            TimerEventHub.PublishTimerStart();
            var timerTask = RunTimer(_timeLimit);
            await UniTask.Delay(TimeSpan.FromSeconds(_timeLimit));

            _playerInputReceiver.CanReceiveInput = false;
            await _startMessageView.Play("<size=150%><color=red>そこまで!!</color></size>");

            OnFinishMiniGameSystem.OnNext(_presenter.GetFinalScore());
        }

        private async UniTask RunTimer(float duration)
        {
            float startTime = Time.time;
            float endTime = startTime + duration;

            while (Time.time < endTime)
            {
                float remain = endTime - Time.time;
                _timerView.SetTime(remain);
                await UniTask.Yield();
            }

            _timerView.SetTime(0);
        }
    }
}
