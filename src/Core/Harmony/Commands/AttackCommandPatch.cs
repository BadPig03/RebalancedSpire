namespace RebalancedSpire.Core.Harmony.Commands;

using Configs;
using Core.Monsters;
using Core.Powers;
using HarmonyLib;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;

[HarmonyPatch]
// ReSharper disable InconsistentNaming
public static class AttackCommandPatch
{
    private static bool Disabled => !RebalancedSpireRuntimeSettings.Current.Doormaker;

    [HarmonyPatch(typeof(AttackCommand), nameof(AttackCommand.TargetingRandomOpponents))]
    [HarmonyPrefix]
    [UsedImplicitly]
    private static bool PreFix_TargetingRandomOpponents(AttackCommand __instance, ICombatState combatState, ref AttackCommand __result)
    {
        if (Disabled || !combatState.ContainsMonster<DoormakerBase>())
        {
            return true;
        }

        var attacker = __instance.Attacker;
        if (attacker == null || (!attacker.HasPower<OmnidynamicsPower>() && attacker.PetOwner?.Creature.HasPower<OmnidynamicsPower>() == false))
        {
            return true;
        }

        __result = __instance.TargetingAllOpponents(combatState);
        return false;
    }
}
