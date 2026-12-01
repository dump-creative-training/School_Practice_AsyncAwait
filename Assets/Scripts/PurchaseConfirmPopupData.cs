using UnityEngine;

public class PurchaseConfirmPopupData
{
    public int[] ItemIds { get; }
    public PurchaseConfirmPopupData(int[] itemIds)
    {
        ItemIds = itemIds;
    }
}

