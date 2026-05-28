using System;
using UnityEngine;
using UnityEngine.UI;

public class UIDailyPanel : UIBaseScrollPanel<UIDailyCell>
{
	public enum StreakType
	{
		GetToday = 0,
		OnStreak = 1,
		StreakEnded = 2,
		Unknown = 3
	}

	[SerializeField]
	[Space]
	private GameObject redCircle;

	[SerializeField]
	private GameObject askAboutNotificationsPanel;

	[SerializeField]
	private GameObject dailyCloseBg;

	[SerializeField]
	private Button buttonYes;

	[SerializeField]
	private Text dailyHeaderText;

	[SerializeField]
	private Image menuDailyPresent;

	public Animator dailyAnim;

	private DateTime currentDate;

	private StreakType type;

	public override void CreateCells()
	{
		base.CreateCells();
		ActivateDailyReward();
	}

	public void OnEnable()
	{
		ActivateDailyReward();
		dailyCloseBg.SetActive(false);
		askAboutNotificationsPanel.SetActive(false);
		StartCoroutine(UIController.instance.Scale(base.transform));
	}

	private void Start()
	{
	}

	public void ShowNotificationAskPanel()
	{
		DataLoader.gui.popUpsPanel.gameObject.SetActive(false);
	}

	public void ActivateDailyReward(bool debug = true)
	{
		UpdateAllContent();
		if (TimeManager.gotDateTime)
		{
			currentDate = TimeManager.CurrentDateTime;
			type = CanGetReward(debug);
			ActivateCurrentDay();
		}
		else
		{
			type = StreakType.Unknown;
			DisableRed(false);
		}
	}

	public StreakType CanGetReward(bool debug = true)
	{
		if (PlayerPrefs.HasKey(StaticConstants.DailyRewardKey))
		{
			DateTime value = new DateTime(Convert.ToInt64(PlayerPrefs.GetString(StaticConstants.DailyRewardKey)), DateTimeKind.Utc);
			int num = (int)currentDate.Subtract(value).TotalDays;
			if (num == DataLoader.playerData.totalDaysInRow)
			{
				if (debug)
				{
					Debug.Log("Can't claim reward today. Total days: " + (DataLoader.playerData.totalDaysInRow + 1));
				}
				DisableRed(false);
				return StreakType.OnStreak;
			}
			if (num == DataLoader.playerData.totalDaysInRow + 1)
			{
				if (debug)
				{
					Debug.Log("You can claim reward. Total days: " + (DataLoader.playerData.totalDaysInRow + 1));
				}
				DisableRed(true);
				return StreakType.GetToday;
			}
			if (debug)
			{
				Debug.Log("Streak ended. You can claim reward. Total days: " + (DataLoader.playerData.totalDaysInRow + 1));
			}
			DataLoader.Instance.SetTotalDays(-1);
			DisableRed(true);
			return StreakType.StreakEnded;
		}
		DisableRed(true);
		return StreakType.StreakEnded;
	}

	public void DisableRed(bool b)
	{
		redCircle.SetActive(b);
	}

	private void ActivateCurrentDay()
	{
	}

	public void ClaimReward()
	{
		if (type == StreakType.GetToday || type == StreakType.StreakEnded)
		{
			DataLoader.Instance.SetTotalDays(DataLoader.playerData.totalDaysInRow + 1);
			if (type == StreakType.StreakEnded)
			{
				PlayerPrefs.SetString(StaticConstants.DailyRewardKey, currentDate.Date.Ticks.ToString());
			}
			dataArray[(DataLoader.Instance.currentDayInRow < 7) ? DataLoader.Instance.currentDayInRow : (DataLoader.Instance.currentDayInRow - 7)].ActivateReward();
			type = StreakType.OnStreak;
			ActivateDailyReward();
			Debug.Log("Got Daily reward");
		}
	}

	public override int GetCellCount()
	{
		return 7;
	}

	public override void UpdateAllContent()
	{
		if (type == StreakType.OnStreak)
		{
			for (int i = 0; i < dataArray.Length; i++)
			{
				dataArray[i].SetContent((DataLoader.playerData.totalDaysInRow + 1 <= 7) ? i : (i + 7));
			}
		}
		else
		{
			for (int j = 0; j < dataArray.Length; j++)
			{
				dataArray[j].SetContent((DataLoader.playerData.totalDaysInRow + 1 < 7) ? j : (j + 7));
			}
		}
		ActivateCurrentDay();
	}
}
