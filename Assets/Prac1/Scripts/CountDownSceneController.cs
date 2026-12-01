using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac1
{
    public class CountDownSceneController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TextMeshProUGUI countDownText;

        private void Start()
        {
            countDownText.SetText(string.Empty);
            startButton.onClick.AddListener(StartCountDown);
            cancelButton.onClick.AddListener(CancelCountDown);
        }

        private void StartCountDown()
        {

        }

        private void CancelCountDown()
        {

        }
    }
}