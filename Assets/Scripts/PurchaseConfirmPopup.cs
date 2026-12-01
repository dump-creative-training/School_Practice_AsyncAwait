using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PurchaseConfirmPopup : MonoBehaviour
{
    [SerializeField] private Button okButton;
    [SerializeField] private Button cancelButton;

    public async Task<bool> ShowAsync(PurchaseConfirmPopupData data, CancellationToken token)
    {
        // Dataに応じたUIの更新処理

        okButton.onClick.AddListener(() =>
        {

            Hide();
        });

        cancelButton.onClick.AddListener(Hide);
        return false;
    }

    private void Hide()
    {
        Destroy(gameObject);
    }
}


