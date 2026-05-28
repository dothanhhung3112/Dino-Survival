using ACEPlay.Bridge;
using Hung;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class UIOfflineReward : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.OfflineReward;
    [SerializeField] private TextMeshProUGUI offlineCoinText;
    [SerializeField] private GameObject offlineX3Button;
    [SerializeField] private TextMeshProUGUI offlineHoursText;
    double coinOffline;

    public override void Show()
    {
        coinOffline = DataLoader.dataUpdateManager.LoadOfflineTime();

        float num2 = 0f;
        num2 = 0f;
        for (int i = 0; i < DataLoader.playerData.heroData.Count; i++)
        {
            num2 += DataLoader.Instance.GetHeroPower(DataLoader.playerData.heroData[i].heroType);
        }

        if (GameManager.instance.currentGameMode != 0)
        {
            return;
        }
        if (PlayerPrefs.HasKey(StaticConstants.UpgradeTutorialCompleted) && coinOffline / 60.0 > (double)StaticConstants.MinOfflineMinutes)
        {
            base.Show();

            if (coinOffline / 60.0 > (double)StaticConstants.MaxOfflineMinutes)
            {
                coinOffline = StaticConstants.MaxOfflineMinutes * 60f;
                
            }

            TimeSpan time = TimeSpan.FromSeconds(coinOffline);
            offlineHoursText.text = "Offline Time: " + string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);

            coinOffline = Math.Floor((float)(coinOffline * (double)num2 * (double)StaticConstants.OfflineGoldConst * (double)(1f + PassiveAbilitiesManager.bonusHelper.GoldBonus)) *
                                  (1f + PassiveAbilitiesManager.bonusHelper.DamageBonus) * (1f + PassiveAbilitiesManager.bonusHelper.AttackSpeedBonus) *
                                  (1f + PassiveAbilitiesManager.bonusHelper.GetCriticalHitChance()));
            base.Show();

            offlineCoinText.text = AbbreviationUtility.AbbreviateNumber(coinOffline);
            DataLoader.dataUpdateManager.SaveOfflineTime();
        }
    }

    public void OnClickButtonClaim()
    {
        DataLoader.Instance.RefreshMoney(coinOffline, true);
        Hide();
    }

    public void OnClickButtonWatchAd()
    {
        UnityEvent e = new();
        e.AddListener(() =>
        {
            offlineX3Button.SetActive(false);
            StartCoroutine(OfflineCounter(coinOffline, coinOffline * 2.0));
            coinOffline *= 3.0;
        });
        BridgeController.instance.ShowRewarded("x3offlinereward",e);
    }

    private IEnumerator OfflineCounter(double currentMoney, double targetMoney)
    {
        offlineCoinText.text = AbbreviationUtility.AbbreviateNumber(currentMoney);

        float duration = 0.6f;       
        int steps = 12;              
        float stepTime = duration / steps;

        double start = currentMoney;
        double end = currentMoney + targetMoney;
        double stepValue = targetMoney / steps;

        for (int i = 1; i <= steps; i++)
        {
            yield return new WaitForSeconds(stepTime);

            double value = start + stepValue * i;
            if (value > end)
                value = end;

            offlineCoinText.text = AbbreviationUtility.AbbreviateNumber(value);
        }

        offlineCoinText.text = AbbreviationUtility.AbbreviateNumber(end);
    }

}
