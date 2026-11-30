using UniRx;

namespace KanadeviaProject.Flute
{
    public class FluteMiniGamePresenter2
    {
        private readonly ScoreModel _scoreModel;

        public IReadOnlyReactiveProperty<int> Score => _scoreModel.Score;

        public FluteMiniGamePresenter2(ScoreModel scoreModel)
        {
            _scoreModel = scoreModel;
        }

        public void OnJoyconShake() //ジョイコンを振った時
        {
            _scoreModel.AddScore50();
        }

        public int GetFinalScore() //最終スコア
        {
            return _scoreModel.Score.Value;
        }
    }
}
