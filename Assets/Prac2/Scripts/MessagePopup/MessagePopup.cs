using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac2.MessagePopup
{
    public class MessagePopup : MonoBehaviour
    {
        [SerializeField] private Button oneButton;
        [SerializeField] private Button twoButton;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private TextMeshProUGUI oneButtonLabel;
        [SerializeField] private TextMeshProUGUI twoButtonLabel;

        public async Task<bool> ShowAsync(MessagePopupData data, CancellationToken token)
        {
            TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
            oneButton.onClick.AddListener(() =>
            {
                taskCompletionSource.TrySetResult(true);
                Destroy(gameObject);
            });
            twoButton.onClick.AddListener(() =>
            {
                taskCompletionSource.TrySetResult(false);
                Destroy(gameObject);
            });
            titleText.SetText(data.Title);
            messageText.SetText(data.Message);
            oneButtonLabel.SetText(data.OneButtonLabel);
            twoButtonLabel.SetText(data.TwoButtonLabel);
            twoButton.gameObject.SetActive(data.PopupType == MessagePopupType.TwoButtonPopup);

            using (token.Register(() => taskCompletionSource.TrySetCanceled(token)))
            {
                return await taskCompletionSource.Task;
            }
        }
    }
}