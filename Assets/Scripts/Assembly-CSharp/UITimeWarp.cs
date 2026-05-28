using Hung;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITimeWarp : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.TimeWarp;

    [SerializeField]
	private Text lbl_coinsAmount;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private float speed;

	[SerializeField]
	private Text popupName;

	private double m_money;

	private bool m_hideAllPopups;

	public void Open(int seconds, bool hideAllPopups = false)
	{
		if (popupName != null)
		{
			popupName.text = LanguageManager.instance.GetLocalizedText((seconds != 3600) ? LanguageKeysEnum.six_hours_time_warp : LanguageKeysEnum.one_hour_time_warp);
			popupName.font = LanguageManager.instance.currentLanguage.font;
		}

		if (descriptionText != null)
		{
            descriptionText.text = (seconds != 3600) ? "+ 6 hours Time Warp" : "+ 1 hours Time Warp";
        }
		base.gameObject.SetActive(true);
		m_money = DataLoader.Instance.GetTimeWarpGoldCount(seconds);
		m_hideAllPopups = hideAllPopups;
		lbl_coinsAmount.text = AbbreviationUtility.AbbreviateNumber(m_money);
		StartCoroutine(AnimateText());
	}

	public void Claim()
	{
		Hide();
	}

	public void OnDisable()
	{
		DataLoader.Instance.RefreshMoney(m_money, true);
	}

	protected IEnumerator AnimateText()
	{
		lbl_coinsAmount.text = "0";
		float speed = 30f;
		double delta = m_money;
		for (int i = 1; (float)i <= speed; i++)
		{
			yield return new WaitForSecondsRealtime(0.05f);
			lbl_coinsAmount.text = AbbreviationUtility.AbbreviateNumber(delta / (double)speed * (double)i);
		}
		lbl_coinsAmount.text = AbbreviationUtility.AbbreviateNumber(delta);
	}
}
