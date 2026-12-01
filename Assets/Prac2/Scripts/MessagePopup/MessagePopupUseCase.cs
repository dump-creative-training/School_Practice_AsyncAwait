using UnityEngine;
using Core;
using System.Threading.Tasks;
using System.Threading;

namespace Prac2.MessagePopup
{
    public static class MessagePopupUseCase
    {
        public static async Task<bool> ShowPopupAsync(MessagePopupData data, CancellationToken token)
        {
            GameObject prefab = ResourceManager.Instance.Load<GameObject>("MessagePopup");
            GameObject instance = GameObject.Instantiate(prefab);
            MessagePopup popup = instance.GetComponent<MessagePopup>();
            return await popup.ShowAsync(data, token);
        }
    }
}