using Hung;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using UnityEngine.Events;
using ACEPlay.Bridge;
using Newtonsoft.Json.Linq;
using static SaveData.BoostersData;
using System.Collections.Generic;

public class UIBuyBooster : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.BuyBooster;

    [SerializeField] private TextMeshProUGUI popupName;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Image boosterIcon;
    SaveData.BoostersData.BoosterType type;
    Action resetUIAction;

    public void UpdateContent(SaveData.BoostersData.BoosterType boosterType, Action resetUIAction)
    {
        this.type = boosterType;
        this.resetUIAction = resetUIAction;
        popupName.text = boosterType.ToString();
        bodyText.text = $"Oops! No {boosterType} remaining.\nPurchase to continue";
        priceText.text = GetBoosterPrice().ToString();
        boosterIcon.sprite = boosterType == SaveData.BoostersData.BoosterType.NewSurvivor ?
        UIMainMenuController.Instance.multiplyImages.activeBoosters[0] :
        UIMainMenuController.Instance.multiplyImages.activeBoosters[1];
        Show();
    }

    public override void Show()
    {
        base.Show();
        UIIngameController.Instance.JoystickUI.SetActive(false);
        Time.timeScale = 0f;
    }

    public void OnClickButtonClose()
    {
        Hide();
        Time.timeScale = 1f;
        UIIngameController.Instance.JoystickUI.SetActive(true);
    }

    public void Buy()
    {
        if (DataLoader.Instance.RefreshGems(GetBoosterPrice()))
        {
            DataLoader.Instance.BuyBoosters(type);
            resetUIAction?.Invoke();
        }
        else
        {
            BridgeController.instance.LogEvent("NotEnoughMoneyBuyBoosterInGame", new Dictionary<string, string>
            {
                    {
                        "Type",
                        type.ToString()
                },
                });
        }
    }

    public void WatchAd()
    {
        UnityEvent e = new UnityEvent();
        e.AddListener(delegate
        {
            DataLoader.Instance.BuyBoosters(type);
            resetUIAction?.Invoke();
        });

        if (BridgeController.instance.IsRewardReady())
            BridgeController.instance.ShowRewarded("boosteringame", e);
        else
            Notice.instance.ActiveNotice("Ad is not available now!");
    }

    int GetBoosterPrice()
    {
        return type == SaveData.BoostersData.BoosterType.NewSurvivor ?
            (int)UIMainMenuController.Instance.UIShop.paratrooper.price :
            (int)UIMainMenuController.Instance.UIShop.killAll.price;
    }
}
