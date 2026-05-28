using System;
using System.Collections;
using System.Collections.Generic;
using IAP;
using UnityEngine;
using UnityEngine.UI;

public class UISubscription : MonoBehaviour
{
	[SerializeField]
	private GameObject priceLoader;

	[SerializeField]
	private Text textPrice;

	[SerializeField]
	private GameObject mainPopup;

	[SerializeField]
	private GameObject claimPopup;

	[SerializeField]
	private Button btn_claim;

	[SerializeField]
	private Button btn_available;

	[SerializeField]
	private Text timerText;

	[SerializeField]
	private Button btn_buy;

	[SerializeField]
	private GameObject redCircle;

	[SerializeField]
	private Text lbl_subRules;

	private Coroutine getPriceCor;


	private void OnEnable()
	{
		StartCoroutine(UIController.instance.Scale(base.transform));
		UpdateContent();
		if (LanguageManager.instance.currentLanguage.language == SystemLanguage.ChineseSimplified || LanguageManager.instance.currentLanguage.language == SystemLanguage.ChineseTraditional)
		{
			lbl_subRules.resizeTextForBestFit = false;
			lbl_subRules.fontSize = 38;
		}
		else if (LanguageManager.instance.currentLanguage.language == SystemLanguage.Japanese)
		{
			lbl_subRules.resizeTextForBestFit = false;
			lbl_subRules.fontSize = 33;
		}
		else
		{
			lbl_subRules.resizeTextForBestFit = true;
		}
		lbl_subRules.text = LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.AndroidSubscriptionDescription);
		lbl_subRules.font = LanguageManager.instance.currentLanguage.font;
	}

	public void UpdateRedCircle()
	{
	}

	public void UpdateContent()
	{
		UpdateRedCircle();
	}


	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void OpenTerms()
	{
		Application.OpenURL("https://sites.google.com/view/dotjoyterms/home");
	}

	public void OpenPrivacy()
	{
		Application.OpenURL("https://sites.google.com/view/dotjoy/home");
	}
}
