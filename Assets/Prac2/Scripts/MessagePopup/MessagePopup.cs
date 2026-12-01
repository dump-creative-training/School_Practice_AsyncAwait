using System;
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

        public void Show(MessagePopupData data, Action onClickOne, Action onClickTwo)
        {
            oneButton.onClick.AddListener(() =>
            {
                onClickOne?.Invoke();
                Destroy(gameObject);
            });
            twoButton.onClick.AddListener(() =>
            {
                onClickTwo?.Invoke();
                Destroy(gameObject);
            });
            titleText.SetText(data.Title);
            messageText.SetText(data.Message);
            oneButtonLabel.SetText(data.OneButtonLabel);
            twoButtonLabel.SetText(data.TwoButtonLabel);
            twoButton.gameObject.SetActive(data.PopupType == MessagePopupType.TwoButtonPopup);
        }
    }
}