using ACEPlay.Bridge;
using Hung;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGamePlayGO : UIBaseGO
{
	[SerializeField]
	private Text expCountText;

	[SerializeField]
	private Text hatersCountText;

	[SerializeField]
	private Text scoreText;

    public override void SetContent(double newcoins, int newHaters, int exp, long score, int time)
	{
		base.SetContent(newcoins, newHaters, exp, score, time);
        if (GameManager.instance.isTutorialNow)
		{
			buttonX2.gameObject.SetActive(false);
            buttonOk.image.rectTransform.anchoredPosition = new Vector2(0, buttonOk.image.rectTransform.anchoredPosition.y);
			BridgeController.instance.LogEvent("TimeGameplayTut" + TimeInSeconds(time));
            BridgeController.instance.LogEvent("TutorialComleted", new Dictionary<string, string> {
            {
                "TimeInSeconds",
                TimeInSeconds(time)
            } });
        }
		else
		{
			BridgeController.instance.LogEvent("TimeGameplay" + TimeInSeconds(time));
            BridgeController.instance.LogEvent("GameOver", new Dictionary<string, string>
            {
                {
                    "TimeInSeconds",
                    TimeInSeconds(time)
                },
                {
                    "Coins",
                    ((int)newcoins).ToString()
                },
                {
                    "Experience",
                    exp.ToString()
                },
                {
                    "NewHaters",
                    newHaters.ToString()
                },
                {
                    "Score",
                    score.ToString()
                }
            });

            buttonOk.image.rectTransform.anchoredPosition = new Vector2(196, buttonOk.image.rectTransform.anchoredPosition.y);
            SoundManager.Instance.soundVolume = 0.15f;
			SoundManager.Instance.PlaySound(SoundManager.Instance.gameOverSound, 1f);
		}
		scoreText.text = LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Score) + ": " + score;
		coinsCountText.text = AbbreviationUtility.AbbreviateNumber(newcoins);
		expCountText.text = exp.ToString();
		hatersCountText.text = newHaters.ToString();
	}

	protected override string GetClipName()
	{
		return (!GameManager.instance.isTutorialNow) ? base.GetClipName() : "TutorialComleted";
	}

	protected override string GetTriggerName()
	{
		return (!GameManager.instance.isTutorialNow) ? base.GetTriggerName() : "TutorialCompleted";
	}

	public override void SetPopupDifferentData()
	{
		base.SetPopupDifferentData();
		if (GameManager.instance.isTutorialNow)
		{
			popUpName.text = "COMPLETED";
            popUpNameBg.sprite = UIMainMenuController.Instance?.multiplyImages.PopupTitle[0];
        }
		else
		{
			popUpName.text = LanguageManager.instance.GetLocalizedText(LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Game_over));
            popUpNameBg.sprite = UIMainMenuController.Instance?.multiplyImages.PopupTitle[1];
        }
	}

	public override void OnPopupAnimationCompleted()
	{
		base.OnPopupAnimationCompleted();
		AnimateAllText();
	}

	public void AnimateAllText()
	{
		StartCoroutine(AnimateText(coinsCountText, 0.0, coins, true));
		StartCoroutine(AnimateText(expCountText, 0.0, exp, true));
		StartCoroutine(AnimateText(hatersCountText, 0.0, haters, false));
	}
}
