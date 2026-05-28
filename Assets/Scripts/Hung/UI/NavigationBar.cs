using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hung;
using System.Collections.Generic;

public class NavigationBar : UIBase<UIHomeType>
{
    public override UIHomeType uiType => UIHomeType.Navigation;

    [SerializeField] HorizontalLayoutGroup horizontalLayoutGroup;
    [SerializeField] RectTransform canvasRect;

    [Header("BtnNavigate")]
    [SerializeField] RectTransform[] btnNavigatesRect;
    [SerializeField] Sprite menu;
    [SerializeField] Sprite menuChoice;

    List<RectTransform> bgRects = new();
    List<Image> bgImages = new();
    List<TextMeshProUGUI> titles = new();
    List<Image> iconImage = new();

    float defaultWidth = 0;
    float defaultHeight = 400;
    float plusWidth = 0f;
    float plusHeight = 20f;

    private UIHomeType currentState;

    private void Awake()
    {
        for (int i = 0; i < btnNavigatesRect.Length; i++)
        {
            bgImages.Add(btnNavigatesRect[i].GetChild(0).GetComponent<Image>());
            bgRects.Add(btnNavigatesRect[i].GetChild(0).GetComponent<RectTransform>());
            titles.Add(btnNavigatesRect[i].GetChild(1).GetComponent<TextMeshProUGUI>());
            iconImage.Add(btnNavigatesRect[i].GetChild(2).GetComponent<Image>());
        }
    }

    public override void Show()
    {
        base.Show();
        SetHomeNavState();
        UIMainMenuController.Instance.CheckNewHero();
    }

    void SetHomeNavState()
    {
        currentState = UIHomeType.Home;

        if (btnNavigatesRect == null || btnNavigatesRect.Length == 0)
            return;

        if (defaultWidth == 0)
        {
            Canvas.ForceUpdateCanvases();
            defaultWidth = canvasRect.rect.width / 5 + 8;
        }

        if (horizontalLayoutGroup.enabled)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(horizontalLayoutGroup.GetComponent<RectTransform>());
            horizontalLayoutGroup.enabled = false;
        }

        // Initialize all navigation buttons
        for (int i = 0; i < btnNavigatesRect.Length; i++)
        {
            btnNavigatesRect[i].sizeDelta = new Vector2(defaultWidth, btnNavigatesRect[i].sizeDelta.y);
            SetNavButtonState(i, false);
        }

        // Set default selected (Home)
        int defaultIndex = 2;
        SetNavButtonState(defaultIndex, true);
        btnNavigatesRect[defaultIndex].SetAsLastSibling();
    }

    private void SetNavButtonState(int index, bool isSelected)
    {
        if (index < 0 || index >= btnNavigatesRect.Length)
            return;

        // Background size
        if (bgRects != null && index < bgRects.Count && bgRects[index] != null)
        {
            float w = isSelected ? defaultWidth + plusWidth : defaultWidth;
            float h = isSelected ? defaultHeight + plusHeight : defaultHeight;
            bgRects[index].sizeDelta = new Vector2(w, h);
        }

        // Background sprite
        if (bgImages != null && index < bgImages.Count && bgImages[index] != null)
            bgImages[index].sprite = isSelected ? menuChoice : menu;

        // Icon animation
        if (iconImage != null && index < iconImage.Count && iconImage[index] != null)
        {
            float scale = isSelected ? 1.2f : 1f;
            float posY = isSelected ? 50f : 0f;
            iconImage[index].rectTransform.DOScale(scale, 0.2f);
            iconImage[index].rectTransform.DOAnchorPosY(posY, 0.2f);
        }

        // Title visibility
        if (titles != null && index < titles.Count && titles[index] != null)
            titles[index].gameObject.SetActive(isSelected);

    }

    public void OnClickButtonNavigate(int index)
    {
        //reset All button
        for (int i = 0; i < btnNavigatesRect.Length; i++)
        {
            SetNavButtonState(i, false);
        }

        btnNavigatesRect[index].SetAsLastSibling();
        UIMainMenuController.Instance.HideUI(currentState);

        currentState = index switch
        {
            0 => UIHomeType.Shop,
            1 => UIHomeType.Hero,
            2 => UIHomeType.Home,
            3 => UIHomeType.League,
            4 => UIHomeType.Town,
            _ => currentState
        };

        if (index < 0 || index >= btnNavigatesRect.Length)
        {
            Debug.LogError($"Chưa xử lý index = {index}");
            return;
        }

        UIMainMenuController.Instance.ShowUI(currentState);

        SetNavButtonState(index, true);
    }

    private void SetPivot(RectTransform rect, RectTransform clickedRect)
    {
        if (clickedRect.anchoredPosition.x > rect.anchoredPosition.x)
        {
            rect.pivot = new Vector2(0, 0);
        }
        else
        {
            rect.pivot = new Vector2(1, 0);
        }
    }
}
