using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hung
{
    public enum UIHomeType
    {
        Home, Shop, DailyWheel, Option, Achievement, Hero, Boss,Town,League,
        TopBar,Navigation,ShopItemInfo,OfflineReward,DiscountPack,TimeWarp
    }

    public enum UIGamePlayType
    {
        Pause,GameOver, IngameNormal, IngameCar, IngamePvP,Present,BuyBooster
    }

    public abstract class UIController<TSelf, TType> : Singleton<TSelf>
        where TSelf : UIController<TSelf, TType>
        where TType : Enum
    {
        [SerializeField]
        protected List<UIBase<TType>> allScreens = new List<UIBase<TType>>();

        protected Dictionary<TType, UIBase<TType>> uiMap = new Dictionary<TType, UIBase<TType>>();

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        public virtual void Initialize()
        {
            uiMap.Clear();

            foreach (var screen in allScreens)
            {
                if (screen == null)
                {
                    continue;
                }

                if (uiMap.ContainsKey(screen.uiType))
                {
                    continue;
                }
                screen.Init();
                uiMap.Add(screen.uiType, screen);
            }
        }

        public virtual void ShowUI(TType type)
        {
            foreach (var kvp in uiMap)
            {
                if (kvp.Key.Equals(type))
                {
                    kvp.Value.Show();
                }
            }
        }

        public void HideUI(TType type)
        {
            foreach (var kvp in uiMap)
            {
                if (kvp.Key.Equals(type))
                    kvp.Value.Hide();
            }
        }

        public void HideAll()
        {
            foreach (var screen in uiMap.Values)
            {
                screen.Hide();
            }
        }

        public UIBase<TType> GetUI(TType type)
        {
            if (uiMap.TryGetValue(type, out var ui))
                return ui;

            return null;
        }
    }
}

