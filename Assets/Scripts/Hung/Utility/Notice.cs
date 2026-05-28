using UnityEngine;
using TMPro;
using DG.Tweening;
using HuynnLib;
using TA;
using System.Collections;

public enum NoticeType
{
    NotEnoughGold,
    NotEnoughMeat,
    UnAvailableAd
}

public class Notice : MonoBehaviour
{
    public static Notice instance;
    [SerializeField] private RectTransform popup;
    [SerializeField] private GameObject bg;
    [SerializeField] private TextMeshProUGUI popupName;
    [SerializeField] private TextMeshProUGUI txt;

    [SerializeField] private TextMeshProUGUI textAnimPrefab;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void ActiveNotice(string mess)
    {
        txt.text = mess;
        bg.SetActive(true);
        popup.gameObject.SetActive(true);
        popup.DOScale(0,0).SetUpdate(true);
        popup.DOScale(1,0.3f).SetUpdate(true);
    }

    public void ActiveNotice(NoticeType noticeType)
    {
        switch (noticeType)
        {
            case NoticeType.NotEnoughGold:
                txt.text = "Not Enough Gold!";
                break;
            case NoticeType.NotEnoughMeat:
                txt.text = "Not Enough Meat!";
                break;
            case NoticeType.UnAvailableAd:
                txt.text = "Ad is not available now!";
                break;
        }
        popupName.text = "Notice";
        bg.SetActive(true);
        popup.gameObject.SetActive(true);
        popup.DOScale(0, 0);
        popup.DOScale(1, 0.3f);
    }

    public void OnCLickButtonClose()
    {
        bg.SetActive(false);
        popup.gameObject.SetActive(false);
        popup.DOScale(0, 0.3f).SetUpdate(true);
    }

    public void ActiveTextAnim(string mess, Vector2 anchorPos)
    {
        TextMeshProUGUI textAnim = LazyPooling.Instant.getObj<TextMeshProUGUI>(textAnimPrefab);
        RectTransform textAnimRect = textAnim.GetComponent<RectTransform>();

        textAnim.gameObject.SetActive(true);
        textAnim.transform.SetParent(this.transform);
        textAnim.transform.localScale = Vector3.one;
        textAnim.alpha = 1;
        textAnim.text = mess;

        textAnimRect.anchoredPosition3D = Vector3.zero;
        textAnimRect.anchoredPosition = anchorPos;
         
        textAnimRect.DOAnchorPosY(anchorPos.y + 100f, 1f);
        textAnim.DOFade(0, 1f).OnComplete(() =>
        {
            textAnim.gameObject.SetActive(false);
        });
    }
}
