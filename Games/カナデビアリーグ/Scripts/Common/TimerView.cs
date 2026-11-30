using TMPro;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace KanadeviaProject.Flute
{
    public class TimerView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _timerText;

        public void SetTime(float seconds) //タイマー表示
        {
            _timerText.text = Mathf.FloorToInt(seconds).ToString();
        }
    }
}
