using UniRx;

namespace KanadeviaProject.Flute
{
    public class FluteMiniGamePresenter1
    {
        private readonly ScoreModel _scoreModel;

        public IReadOnlyReactiveProperty<int> Score => _scoreModel.Score;

        public FluteMiniGamePresenter1(ScoreModel scoreModel)
        {
            _scoreModel = scoreModel;
        }

        public void OnButtonPressed() //ボタンが押された時
        {
            _scoreModel.AddScore30();
        }

        public int GetFinalScore() //最終スコア
        {
            return _scoreModel.Score.Value;
        }
    }
}
