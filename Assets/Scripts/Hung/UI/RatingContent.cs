using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RatingContent : UIScrollCell
{
    [SerializeField] TextMeshProUGUI bonusText;
    [SerializeField] TextMeshProUGUI percentageText;
    [SerializeField] TextMeshProUGUI ratingCountText;

    [SerializeField] Image crown;

    private StagedArenaInfo arenaInfo;

    public void UpdateContent(int index)
    {
        arenaInfo = ArenaManager.instance.GetStagedArenaInfoByIndex(index);
        bonusText.text = "Bonus" + " " + (index + 1);
        percentageText.text = "+" + arenaInfo.stages[0].gemsReward;

        int currentArenaIndex = ArenaManager.instance.GetArenaIndexByRating(DataLoader.playerData.arenaRating);

        if(index == currentArenaIndex)
        {
            crown.gameObject.SetActive(true);
        }
        else
        {
            crown.gameObject.SetActive(false);
        }

        if (index == currentArenaIndex)
        {
            ratingCountText.text = "Rating " + DataLoader.playerData.arenaRating.ToString();
        }
        else if (index == 0)
        {
            ratingCountText.text = "Rating " + "0";
        }
        else
        {
            ratingCountText.text = "Rating " + arenaInfo.stages.First().rating.ToString();
        }


    }
}
