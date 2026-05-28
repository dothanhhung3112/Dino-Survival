using DG.Tweening;
using Hung;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITopBar : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.TopBar;

    [Header("PlayerInfo")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image levelFillBar;

    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI gemText;

    public void OnClickButtonOption()
    {
        UIMainMenuController.Instance.ShowUI(UIHomeType.Option);
    }

    public override void Show()
    {
        animRect.anchoredPosition = new Vector2(0, 300);
        animRect.DOAnchorPosY(0f, 0.5f);
        this.gameObject.SetActive(true);
        UpdatePlayerInfo();
        UpdateMoney();
        UpdateGems();
    }

    public void UpdatePlayerInfo()
    {
        nameText.text = PlayerPrefs.GetString("USERNAME", "Alec Paul");

        int currentPlayerLevel = DataLoader.Instance.GetCurrentPlayerLevel();
        levelText.text = "lv" + currentPlayerLevel.ToString();

        if (currentPlayerLevel == DataLoader.Instance.levelExperience.Length)
        {
            levelText.text = DataLoader.Instance.levelExperience.Length.ToString();
            levelFillBar.fillAmount = 1f;
        }
        else
        {
            levelFillBar.fillAmount = (float)((DataLoader.playerData.experience - DataLoader.Instance.levelExperience[currentPlayerLevel - 1]) /
                (DataLoader.Instance.levelExperience[currentPlayerLevel] - DataLoader.Instance.levelExperience[currentPlayerLevel - 1]));
        }
    }

    public void UpdateMoney()
    {
        coinText.text = AbbreviationUtility.AbbreviateNumber(Math.Floor(DataLoader.playerData.money));
    }

    public void UpdateGems()
    {
        gemText.text = DataLoader.playerData.gems.ToString();
    }
}
