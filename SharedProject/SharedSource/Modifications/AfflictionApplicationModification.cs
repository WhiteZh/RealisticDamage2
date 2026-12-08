using System.Collections.Immutable;
using Barotrauma;
using HarmonyLib;

namespace RealisticDamage2.Modifications;

internal sealed class AfflictionApplicationModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;

    private record Entry(
        String Identifier,
        Single AdditionCoefficient
    );

    private readonly static ImmutableDictionary<String, Entry> Entries = new Entry[] {
        new(AfflictionIdentifiers.InternalDamage, 1.0f),
        new(AfflictionIdentifiers.BluntTrauma, 0.6f),
        new(AfflictionIdentifiers.Laceration, 0.35f),
        new(AfflictionIdentifiers.BiteWounds, 1.0f),
        new(AfflictionIdentifiers.GunshotWound, 1.0f),
        // new(AfflictionIdentifiers.OrganDamage, 1.0f),
        new(AfflictionIdentifiers.ExplosionDamage, 1.0f),
        new(AfflictionIdentifiers.Bleeding, 1.0f),
        new(AfflictionIdentifiers.Burn, 1.0f),
    }.ToImmutableDictionary(entry => entry.Identifier, entry => entry);

    public void Go() {
#if SERVER
        // Plugin.HookService.RegisterHook<PluginOnCharacterCreated>((character) => {
        //     character.OnAttacked += (attacker, attackResult) => {
        //         var newAfflictions = attackResult.Afflictions.Select((affliction) => {
        //             var additionCoefficient = Entries.GetValueOrDefault(affliction.Identifier.Value)?.AdditionCoefficient ?? 0.0f;
        //             var additionalAffliction = new Affliction(affliction.Prefab, affliction.Strength * additionCoefficient);
        //             additionalAffliction.CopyProperties(affliction);
        //
        //             if (Plugin.Config.AfflictionApplicationModificationLogApplication) {
        //                 Plugin.Logger.LogDebug(
        //                     $"Apply affliction {additionalAffliction.Identifier.Value}: {additionalAffliction.Strength:F} on {attackResult.HitLimb.Name} of {character.Name}."
        //                 );
        //             }
        //
        //             return additionalAffliction;
        //         }).ToList();
        //
        //         var newAttackResult = new AttackResult(newAfflictions, attackResult.HitLimb, attackResult.AppliedDamageModifiers, attackResult.FlatKarmaPenalty);
        //
        //         character.CharacterHealth.OnAttacked(attacker, attackResult);
        //     };
        // });

        ThreadLocal<Boolean> isExecutingApplyDamage = new(() => false);
        CharacterHealthApplyDamagePatch.PostfixDelegates += (instance, hitLimb, attackResult, allowStacking, recalculateVitality) => {
            if (isExecutingApplyDamage.Value) {
                return;
            }

            isExecutingApplyDamage.Value = true;
            try {
                var newAfflictions = attackResult.Afflictions.Select((affliction) => {
                    var additionCoefficient = Entries.GetValueOrDefault(affliction.Identifier.Value)?.AdditionCoefficient ?? 0.0f;
                    var additionalAffliction = new Affliction(affliction.Prefab, affliction.Strength * additionCoefficient);
                    additionalAffliction.CopyProperties(affliction);

                    if (Plugin.Config.AfflictionApplicationModificationLogApplication) {
                        Plugin.Logger.LogDebug(
                            $"Apply affliction {additionalAffliction.Identifier.Value}: {additionalAffliction.Strength:F} on {hitLimb.Name} of {instance.Character.Name}."
                        );
                    }

                    return additionalAffliction;
                }).ToList();

                var newAttackResult = new AttackResult(newAfflictions, attackResult.HitLimb, attackResult.AppliedDamageModifiers, attackResult.FlatKarmaPenalty);

                instance.ApplyDamage(hitLimb, newAttackResult, allowStacking, recalculateVitality);
            } finally {
                isExecutingApplyDamage.Value = false;
            }
        };

        Plugin.HarmonyProvider.GetHarmony().Patch(
            original: AccessTools.Method(typeof(CharacterHealth), nameof(CharacterHealth.ApplyDamage)),
            postfix: new(typeof(CharacterHealthApplyDamagePatch), nameof(CharacterHealthApplyDamagePatch.Postfix))
        );

        Plugin.Logger.Log($"{nameof(AfflictionApplicationModification)} applied.");
#endif
    }

    private static class CharacterHealthApplyDamagePatch {
        public delegate void PostfixDelegate(
            CharacterHealth __instance,
            Limb hitLimb,
            AttackResult attackResult,
            bool allowStacking,
            bool recalculateVitality
        );

        public static PostfixDelegate? PostfixDelegates;

        private readonly static ThreadLocal<Boolean> IsExecutingApplyDamage = new(() => false);

        public static void Postfix(
            CharacterHealth __instance,
            Limb hitLimb,
            AttackResult attackResult,
            bool allowStacking,
            bool recalculateVitality
        ) {
            PostfixDelegates?.Invoke(__instance, hitLimb, attackResult, allowStacking, recalculateVitality);
        }
    }
}