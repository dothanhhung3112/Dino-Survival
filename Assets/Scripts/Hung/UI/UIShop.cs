using ACEPlay.Bridge;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Hung
{
    public class UIShop : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.Shop;
        public ShopItemInfo timeWarpInfo;
        public ShopItemInfo goldBonus;
        public ShopItemInfo paratrooper;
        public ShopItemInfo killAll;

        [Header("Noad")]
        [SerializeField] private GameObject noAdObj;
        [SerializeField] private RectTransform scroll;

        [Header("TimeWarp")]
        [SerializeField] private TextMeshProUGUI rewardText;

        [Header("Booster")]
        [SerializeField] private Text paratrooperAmount;
        [SerializeField] private Text killAllAmount;

        [Header("Gold Bonus")]
        [SerializeField] private TextMeshProUGUI IAPPriceText;
        [SerializeField] private TextMeshProUGUI timeLeftText;
        [SerializeField] private GameObject purchasedGO;

        private Coroutine temporaryMultiplier;

        public override void Show()
        {
            base.Show();
            UpdateContent();
            CheckMoneyMultiplier();
        }

        public void PurchaseGem(int amount)
        {
            UnityStringEvent e = new UnityStringEvent();
            e.AddListener(delegate
            {
                DataLoader.Instance.RefreshGems(amount);
            });
            int costIAP = 0;
            switch (amount)
            {
                case 50:costIAP = 1;break;
                case 300:costIAP = 5;break;
                case 700:costIAP = 16;break;
                case 1500:costIAP = 26;break;
                case 4000:costIAP = 50;break;
            }
            BridgeController.instance.PurchaseProduct(Application.identifier +"_meat_"+ costIAP, e);
        }

        public void OnClickButtonNoAd()
        {
            UnityStringEvent e = new UnityStringEvent();
            e.AddListener(delegate
            {
                BridgeController.instance.CanShowAds = false;
                UpdateContent();
            });
            BridgeController.instance.PurchaseProduct(Application.identifier + "_noads", e);
        }

        public void OnClickButtonTimeWarp() => OpenShopItem(timeWarpInfo, delegate
        {
            if (DataLoader.Instance.RefreshGems(-(int)timeWarpInfo.price))
            {
                float m_money = DataLoader.Instance.GetTimeWarpGoldCount(3600);
                DataLoader.Instance.RefreshMoney(m_money);
                UpdateContent();
            }
        });

        public void OnClickButtonGoldBonus() 
        {
            if (PlayerPrefs.HasKey(StaticConstants.infinityMultiplierPurchased)) return;
            OpenShopItem(goldBonus, () =>
            {
                PlayerPrefs.SetInt(StaticConstants.MultiplierKey, 2);
                if (!PlayerPrefs.HasKey(StaticConstants.infinityMultiplierPurchased))
                    PlayerPrefs.SetInt(StaticConstants.infinityMultiplierPurchased, 1);
                CheckMoneyMultiplier();
            },
            () => DataLoader.Instance.SetNewMultiplier(DataLoader.Instance.moneyMultiplier != 1 ?
            DataLoader.Instance.moneyMultiplier : 2, StaticConstants.MultiplierDurationInSeconds));
        }

        public void OnClickButtonParatrooper() => OpenShopBooster(paratrooper, SaveData.BoostersData.BoosterType.NewSurvivor);

        public void OnClickButtonKillAll() => OpenShopBooster(killAll, SaveData.BoostersData.BoosterType.KillAll);

        private void OpenShopItem(ShopItemInfo info, Action onDoneBuy = null, Action onDoneWatchAd = null, bool haveAmount = false)
        {
            UIMainMenuController.Instance
                .GetUI(UIHomeType.ShopItemInfo)
                .As<UIShopItemInfo>()
                .SetContent(info, onDoneBuy, onDoneWatchAd,haveAmount);
        }

        private void OpenShopBooster(ShopItemInfo item, SaveData.BoostersData.BoosterType type)
        {
            OpenShopItem(item,
                () =>
                {
                    if (DataLoader.Instance.RefreshGems((int)-item.price))
                        DataLoader.Instance.BuyBoosters(type, 1);
                    else
                         BridgeController.instance.LogEvent("NotEnoughMoneyBuyBoosterShop", new System.Collections.Generic.Dictionary<string, string>
                        { 
                            {
                                "Type",
                                type.ToString()
                            },
                        });
                    UpdateContent();
                },
                () => { DataLoader.Instance.BuyBoosters(type, 1); UpdateContent(); },true);
        }

        private void UpdateContent()
        {
            noAdObj.SetActive(BridgeController.instance.CanShowAds);

            Vector2 offsetMax = scroll.offsetMax;
            offsetMax.y = BridgeController.instance.CanShowAds ? -500 : -200;
            scroll.offsetMax = offsetMax;

            rewardText.text = AbbreviationUtility.AbbreviateNumber(DataLoader.Instance.GetTimeWarpGoldCount(3600));

            paratrooperAmount.text = DataLoader.Instance.GetBoostersCount(SaveData.BoostersData.BoosterType.NewSurvivor).ToString();
            killAllAmount.text = DataLoader.Instance.GetBoostersCount(SaveData.BoostersData.BoosterType.KillAll).ToString();
        }

        public void CheckMoneyMultiplier()
        {
            temporaryMultiplier = StartCoroutine(StartMoneyMultiplier());
        }

        private IEnumerator StartMoneyMultiplier()
        {
            if (temporaryMultiplier != null)
            {
                StopCoroutine(temporaryMultiplier);
            }

            int multiplier = PlayerPrefs.GetInt(StaticConstants.MultiplierKey, 1);
            DataLoader.Instance.moneyMultiplier = multiplier;

            bool hasInfinity = PlayerPrefs.HasKey(StaticConstants.infinityMultiplierPurchased);
            bool hasTime = PlayerPrefs.HasKey(StaticConstants.DailyMultiplierTime);

            //infinity multiply
            if (hasInfinity && multiplier <= 2)
            {
                DataLoader.Instance.moneyMultiplier = 2;
                timeLeftText.gameObject.SetActive(false);
                purchasedGO.SetActive(true);
                yield break;
            }

            if (hasTime && TimeManager.gotDateTime)
            {
                TimeSpan remainingTime = DataLoader.Instance.GetMultiplierTime();

                //update current multiply
                IAPPriceText.text = goldBonus.price.ToString() + "$";

                while (remainingTime.TotalSeconds > 0 && DataLoader.Instance.moneyMultiplier > 1)
                {
                    //update time left multiply
                    timeLeftText.text = $"{remainingTime.Hours + remainingTime.Days * 24:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";

                    yield return new WaitForSeconds(1f);
                    remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
                }

                //end multiply
                DataLoader.Instance.moneyMultiplier = 1;
                PlayerPrefs.SetInt(StaticConstants.MultiplierKey, 1);

                //update ui
                IAPPriceText.text = goldBonus.price.ToString() + "$";
                timeLeftText.text = "00:00:00";
                purchasedGO.SetActive(false);
                yield break;
            }

            // no multiply
            DataLoader.Instance.moneyMultiplier = 1;
            PlayerPrefs.SetInt(StaticConstants.MultiplierKey, 1);

            // update ui
            IAPPriceText.text = goldBonus.price.ToString() + "$";
            timeLeftText.text = "00:00:00";
            purchasedGO.SetActive(false);
        }
    }
}
