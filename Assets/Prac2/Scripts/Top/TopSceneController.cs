using UnityEngine;
using UnityEngine.UI;
using Prac2.MessagePopup;
using System;

namespace Prac2.Top
{
    public class TopSceneController : MonoBehaviour
    {
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        void Start()
        {
            leftButton.onClick.AddListener(ShowOneButtonPopup);
            rightButton.onClick.AddListener(ShowTwoButtonPopup);
        }

        private void ShowOneButtonPopup()
        {
            MessagePopupData data = MessagePopupData.CreateOneButtonData("OneButton", "Tap the button to close this popup.");
            MessagePopupUseCase.ShowPopup(data, () => Debug.Log("On click ok button."));
        }

        private void ShowTwoButtonPopup()
        {
            MessagePopupData data = MessagePopupData.CreateTwoButtonData("TwoButton", "Tap the button to close this popup.\nEach button triggers a different callback.");
            MessagePopupUseCase.ShowPopup(data, () => Debug.Log("On click yes button."), () => Debug.Log("On click no button"));
        }
    }
}