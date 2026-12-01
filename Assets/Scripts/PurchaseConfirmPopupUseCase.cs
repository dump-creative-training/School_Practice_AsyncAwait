using System.Threading;
using System.Threading.Tasks;
using UnityEngine;


public static class PurchaseConfirmPopupUseCase
{
    public static async Task<bool> ShowPopupAsync(PurchaseConfirmPopupData data, CancellationToken token)
    {
        GameObject prefab = DummyResourceManager.Instance.Load<GameObject>("ConfirmPurchase");
        GameObject obj = GameObject.Instantiate(prefab);
        PurchaseConfirmPopup popup = obj.GetComponent<PurchaseConfirmPopup>();
        return await popup.ShowAsync(data, token);
    }
}


