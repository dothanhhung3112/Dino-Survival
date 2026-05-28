using DG.Tweening;
using Hung;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIIngamePvP : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.IngamePvP;
    public PvpPointer pvpPointer;

    public Text pvpInGameTimer;

    public Image pvpLevelFillBar;

    public TextMeshProUGUI pvpPlayerLevel;

    public UIPvpScoreBoard pvpScoreBoard;

    private List<AbilityButton> abilityButtons = new List<AbilityButton>();

    private void Awake()
    {
        abilityButtons.AddRange(GetComponentsInChildren<AbilityButton>(true));
    }

    public override void Show()
    {
        this.gameObject.SetActive(true);
        animRect.DOAnchorPosY(500, 0f);
        animRect.DOAnchorPosY(0, 0.5f);
        foreach (var item in abilityButtons)
        {
            item.Reset();
        }
    }

    public override void Hide()
    {
        this.gameObject.SetActive(false);
        animRect.DOAnchorPosY(500, 0.5f);
    }

    public void UpdatePlayerLevel(int level)
    {
        pvpPlayerLevel.text = level.ToString();
    }

    public void UpdateTime(string text)
    {
        pvpInGameTimer.text = text;
    }

    public void UpdateLevelFillBar(float percentage)
    {
        pvpLevelFillBar.fillAmount = percentage;
    }

    public void StartPVP()
    {
        UIIngameController.Instance.JoystickUI.SetActive(true);
        Time.timeScale = 1f;
        pvpPointer.StartPointer();
    }
}
