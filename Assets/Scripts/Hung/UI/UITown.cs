using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Hung
{
    public class UITown : UIBase<UIHomeType>
    {
        public override UIHomeType uiType => UIHomeType.Town;
        [Header("World1")]
        [SerializeField] TextMeshProUGUI incomeWorld1Text;
        [SerializeField] TextMeshProUGUI buttonWorld1Text;
        [SerializeField] Image buttonWorld1Image;

        [Header("World2")]
        [SerializeField] TextMeshProUGUI incomeWorld2Text;
        [SerializeField] GameObject lockObject;
        [SerializeField] TextMeshProUGUI buttonWorld2Text;
        [SerializeField] Image buttonWorld2Image;


        private void Start()
        {
            UpdateContent();
        }

        public override void Show()
        {
            base.Show();
            UpdateContent();
        }

        public void UpdateContent()
        {
            incomeWorld1Text.text = AbbreviationUtility.AbbreviateNumber(DataLoader.Instance.GetTimeWarpGoldCount(1),1);
            incomeWorld2Text.text = AbbreviationUtility.AbbreviateNumber(DataLoader.Instance.GetTimeWarpGoldCount(1),1);

            bool isWorld1 = GameManager.instance.currentWorldNumber == 1;

            buttonWorld1Text.text = isWorld1 ? "Active" : "Go";
            buttonWorld2Text.text = !isWorld1 ? "Active" : "Go";
            buttonWorld1Image.sprite =UIMainMenuController.Instance.multiplyImages.ButtonSprite[isWorld1 ? 0 : 1];
            buttonWorld2Image.sprite =UIMainMenuController.Instance.multiplyImages.ButtonSprite[!isWorld1 ? 0 : 1];

            lockObject.SetActive(GameManager.instance.IsWorldOpen(2));
        }

        public void OnClickWorld1()
        {
            GameManager.instance.ChangeWorldTo(1);
            UpdateContent();
        }

        public void OnClickWorld2()
        {
            GameManager.instance.ChangeWorldTo(2);
            UpdateContent();
        }
    }
}
