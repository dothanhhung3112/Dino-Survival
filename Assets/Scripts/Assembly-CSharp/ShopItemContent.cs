using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum BuyType
{
    WatchAd,
    Coins,
    IAP,
    AdAndCoins,
    AdAndIAP
}

public class ShopItemContent : MonoBehaviour
{
    [SerializeField] ShopItemInfo shopItemInfo;
    [SerializeField] protected TextMeshProUGUI nameSkillText;
    [SerializeField] protected Image iconImage;
    [SerializeField] protected TextMeshProUGUI priceText;

    public virtual void SetContent()
    {
        nameSkillText.text = shopItemInfo.name;
        iconImage.sprite = shopItemInfo.icon;
        priceText.text = shopItemInfo.price.ToString();
    }

    public virtual void WatchAdAction()
    {

    }

    public virtual void BuyAction()
    {

    }

    public void Clicked()
    {
        
    }
}
