using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBossCell : MonoBehaviour
{
	public TextMeshProUGUI textName;

	public TextMeshProUGUI textKillCount;

	public TextMeshProUGUI textReward;

	public Image progressImage;

	public Image buttonClaim;

	public GameObject objDone;

	public GameObject objProgress;

	public Image iconImage;

	private WavesManager.Boss boss;

	private KilledBosses savedBoss;

	private Camera bossCamera;

	private GameObject bossObj;

	private int index = -1;

	private UIWantedList uIWantedList;

    [SerializeField]
    private ParticleSystem claimParticle;

    public void SetContent(WavesManager.Boss boss, int _index)
	{
		this.boss = boss;
		index = _index;
		UpdateCell();
	}

	public void UpdateCell(UIWantedList uIWantedList = null)
	{
		this.uIWantedList = uIWantedList; 
		savedBoss = DataLoader.playerData.killedBosses.Find((KilledBosses kb) => kb.name == boss.prefabBoss.myNameIs);

		if(textReward  != null )
        textReward.text = string.Format("{0:N0}", GetRewardCount());
		iconImage.sprite = boss.icon;
        buttonClaim.sprite = IsReady() ? UIMainMenuController.Instance.multiplyImages.ButtonSprite[3] : UIMainMenuController.Instance.multiplyImages.ButtonSprite[2];

        if (savedBoss != null)
		{
			bool flag = savedBoss.rewardedStage >= StaticConstants.bossStages.Length;
			if (!flag)
			{
				progressImage.fillAmount = (float)(StaticConstants.bossStages[savedBoss.rewardedStage] - (StaticConstants.bossStages[savedBoss.rewardedStage] - savedBoss.count)) / (float)StaticConstants.bossStages[savedBoss.rewardedStage];
			}

            if (textName != null)
			{
                textName.text = boss.prefabBoss.myNameIs;
                if (textReward != null)
                    textReward.gameObject.SetActive(!flag);
            }

            if (textKillCount != null)
			{
				if(!flag)
                textKillCount.text = StaticConstants.bossStages[savedBoss.rewardedStage] - (StaticConstants.bossStages[savedBoss.rewardedStage] - savedBoss.count) + "/" + StaticConstants.bossStages[savedBoss.rewardedStage];
                textKillCount.gameObject.SetActive(!flag);
            }

            objDone.SetActive(flag);
            objProgress.SetActive(!flag);
			buttonClaim.gameObject.SetActive(!flag);
			return;
		}
		progressImage.fillAmount = 0f;
        if (textKillCount != null)
            textKillCount.text = "0/" + StaticConstants.bossStages[0];

		objDone.SetActive(false);
		objProgress.SetActive(true);

		if (index == 0 || IsPrevBossKilled(index - 1))
		{
			if(textName != null)
			{
                if (textReward != null)
                    textReward.gameObject.SetActive(true);
                textName.text = boss.prefabBoss.myNameIs;
            }
        }
		else if (GameManager.instance.IsWorldOpen(2) && index == WavesManager.instance.bossesByWorld[0].bosses.Length)
		{
            if (textName != null)
                textName.text = boss.prefabBoss.myNameIs;
		}
		else
		{
            if (textName != null)
                textName.text = boss.prefabBoss.myNameIs;
        }
	}

	private bool IsPrevBossKilled(int _index)
	{
		for (int i = 0; i < WavesManager.instance.bossesByWorld.Length; i++)
		{
			for (int j = 0; j < WavesManager.instance.bossesByWorld[i].bosses.Length; j++)
			{
				if (_index == 0)
				{
					for (int k = 0; k < DataLoader.playerData.killedBosses.Count; k++)
					{
						if (DataLoader.playerData.killedBosses[k].name == WavesManager.instance.bossesByWorld[i].bosses[j].prefabBoss.myNameIs)
						{
							return true;
						}
					}
					return false;
				}
				_index--;
			}
		}
		return false;
	}

	public void GetReward()
	{
		if (!IsReady()) return;

		claimParticle?.Play();
        DataLoader.Instance.RefreshGems(GetRewardCount());
		savedBoss.rewardedStage++;
		savedBoss.count = 0;
		UpdateCell(uIWantedList);
		if (uIWantedList != null)
		{
			uIWantedList.UpdateKillAllCells();
		}
		DataLoader.Instance.SavePlayerData();
		SoundManager.Instance.PlayClickSound();
	}

	public bool IsReady()
	{
		if (savedBoss == null)
		{
			return false;
		}
		if (savedBoss.rewardedStage >= StaticConstants.bossStages.Length)
		{
			return false;
		}
		return savedBoss.count >= StaticConstants.bossStages[savedBoss.rewardedStage];
	}

	private int GetRewardCount()
	{
        if (savedBoss == null)
		{
			return boss.gemsReward;
		}
		switch (savedBoss.rewardedStage)
		{
			case 0:
				return boss.gemsReward;
			case 1:
				return 1;
			case 2:
				return 1;
			case 3:
				return 1;
			default:
				return boss.gemsReward;
		}
	}
}
