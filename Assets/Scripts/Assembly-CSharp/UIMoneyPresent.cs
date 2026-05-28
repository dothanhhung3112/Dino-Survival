using System.Collections;
using ACEPlay.Bridge;
using Hung;
using UnityEngine;
using UnityEngine.Events;



[System.Serializable]
public class RewardWeight
{
    public rewardType type;
    public int weight;
}

public class UIMoneyPresent : UIPresent
{
    [SerializeField]
    private RectTransform boxCap;

    private int money;

    private rewardType rewardType;

    [SerializeField]
    private RewardWeight[] rewardWeights = new RewardWeight[]
{
    new RewardWeight { type = rewardType.coin, weight = 40 },
    new RewardWeight { type = rewardType.meat, weight = 20 },
    new RewardWeight { type = rewardType.paratrooper, weight = 40 },
    new RewardWeight { type = rewardType.killall, weight = 40 }
};

    public override void SetContent(int money)
    {
        base.SetContent(money);
        base.gameObject.SetActive(true);
        this.money = (int)((float)money * 1.5f);
        ResetButtons();
        rewardType = GetRandomRewardType();
        boxCap.anchoredPosition = new Vector2(0f, 58);
    }

    public rewardType GetRandomRewardType()
    {
        int totalWeight = 0;
        foreach (var rw in rewardWeights)
            totalWeight += rw.weight;

        int rand = Random.Range(0, totalWeight);
        int cumulative = 0;

        foreach (var rw in rewardWeights)
        {
            cumulative += rw.weight;
            if (rand < cumulative)
            {
                return rw.type;
            }
        }
        return rewardType.coin;
    }

    public void OnEnable()
    {
        StartSimulation();
    }

    public override string GetSkipEventName()
    {
        return "MoneyPresentSkipped";
    }

    public void WatchAd()
    {
        UnityEvent onDone = new UnityEvent();
        onDone.AddListener(() => { StartCoroutine(InvokeOpen()); });
        BridgeController.instance.ShowRewarded($"gift box", onDone);
    }

    public IEnumerator InvokeOpen()
    {
        videoBtn.gameObject.SetActive(false);
        skipBtn.gameObject.SetActive(false);
        
        yield return new WaitForSecondsRealtime(0.3f);
        boxCap.anchoredPosition = new Vector2(0, -224f);
        ClaimReward();
        UIIngameController.Instance.HideUI(UIGamePlayType.Present);
        RewardClaim.Instance.ShowRewardClaim(rewardType, () =>{
            GoToGameOver();
        }).SetAmount(GetRewardAmount());
        SoundManager.Instance.PlaySound(rewardClip, 1f);
    }

    double GetRewardAmount()
    {
        switch (rewardType)
        {
            case rewardType.coin:
                return money;

            case rewardType.meat:
                return 5;

            case rewardType.killall:
                return 2;

            case rewardType.paratrooper:
                return 2;
            default:
                return 2;
        }
    }

    void ClaimReward()
    {
        switch (rewardType)
        {
            case rewardType.coin:
                DataLoader.Instance.RefreshMoney(money);
                break;

            case rewardType.meat:
                DataLoader.Instance.RefreshGems(5);
                break;

            case rewardType.killall:
                DataLoader.Instance.BuyBoosters(SaveData.BoostersData.BoosterType.KillAll, 2);
                break;

            case rewardType.paratrooper:
                DataLoader.Instance.BuyBoosters(SaveData.BoostersData.BoosterType.NewSurvivor, 2);
                break;
            default:
                break;
        }
    }
}
