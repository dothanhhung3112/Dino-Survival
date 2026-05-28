using ACEPlay.Bridge;
using DG.Tweening;
using GuiInGame;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static SaveData;

namespace Hung
{
    public class UIHero : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.Hero;

        Survivors survivor;
        HeroData heroData;
        HeroData.HeroType type;

        [Header("Hero Information")]
        [SerializeField] TextMeshProUGUI levelText;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI descriptionText;
        [SerializeField] TextMeshProUGUI powerText;
        [SerializeField] TextMeshProUGUI upgradeLevelText;
        [SerializeField] TextMeshProUGUI costUpgradeText;
        [SerializeField] TextMeshProUGUI equipText;
        [SerializeField] Image upgradeFillBar;
        [SerializeField] Image heroImage;

        [Header("Hero Selection")]
        [SerializeField] HeroContent prefabHero;
        [SerializeField] RectTransform parentTransform;

        [Header("Locked")]
        [SerializeField] TextMeshProUGUI priceText;
        [SerializeField] GameObject upgradeInfo;
        [SerializeField] RectTransform buttonEquip;
        [SerializeField] GameObject buttonUpgrade;
        [SerializeField] GameObject buttonBuy;

        List<Survivors.SurvivorLevels> levelsInfo;
        List<HeroContent> heroContents;
        int currentHeroSelected = 0;

        public override void Init()
        {
            DOVirtual.DelayedCall(0.1f, () =>
            {
                CreateCell();
            });
        }

        public void Start()
        {
            if (GameManager.instance.isTutorialNow)
            {
                buttonEquip.GetComponent<Button>().interactable = false;
            }
        }

        public override void Show()
        {
            base.Show();
            heroContents[0].OnSelected();
            Refresh();
        }

        void CreateCell()
        {
            heroContents = LayoutUtility.CreateHorizontalLayout(
                parentTransform, 
                prefabHero,
                DataLoader.Instance.survivors.Count,
                30,
                new LayoutUtility.Padding(left: 13, right: 13, top: 10, bottom: 0),
                (item, index) => item.SetAction(SetCurrentHero).SetContent(index));
        }

        void SetCurrentHero(int index)
        {
            heroContents[currentHeroSelected].DeSelected();
            currentHeroSelected = index;
            Refresh();
        }

        private void Refresh()
        {
            survivor = DataLoader.Instance.survivors[currentHeroSelected];
            levelsInfo = survivor.levels;
            heroData = DataLoader.playerData?.heroData?
                .FirstOrDefault(hd => hd.heroType == survivor.heroType);
            type = survivor.heroType;

            foreach(var item in heroContents)
            {
                item.UpdateContent();
            }

            if (heroData == null)
            {
                Debug.LogWarning($"No hero data found for {type}");
                return;
            }

            int currentLevel = heroData.currentLevel;
            bool isOpened = heroData.isOpened;
            bool isCommingSoon = survivor.IsCommingSoon;
            float bonusMultiplier = GetBonusMultiplier();

            UpdateHeroUIBase(isOpened, currentLevel);

            if (isOpened)
                UpdateUpgradeInfo(currentLevel, bonusMultiplier);
            else
                SetLockedHeroDescription();

            if(isCommingSoon) SetHeroCommingSoon();
        }

        private float GetBonusMultiplier()
        {
            var helper = PassiveAbilitiesManager.bonusHelper;
            return (1f + helper.GetCriticalHitChance()) *
                   (1f + helper.AttackSpeedBonus) *
                   (1f + helper.DamageBonus);
        }

        private void UpdateHeroUIBase(bool isOpened, int currentLevel)
        {
            levelText.text = isOpened ? currentLevel.ToString() : string.Empty;
            nameText.text = LanguageManager.instance.GetLocalizedText(survivor.name);
            descriptionText.text = isOpened
                ? "<color=#311407>" + LanguageManager.instance.GetLocalizedText(survivor.heroStory) + "</color>"
                : "<color=#B11400>REACH LEVEL " + survivor.requiredLevelToOpen + " TO OPEN THE NEW HERO</color>";

            heroImage.sprite = survivor.icon ?? null;
            heroImage.color = isOpened ? Color.white : Color.black;
        }

        private void UpdateUpgradeInfo(int currentLevel, float bonusMultiplier)
        {
            float basePower = GetLevelPower(currentLevel) * bonusMultiplier;
            bool isMaxed = IsMaxLevel(currentLevel);
            string powerTextValue;
            if (!isMaxed)
            {
                float nextPower = GetLevelPower(currentLevel + 1) * bonusMultiplier;
                float powerDiff = nextPower - basePower;
                powerTextValue = AbbreviationUtility.AbbreviateNumber(basePower, 2) + "<color=#CE3000> +" + AbbreviationUtility.AbbreviateNumber(powerDiff, 2) + "</color>";
            } 
            else
            {
                powerTextValue = AbbreviationUtility.AbbreviateNumber(basePower, 2);
            }

            upgradeInfo.SetActive(true);

            powerText.text = powerTextValue;

            float progress = isMaxed ? 1f : (currentLevel % 25f) / 25f;
            upgradeFillBar.fillAmount = progress;

            int milestone = ((int)((currentLevel + (isMaxed ? 0 : 25)) / 25)) * 25;
            upgradeLevelText.text = milestone.ToString();

            costUpgradeText.text = isMaxed ? "MAX" : AbbreviationUtility.AbbreviateNumber(levelsInfo[currentLevel].cost,1);
            UpdateButton(true,isMaxed);
        }

        private void SetLockedHeroDescription()
        {
            priceText.text = survivor.price.ToString();
            upgradeInfo.SetActive(false);
            UpdateButton(false);
        }

        private void SetHeroCommingSoon()
        {
            upgradeInfo.SetActive(false);
            buttonBuy.SetActive(false);
            buttonUpgrade.SetActive(false);
            buttonEquip.gameObject.SetActive(false);
            levelText.text = string.Empty;
            nameText.text = LanguageManager.instance.GetLocalizedText(survivor.name);
            descriptionText.text ="<color=#B11400>COMMING SOON!</color>";
            heroImage.sprite = survivor.icon ?? null;
            heroImage.color = Color.black;
        }

        private void UpdateButton(bool isOpened,bool isMaxed = false)
        {
            bool isEquipped = GameManager.instance.survivors.Any(item => item.heroType == type);

            buttonBuy.SetActive(!isOpened);
            buttonUpgrade.SetActive(isOpened && !isMaxed);
            buttonEquip.gameObject.SetActive(isOpened);
            buttonEquip.anchoredPosition = isMaxed ? new Vector2(150,buttonEquip.anchoredPosition.y) : new Vector2(0, buttonEquip.anchoredPosition.y);
            equipText.text = isEquipped ? "UnEquip" : "Equip";
        }

        bool IsMaxLevel(int currentLevel)
        {
            int maxLevel = DataLoader.playerData.survivorMaxLevel;
            return currentLevel >= maxLevel;
        }

        private float GetLevelPower(int level)
        {
            level = Mathf.Clamp(level, 1, DataLoader.playerData.survivorMaxLevel);
            var levels = DataLoader.Instance.survivors[currentHeroSelected].levels;

            if (level > levels.Count)
                level = levels.Count;

            return levels[level - 1].power * 10f;
        }

        void CheckTut()
        {
            if (GameManager.instance.isTutorialNow)
            {
                UIMainMenuController.Instance.DisplayTutUpgrade(false);
                buttonEquip.GetComponent<Button>().interactable = true;
            }
        }

        public void Upgrade(bool rewarded)
        {
            CheckTut();
            if (!heroData.isOpened || heroData.currentLevel >= DataLoader.playerData.survivorMaxLevel)
            {
                return;
            }
            if (rewarded)
            {
                UnityEvent onDone = new UnityEvent();
                onDone.AddListener(delegate
                {
                    IncreaseLevel(true);
                });
                BridgeController.instance.ShowRewarded($"Show rewarded:{AdName.RewardUpgradeHero}", onDone);
            }
            else if (DataLoader.Instance.RefreshMoney(-survivor.levels[heroData.currentLevel].cost))
            {
                IncreaseLevel(false);
            }
            else
            {
                Notice.instance.ActiveTextAnim("NotEnoughMoney", Vector2.zero);
            }
        }

        public void IncreaseLevel(bool rewarded)
        {
            if (heroData.currentLevel >= DataLoader.playerData.survivorMaxLevel)
                return;

            SoundManager.Instance.PlaySound(SoundManager.Instance.upgradeSound);
            heroData.currentLevel++;

            var list = DataLoader.playerData.heroData;
            int index = list.FindIndex(h => h.heroType == survivor.heroType);
            if (index >= 0) list[index] = heroData;

            Refresh();
            heroContents[currentHeroSelected].UpdateContent();
            DataLoader.Instance.UpdateIdleHero(heroData.heroType);
            DataLoader.Instance.SavePlayerData();
        }

        public void EquipHero()
        {
            int heroIndex = (int)type;
            var selectedSur = GameManager.instance.survivors;
            bool check = selectedSur.Any(item => item.heroType == type);

            if (check)
            {
                if (GameManager.instance.survivors.Count < 2)
                {
                    Notice.instance.ActiveNotice("You need at least 1 hero on the team");
                    return;
                }
                if (GameManager.instance != null)
                {
                    var spawned = GameManager.instance.survivors.FirstOrDefault(s => s.heroType == type);
                    if (spawned != null)
                    {
                        GameManager.instance.survivors.Remove(spawned);
                        Destroy(spawned.gameObject);
                    }
                }
            }
            else
            {
                if (GameManager.instance.survivors.Count < 4)
                {
                    if (GameManager.instance != null)
                    {
                        bool alreadySpawned = GameManager.instance.survivors.Any(s => (int)s.heroType == heroIndex);
                        if (!alreadySpawned)
                        {
                            Vector3 spawnPos = GameManager.instance.Position;

                            float num = UnityEngine.Random.Range(-0.5f, 0.5f);
                            float num2 = UnityEngine.Random.Range(-0.5f, 0.5f);

                            var prefab = DataLoader.Instance.GetSurvivorPrefab((SaveData.HeroData.HeroType)heroIndex);
                            if (prefab != null)
                            {
                                var survivor = Instantiate(prefab, new Vector3(spawnPos.x + num, spawnPos.y, spawnPos.z + num2), Quaternion.identity, TransformParentManager.Instance.heroes);
                            }
                        }
                    }
                }
                else
                {
                    Notice.instance.ActiveNotice("You can only equip 4 heros");
                }
            }
            DOVirtual.DelayedCall(0.1f, delegate
            {
                equipText.text = IsHeroEquipped(type,true) ? "UnEquip" : "Equip";
                heroContents[currentHeroSelected].UpdateContent();
            });
        }

        public void UnLockHero()
        {
            if (DataLoader.Instance.RefreshGems(-survivor.price))
            {
                DataLoader.Instance.OpenHero(type);
                UpdateButton(true);
                Refresh();
            }
        }

        public static bool IsHeroEquipped(HeroData.HeroType type,bool isForceSave = false)
        {
            List<int> selected = new List<int>();
            foreach (var item in GameManager.instance.survivors)
            {
                selected.Add((int)item.heroType);
            }
            if (selected.Count < 4)
            {
                selected.Add(-1);
            }
            SaveData.HeroData.HeroType[] heroTypes = selected
                .Select(i => (SaveData.HeroData.HeroType)i)
                .ToArray();

            if (isForceSave)
            {
                DataLoader.Instance.SaveSelectedSurvivor(heroTypes);
            }
            return selected.Contains((int)type);
        }
    }
}
