using ACEPlay.Bridge;
using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Hung
{
    public class UIMainMenuController : UIController<UIMainMenuController, UIHomeType>
    {
        public MultiplyImages multiplyImages;
        [HideInInspector] public UIShop UIShop;
        [HideInInspector] public UITopBar topBar;
        [HideInInspector] public UIHome UIHome;

        [Header("Tutorial Upgrade")]
        [SerializeField]
        private GameObject tutUpgrade;

        [SerializeField]
        private TextMeshProUGUI tutUpgradeText;

        [SerializeField]
        private RectTransform fingerPoint;

        public bool haveAchievementDone;

        public bool haveBossDone;

        protected override void Awake()
        {
            base.Awake();
            UIShop = GetUI(UIHomeType.Shop).As<UIShop>();
            topBar = GetUI(UIHomeType.TopBar).As<UITopBar>();
            UIHome = GetUI(UIHomeType.Home).As<UIHome>();
        }

        private void Start()
        {
            ShowHomeUI(!GameManager.instance.isTutorialNow);
            BridgeController.instance.ShowBanner();
            DataLoader.dataUpdateManager.StartUpdate();
            SoundManager.Instance.GetSavedInfo();
        }

        public void ShowHomeUI(bool enable)
        {
            if(enable)
            {
                ShowUI(UIHomeType.TopBar);
                ShowUI(UIHomeType.Home);
                ShowUI(UIHomeType.Navigation);
            }
            else
            {
                HideUI(UIHomeType.TopBar);
                HideUI(UIHomeType.Home);
                HideUI(UIHomeType.Navigation);
            }
        }

        public void CheckNewHero()
        {
            List<SaveData.HeroData> newOpenedHeroes = DataLoader.Instance.GetNewOpenedHeroes();
            if(newOpenedHeroes.Count > 0 && !GameManager.instance.isTutorialNow)
            Notice.instance.ActiveNotice("New Hero Unlocked!");
        }

        public void UpdateCoinPerSecond()
        {
            double heroPower = 0f;
            for (int i = 0; i < DataLoader.playerData.heroData.Count; i++)
            {
                heroPower += DataLoader.Instance.GetHeroPower(DataLoader.playerData.heroData[i].heroType);
            }

            //double coin = Math.Floor(((double)heroPower * (double)StaticConstants.IdleGoldConst * (double)(1f + PassiveAbilitiesManager.bonusHelper.GoldBonus)) *
            //                          (1f + PassiveAbilitiesManager.bonusHelper.DamageBonus) * (1f + PassiveAbilitiesManager.bonusHelper.AttackSpeedBonus) *
            //                          (1f + PassiveAbilitiesManager.bonusHelper.GetCriticalHitChance())) *
            //                          (1f + PassiveAbilitiesManager.bonusHelper.DamageBonus) * (1f + PassiveAbilitiesManager.bonusHelper.AttackSpeedBonus) *
            //                          (1f + PassiveAbilitiesManager.bonusHelper.GetCriticalHitChance());
            DataLoader.Instance.RefreshMoney(DataLoader.Instance.GetTimeWarpGoldCount(1), true);
        }

        public void DisplayTutUpgrade(bool enable)
        {
            if (enable)
            {
                DOVirtual.DelayedCall(0.5f, delegate
                {
                    GetUI(UIHomeType.Navigation).As<NavigationBar>().OnClickButtonNavigate(1);
                    tutUpgrade.SetActive(true);
                    tutUpgradeText.DOText("", 2f).From(true).SetUpdate(true).SetEase(Ease.Linear);
                    fingerPoint.DOAnchorPosY(-56, 1).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
                });
            }
            else
            {
                tutUpgrade.SetActive(false);
                GameManager.instance.SetTutorialsComplete();
            }
        }
    }
}
