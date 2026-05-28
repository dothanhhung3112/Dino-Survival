using DG.Tweening;
using Hung;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIIngameNormal : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.IngameNormal;
    [SerializeField]
    private TextMeshProUGUI bestScoreText;

    [SerializeField]
    private TextMeshProUGUI scoreText;

    [SerializeField]
    private TextMeshProUGUI moneyText;

    [SerializeField]
    private GameObject bossHealthObj;

    [SerializeField]
    private GameObject progressToBossObj;

    [SerializeField]
    private Slider fillProgressToBoss;

    [SerializeField]
    private Image fillBossHealth;

    [SerializeField]
    private TextMeshProUGUI bossNameText;

    private List<AbilityButton> abilityButtons = new List<AbilityButton>();

    private void Awake()
    {
        abilityButtons.AddRange(GetComponentsInChildren<AbilityButton>(true));
    }

    public override void Show()
    {
        this.gameObject.SetActive(true);
        animRect.DOAnchorPosY(500,0f);
        animRect.DOAnchorPosY(0,0.5f);
        bestScoreText.text = DataLoader.playerData.bestScore.ToString();
        RefreshProgressToBoss();
        foreach(var item in abilityButtons)
        {
            item.Reset();
        }
    }

    public override void Hide()
    {
        this.gameObject.SetActive(false);
        animRect.DOAnchorPosY(500, 0.5f);
    }

    public void UpdateMoneyText(double money)
    {
        moneyText.text = AbbreviationUtility.AbbreviateNumber(money);
    }

    private void FixedUpdate()
    {
        scoreText.text = Mathf.RoundToInt(GameManager.instance.Points).ToString();
    }

    public void OnClickButtonPause()
    {
        if (GameManager.instance.currentGameMode != GameManager.GameModes.PVP 
            && !GameManager.instance.isTutorialNow &&
                PlayerPrefs.HasKey(StaticConstants.AbilityTutorialCompleted))
        {
            UIIngameController.Instance.JoystickUI.SetActive(false);
            UIIngameController.Instance.ShowUI(UIGamePlayType.Pause);
            Time.timeScale = 0f;
        }
    }

    public void RefreshProgressToBoss()
    {
        if (!WavesManager.instance.bossInDaHause)
        {
            float progress =
                (GameManager.instance.Points - (float)WavesManager.instance.GetBossDeadAtPoints())
                / (float)WavesManager.instance.GetNextBossTargetPoints();
            progress = Mathf.Clamp01(progress);
            fillProgressToBoss.value = progress;
        }
        else
        {
            fillProgressToBoss.value = 1f;
        }
    }

    public void RefreshBossHealth(float maxCountHealth, float countHealth, string name = "")
    {
        if (countHealth <= 0f)
        {
            if (WavesManager.instance.GetNextBossTargetPoints() > 0)
            {
                fillBossHealth.fillAmount = 0;
            }
            else
            {
                bossHealthObj.SetActive(false);
                progressToBossObj.SetActive(false);
            }
        }
        if (WavesManager.instance.bossInDaHause)
        {
            fillBossHealth.fillAmount = countHealth / maxCountHealth;
            bossNameText.text = LanguageManager.instance.GetLocalizedText(name);
        }
        else
        {
            fillBossHealth.rectTransform.sizeDelta = new Vector2(0f, fillBossHealth.rectTransform.sizeDelta.y);
        }
    }

    public void UpdateFillBarIngame(bool bossInDaHause)
    {
        bossHealthObj.SetActive(bossInDaHause);
        progressToBossObj.SetActive(!bossInDaHause);
    }
}
