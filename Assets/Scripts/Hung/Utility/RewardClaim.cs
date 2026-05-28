using DG.Tweening;
using Hung;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum rewardType
{
    coin, meat, paratrooper, killall
}

public class RewardClaim : Singleton<RewardClaim>
{
    [SerializeField] RectTransform container;
    [SerializeField] Image rewardImage;
    [SerializeField] RectTransform rewardRect;
    [SerializeField] RectTransform textRect;
    [SerializeField] TextMeshProUGUI rewardAmount;
    [SerializeField] Action claimAction;

    Vector2 originalPos = new Vector2(125,210);
    Vector2 coinPos = new Vector2(0, -175);

    public RewardClaim ShowRewardClaim(rewardType rewardType, Action claimAction = null)
    {
        this.rewardImage.sprite = GetRewardSprite(rewardType);
        this.claimAction = claimAction;
        this.container.gameObject.SetActive(true);
        textRect.anchoredPosition = rewardType == rewardType.coin ? coinPos : originalPos;
        rewardRect.localScale = Vector3.zero;
        rewardRect.DOScale(1, 0.7f).SetUpdate(true);
        return this;
    }

    public RewardClaim SetAmount(double amount)
    {
        rewardAmount.text = "+" + AbbreviationUtility.AbbreviateNumber(amount);
        return this;
    }

    public void Claim()
    {
        container.gameObject.SetActive(false);
        claimAction?.Invoke();
    }

    public Sprite GetRewardSprite(rewardType rewardType) =>
    rewardType switch
    {
        rewardType.coin => UIMainMenuController.Instance.multiplyImages.RewardIcon[0],
        rewardType.meat => UIMainMenuController.Instance.multiplyImages.RewardIcon[1],
        rewardType.killall => UIMainMenuController.Instance.multiplyImages.RewardIcon[2],
        rewardType.paratrooper => UIMainMenuController.Instance.multiplyImages.RewardIcon[3],
        _ => UIMainMenuController.Instance.multiplyImages.RewardIcon[0]
    };
}
