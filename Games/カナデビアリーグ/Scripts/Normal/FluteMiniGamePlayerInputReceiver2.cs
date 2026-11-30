using KanadeviaProject.Players;
using PerfectBackParkerRev.Utilities;
using UnityEngine;

namespace KanadeviaProject.Flute
{
    /// <summary>
    /// ミニゲーム用プレイヤー入力受付クラス
    /// </summary>
    public class FluteMiniGamePlayerInputReceiver2 : MonoBehaviour
    {
        [SerializeField] private GameObject _joyconManagerObj; //
        private Joycon _assignedJoycon = null; //このプレイヤーに対応するジョイコン
        public bool CanReceiveInput = false; //入力受付可能かどうか

        private FluteMiniGamePlayerController2 _playerController; //入力の伝達先
        private bool _isLeft; //このジョイコンは左か右か
        private bool _isPressing = false; //押下中かどうか

        //Joyconボタン一覧
        private Joycon.Button _fireButton;

        [SerializeField] private float _shakeCooldown = 1.0f; //印鑑押しcd
        private float _lastFireTime = 0f; //cd管理用
        [SerializeField] private float _threshold;


        /// <summary>
        /// 入力受付の初期化
        /// </summary>
        /// <param name="assignedJoycon"></param>
        public void Init(Joycon assignedJoycon)
        {
            //キャッシュを取得
            _playerController = GetComponent<FluteMiniGamePlayerController2>();

            //割り当てられたJoyconを取得
            _assignedJoycon = assignedJoycon;
            _isLeft = _assignedJoycon.isLeft;

            //LRに合わせて対応ボタンを設定
            _fireButton = _isLeft ? Joycon.Button.DPAD_RIGHT : Joycon.Button.DPAD_LEFT;

            //入力受付可能に設定
            CanReceiveInput = true;
        }


        private void Update()
        {
            if (!CanReceiveInput) return;

            //ジョイコンを振ったのを検出
            if (_assignedJoycon.GetAccel().magnitude >= _threshold)
            {
                if (Time.time - _lastFireTime < _shakeCooldown) //振りcd
                    return;

                _lastFireTime = Time.time;
                _playerController.TestFire();
            }
        }


        /// <summary>
        /// 指定したボタンがこのフレーム押されたかどうかをチェックする
        /// JoyconLibの仕様上GetButtonDownが複数回連続で呼ばれるためここで是正
        /// </summary>
        /// <param name="button">チェックするボタン</param>
        /// <returns>このフレームで押されたかどうか</returns>
        private bool CheckPerformedThisFrame(Joycon.Button button)
        {
            if (_assignedJoycon.GetButtonDown(button))
            {
                if (!_isPressing)
                {
                    _isPressing = true;
                    return true;
                }
            }
            else if (_assignedJoycon.GetButtonUp(_fireButton))
            {
                _isPressing = false;
            }
            return false;
        }


        /// <summary>
        /// 強制的にこのオブジェクトを操作するJoyconを差し替える
        /// </summary>
        /// <param name="newJoycon">新たなJoycon</param>
        public void ChangeJoycon(Joycon newJoycon)
        {
            MyLogger.Log($"<color=blue>プレイヤーを操作するJoyconが変更されました</color>");
            _assignedJoycon = newJoycon;
            _isLeft = _assignedJoycon.isLeft;
            _fireButton = _isLeft ? Joycon.Button.DPAD_RIGHT : Joycon.Button.DPAD_LEFT;
        }
    }
}