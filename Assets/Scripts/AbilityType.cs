using UnityEngine;

public enum AbilityType {Z, X}

public interface IAbilityInteractable
{
    void UseAbility(Player player, AbilityType abilityType);
}
