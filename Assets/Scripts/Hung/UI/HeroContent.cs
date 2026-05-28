using System;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SaveData;

namespace Hung
{
    public class HeroContent : UIScrollCell
    {
        [SerializeField] Image heroImage;
        [SerializeField] TextMeshProUGUI levelText;
        [SerializeField] GameObject lockObj;
        [SerializeField] Image bg;
        [SerializeField] Sprite selectedSprite;
        [SerializeField] Sprite unSelectedSprite;
        [SerializeField] SaveData.HeroData heroData;
        [SerializeField] HeroData.HeroType type;
        Action<int> ShowHeroInfo;

        public override void SetContent(int index)
        {
            base.SetContent(index);
            heroData = DataLoader.playerData?.heroData?.FirstOrDefault(
                hd => hd.heroType == DataLoader.Instance.survivors[index].heroType);
            type = heroData.heroType;
            DeSelected();
            UpdateContent();
        }

        public void UpdateContent()
        {
            heroImage.sprite = DataLoader.Instance.survivors[cellIndex].icon ?? null;
            heroImage.color = heroData.isOpened && !DataLoader.Instance.survivors[cellIndex].IsCommingSoon ? Color.white : Color.black;

            levelText.text = UIHero.IsHeroEquipped(type) ? "Equipped" : "Lv " + heroData.currentLevel.ToString();
            lockObj.SetActive(!heroData.isOpened || DataLoader.Instance.survivors[cellIndex].IsCommingSoon);
        }

        public HeroContent SetAction(Action<int> action)
        {
            this.ShowHeroInfo = action;
            return this;
        }

        public void OnSelected()
        {
            ShowHeroInfo?.Invoke(cellIndex);
            bg.sprite = selectedSprite;
        }

        public void DeSelected()
        {
            bg.sprite = unSelectedSprite;
        }
    }
}
