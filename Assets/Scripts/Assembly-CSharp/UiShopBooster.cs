using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ACEPlay.Bridge;
using GuiInGame;
using IAP;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UiShopBooster : MonoBehaviour
{
	public Text lbl_price;

	public Text busterCountText;

	public Text newBoosterCountText;

	public ParticleSystem buyFx;

	public Image icon;

	[Space(20f)]
	public SaveData.BoostersData.BoosterType boosterType;

	public int amount = 1;

	private UIPopupShop uIPopupShop;

	private Vector2 iconStartSize;

	private Coroutine incIcon;

	private float speed = 450f;

	[SerializeField]
	private GameObject priceLoader;

	private Coroutine priceCor;

	private void Start()
	{
		uIPopupShop = GetComponentInParent<UIPopupShop>();
		iconStartSize = icon.rectTransform.sizeDelta;
	}

	public void updatePrice()
	{
		busterCountText.text = DataLoader.Instance.GetBoostersCount(boosterType).ToString();
	}

	public void OnBuyMoney()
	{
	}

	public void OnBuyReal()
	{
	}

	public void OnShowAds()
	{
		UnityEvent onDone = new UnityEvent();
		onDone.AddListener(delegate
		{
			DataLoader.Instance.BuyBoosters(boosterType, amount);
			PurchaseFx();
			uIPopupShop.UpdateBoosters();
		});
		BridgeController.instance.ShowRewarded($"Reward: {((boosterType != SaveData.BoostersData.BoosterType.KillAll) ? AdName.RewardMoreSurvival : AdName.RewardKillAll)}", onDone);
	}

	public void PurchaseFx()
	{
		if (incIcon != null)
		{
			StopCoroutine(incIcon);
		}
		incIcon = StartCoroutine(IncIcon());
	}

	private IEnumerator IncIcon()
	{
		icon.rectTransform.sizeDelta = iconStartSize;
		Vector2 newSize = iconStartSize * 1.18f;
		while (icon.rectTransform.sizeDelta != newSize)
		{
			icon.rectTransform.sizeDelta = Vector2.MoveTowards(icon.rectTransform.sizeDelta, newSize, speed * Time.deltaTime);
			yield return null;
		}
		buyFx.Play();
		while (icon.rectTransform.sizeDelta != iconStartSize)
		{
			icon.rectTransform.sizeDelta = Vector2.MoveTowards(icon.rectTransform.sizeDelta, iconStartSize, speed * Time.deltaTime);
			yield return null;
		}
		icon.rectTransform.sizeDelta = iconStartSize;
	}
}
