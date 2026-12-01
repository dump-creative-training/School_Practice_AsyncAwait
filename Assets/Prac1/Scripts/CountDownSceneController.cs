using System.Threading;
using System.Threading.Tasks;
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

        private CancellationTokenSource cts;

        private void Start()
        {
            countDownText.SetText(string.Empty);
            startButton.onClick.AddListener(StartCountDown);
            cancelButton.onClick.AddListener(CancelCountDown);
        }

        private void StartCountDown()
        {
            CancelCountDown();
            cts = new CancellationTokenSource();
            _ = CountDownAsync(cts.Token);
        }

        private async Task CountDownAsync(CancellationToken token)
        {
            for (int i = 3; i > 0; i--)
            {
                token.ThrowIfCancellationRequested();
                countDownText.SetText(i.ToString());
                await Task.Delay(1000);
            }
            token.ThrowIfCancellationRequested();
            countDownText.SetText(string.Empty);
        }

        private void CancelCountDown()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
            countDownText.SetText(string.Empty);
        }

        private void OnDestroy()
        {
            cts?.Dispose();
            cts = null;
        }
    }
}