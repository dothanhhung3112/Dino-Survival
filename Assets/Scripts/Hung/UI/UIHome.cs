using ACEPlay.Bridge;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TA;
using UnityEngine;

namespace Hung
{
    public class UIHome : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.Home;

        [SerializeField] GameObject noticeAchievement;
        [SerializeField] GameObject noticeBoss;
        [SerializeField] GameObject noticeSpin;

        public override void Show()
        {
            animRect.anchoredPosition = new Vector2(-300,0);
            animRect.DOAnchorPosX(0f,0.5f);
            this.gameObject.SetActive(true);
            CheckShowNoticeBoss();
            CheckShowNoticeAchievement();
            StartCoroutine(CheckShowNoticeSpin());
        }

        public void OnClickButtonPlay()
        {
            UIMainMenuController.Instance.HideAll();
            UIIngameController.Instance.ShowUI(UIGamePlayType.IngameNormal);
            UIIngameController.Instance.JoystickUI.SetActive(true);
            GameManager.instance.Go();
            BridgeController.instance.LogLevelStartWithParameter("MainGame",1);
            BridgeController.instance.PlayCount++;
            if (!PlayerPrefs.HasKey(StaticConstants.AbilityTutorialCompleted))
            {
                UIIngameController.Instance.DisplayTutBooster(true);
            }
        }

        public void CheckShowNoticeBoss()
        {
            foreach(var item in DataLoader.playerData.killedBosses)
            {
                if (item.rewardedStage >= StaticConstants.bossStages.Length) continue;
                if (item.count >= StaticConstants.bossStages[item.rewardedStage])
                {
                    noticeBoss.SetActive(true);
                    return;
                }
            }
            noticeBoss.SetActive(false);
        }

        public IEnumerator CheckShowNoticeSpin()
        {
            if (!PlayerPrefs.HasKey(StaticConstants.DailyRewardKey))
            {
                noticeSpin.SetActive(true);
                yield break;
            }

            DateTime lastSpinTime = new DateTime(Convert.ToInt64(PlayerPrefs.GetString(StaticConstants.DailyRewardKey)),DateTimeKind.Utc);
            yield return new WaitUntil(() => MyTime.instance.isDoneStart);
            Debug.Log("lastSpin: " + lastSpinTime + MyTime.instance.CheckNewDay(lastSpinTime));
            noticeSpin.SetActive(MyTime.instance.CheckNewDay(lastSpinTime));
        }

        public void CheckShowNoticeAchievement()
        {
            for (int i = 0; i < DataLoader.Instance.achievements.Count; i++)
            {
                var achievement = DataLoader.Instance.achievements[i];
                int currentValue = 0;

                switch (achievement.type)
                {
                    case 1:
                        currentValue = (DataLoader.playerData.heroData[achievement.ID].isOpened ? 1 : 0);
                        break;

                    case 2:
                        foreach (var hero in DataLoader.playerData.heroData)
                            currentValue += hero.pickedUpCount;
                        break;

                    case 3:
                        currentValue = DataLoader.playerData.heroData[achievement.ID - 1].currentLevel;
                        break;

                    case 4:
                        foreach (var hero in DataLoader.playerData.heroData)
                            currentValue += hero.diedCount;
                        break;

                    case 5:
                        currentValue = DataLoader.playerData.zombieData[achievement.ID - 1].totalTimesKilled;
                        break;

                    case 6:
                        foreach (var z in DataLoader.playerData.zombieData)
                            currentValue += z.killedByCapsule;
                        break;

                    case 7:
                        currentValue = (int)DataLoader.playerData.totalDamage;
                        break;
                }

                bool alreadyClaimed = DataLoader.playerData.achievementsCompleted.Any(a =>
                    a.typeID == achievement.type && a.localID == achievement.ID);

                if (alreadyClaimed)
                    continue;

                if(currentValue >= achievement.count)
                {
                    noticeAchievement.SetActive(true);
                    return;
                }
            }
            noticeAchievement.SetActive(false);
        }

        public void OnClickButtonAchievement()
        {
            UIMainMenuController.Instance.ShowUI(UIHomeType.Achievement);
        }

        public void OnClickButtonBossReward()
        {
            UIMainMenuController.Instance.ShowUI(UIHomeType.Boss);
        }

        public void OnClickButtonDailyWheel()
        {
            UIMainMenuController.Instance.ShowUI(UIHomeType.DailyWheel);
        }

        public void OnClickButtonPack()
        {
            UIMainMenuController.Instance.ShowUI(UIHomeType.DiscountPack);
        }
    }
}