using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Cameras;

public class Loading : Singleton<Loading>
{
	[SerializeField]
	private GameObject backGround;

    [SerializeField]
    private GameObject loadingImagesParent;

    private Vector2 startSize = Vector2.zero;

	private int currentImg;

	private Coroutine loadingAnim;

	public void StartLoading()
	{
		backGround.gameObject.SetActive(true);
        loadingImagesParent.SetActive(true);
		StatusBarManager.BarAnim(0);
		StatusBarManager.Show(false);
	}

	public void EndLoading()
	{
		if (backGround.gameObject.activeSelf)
		{
			StartCoroutine(CamSpeed());
		}
	}

	private IEnumerator Decrease(Image img)
	{
		Color color = img.color;
		while (img.rectTransform.sizeDelta.x > 0f)
		{
			float t = 6f;
			color.a -= 0.08f;
			img.color = color;
			img.rectTransform.sizeDelta = new Vector2(img.rectTransform.sizeDelta.x - t, img.rectTransform.sizeDelta.y - t);
			yield return new WaitForSecondsRealtime(0.02f);
		}
	}

	private int GetCorrectID(int maxLength, int nextID)
	{
		if (nextID >= maxLength)
		{
			nextID -= maxLength;
		}
		if (nextID < 0)
		{
			nextID += maxLength;
		}
		return nextID;
	}

	private IEnumerator CamSpeed()
	{
		GameObject cam = Object.FindObjectOfType<FreeLookCam>().gameObject;
		Vector3 cameraTargetPos = Object.FindObjectOfType<CameraTarget>().transform.position;
		cam.transform.position = new Vector3(cameraTargetPos.x, cam.transform.position.y, cameraTargetPos.z);
		if (GameManager.instance.currentGameMode == GameManager.GameModes.PVP)
		{
			Time.timeScale = 1f;
			yield return null;
			Time.timeScale = 0f;
		}
        loadingImagesParent.SetActive(false);
        StopAllCoroutines();
        backGround.gameObject.SetActive(false);
        if (GameManager.instance.currentGameMode == GameManager.GameModes.Arena)
		{
			GameManager.instance.ArenaReadyToStart();
		}
		if (GameManager.instance.currentGameMode == GameManager.GameModes.PVP)
		{
			GameManager.instance.PVPReadyToStart();
		}
	}
}
