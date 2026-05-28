using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ACEPlay.Native
{
    public class NativeAds : MonoBehaviour
    {
        [SerializeField] private bool IsDontDestroy;
        [SerializeField] private int ID;

        [Header("UI Native")]
        [SerializeField] private bool isIconNative;
        [SerializeField] private GameObject nativeAds;
        [SerializeField] private RawImage rawMainImage, rawIconImage;
        [SerializeField] private TextMeshProUGUI txtTitle;
        [SerializeField] private TextMeshProUGUI txtDescription;
        [SerializeField] private TextMeshProUGUI txtButton;


        private void Awake()
        {
            nativeAds.SetActive(false);
        }

        public void DisplayNativeAds(bool enable)
        {
            nativeAds.SetActive(enable);
        }
    }
}
