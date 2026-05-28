using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Cameras;

public class LoadingScene : MonoBehaviour
{
	[SerializeField]
	private Image[] backGround;

    [SerializeField]
    private GameObject loadingIcon;

    [SerializeField]
	private GameObject camX;

	private Vector2[] startpos;

	private Coroutine loading;

	private int currentImg;

	private bool camOnPos;

	private AsyncOperation operation;

	private Vector2 startSize;

    private void Awake()
    {
		StartLoading();
    }

    private IEnumerator EndLoading()
	{
		yield return null;
		while (!operation.isDone)
		{
			yield return null;
		}
		camX.SetActive(false);
        camOnPos = false;
		yield return new WaitForSeconds(0.5f);
		DetectCam();
        loadingIcon.SetActive(false);
        while (backGround[0].color.a > 0f)
		{
			Color color1 = backGround[0].color;
			Color color2 = backGround[1].color;
            color1.a -= Time.deltaTime;
            color2.a -= Time.deltaTime;
            backGround[0].color = color1;
            backGround[1].color = color2;
			yield return null;
		}
        SceneManager.UnloadSceneAsync("Loading");
	}

	private void DetectCam()
	{
		StartCoroutine("CamSpeed");
	}

	private IEnumerator CamSpeed()
	{
		GameObject cam = Object.FindObjectOfType<FreeLookCam>().gameObject;
		Vector3 oldPos2 = cam.transform.position;
		do
		{
			oldPos2 = cam.transform.position;
			yield return new WaitForFixedUpdate();
		}
		while (oldPos2 != cam.transform.position);
		camOnPos = true;
	}

	public void StartLoading()
	{
		StartCoroutine(Loading());
	}

	private IEnumerator Loading()
	{
		yield return new WaitForSeconds(0.5f);
		operation = SceneManager.LoadSceneAsync("Dino", LoadSceneMode.Additive);
		StartCoroutine(EndLoading());
	}
}
