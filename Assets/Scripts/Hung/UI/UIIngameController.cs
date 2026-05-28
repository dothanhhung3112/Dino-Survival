using System;
using UnityEngine;

namespace Hung
{
    public class UIIngameController : UIController<UIIngameController, UIGamePlayType>
    {
        [HideInInspector]
        public UIIngameNormal UIIngameNormal;

        [HideInInspector]
        public UIIngameCar UIIngameCar;

        [HideInInspector]
        public UIIngamePvP UIIngamePvP;

        [HideInInspector] 
        public UIBuyBooster UIBuyBooster;

        [HideInInspector] 
        public GameOverManager UIGameOver;

        public GameObject JoystickUI;

        [SerializeField]
        private Tutorial tutorial;

        [SerializeField]
        private GameObject BoosterTut;

        [SerializeField]
        private GameObject[] boosterAnim;

        protected override void Awake()
        {
            base.Awake();
            UIIngameNormal = GetUI(UIGamePlayType.IngameNormal).As<UIIngameNormal>();
            UIIngameCar = GetUI(UIGamePlayType.IngameCar).As<UIIngameCar>();
            UIIngamePvP = GetUI(UIGamePlayType.IngamePvP).As<UIIngamePvP>();
            UIGameOver = GetUI(UIGamePlayType.GameOver).As<GameOverManager>();
            UIBuyBooster = GetUI(UIGamePlayType.BuyBooster).As<UIBuyBooster>();
        }

        private void Start()
        {
            tutorial.gameObject.SetActive(GameManager.instance.isTutorialNow);
        }

        public void GameOver(float timeDelay)
        {
            SoundManager.Instance.PlayStepsSound(false);
            JoystickUI.SetActive(false);
            if (GameManager.instance.isTutorialNow)
            {
                UIGameOver.SetGameOverMenu(200.0, 1, 5, 1L, GameManager.instance.inGameTime);
                UIGameOver.Show();
            }
            else
            {
                UIGameOver.presentController.TryToShowPresent((int)DataLoader.Instance.inGameMoneyCounter, timeDelay);
            }
        }

        public void MainMenu()
        {
            UIMainMenuController.Instance?.ShowUI(UIHomeType.TopBar);
            UIMainMenuController.Instance?.ShowUI(UIHomeType.Navigation);

            if (!GameManager.instance.isTutorialNow)
            {
                UIMainMenuController.Instance?.ShowUI(UIHomeType.Home);
            }
            else
            {
                UIMainMenuController.Instance.DisplayTutUpgrade(true);
            }

            GameManager.instance.Reset();
            DataLoader.dataUpdateManager.UpdateAfterConnect();
            SoundManager.Instance.soundVolume = 1f;
        }

        public void DisplayTutBooster(bool enable)
        {
            if(enable)
            {
                BoosterTut.SetActive(true);
                foreach (var item in boosterAnim)
                {
                    item.SetActive(true);
                }
            }
            else
            {
                BoosterTut.SetActive(false);
                foreach (var item in boosterAnim)
                {
                    item.SetActive(false);
                }
                WavesManager.instance.StartGame();
                GameManager.instance.isTutorialNow = false;
                PlayerPrefs.SetInt(StaticConstants.AbilityTutorialCompleted, 1);
            }
        }

        public void OpenIngameShop(SaveData.BoostersData.BoosterType boosterType,Action refreshUI)
        {
            UIBuyBooster.UpdateContent(boosterType, refreshUI);
        }
    }
}
