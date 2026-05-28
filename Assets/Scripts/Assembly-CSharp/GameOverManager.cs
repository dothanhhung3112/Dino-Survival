using ACEPlay.Bridge;
using Hung;
using UnityEngine;

public class GameOverManager : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.GameOver;

	public UIPresentController presentController;

	[SerializeField]
	private UIGamePlayGO gamePlayGameOver;

	[SerializeField]
	private UIArenaGO arenaGameOver;

	[SerializeField]
	private UIPvpGO pvpGameOver;

	[HideInInspector]
	public bool gameOverOpened;

	double newcoins;
	int newHaters;
	int exp;
	long score;
	int time;

	public void SetGameOverMenu(double newcoins, int newHaters, int exp, long score, int time)
	{
        this.newcoins = newcoins;
		this.newHaters = newHaters;
		this.exp = exp;
		this.score = score;
		this.time = time;
    }

    public override void Hide()
    {
        base.Hide();
        BridgeController.instance.HideMRECs();
    }

    public override void Show()
    {
        base.Show();
        BridgeController.instance.ShowMRECs();
        gameOverOpened = true;
        switch (GameManager.instance.currentGameMode)
        {
            case GameManager.GameModes.GamePlay:
                arenaGameOver.Hide();
                gamePlayGameOver.Show();
                pvpGameOver.Hide();
                gamePlayGameOver.SetContent(newcoins, newHaters, exp, score, time);
                break;
            case GameManager.GameModes.Arena:
                gamePlayGameOver.Hide();
                arenaGameOver.Show();
                pvpGameOver.Hide();
                arenaGameOver.SetContent(newcoins, newHaters, exp, score, time);
                break;
            case GameManager.GameModes.PVP:
                gamePlayGameOver.Hide();
                arenaGameOver.Hide();
                pvpGameOver.Show();
                pvpGameOver.SetContent(newcoins, newHaters, exp, score, time);
                break;
            default:
                Debug.LogError("Game over wrong gamemode: " + GameManager.instance.currentGameMode);
                break;
        }
    }
}
