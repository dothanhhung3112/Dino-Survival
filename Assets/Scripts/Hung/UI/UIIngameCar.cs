using DG.Tweening;
using Hung;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIIngameCar : UIBase<UIGamePlayType>
{
    public override UIGamePlayType uiType => UIGamePlayType.IngameCar;
    [SerializeField]
    private Image fillApocalypse;

    [SerializeField]
    private Image imageCanister;

    [SerializeField]
    public CarPointer carPointer;

    [SerializeField]
    private FuelPointer fuelPointer;

    private List<Image> imageCanisters;

    private List<AbilityButton> abilityButtons = new List<AbilityButton>();

    private void Awake()
    {
        abilityButtons.AddRange(GetComponentsInChildren<AbilityButton>(true));
    }

    public override void Show()
    {
        this.gameObject.SetActive(true);
        animRect.DOAnchorPosY(500, 0f);
        animRect.DOAnchorPosY(0, 0.5f);
        foreach (var item in abilityButtons)
        {
            item.Reset();
        }
    }

    public override void Hide()
    {
        this.gameObject.SetActive(false);
        animRect.DOAnchorPosY(500, 0.5f);
    }

    public void InitCanistersUI(int countCanisters)
    {
        if (imageCanisters == null)
        {
            imageCanisters = new List<Image>();
        }
        while (imageCanisters.Count > countCanisters)
        {
            UnityEngine.Object.Destroy(imageCanisters[imageCanisters.Count - 1].gameObject);
            imageCanisters.RemoveAt(imageCanisters.Count - 1);
        }
        for (int i = imageCanisters.Count; i < countCanisters; i++)
        {
            imageCanisters.Add(UnityEngine.Object.Instantiate(imageCanister, imageCanister.transform.parent));
        }
        for (int j = 0; j < countCanisters; j++)
        {
            imageCanisters[j].gameObject.SetActive(true);
            imageCanisters[j].color = new Color(1f, 1f, 1f, 0.3f);
            imageCanisters[j].transform.localPosition = new Vector3(80f * ((float)j - (float)countCanisters / 2f) + 40f, 0f, 0f);
        }
        imageCanister.gameObject.SetActive(false);
    }

    public void RefreshCarCaravanProgress()
    {
        if (CarControll.countGasInHands <= 0)
        {
            StartCoroutine(RefreshCanistersUI());
        }
        else
        {
            imageCanisters[CarControll.countGasInHands - 1].GetComponentInChildren<ParticleSystem>().Play();
            imageCanisters[CarControll.countGasInHands - 1].color = new Color(1f, 1f, 1f, 1f);
        }
        float num = CarControll.countGasInHands - 1;
        if (num < 0f)
        {
            num = 0f;
        }
        num *= 0.12f;
        SurvivorHuman.moveForceArenaMultiplier = 1f - num;
    }

    private IEnumerator RefreshCanistersUI()
    {
        if (imageCanisters == null)
        {
            yield break;
        }
        int countActiveCanisters = 0;
        foreach (Image imgcan in imageCanisters)
        {
            if (!imgcan.gameObject.activeSelf)
            {
                continue;
            }
            if (imgcan.color == new Color(1f, 1f, 1f, 1f))
            {
                while (imgcan.transform.localScale != Vector3.zero)
                {
                    imgcan.transform.localScale = Vector3.MoveTowards(imgcan.transform.localScale, Vector3.zero, Time.deltaTime * 8f);
                    yield return null;
                }
                Destroy(imgcan.gameObject);
            }
            else
            {
                countActiveCanisters++;
            }
        }
        imageCanisters.RemoveRange(0, imageCanisters.Count - countActiveCanisters);
        for (int i = 0; i < imageCanisters.Count; i++)
        {
            Vector3 newPos = new Vector3(80f * ((float)i - (float)imageCanisters.Count / 2f) + 40f, 0f, 0f);
            while (imageCanisters[i].transform.localPosition != newPos)
            {
                imageCanisters[i].transform.localPosition = Vector3.MoveTowards(imageCanisters[i].transform.localPosition, newPos, Time.deltaTime * 100f);
                yield return null;
            }
        }
    }

    public void RefreshArenaTimeRemaining(int seconds, bool setFull = false)
    {
        if (setFull)
        {
            fillApocalypse.fillAmount = 1f; 
            return;
        }

        if (seconds == ArenaWavesManager.instance.timeBeforeStart)
        {
            fillApocalypse.fillAmount = 0f; 
            return;
        }

        float progress = 1f - (float)seconds / (float)ArenaWavesManager.instance.timeBeforeStart;
        fillApocalypse.fillAmount = Mathf.Clamp01(progress);
    }

    public void OnClickButtonPause()
    {
        if (GameManager.instance.currentGameMode != GameManager.GameModes.PVP
            && !GameManager.instance.isTutorialNow &&
                PlayerPrefs.HasKey(StaticConstants.AbilityTutorialCompleted))
        {
            UIIngameController.Instance.JoystickUI.SetActive(false);
            UIIngameController.Instance.ShowUI(UIGamePlayType.Pause);
            Time.timeScale = 0f;
        }
    }

    public void StartArena()
    {
        UIIngameController.Instance.JoystickUI.SetActive(true);
        Time.timeScale = 1f;
        carPointer.StartPointer();
        fuelPointer.StartPointer();
    }
}
