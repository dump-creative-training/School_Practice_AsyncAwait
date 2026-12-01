using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class Presenter : MonoBehaviour
{
    [SerializeField] private Button purchaseButton;

    void Start()
    {
        purchaseButton.onClick.AddListener(() =>
        {
            int[] itemIds = new int[] { 1, 2, 3 };
            _ = PurchaseAsync(itemIds);
        });
    }

    private async Task PurchaseAsync(int[] itemIds)
    {
        PurchaseConfirmPopupData data = new PurchaseConfirmPopupData(itemIds);
        bool isOk = await PurchaseConfirmPopupUseCase.ShowPopupAsync(data, destroyCancellationToken);
        if (!isOk) return;

        // 購入処理
    }
}


