using ACEPlay.Bridge;
using Hung;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class ShopItemInfo
{
    public string name;
    public string itemDescription;
    public string watchAdDescription;
    public string buyDescription;
    public Sprite icon;
    public float price;
    public BuyType buyType;
}

public class UIShopItemInfo : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.ShopItemInfo;

    [Header("ItemInfoPopup")]
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI itemDescription;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] TextMeshProUGUI IAPPriceText;
    [SerializeField] TextMeshProUGUI watchAdDescription;
    [SerializeField] RectTransform watchAdDescriptionRect;
    [SerializeField] TextMeshProUGUI buyDescription;
    [SerializeField] RectTransform buyDescriptionRect;
    [SerializeField] Image icon;
    [SerializeField] GameObject btnWatchAds;
    [SerializeField] GameObject btnBuyCoin;
    [SerializeField] GameObject btnPurchase;
    private ShopItemInfo itemInfo;
    Action onDoneWatchAd;
    Action onDoneBuy;

    [Header("Amount properties")]
    private Vector2 midRectDes = new Vector2(0,-215);
    private Vector2 amountRectDes = new Vector2(160, 230);
    private Vector2 buyRectDes = new Vector2(195, -215);
    private const string darkRedColor = "B80A00";
    private const string freshYellow = "FFEA00";

    public void SetContent(ShopItemInfo itemInfo, Action onDoneBuy = null, Action onDoneWatchAd = null, bool haveAmount = false)
    {
        this.itemInfo = itemInfo;
        this.onDoneWatchAd = onDoneWatchAd;
        this.onDoneBuy = onDoneBuy;

        // --- Set basic UI content ---
        itemName.text = itemInfo.name;
        itemDescription.text = itemInfo.itemDescription;
        priceText.text = itemInfo.price.ToString();
        IAPPriceText.text = $"{itemInfo.price}$";
        icon.sprite = itemInfo.icon;

        ResetUIState();

        // --- Configure based on buy type ---
        switch (itemInfo.buyType)
        {
            case BuyType.Coins:
                SetupCoinsPurchase();
                break;

            case BuyType.AdAndIAP:
                SetupAdAndIAPPurchase();
                break;

            case BuyType.AdAndCoins:
                SetupAdAndCoinsPurchase();
                break;
        }

        // --- Set description text color and layout ---
        ApplyDescriptionLayout(haveAmount);

        Show();
    }

    #region --- UI Setup Helpers ---

    private void ResetUIState()
    {
        watchAdDescription.gameObject.SetActive(false);
        buyDescription.gameObject.SetActive(false);
        btnWatchAds.SetActive(false);
        btnBuyCoin.SetActive(false);
        btnPurchase.SetActive(false);
    }

    private void SetupCoinsPurchase()
    {
        btnBuyCoin.SetActive(true);
        buyDescription.gameObject.SetActive(true);
        buyDescription.rectTransform.anchoredPosition = midRectDes;
    }

    private void SetupAdAndIAPPurchase()
    {
        btnWatchAds.SetActive(true);
        btnPurchase.SetActive(true);

        buyDescription.gameObject.SetActive(true);
        watchAdDescription.gameObject.SetActive(true);

        buyDescription.rectTransform.anchoredPosition = buyRectDes;
    }

    private void SetupAdAndCoinsPurchase()
    {
        btnWatchAds.SetActive(true);
        btnBuyCoin.SetActive(true);

        buyDescription.gameObject.SetActive(true);
        watchAdDescription.gameObject.SetActive(true);

        buyDescription.rectTransform.anchoredPosition = buyRectDes;
    }

    private void ApplyDescriptionLayout(bool haveAmount)
    {
        buyDescription.text = itemInfo.buyDescription;
        watchAdDescription.text = itemInfo.watchAdDescription;

        if (haveAmount)
        {
            watchAdDescription.gameObject.SetActive(false);
            buyDescription.text = $"<color=#{darkRedColor}>{itemInfo.buyDescription}</color>";
            buyDescription.rectTransform.anchoredPosition = amountRectDes;
        }
        else
        {
            buyDescription.text = $"<color=#{freshYellow}>{itemInfo.buyDescription}</color>";
        }
    }
    #endregion

    public void OnClickButtonBuy()
    {
        if (itemInfo.buyType == BuyType.Coins || itemInfo.buyType == BuyType.AdAndCoins)
        {
            onDoneBuy?.Invoke();
            Hide();
        }
        else
        {
            UnityStringEvent e = new UnityStringEvent();
            e.AddListener(delegate
            {
                onDoneBuy?.Invoke();
                Hide();
            });
            string productID = Application.identifier + "_" + itemInfo.name.ToLower().Replace(" ","");
            BridgeController.instance.PurchaseProduct(productID,e);
        }
    }

    public void OnClickButtonWatchAd()
    {
        UnityEvent e = new UnityEvent();
        e.AddListener(delegate
        {
            onDoneWatchAd?.Invoke();
            Hide();
        });
        if (BridgeController.instance.IsRewardReady())
        {
            BridgeController.instance.ShowRewarded(itemInfo.name.ToLower(), e);
        }
        else
        {
            Notice.instance.ActiveNotice(NoticeType.UnAvailableAd);
        }
    }
}
