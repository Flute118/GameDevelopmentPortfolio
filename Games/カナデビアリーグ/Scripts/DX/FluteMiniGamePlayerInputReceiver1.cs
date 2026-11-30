using KanadeviaProject.Players;
using PerfectBackParkerRev.Utilities;
using UnityEngine;

namespace KanadeviaProject.Flute
{
    /// <summary>
    /// ミニゲーム用プレイヤー入力受付クラス
    /// </summary>
    public class FluteMiniGamePlayerInputReceiver1 : MonoBehaviour
    {
        [SerializeField] private GameObject _joyconManagerObj; //
        private Joycon _assignedJoycon = null; //このプレイヤーに対応するジョイコン
        public bool CanReceiveInput = false; //入力受付可能かどうか

        private FluteMiniGamePlayerController1 _playerController; //入力の伝達先
        private bool _isLeft; //このジョイコンは左か右か
        private bool _isPressing = false; //押下中かどうか

        //Joyconボタン一覧
        private Joycon.Button _fireButton;
        private Joycon.Button[] _fireButtons;

        [SerializeField] private float _fireCooldown = 0.2f; //ボタンcd
        private float _lastFireTime = 0f; //cd管理用


        /// <summary>
        /// 入力受付の初期化
        /// </summary>
        /// <param name="assignedJoycon"></param>
        public void Init(Joycon assignedJoycon)
        {
            //キャッシュを取得
            _playerController = GetComponent<FluteMiniGamePlayerController1>();

            //割り当てられたJoyconを取得
            _assignedJoycon = assignedJoycon;
            _isLeft = _assignedJoycon.isLeft;

            //全てのボタンで発火
            _fireButtons = new Joycon.Button[]
            {
                Joycon.Button.DPAD_RIGHT,
                Joycon.Button.DPAD_LEFT,
                Joycon.Button.DPAD_UP,
                Joycon.Button.DPAD_DOWN
            };

            //入力受付可能に設定
            CanReceiveInput = true;
        }


        private void Update()
        {
            if (!CanReceiveInput) return;
            
            if (Time.time - _lastFireTime < _fireCooldown) //ボタンcd
                return;
            
            foreach (var button in _fireButtons)
            {
                //ボタン押下を検出
                if (CheckPerformedThisFrame(button))
                {
                    _lastFireTime = Time.time;
                    _playerController.TestFire();
                    break;
                }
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
            else if (_assignedJoycon.GetButtonUp(button))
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