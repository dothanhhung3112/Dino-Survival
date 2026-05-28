using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICellKillAllBosses : MonoBehaviour
{
	public TextMeshProUGUI textKill;

	public TextMeshProUGUI textReward;

	public TextMeshProUGUI textWorldName;

	public TextMeshProUGUI progressText;

	public Image btnClaim;

	public Image progresImage;

	public GameObject objDone;

	public ParticleSystem claimFx;

	private WavesManager.Bosses bosses;

	private int worldIndex;

	public void SetContent(WavesManager.Bosses bosses, int index)
	{
		this.bosses = bosses;
		worldIndex = index;
        if (textReward != null)
            textReward.text = string.Format("{0:N0}", bosses.allBossesReward);
		UpdateContent();
	}

	public void UpdateContent()
	{
        if (textKill != null)
            textKill.text = LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Kill_all_bosses);
        if (textWorldName != null)
            textWorldName.text = LanguageManager.instance.GetLocalizedText(GameManager.instance.worldNames[worldIndex]);
		int killedBossesCount = GetKilledBossesCount();

        if (progressText != null)
        progressText.text = killedBossesCount + "/" + bosses.bosses.Length;
		progresImage.fillAmount = (float)killedBossesCount / (float)bosses.bosses.Length;
        btnClaim.gameObject.SetActive(!PlayerPrefs.HasKey(StaticConstants.allBossesRewardedkey + worldIndex));
        if (progresImage.fillAmount >= 1f)
		{
            btnClaim.sprite = UIMainMenuController.Instance.multiplyImages.ButtonSprite[3];
            objDone.SetActive(!btnClaim.gameObject.activeSelf);

            if (textReward != null)
                textReward.gameObject.SetActive(btnClaim.gameObject.activeInHierarchy);
			progresImage.transform.parent.gameObject.SetActive(btnClaim.gameObject.activeInHierarchy);
		}
		else
		{
			progresImage.transform.parent.gameObject.SetActive(true);
            btnClaim.sprite = UIMainMenuController.Instance.multiplyImages.ButtonSprite[2];
            objDone.SetActive(false);
            //btnClaim.gameObject.SetActive(false);
            if (textReward != null)
                textReward.gameObject.SetActive(true);
		}
	}

	public int GetKilledBossesCount()
	{
		int num = 0;
		for (int i = 0; i < bosses.bosses.Length; i++)
		{
			foreach (KilledBosses killedBoss in DataLoader.playerData.killedBosses)
			{
				if (killedBoss.name == bosses.bosses[i].prefabBoss.myNameIs && killedBoss.rewardedStage > 0)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public void GetReward()
	{
		if (PlayerPrefs.HasKey(StaticConstants.allBossesRewardedkey + worldIndex) || progresImage.fillAmount < 1f) return;

		PlayerPrefs.SetInt(StaticConstants.allBossesRewardedkey + worldIndex, 1);
		claimFx.Play();
		UpdateContent();
		UIController.instance.scrollControllers.wantedListController.UpdateCountText();
		SoundManager.Instance.PlayClickSound();
		DataLoader.Instance.RefreshGems((int)bosses.allBossesReward, true);
		Debug.Log("AllBossesReward: " + GameManager.instance.worldNames[worldIndex]);
	}

	public bool IsReady()
	{
		return !PlayerPrefs.HasKey(StaticConstants.allBossesRewardedkey + worldIndex) && GetKilledBossesCount() >= bosses.bosses.Length;
	}
}
