using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ACEPlay.Bridge;
using DG.Tweening;
using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIDailyWheel : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.DailyWheel;
    public enum SpinType
    {
        Free = 0,
        Sub = 1,
        Pizza = 2
    }

    public enum RewardType
    {
        Booster = 0,
        BigGems = 1,
        SmallGems = 2,
        MidGems = 3,
        TimeWarp = 4,
        Money = 5,
        BigMoney = 6
    }

    [Serializable]
    public class Reward
    {
        public RewardType rewardType;

        public int weight;

        public int reward;

        [NonSerialized]
        public int index;

        [NonSerialized]
        public int hitsInRow;

        public int SetIndexGetReward(int index)
        {
            this.index = index;
            return reward;
        }
    }

    [SerializeField]
    private UIWheelCell[] cells;

    [SerializeField]
    private UIWheelCell smallCell;

    [SerializeField]
    private RectTransform wheelCircle;

    [SerializeField]
    private CanvasGroup btnSpinCanvasGroup;

    [SerializeField]
    private TextMeshProUGUI spinText;

    [SerializeField]
    private Text pizzaSpinText;

    [SerializeField]
    private TextMeshProUGUI pizzaSpinTextCount;

    [SerializeField]
    private GameObject askAboutNotificationsPanel;

    [SerializeField]
    private GameObject btnBuy;

    [SerializeField]
    private GameObject btnClaim;

    [SerializeField]
    private GameObject btnCancle;

    [SerializeField]
    private List<Reward> rewardWeights;

    [SerializeField]
    private Image lightSegment;

    [SerializeField]
    private ParticleSystem wheelFx;

    private int maxHitsInRow = 2;

    private int selectedCellIndex;

    private bool spinning;

    private bool subEnabled;

    private SpinType spinType;

    public int spinPrice = 25;

    private int spinCount;

    public override void Show()
    {
        this.gameObject.SetActive(true);
        btnCancle.SetActive(true);
        animRect.localScale = Vector3.one;
        animRect.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.3f);
        UIMainMenuController.Instance.ShowHomeUI(false);
    }

    public override void Hide()
    {
        this.gameObject.SetActive(false);
        animRect.DOScale(new Vector3(0, 0, 0), 0.3f);
        UIMainMenuController.Instance.UIHome.CheckShowNoticeSpin();

    }

    private IEnumerator LightSegmentAnimation()
    {
        lightSegment.gameObject.SetActive(true);
        while (!spinning)
        {
            lightSegment.rectTransform.Rotate(new Vector3(0f, 0f, 60f));
            yield return new WaitForSeconds(0.07f);
        }
        lightSegment.gameObject.SetActive(false);
    }

    public void RefreshContent()
    {
        List<int> shuffledPositions = ShufflePositions();

        AssignReward(shuffledPositions[0], RewardType.TimeWarp,
            (pos, val) => cells[pos].SetTimeWarp(val));

        AssignReward(shuffledPositions[1], RewardType.MidGems,
            (pos, val) => cells[pos].SetPizza(val));

        AssignReward(shuffledPositions[2], RewardType.Booster,
            (pos, val) => cells[pos].SetBoosters(val, SaveData.BoostersData.BoosterType.NewSurvivor));

        AssignReward(shuffledPositions[3], RewardType.Booster,
            (pos, val) => cells[pos].SetBoosters(val, SaveData.BoostersData.BoosterType.KillAll),
            useLast: true);

        AssignReward(shuffledPositions[4], RewardType.SmallGems,
            (pos, val) => cells[pos].SetPizza(val));

        AssignReward(shuffledPositions[5], RewardType.BigGems,
            (pos, val) => cells[pos].SetPizza(val));
    }

    private List<int> ShufflePositions()
    {
        List<int> positions = new List<int> { 0, 1, 2, 3, 4, 5 };

        // shuffle
        for (int i = positions.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int temp = positions[i];
            positions[i] = positions[j];
            positions[j] = temp;
        }
        return positions;
    }

    private void AssignReward(int position, RewardType type, Action<int, int> setter, bool useLast = false)
    {
        Reward reward = useLast
            ? rewardWeights.Last(item => item.rewardType == type)
            : rewardWeights.First(item => item.rewardType == type);

        int value = reward.SetIndexGetReward(position);
        setter(position, value);
    }

    public Reward ChooseReward()
    {
        List<Reward> list = new List<Reward>();
        for (int i = 0; i < rewardWeights.Count; i++)
        {
            if (rewardWeights[i].hitsInRow < maxHitsInRow)
            {
                list.Add(rewardWeights[i]);
                continue;
            }
            Reward reward = rewardWeights[i];
            reward.hitsInRow = 0;
            rewardWeights[i] = reward;
        }
        int max = list.Sum((Reward c) => c.weight);
        int num = UnityEngine.Random.Range(0, max);
        int num2 = 0;
        for (int j = 0; j < list.Count; j++)
        {
            for (int k = num2; k < list[j].weight + num2; k++)
            {
                if (k < num)
                {
                    continue;
                }
                Reward reward = list[j];
                reward.hitsInRow++;
                for (int l = 0; l < rewardWeights.Count; l++)
                {
                    if (rewardWeights[l].rewardType == list[j].rewardType)
                    {
                        rewardWeights[l] = reward;
                    }
                }
                return list[j];
            }
            num2 += list[j].weight;
        }
        Debug.LogWarning("Something Wrong With Present Weights");
        return rewardWeights.First();
    }

    private void OnEnable()
    {
        wheelFx.Stop();
        spinCount = 0;
        spinning = false;
        spinType = GetSpinType();
        UpdateSpinButton();
        btnSpinCanvasGroup.alpha = 1f;
        if (DataLoader.playerData.gems >= spinPrice)
        {
            pizzaSpinTextCount.color = Color.white;
        }
        else
        {
            pizzaSpinTextCount.color = Color.red;
        }
        btnBuy.SetActive(true);
        btnClaim.SetActive(false);
        RefreshContent();
    }

    public void ShowNotificationAskPanel()
    {
        if (spinCount > 0)
        {
            SaveReward();
            if (smallCell.type == WheelCellType.TimeWarp)
            {
                base.gameObject.SetActive(false);
            }
            else
            {
                Hide();
                UIMainMenuController.Instance.ShowHomeUI(true);
                DataLoader.gui?.popUpsPanel.gameObject.SetActive(false);
            }
        }
        else
        {
            Hide();
            UIMainMenuController.Instance.ShowHomeUI(true);
            DataLoader.gui?.popUpsPanel.gameObject.SetActive(false);
        }
    }

    private void SaveReward()
    {
        smallCell.SaveReward(() =>
        {
            Hide();
            UIMainMenuController.Instance.ShowHomeUI(true);
        });
    }

    public void Cancle()
    {
        UIMainMenuController.Instance.ShowHomeUI(true);
        Hide();
    }

    public void ShowRewardClaim()
    {
        SaveReward();
        Hide();
        UIMainMenuController.Instance.ShowUI(UIHomeType.TopBar);
    }

    public void Spin()
    {
        if (spinning)
        {
            return;
        }
        if ((spinType == SpinType.Pizza || spinType == SpinType.Sub) && !DataLoader.Instance.RefreshGems(-spinPrice, true))
        {
            Notice.instance.ActiveNotice(NoticeType.NotEnoughMeat);
            return;
        }
        if (spinType == SpinType.Sub)
        {
            spinType = SpinType.Pizza;
        }
        selectedCellIndex = ChooseReward().index;
        switch (cells[selectedCellIndex].type)
        {
            case WheelCellType.Booster:
                smallCell.SetBoosters(cells[selectedCellIndex].rewardAmount, cells[selectedCellIndex].boosterType);
                break;
            case WheelCellType.Coin:
                smallCell.SetMoney(cells[selectedCellIndex].rewardAmount);
                break;
            case WheelCellType.Pizza:
                smallCell.SetPizza(cells[selectedCellIndex].rewardAmount);
                break;
            case WheelCellType.TimeWarp:
                smallCell.SetTimeWarp(cells[selectedCellIndex].rewardAmount);
                break;
        }
        if (spinType == SpinType.Free)
        {
            PlayerPrefs.SetString(StaticConstants.DailyRewardKey, MyTime.instance.GetCurrentTime().Date.Ticks.ToString());//TimeManager.CurrentDateTime.Date.Ticks.ToString());
            DataLoader.Instance.SetTotalDays(DataLoader.playerData.totalDaysInRow + 1);
        }
        else if (spinType == SpinType.Sub)
        {
            PlayerPrefs.SetString(StaticConstants.SubscriptionRewardkey, TimeManager.CurrentDateTime.Date.Ticks.ToString());
        }
        StartCoroutine(Spinning(selectedCellIndex));
    }

    private IEnumerator Spinning(int targetCell)
    {
        btnBuy.SetActive(false);
        btnCancle.SetActive(false);
        if (!spinning)
        {
            wheelFx.Play();
            spinCount++;

            int segmentAngle = 360 / cells.Length;
            int targetRotation = UnityEngine.Random.Range(4, 6) * 360 + segmentAngle * targetCell + 30;

            float currentRotation = wheelCircle.eulerAngles.z;
            float prevAngle = currentRotation;
            int nextClickAngle = segmentAngle;
            spinning = true;

            while (currentRotation < targetRotation)
            {
                float delta = Mathf.Clamp(targetRotation - currentRotation, 5f, 360f) * Time.unscaledDeltaTime * 2f;
                currentRotation += delta;
                wheelCircle.eulerAngles = new Vector3(0, 0, currentRotation);

                if (currentRotation >= nextClickAngle)
                {
                    SoundManager.Instance.PlayClickSound();
                    nextClickAngle += segmentAngle;
                }

                yield return null;
            }

            wheelCircle.eulerAngles = new Vector3(0, 0, targetRotation);

            yield return new WaitForSeconds(1f);
            ShowRewardClaim();
            spinning = false;
            btnClaim.SetActive(true);
            wheelFx.Stop();
        }
    }


    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void GetSub()
    {
        DataLoader.gui.popUpsPanel.gameObject.SetActive(true);
        base.gameObject.SetActive(false);
        DataLoader.gui.popUpsPanel.subscription.gameObject.SetActive(true);
    }

    public void ClosePopup()
    {
        if (!spinning)
        {
            ShowNotificationAskPanel();
        }
    }

    public void UpdateSpinButton()
    {
        if (spinType == SpinType.Pizza || spinType == SpinType.Sub)
        {
            pizzaSpinText.gameObject.SetActive(true);
            spinText.gameObject.SetActive(false);
        }
        else
        {
            pizzaSpinText.gameObject.SetActive(false);
            spinText.gameObject.SetActive(true);
        }
    }

    private SpinType GetSpinType()
    {
        if (PlayerPrefs.HasKey(StaticConstants.DailyRewardKey))
        {
            DateTime value = new DateTime(Convert.ToInt64(PlayerPrefs.GetString(StaticConstants.DailyRewardKey)), DateTimeKind.Utc);
            if (MyTime.instance.CheckNewDay(value))
            {
                return SpinType.Free;
            }
            else
            {
                return SpinType.Pizza;
            }
        }
        return SpinType.Free;
    }
}
