using System;
using System.Collections;
using System.Collections.Generic;
using ACEPlay.Bridge;
using Hung;
using IAP;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIStarterPack : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.DiscountPack;

    public List<StarterPackPurchaseInfo> packs;

	public StarterPackPurchaseInfo starterPack;

    [SerializeField]
	private TextMeshProUGUI textBoosterSurvivior;

	[SerializeField]
	private TextMeshProUGUI textBoosterKillAll;

	[SerializeField]
	private TextMeshProUGUI textCoins;

	[SerializeField]
	private TextMeshProUGUI textPrice;

	[SerializeField]
	private TextMeshProUGUI timeLeft;

	[SerializeField]
	private TextMeshProUGUI packName;

	public Button buttonBuy;

	[SerializeField]
	private GameObject priceLoader;

	private StarterPackPurchaseInfo sp;

	private TimeSpan timeLeftSpan;

	[HideInInspector]
	public bool autoShowCompleted;

	private Coroutine getPriceCor;

	private string LastPackDate = "LastPackDate";

	private string LastPackIndex = "LastPackIndex";

	private string startPriceText = string.Empty;

	private void Start()
	{
		startPriceText = textPrice.text;
	}

    public override void Show()
    {
		base.Show();
        if (GameManager.instance.currentGameMode != 0)
        {
            return;
        }
        TimeSpan timeSpan;
        if (DataLoader.playerData.GetTimeInGameCount(out timeSpan))
        {
            if (timeSpan.TotalDays >= 2.0 || PlayerPrefs.HasKey(StaticConstants.starterPackPurchased))
            {
                ShowDiscountPack();
            }
            else
            {
                ShowStarter();
            }
        }
    }

	private void ShowStarter()
	{
		sp = starterPack;
		timeLeftSpan = TimeSpan.FromHours(StaticConstants.StarterPackHoursDuration).Subtract(TimeManager.CurrentDateTime.Subtract(DataLoader.playerData.firstEnterDate));
		RefreshPackInfoAndShow();
	}

	private void ShowDiscountPack()
	{
		timeLeftSpan = TimeManager.CurrentDateTime.AddDays(1.0).Date.Subtract(TimeManager.CurrentDateTime);
		sp = ((!IsNewPackTime()) ? GetPackPurchaseInfo(PlayerPrefs.GetInt(LastPackIndex)) : GetNextPack());
		RefreshPackInfoAndShow();
	}

	public StarterPackPurchaseInfo GetNextPack()
	{
		PlayerPrefs.SetString(LastPackDate, TimeManager.CurrentDateTime.Ticks.ToString());
		int num = ((!PlayerPrefs.HasKey(LastPackIndex)) ? 1 : GetNextIndex(PlayerPrefs.GetInt(LastPackIndex)));
		PlayerPrefs.SetInt(LastPackIndex, num);
		return GetPackPurchaseInfo(num);
	}

	private void RefreshPackInfoAndShow()
	{
		textBoosterSurvivior.text = sp.boosters[0].amount.ToString();
		textBoosterKillAll.text = sp.boosters[1].amount.ToString();
		textCoins.text = string.Format("{0:N0}", sp.reward);
		textPrice.text = sp.price.ToString() + " $";
        packName.text = LanguageManager.instance.GetLocalizedText(sp.displayedPackName);
		buttonBuy.onClick.RemoveAllListeners();
		buttonBuy.onClick.AddListener(delegate
		{
			UnityStringEvent e = new();
			e.AddListener(delegate
			{
				PackPurchased(sp);
            });
			BridgeController.instance.PurchaseProduct(sp.purchaseGooglePlay, e);
		});
		autoShowCompleted = true;
		base.gameObject.SetActive(true);
	}

	private void PackPurchased(StarterPackPurchaseInfo p)
	{
		Debug.LogWarning("Purchased" + p.purchaseName + "Pack Type = " + p.starterType);
		PlayerPrefs.SetInt(StaticConstants.starterPackPurchased, (int)p.starterType);
		DataLoader.Instance.RefreshGems(p.reward, true);
		GetNextPack();
		Show();
		for (int i = 0; i < p.boosters.Count; i++)
		{
			DataLoader.Instance.BuyBoosters(p.boosters[i].boosterType, p.boosters[i].amount);
		}
	}

	public void OnClickButtonClose()
	{
          this.Hide();
    }
        
    public IEnumerator Countdown()
    {
        if (timeLeftSpan.Ticks == 0)
        {
            yield return null;
        }
		while (timeLeftSpan.Ticks > 0)
		{
			timeLeft.text = string.Format("{0:D2}:{1:D2}:{2:D2}", timeLeftSpan.Hours + timeLeftSpan.Days * 24, timeLeftSpan.Minutes, timeLeftSpan.Seconds);
			yield return new WaitForSecondsRealtime(1f);
			timeLeftSpan = timeLeftSpan.Add(TimeSpan.FromSeconds(-1.0));
		}
		Show();
	}

	private void OnEnable()
	{
		StartCoroutine(Countdown());
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private StarterPackPurchaseInfo GetPackPurchaseInfo(int index)
	{
		return packs[index];
	}

	private int GetNextIndex(int currentIndex)
	{
		return (currentIndex + 1 < packs.Count) ? (currentIndex + 1) : 0;
	}

	private bool IsNewPackTime()
	{
		return !PlayerPrefs.HasKey(LastPackDate) || (TimeManager.CurrentDateTime - new DateTime(Convert.ToInt64(PlayerPrefs.GetString(LastPackDate)))).Days > 1;
	}
}
