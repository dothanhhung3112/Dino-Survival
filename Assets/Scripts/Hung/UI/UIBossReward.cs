using ACEPlay.Bridge;
using DG.Tweening;
using Hung;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UIBossReward : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.Boss;

    [Header("BossReward")]
    [SerializeField] UICellKillAllBosses killAllBossesPrefab;
    [SerializeField] UIBossCell bossRewardPrefab;
    [SerializeField] RectTransform parentTransform;
    [SerializeField] private float spacing = 0f;
    private List<UICellKillAllBosses> killAllBossesContents = new();
    private List<UIBossCell> BossRewardContent = new();

    public override void Init()
    {
        base.Init();
        DOVirtual.DelayedCall(0.1f, () =>
        {
            CreateCells();
        });
    }

    public void OnClickButtonClose()
    {
            this.Hide();
            UIMainMenuController.Instance.UIHome.CheckShowNoticeBoss();
    }

    public override void Show()
    {
        base.Show();
        UpdateAllContent();
    }

    void CreateCells()
    {
        WavesManager.Bosses[] bossesByWorld = WavesManager.instance.bossesByWorld;

        float currentY = 0;
        float maxWidth = parentTransform.sizeDelta.x;

        for (int i = 0; i < bossesByWorld.Length; i++)
        {
            UICellKillAllBosses killAllBossContent = Object.Instantiate(killAllBossesPrefab, parentTransform);
            killAllBossesContents.Add(killAllBossContent);
            killAllBossContent.SetContent(bossesByWorld[i], i);

            RectTransform killAllrect = killAllBossContent.GetComponent<RectTransform>();
            killAllrect.anchoredPosition = new Vector2(0, currentY);
            currentY -= killAllrect.sizeDelta.y + spacing;

            for (int j = 0; j < bossesByWorld[i].bosses.Length; j++)
            {
                UIBossCell bossReward = Object.Instantiate(bossRewardPrefab, parentTransform);
                BossRewardContent.Add(bossReward);
                bossReward.SetContent(bossesByWorld[i].bosses[j], j + i * bossesByWorld[i].bosses.Length);

                RectTransform bossRect = bossReward.GetComponent<RectTransform>();
                bossRect.anchoredPosition = new Vector2(0, currentY);
                currentY -= bossRect.sizeDelta.y + spacing;
            }
        }

        // caculate size
        float totalHeight = Mathf.Abs(currentY) - spacing;
        parentTransform.sizeDelta = new Vector2(maxWidth, totalHeight);

        killAllBossesPrefab.gameObject.SetActive(false);
        bossRewardPrefab.gameObject.SetActive(false);
    }

    public void UpdateAllContent()
    {
        foreach (var item in BossRewardContent)
        {
            item.UpdateCell();
        }
    }
}
