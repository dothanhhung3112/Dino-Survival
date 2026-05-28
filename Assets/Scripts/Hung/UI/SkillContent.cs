using Hung;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillContent : MonoBehaviour
{
    [SerializeField] private PassiveAbilityTypes skillType;
    [SerializeField] private TextMeshProUGUI nameSkillText; 
    [SerializeField] private Text addBonusText; 
    [SerializeField] private TextMeshProUGUI currentBonusText; 
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Image icon;
    private AbilityData ability;

    private void Start()
    {
        UpdateContent();
    }

    public void UpdateContent()
    {
        ability = DataLoader.Instance.passiveAbilitiesManager.GetAbility(skillType);
        nameSkillText.text = ability.GetLocalizedName();
        addBonusText.text = ability.IsMaxLevel() ? "" : "+" + (ability.GetBonusBylevel(ability.savedAbility.abilityLevel + 1) - ability.GetBonusBylevel(ability.savedAbility.abilityLevel)) * 100f + "%";
        currentBonusText.text = ability.GetBonusBylevel(ability.savedAbility.abilityLevel) * 100f + "%";
        priceText.text = ability.IsMaxLevel() ? "Max" : ability.GetCurrentPrice().ToString();
    }

    public ShopItemInfo GetInfo()
    {
        ShopItemInfo info = new ShopItemInfo();
        info.name = ability.GetLocalizedName();
        info.itemDescription = ability.GetDescription();
        info.buyDescription = "Upgrade Now!";
        info.icon = icon.sprite;
        info.price = ability.GetCurrentPrice();
        info.buyType = BuyType.Coins;
        return info;
    }

    public void OnClicked()
    {
        if(!ability.IsMaxLevel())
        UIMainMenuController.Instance?.GetUI(UIHomeType.ShopItemInfo).As<UIShopItemInfo>().SetContent(this.GetInfo(),Upgrade);
    }

    private void Upgrade()
    {
        if (DataLoader.Instance.passiveAbilitiesManager.UpgradeAbility(ability.abilityType))
        {
            UpdateContent();
        }
    }
}
