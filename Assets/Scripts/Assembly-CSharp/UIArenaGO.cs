using System.Collections;
using System.Collections.Generic;
using ACEPlay.Bridge;
using GuiInGame;
using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIArenaGO : UIBaseGO
{
	[SerializeField]
	private Image cup;

	[SerializeField]
	private TextMeshProUGUI noticeText;

	[SerializeField]
	private Text ratingText;

	[SerializeField]
	private Text bonusText;

	[SerializeField]
	private Text percentageText;

	[SerializeField]
	private Text gemsText;

	private int target;

	private int current;

	private Coroutine ratingCor;

    protected override string GetVideoEventName()
	{
		return "LeagueAddRating";
	}

	protected override AdName GetAdName()
	{
		return AdName.RewardIncRatingArena;
	}

	public override void SetContent(double newcoins, int newHaters, int exp, long score, int time)
	{
		base.SetContent(newcoins, newHaters, exp, score, time);
        BridgeController.instance.LogEvent("TimeArena" + TimeInSeconds(time));
        BridgeController.instance.LogEvent(GetResultEventName(), new Dictionary<string, string>
        {
            {
                "Rating",
                DataLoader.playerData.arenaRating.ToString()
            },
            {
                "TimeInSeconds",
                TimeInSeconds(time)
            }
        });
    }

	public override void SetPopupDifferentData()
	{
		base.SetPopupDifferentData();
		current = ArenaManager.instance.ratingBeforeGame;
		if (ArenaManager.instance.ratingBeforeGame < DataLoader.playerData.arenaRating)
		{
			DataLoader.Instance.RefreshGems(ArenaManager.instance.currentArenaInfo.gemsReward, true);
			gemsText.text = ArenaManager.instance.currentArenaInfo.gemsReward.ToString();
			popUpName.text = "Victory";
            popUpNameBg.sprite = UIMainMenuController.Instance?.multiplyImages.PopupTitle[0];
            noticeText.text = "Great job!\nYou've cleared the mission.";

            if (watchAdDescription != null)
                watchAdDescription.text = "x2 Reward";

            int maxRating = ArenaManager.instance.GetMaxRating();
			if (ArenaManager.instance.ratingBeforeGame >= maxRating)
			{
				ratingText.text = "<color=#311407>" + ArenaManager.instance.ratingBeforeGame + "</color>";
				target = current;
			}
			else if (ArenaManager.instance.ratingBeforeGame > maxRating - ArenaManager.instance.winRating)
			{
				target = current + (maxRating - ArenaManager.instance.ratingBeforeGame);
				ratingText.text = "<color=#311407>" + current + "</color><color=#B11500> + " + (maxRating - ArenaManager.instance.ratingBeforeGame) + "</color>";
			}
			else
			{
				target = current + ArenaManager.instance.winRating;
				ratingText.text = "<color=#311407>" + current + "</color><color=#B11500> + " + ArenaManager.instance.winRating + "</color>";
			}
		}
		else
		{
			gemsText.text = "0";
			popUpName.text = LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Mission_failed);
            popUpNameBg.sprite = UIMainMenuController.Instance?.multiplyImages.PopupTitle[1];
            noticeText.text = "The mission has failed!\nGive it another shot!";

            if (watchAdDescription != null)
                watchAdDescription.text = "+" + ArenaManager.instance.loseRating.ToString() + "Rating";

            if (ArenaManager.instance.ratingBeforeGame > ArenaManager.instance.loseRating)
			{
				target = current - ArenaManager.instance.loseRating;
				ratingText.text = "<color=#311407>" + current + "</color><color=#B11500> - " + ArenaManager.instance.loseRating + "</color>";
			}
			else
			{
				target = current - ArenaManager.instance.ratingBeforeGame;
				ratingText.text = "<color=#311407>" + current + "</color><color=#B11500> - " + ArenaManager.instance.ratingBeforeGame + "</color>";
			}
			if (target == current)
			{
				ratingText.text = "<color=#311407>" + current + "</color>";
			}
		}
	}

	private IEnumerator RatingCounter(bool addRating)
	{
		yield return new WaitForSecondsRealtime(0.3f);
		int delta = target - current;
		float speed = 25f;
		if (delta != 0)
		{
			for (int i = 1; (float)i <= speed; i++)
			{
				yield return new WaitForSecondsRealtime(0.05f);
				int temp = current + Mathf.CeilToInt((float)delta / speed * (float)i);
				if (addRating)
				{
					ratingText.text = "<color=#311407>" + temp + "</color><color=#B11500> + " + (target - temp) + "</color>";
				}
				else
				{
					ratingText.text = "<color=#311407>" + temp + "</color><color=#B11500> - " + -(target - temp) + "</color>";
				}
			}
		}
		ratingText.text = "<color=#B11500>" + target + "</color>";
	}

	private string GetResultEventName()
	{
		return (ArenaManager.instance.ratingBeforeGame >= DataLoader.playerData.arenaRating) ? "ArenaLose" : "ArenaWin";
	}

	public override void ExitToMenu()
	{
		base.ExitToMenu();
		DataLoader.gui?.popUpsPanel.OpenPopup();
		DataLoader.gui?.popUpsPanel.ratingGames.gameObject.SetActive(true);
	}

	public override void OnPopupAnimationCompleted()
	{
		base.OnPopupAnimationCompleted();
		//StartCoroutine(AnimateText(coinsCountText, 0.0, coins, true));
		ratingCor = StartCoroutine(RatingCounter(ArenaManager.instance.ratingBeforeGame < DataLoader.playerData.arenaRating));
	}

	protected override IEnumerator ActivateVideoBonus()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		buttonX2.gameObject.SetActive(false);
        buttonOk.image.rectTransform.anchoredPosition = new Vector2(0, buttonOk.image.rectTransform.anchoredPosition.y);
        if (ArenaManager.instance.ratingBeforeGame < DataLoader.playerData.arenaRating)
		{
            StopCoroutine(ratingCor);
            current = target;
            target = current + ArenaManager.instance.loseRating;
            ratingCor = StartCoroutine(RatingCounter(true));
            ArenaManager.instance.SaveArenaRating(ArenaManager.instance.loseRating);
		}
		else
		{
            gemsText.text = (ArenaManager.instance.currentArenaInfo.gemsReward * 2).ToString();
            DataLoader.Instance.RefreshGems(ArenaManager.instance.currentArenaInfo.gemsReward, true);
        }
            
	}
}
