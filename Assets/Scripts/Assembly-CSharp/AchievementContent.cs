using Hung;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementContent : UIScrollCell
{
	public enum ClaimType
	{
		NOTREADY = 0,
		READY = 1,
		CLAIMED = 2
	}

	[SerializeField]
	private Image icon;

	[SerializeField]
	private Image fillImage;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private Text nameText;

	[SerializeField]
	private TextMeshProUGUI currentValueText;

	[SerializeField]
	private Image button;

	[SerializeField]
	private GameObject progress;

	[SerializeField]
	private GameObject completed;

	[SerializeField]
	private TextMeshProUGUI rewardText;

	[SerializeField]
	private ParticleSystem claimParticle;

	private Action claimAction;

	[NonSerialized]
	public ClaimType claimType;

	private string description;

	public override void SetContent(int index)
	{
		base.SetContent(index);
		SetLocalizedText();
		GetCorrectContentValues();
		SetLocalizedText();
	}

	public void SetClaimAction(Action action)
	{
		claimAction = action;
	}

	public void UpdateContent()
	{
		GetCorrectContentValues();
	}

	public void UpdateLocalizaton()
	{
		SetLocalizedText();
	}

	public void SetLocalizedText()
	{
		if (descriptionText != null)
		{
			descriptionText.text = LanguageManager.instance.GetLocalizedText(DataLoader.Instance.achievements[base.cellIndex].description);
		}
		if (nameText != null)
		{
			nameText.text = LanguageManager.instance.GetLocalizedText(DataLoader.Instance.achievements[base.cellIndex].name);
			nameText.font = LanguageManager.instance.currentLanguage.font;
		}
	}

	public void ClaimReward()
	{
		if (claimType != ClaimType.READY) return;
		claimType = ClaimType.CLAIMED;

        DataLoader.playerData.achievementsCompleted.Add(new SaveData.AchievementsCompleted
		{
			typeID = DataLoader.Instance.achievements[base.cellIndex].type,
			localID = DataLoader.Instance.achievements[base.cellIndex].ID
		});
		claimAction?.Invoke();
		DataLoader.Instance.RefreshGems(DataLoader.Instance.achievements[base.cellIndex].reward, true);
		claimParticle?.Play();
		button.gameObject.SetActive(false);
		progress.gameObject.SetActive(false);
		completed.SetActive(true);
        UpdateContent();
        SoundManager.Instance.PlaySound(SoundManager.Instance.claimSound);
	}

	public void MarkComleted()
	{
		DataLoader.playerData.achievementsCompleted.Add(new SaveData.AchievementsCompleted
		{
			typeID = DataLoader.Instance.achievements[base.cellIndex].type,
			localID = DataLoader.Instance.achievements[base.cellIndex].ID
		});
		button.gameObject.SetActive(false);
		progress.gameObject.SetActive(false);
		completed.SetActive(true);
		UpdateContent();
	}

	public void GetCorrectContentValues()
	{
		int num = 0;
		switch (DataLoader.Instance.achievements[base.cellIndex].type)
		{
		case 1:
			num = (DataLoader.playerData.heroData[DataLoader.Instance.achievements[base.cellIndex].ID].isOpened ? 1 : 0);
			break;
		case 2:
		{
			for (int j = 0; j < DataLoader.playerData.heroData.Count; j++)
			{
				num += DataLoader.playerData.heroData[j].pickedUpCount;
			}
			break;
		}
		case 3:
			num = DataLoader.playerData.heroData[DataLoader.Instance.achievements[base.cellIndex].ID - 1].currentLevel;
			break;
		case 4:
		{
			for (int k = 0; k < DataLoader.playerData.heroData.Count; k++)
			{
				num += DataLoader.playerData.heroData[k].diedCount;
			}
			break;
		}
		case 5:
			num = DataLoader.playerData.zombieData[DataLoader.Instance.achievements[base.cellIndex].ID - 1].totalTimesKilled;
			break;
		case 6:
		{
			for (int i = 0; i < DataLoader.playerData.zombieData.Count; i++)
			{
				num += DataLoader.playerData.zombieData[i].killedByCapsule;
			}
			break;
		}
		case 7:
			num = (int)DataLoader.playerData.totalDamage;
			break;
		}
		if(rewardText != null) 
		rewardText.text = string.Format("{0:N0}", DataLoader.Instance.achievements[base.cellIndex].reward);
		fillImage.fillAmount = (float)num / (float)DataLoader.Instance.achievements[base.cellIndex].count;

		if(currentValueText != null)
		currentValueText.text = num + "/" + DataLoader.Instance.achievements[base.cellIndex].count;
		if (DataLoader.playerData.achievementsCompleted.Any((SaveData.AchievementsCompleted a) => a.typeID == DataLoader.Instance.achievements[base.cellIndex].type && a.localID == DataLoader.Instance.achievements[base.cellIndex].ID))
		{
			button.gameObject.SetActive(false);
			progress.gameObject.SetActive(false);
			completed.SetActive(true);
            if (rewardText != null)
                rewardText.gameObject.SetActive(false);
			claimType = ClaimType.CLAIMED;
		}
		else if (fillImage.fillAmount >= 1f)
		{
			claimType = ClaimType.READY;
			progress.gameObject.SetActive(false);
			button.sprite = UIMainMenuController.Instance.multiplyImages.ButtonSprite[3];
		}
		else
		{
            button.sprite = UIMainMenuController.Instance.multiplyImages.ButtonSprite[2];
            claimType = ClaimType.NOTREADY;
		}
	}

	public float GetProgressPercentage()
	{
		return fillImage.fillAmount;
	}
}
