using ACEPlay.Bridge;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static AchievementContent;

namespace Hung
{
    public class UIAchievements : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.Achievement;

        [Header("Achivement")]
        [SerializeField] AchievementContent prefabAchievement;
        [SerializeField] RectTransform parentTransform;
        [SerializeField] private float spacing = 20f;
        private List<AchievementContent> achievementContents = new();

        public override void Init()
        {
            base.Init();
            DOVirtual.DelayedCall(0.1f, () =>
            {
                CreateCell();
            });
        }

        public void OnClickButtonClose()
        {
            this.Hide();
            UIMainMenuController.Instance.UIHome.CheckShowNoticeAchievement();
        }

        void CreateCell()
        {
            int count = DataLoader.Instance.achievements.Count;

            achievementContents = LayoutUtility.CreateVerticalLayout(
                parentTransform,
                prefabAchievement,
                count,
                spacing,
                default,
                (content, index) =>
                {
                    content.SetContent(index);
                }
            );

            foreach (var item in achievementContents)
            {
                item.SetClaimAction(() => SortAchievements(true));
            }
        }

        public override void Show()
        {
            base.Show();
            UpdateAllContent();
            SortAchievements(false);
        }

        public void UpdateAllContent()
        {
            foreach (var item in achievementContents)
            {
                item.UpdateContent();
            }
        }

        public void SortAchievements(bool isTween)
        {
            List<AchievementContent> ready = new();
            List<AchievementContent> notReady = new();
            List<AchievementContent> claimed = new();

            foreach (var a in achievementContents)
            {
                switch (a.claimType)
                {
                    case ClaimType.READY: ready.Add(a); break;
                    case ClaimType.NOTREADY: notReady.Add(a); break;
                    case ClaimType.CLAIMED: claimed.Add(a); break;
                }
            }

            List<AchievementContent> sorted = new();
            sorted.AddRange(ready);
            sorted.AddRange(notReady);
            sorted.AddRange(claimed);

            float currentY = 0f;

            for (int i = 0; i < sorted.Count; i++)
            {
                RectTransform rect = sorted[i].GetComponent<RectTransform>();

                rect.DOAnchorPos(new Vector2(0, -currentY), isTween ? 0.7f : 0);

                currentY += rect.sizeDelta.y + spacing;
            }

            parentTransform.sizeDelta = new Vector2(parentTransform.sizeDelta.x, currentY);

            achievementContents = sorted;
        }

    }
}
