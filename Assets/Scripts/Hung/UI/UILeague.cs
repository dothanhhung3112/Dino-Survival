using ACEPlay.Bridge;
using System.Collections.Generic;
using UnityEngine;

namespace Hung
{
    public class UILeague : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.League;
        [Header("Rating Cell")]
        [SerializeField] private RatingContent[] ratingContents;

        [Header("PlayerInfo")]
        [SerializeField]
        public Color[] playersColors;

        private string[] botNames;

        private void OnEnable()
        {
            botNames = Resources.Load<TextAsset>("Names").text.Split('\n');
            PVPManager.pvpPlayers = new List<PVPPlayerInfo>();
            List<Color> list = new List<Color>();
            for (int i = 1; i < playersColors.Length; i++)
            {
                list.Add(playersColors[i]);
            }
            List<string> list2 = new List<string>();
            string[] array = botNames;
            foreach (string item in array)
            {
                list2.Add(item);
            }
            float num = 0f;
            float[] array2 = new float[playersColors.Length];
            float num2 = 0f;
            for (int k = 0; k < DataLoader.playerData.heroData.Count; k++)
            {
                num2 += DataLoader.Instance.GetHeroPowerByLevel(DataLoader.playerData.heroData[k].heroType, DataLoader.playerData.survivorMaxLevel);
            }
            for (int l = 0; l < playersColors.Length; l++)
            {
                PVPManager.pvpPlayers.Add(new PVPPlayerInfo
                {
                    survivors = new List<SurvivorHuman>(),
                    controller = new BasePVPGroupController(),
                    groupLootCount = 0f
                });
                if (l == 0)
                {
                    PVPManager.pvpPlayers[0].name = PlayerPrefs.GetString("USERNAME","Alec Paul");
                    PVPManager.pvpPlayers[0].color = playersColors[0];
                    float num3 = 0f;
                    for (int m = 0; m < DataLoader.playerData.heroData.Count; m++)
                    {
                        if (DataLoader.playerData.IsHeroOpened(DataLoader.playerData.heroData[m].heroType))
                        {
                            num3 += DataLoader.Instance.GetHeroPower(DataLoader.playerData.heroData[m].heroType);
                        }
                    }
                    array2[l] = num3;
                }
                else
                {
                    string item2 = list2[Random.Range(0, list2.Count)];
                    Color color = list[Random.Range(0, list.Count)];
                    PVPManager.pvpPlayers[l].name = item2;
                    PVPManager.pvpPlayers[l].color = color;
                    list2.Remove(item2);
                    list.Remove(color);
                    array2[l] = array2[0] * Random.Range(0.8f, 1.2f);
                    if (array2[l] > num2)
                    {
                        array2[l] = num2;
                    }
                }
                num += array2[l];
            }
        }

        public override void Show()
        {
            base.Show();
            UpdateContent();
        }

        public void UpdateContent()
        {
            int centerIndex = Mathf.Clamp(ArenaManager.instance.GetArenaIndexByRating(DataLoader.playerData.arenaRating),1,3);

            for (int i = -1; i <= 1; i++)
            {
                int targetIndex = centerIndex + i;
                int arrayIndex = i + 1;
                ratingContents[arrayIndex].UpdateContent(targetIndex);
            }
        }

        public void OnClickButtonPVPMode()
        {
            UIMainMenuController.Instance.HideAll();
            UIIngameController.Instance.ShowUI(UIGamePlayType.IngamePvP);
            UIIngameController.Instance.JoystickUI.SetActive(true);
            GameManager.instance.LoadPVPArena();
            BridgeController.instance.LogLevelStartWithParameter("Arena", 1);
            BridgeController.instance.PlayCount++;
        }

        public void OnClickButtonCarMode()
        {
            UIMainMenuController.Instance.HideAll();
            UIIngameController.Instance.ShowUI(UIGamePlayType.IngameCar);
            UIIngameController.Instance.JoystickUI.SetActive(true);
            GameManager.instance.GoArena();
            BridgeController.instance.LogLevelStartWithParameter("CarFueling", 1);
            BridgeController.instance.PlayCount++;
        }
    }
}
