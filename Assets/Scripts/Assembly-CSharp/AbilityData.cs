using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AbilityData
{
	public PassiveAbilityTypes abilityType;

	public List<int> price = new List<int>();

	public List<float> bonus = new List<float>();

	public SaveData.PassiveAbilityData savedAbility;

	public AbilityData(PassiveAbilityTypes abilityType)
	{
		this.abilityType = abilityType;
		savedAbility = DataLoader.playerData.GetPassiveAbilityByType(abilityType);
		if (savedAbility.abilityLevel > DataLoader.Instance.passiveAbilitiesManager.maxAbilityLevel)
		{
			savedAbility.abilityLevel = DataLoader.Instance.passiveAbilitiesManager.maxAbilityLevel;
		}
	}

	public bool IsOpened()
	{
		return savedAbility.abilityLevel > 0;
	}

	public int GetCurrentPrice()
	{
		return price[savedAbility.abilityLevel];
	}

	public float GetCurrentBonus()
	{
		if (IsOpened())
		{
			PassiveAbilityTypes passiveAbilityTypes = abilityType;
			if (passiveAbilityTypes == PassiveAbilityTypes.CriticalHitChance)
			{
				return (Random.value < bonus[savedAbility.abilityLevel]) ? 1 : 0;
			}
			return bonus[savedAbility.abilityLevel];
		}
		return 0f;
	}

	public float GetBonusBylevel(int level)
	{
		if (level < bonus.Count)
		{
			return bonus[level];
		}
		return bonus.Last();
	}

	public bool IsMaxLevel()
	{
		return savedAbility.abilityLevel >= DataLoader.Instance.passiveAbilitiesManager.maxAbilityLevel;
	}

	public string GetLocalizedName()
	{
		switch (abilityType)
		{
		case PassiveAbilityTypes.CriticalHitChance:
			return LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Critical_shot);
		case PassiveAbilityTypes.AttackSpeed:
			return LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Quick_shot);
		case PassiveAbilityTypes.Damage:
			return LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Amplified_shot);
		case PassiveAbilityTypes.GoldProfit:
			return LanguageManager.instance.GetLocalizedText(LanguageKeysEnum.Bonus_to_gold);
		default:
			Debug.LogError("Unknown ability type: " + abilityType);
			return string.Empty;
		}
	}

    public string GetDescription()
    {
        string statName;
        switch (abilityType)
        {
            case PassiveAbilityTypes.CriticalHitChance:
                statName = "Critical Chance";
                break;
            case PassiveAbilityTypes.AttackSpeed:
                statName = "Attack Speed";
                break;
            case PassiveAbilityTypes.Damage:
                statName = "Damage";
                break;
            case PassiveAbilityTypes.GoldProfit:
                statName = "Gold Profit";
                break;
            default:
                Debug.LogError("Unknown ability type: " + abilityType);
                return string.Empty;
        }

        int curLevel = savedAbility.abilityLevel;
        float currentBonus = GetBonusBylevel(curLevel) * 100f;
        float nextBonus = GetBonusBylevel(curLevel + 1) * 100f;
        float bonusIncrease = nextBonus - currentBonus;

        string colorCode = "#F11200";

        return $"<size=95%>+{currentBonus:0.##}% {statName}</size>\n\n" +
               $"LEVEL {curLevel + 1}         BONUS {currentBonus:0.##}% " +
               $"<color={colorCode}>+{bonusIncrease:0.##}%</color>";
    }

}
