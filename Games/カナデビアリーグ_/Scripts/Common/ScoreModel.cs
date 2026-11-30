using UniRx;

namespace KanadeviaProject.Flute
{
    public class ScoreModel
    {
        public ReactiveProperty<int> Score { get; } = new(0);

        public void AddScore50() //スコア加算
        {
            Score.Value += 50;
        }

        public void AddScore30() //スコア加算
        {
            Score.Value += 30;
        }
    }
}
