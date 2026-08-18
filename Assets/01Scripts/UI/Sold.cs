using UnityEngine;

public class Sold : MonoBehaviour
{
    [SerializeField] private GameObject potionIcon;
    [SerializeField] private GameObject maceSpinIcon;

    [SerializeField] private string potionItemID = "Potion";
    [SerializeField] private string maceSpinItemID = "MaceSpin";

    private void Start()
    {
        RefreshIcons();
    }

    private void OnEnable()
    {
        RefreshIcons();
    }
        
    public void PurchaseItem()
    {
        PurchasePotion();
    }

    public void PurchasePotion()
    {
        ShopInventory.Purchase(potionItemID);
        RefreshIcons();
    }

    public void PurchaseMaceSpin()
    {
        ShopInventory.Purchase(maceSpinItemID);
        RefreshIcons();
    }

    public void RefreshIcons()
    {
        bool hasPotion = ShopInventory.Has(potionItemID);
        bool hasMaceSpin = ShopInventory.Has(maceSpinItemID);

        if (potionIcon != null)
            potionIcon.SetActive(hasPotion);

        if (maceSpinIcon != null)
            maceSpinIcon.SetActive(hasMaceSpin);
    }
}


