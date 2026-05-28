using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIDailyCell : UIScrollCell
{
	[SerializeField]
	private Image dailyPresent;

	[SerializeField]
	private ParticleSystem claimFx;

	[SerializeField]
	private Image boosterImage;

	[SerializeField]
	private Text boosterCountText;

	[SerializeField]
	private GameObject boosterCountObj;

	[SerializeField]
	private GameObject halfTransparentImage;

	[SerializeField]
	private Text coinsCountText;

	[SerializeField]
	private Text dayNumberText;

	[SerializeField]
	private Button btnClaim;

	[Space]
	private DailyBonusData.RewardType rewardType;


	private void Start()
	{
		btnClaim.onClick.AddListener(UIController.instance.scrollControllers.dailyController.ClaimReward);
	}

	public void SetData()
	{
		
	}

	private void SetMoney(bool money)
	{
		
	}

	public float CalculateCoinsReward()
	{
		int currentPlayerLevel = DataLoader.Instance.GetCurrentPlayerLevel();
		return Mathf.Round((float)DataLoader.Instance.dailyBonus[base.cellIndex].reward * Mathf.Pow(StaticConstants.DailyCoinMultiplier, currentPlayerLevel - 1) + StaticConstants.DailyCoinMultiplier2 * (float)(currentPlayerLevel - 1));
	}

	public void SetBooster(bool active)
	{
		boosterImage.gameObject.SetActive(active);
		boosterCountText.text = DataLoader.Instance.dailyBonus[base.cellIndex].reward.ToString();
	}

	public void ActivateReward()
	{
		SoundManager.Instance.PlaySound(SoundManager.Instance.claimSound);
		switch (rewardType)
		{
		case DailyBonusData.RewardType.Money:
			DataLoader.Instance.RefreshMoney(CalculateCoinsReward(), true);
			break;
		case DailyBonusData.RewardType.Multiplier:
			DataLoader.Instance.SetNewMultiplier(DataLoader.Instance.dailyBonus[base.cellIndex].reward, StaticConstants.MultiplierDurationInSeconds * 2);
			break;
		case DailyBonusData.RewardType.Booster:
			DataLoader.Instance.BuyBoosters(DataLoader.Instance.dailyBonus[base.cellIndex].boosterType, DataLoader.Instance.dailyBonus[base.cellIndex].reward);
			break;
		}
		claimFx.Play();
		
	}
}
