using UnityEngine;
using UnityEngine.UI;
using Prac2.MessagePopup;
using System.Threading.Tasks;

namespace Prac2.Top
{
    public class TopSceneController : MonoBehaviour
    {
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        void Start()
        {
            leftButton.onClick.AddListener(() => _ = ShowOneButtonPopupAsync());
            rightButton.onClick.AddListener(() => _ = ShowTwoButtonPopupAsync());
        }

        private async Task ShowOneButtonPopupAsync()
        {
            MessagePopupData data = MessagePopupData.CreateOneButtonData("OneButton", "Tap the button to close this popup.");
            await MessagePopupUseCase.ShowPopupAsync(data, destroyCancellationToken);
            Debug.Log("On click ok button.");
        }

        private async Task ShowTwoButtonPopupAsync()
        {
            MessagePopupData data = MessagePopupData.CreateTwoButtonData("TwoButton", "Tap the button to close this popup.\nEach button triggers a different callback.");
            bool isOk = await MessagePopupUseCase.ShowPopupAsync(data, destroyCancellationToken);

            if (isOk)
            {
                Debug.Log("On click yes button.");
            }
            else
            {
                Debug.Log("On click no button");
            }
        }
    }
}