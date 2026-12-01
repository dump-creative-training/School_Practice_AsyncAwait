using System;
using UnityEngine;
using Core;

namespace Prac2.MessagePopup
{
    public static class MessagePopupUseCase
    {
        public static void ShowPopup(MessagePopupData data, Action onClickOne, Action onClickTwo = null)
        {
            GameObject prefab = ResourceManager.Instance.Load<GameObject>("MessagePopup");
            GameObject instance = GameObject.Instantiate(prefab);
            MessagePopup popup = instance.GetComponent<MessagePopup>();
            popup.Show(data, onClickOne, onClickTwo);
        }
    }
}