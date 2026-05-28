using ACEPlay.Bridge;
using Hung;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class UIPause : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.Pause;
    [SerializeField]
    private GameObject musicON;

    [SerializeField]
    private GameObject musicOFF;

    [SerializeField]
    private GameObject soundON;

    [SerializeField]
    private GameObject soundOFF;

    public void GameOver()
    {
        Hide();
        GameManager.instance.GameOver(0f);
        BridgeController.instance.HideMRECs();
    }

    public override void Show()
    {
        base.Show();
        BridgeController.instance.ShowMRECs();
        Time.timeScale = 0f;
        SetMusic(SoundManager.Instance.musicIsMuted);
        SetSound(SoundManager.Instance.soundIsMuted);
    }

    public override void Hide()
    {
        base.Hide();
    }

    public void Resume()
    {
        UnityEvent e = new();
        e.AddListener(delegate
        {
            Hide();
            UIIngameController.Instance.JoystickUI.SetActive(true);
            Time.timeScale = 1f;
            BridgeController.instance.HideMRECs();
        });
        BridgeController.instance.ShowInterstitial("pause_resume", e);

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
}
