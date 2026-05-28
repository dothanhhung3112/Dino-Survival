using ACEPlay.Bridge;
using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class UIOptions : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.Option;

    [Header("Sound")]
    [SerializeField]
    private GameObject musicON;

    [SerializeField]
    private GameObject musicOFF;

    [SerializeField]
    private GameObject soundON;

    [SerializeField]
    private GameObject soundOFF;

	[Header("User Info")]

    [SerializeField]
    private TextMeshProUGUI levelText;

    [SerializeField]
    private Image levelFillBar;

	[SerializeField]
	private TMP_InputField inputNameText;

    public Text languageText;

	public RectTransform rect;

	public GameObject leaderboardObj;

	public GameObject restorePurchasesObj;

	public GameObject SignInObj;

	public GameObject SignOutObj;

	private void OnEnable()
	{
		//UpdateLanguageText();
		//RefreshGooglePlayUI();
		//StartCoroutine(UIController.instance.Scale(base.transform));

		inputNameText.onEndEdit.AddListener(SetUserName);
    }

    private void OnDisable()
    {
        inputNameText.onEndEdit.RemoveListener(SetUserName);
    }

    public override void Show()
	{
		base.Show();
		BridgeController.instance.ShowMRECs();
		UpdateUserInfo();
        SetMusic(PlayerPrefs.GetInt(StaticConstants.MusicMuted) == 1);
        SetSound(PlayerPrefs.GetInt(StaticConstants.SoundMuted) == 1);
    }

    public override void Hide()
    {
        base.Hide();
		BridgeController.instance.HideMRECs();
    }

    public void UpdateLanguageText()
	{
		SetLanguageText();
	}

	public void ShowLeaderboard()
	{
		LeaderboardManager.instance.ShowLeaderboard();
	}

	public void OnClickButtonMusic()
	{
		SoundManager.Instance.MuteMusic();
		SetMusic(SoundManager.Instance.musicIsMuted);
	}

    public void OnClickButtonSound()
    {
        SoundManager.Instance.MuteSound();
        SetSound(SoundManager.Instance.soundIsMuted);
    }

	public void SetUserName(string text)
	{
		PlayerPrefs.SetString("USERNAME", text);
		UIMainMenuController.Instance.topBar.UpdatePlayerInfo();
	}

	public void OnClickButtonClose()
	{
         this.Hide();
    }

	public void SubscribeYoutube()
	{
		BridgeController.instance.SubcribeYoutube(null);
	}

    public void SubscribeFacebook()
    {
        BridgeController.instance.ShowFacebook(null);
    }

    void SetMusic(bool state)
    {
        musicON.SetActive(!state);
        musicOFF.SetActive(state);
    }

    void SetSound(bool state)
    {
        soundON.SetActive(!state);
        soundOFF.SetActive(state);
    }

	void UpdateUserInfo()
	{
        int currentPlayerLevel = DataLoader.Instance.GetCurrentPlayerLevel();
        inputNameText.text = PlayerPrefs.GetString("USERNAME", "EnterName");
        levelText.text ="Lv" + DataLoader.Instance.GetCurrentPlayerLevel().ToString();
        levelFillBar.fillAmount = (float)((DataLoader.playerData.experience - DataLoader.Instance.levelExperience[currentPlayerLevel - 1]) /
                    (DataLoader.Instance.levelExperience[currentPlayerLevel] - DataLoader.Instance.levelExperience[currentPlayerLevel - 1]));
    }

    public void SignIn()
	{
		LeaderboardManager.instance.AuthenticateUser();
	}

	public void SignOut()
	{
		LeaderboardManager.instance.SignOut();
		RefreshGooglePlayUI();
	}

	public void RefreshGooglePlayUI()
	{
		//rect.sizeDelta = new Vector2(rect.sizeDelta.x, 1340f);
		//restorePurchasesObj.SetActive(false);
		//SignOutObj.SetActive(LeaderboardManager.loginSuccessful);
		//SignInObj.SetActive(!LeaderboardManager.loginSuccessful);
	}

	public void SetLanguageText()
	{
		Language currentLanguage = LanguageManager.instance.currentLanguage;
		languageText.text = currentLanguage.languageName;
		languageText.font = currentLanguage.font;
	}
}
