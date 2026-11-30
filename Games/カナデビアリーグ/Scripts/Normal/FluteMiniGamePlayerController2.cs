using Alchemy.Inspector;
using PerfectBackParkerRev.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System;

namespace KanadeviaProject.Flute
{
    /// <summary>
    /// ミニゲーム用プレイヤーコントローラ
    /// </summary>
    public class FluteMiniGamePlayerController2 : MonoBehaviour
    {
        [Title("デバッグ用")]
        [SerializeField, Header("操作に関するログを出力するか")]
        private bool _useDebugLog = true;

        [SerializeField] private StampView _stampView;
        [SerializeField] private PaperView _paperView;
        private FluteMiniGamePresenter2 _presenter;
        public void Inject(FluteMiniGamePresenter2 presenter)
        {
            _presenter = presenter;
        }

        public void TestFire()
        {
            if (!Application.isPlaying) return;

            MyLogger.Log($"<color=cyan>TestFire!!</color>", gameObject, _useDebugLog);

            _presenter.OnJoyconShake();
            _stampView.StampSeal();
            _paperView.ChangePaper();
        }
    }
}