using ACEPlay.Bridge;
using DG.Tweening;
using UnityEngine;

public class OnChangePosY_ByBanner : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Khi show Banner sẽ dịch chuyển target xuống")]
    private bool isMoveDown;
    [SerializeField]
    [Tooltip("Giá trị Y ban đầu")]
    private int baseY;
    [SerializeField]
    [Tooltip("Độ lệch Y với đơn vị là Screen pixel")]
    private float offsetY;

    RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (BridgeController.instance.IsBannerShowing)
        {
            OnChange(true, (int)BridgeController.instance.GetBannerHeightInPixels());
        }
        else
        {
            OnChange(false, baseY);
        }
        BridgeController.instance.onBannerState += OnChange;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BridgeController.instance.IsBannerShowing = true;
            OnChange(true, (int)BridgeController.instance.GetBannerHeightInPixels());
        }
    }

    private void OnDisable()
    {
        BridgeController.instance.onBannerState -= OnChange;
    }

    private void OnChange(bool isShow, int heightBanner)
    {
        var scaleFactor = 1;
        if (isMoveDown)
        {
            rectTransform.DOAnchorPosY((isShow ? baseY - (heightBanner + offsetY) : baseY) / scaleFactor, 0.02f);
        }
        else
        {
            rectTransform.DOAnchorPosY((isShow ? baseY + (heightBanner + offsetY) : baseY) / scaleFactor, 0.02f);
        }
    }
}
