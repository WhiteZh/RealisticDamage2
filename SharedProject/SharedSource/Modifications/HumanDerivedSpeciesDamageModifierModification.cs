using System.Collections.Immutable;
using System.Xml.Linq;
using Barotrauma;

namespace RealisticDamage2.Modifications;

internal class HumanDerivedSpeciesDamageModifierModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;

    private record DamageModifierEntry(
        String AfflictionIdentifier,
        Single DamageMultiplierScale = 1.0f, // not supported at the moment
        Single? DamageMultiplier = null
    );

    private record Entry(
        LimbType LimbType,
        ImmutableDictionary<String, DamageModifierEntry> IdentifierDamageModifierEntries,
        ImmutableDictionary<String, DamageModifierEntry> TypeDamageModifierEntries
    ) {
        public Entry(
            LimbType limbType,
            IEnumerable<DamageModifierEntry>? identifierDamageModifierEntries = null,
            IEnumerable<DamageModifierEntry>? typeDamageModifierEntries = null
        ) : this(
            limbType,
            identifierDamageModifierEntries?.ToImmutableDictionary(it => it.AfflictionIdentifier, it => it) ?? ImmutableDictionary<String, DamageModifierEntry>.Empty,
            typeDamageModifierEntries?.ToImmutableDictionary(it => it.AfflictionIdentifier, it => it) ?? ImmutableDictionary<String, DamageModifierEntry>.Empty
        ) { }
    }

    private readonly static ImmutableDictionary<LimbType, Entry> Entries = new Entry[] {
        new(
            LimbType.Head,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 3.0f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.Laceration, 3.0f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.BluntTrauma, 3.0f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.ExplosionDamage, 3.0f / 0.5f, 1.0f),
            ]
        ),
        new(
            LimbType.Torso,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 1.1f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.Laceration, 1.1f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.BluntTrauma, 1.1f / 0.5f, 1.0f),
            ]
        ),
        new(
            LimbType.Waist,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 1.1f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.Laceration, 1.1f / 0.5f, 1.0f),
                new(AfflictionIdentifiers.BluntTrauma, 1.1f / 0.5f, 1.0f),
            ]
        ),
        new(
            LimbType.LeftArm,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.LeftForearm,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.LeftHand,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightArm,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightForearm,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightHand,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.LeftThigh,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.LeftLeg,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.LeftFoot,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightThigh,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightLeg,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
        new(
            LimbType.RightFoot,
            identifierDamageModifierEntries: [
                new(AfflictionIdentifiers.GunshotWound, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Laceration, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BluntTrauma, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.ExplosionDamage, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.BiteWounds, 0.7f / 0.5f, 0.7f),
                new(AfflictionIdentifiers.Bleeding, 0.7f / 0.5f, 0.75f),
            ]
        ),
    }.ToImmutableDictionary(it => it.LimbType, it => it);

    private readonly static ImmutableList<String> BlackListedCharacterIdentifiers = [
        "Humancrookcape", // from barotrauma, seems to be WIP as having incomplete character health config; unchanged in case I'm wrong, and if I am, boy it's gonna take some walkaround
    ];

    public void Go() {
        foreach (var characterPrefab in CharacterPrefab.Prefabs) {
            if (
                !characterPrefab.ConfigElement.GetAttributeBool(ContentXElementAttributes.Humanoid, false) ||
                !characterPrefab.ConfigElement.GetAttributeBool(ContentXElementAttributes.HasInfo, false) || // has a job or capable of (pun unintended)
                BlackListedCharacterIdentifiers.Contains(characterPrefab.Name)
            ) {
                continue;
            }

            /*
            if (characterPrefab.Identifier == CharacterPrefab.HumanSpeciesName && IsModdedWithNeurotrauma) {
                plugin.Log($"{nameof(HumanDerivedSpeciesDamageModifierModification)}: skipping Human as Neurotrauma is detected.");
                continue;
            }
            */

            if (Plugin.Config.HumanDerivedSpeciesDamageModifierModificationLogProcessing) {
                Plugin.Logger.LogDebug($"{nameof(HumanDerivedSpeciesDamageModifierModification)}: processing {characterPrefab.Name} from {characterPrefab.ContentPackage?.Name ?? "<null>"}.");
            }

            HumanRagdollParams ragdollParams;
            try {
                // It only wants a CharacterParams to find a mainElement.
                // The found mainElement is also likely to be a new XElement created by us, just like the CharacterParams we provided.
                // However, that is okay, because it only wants some information from the found mainElement to find the cached/loaded ragdoll.
                //
                // TL;DR: Although CharacterParams is a reference type, it is used like a value type by the following called function, which is why it is safe for us to instantiate a new one on our own.
                ragdollParams = RagdollParams.GetDefaultRagdollParams<HumanRagdollParams>(
                    characterPrefab.Identifier,
                    new CharacterParams(characterPrefab.ContentFile as CharacterFile),
                    characterPrefab.ContentPackage
                );
            } catch (Exception e) {
                Plugin.Logger.LogError($"{nameof(HumanDerivedSpeciesDamageModifierModification)}: unable to process {characterPrefab.Identifier}. {e.Message}");
                continue;
            }

            foreach (var limbParams in ragdollParams.Limbs) {
                if (!Entries.TryGetValue(limbParams.Type, out var entry)) {
                    continue;
                }

                var limbElement = limbParams.Element;
                var damageModifierParamsForAddition = new List<RagdollParams.DamageModifierParams>();
                var damageModifierParamsForRemoval = new List<RagdollParams.DamageModifierParams>();
                foreach (var damageModifierParams in limbParams.DamageModifiers) {
                    var damageModifierElement = damageModifierParams.Element;
                    var damageMultiplier = damageModifierElement.GetAttributeFloat(ContentXElementAttributes.DamageMultiplier, 1.0f);
                    var afflictionIdentifiers = damageModifierElement.GetAttributeString(ContentXElementAttributes.AfflictionIdentifiers, "").Split(",");
                    var afflictionTypes = damageModifierElement.GetAttributeString(ContentXElementAttributes.AfflictionTypes, "").Split(",");

                    foreach (var afflictionIdentifier in afflictionIdentifiers) {
                        if (afflictionIdentifier.IsNullOrEmpty()) {
                            continue;
                        }

                        entry.IdentifierDamageModifierEntries.TryGetValue(afflictionIdentifier, out var damageModifierEntry);

                        var newDamageModifierElement = new XElement(damageModifierElement.Element);
                        newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.AfflictionIdentifiers, afflictionIdentifier);
                        newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.AfflictionTypes, "");
                        if (damageModifierEntry is null) {
                            newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.DamageMultiplier, damageMultiplier);
                        } else if (damageModifierEntry.DamageMultiplier is not null) {
                            newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.DamageMultiplier, damageModifierEntry.DamageMultiplier);
                        } else {
                            throw new NotImplementedException($"{nameof(HumanDerivedSpeciesDamageModifierModification)}: {nameof(DamageModifierEntry.DamageMultiplierScale)} is not yet supported.");

                            newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.DamageMultiplier,
                                damageMultiplier * (damageModifierEntry?.DamageMultiplierScale ?? 1.0f));
                        }

                        limbElement.Element.Add(newDamageModifierElement);

                        var newDamageModifierParams = new RagdollParams.DamageModifierParams(
                            new ContentXElement(damageModifierElement.ContentPackage, newDamageModifierElement),
                            ragdollParams
                        );

                        damageModifierParamsForAddition.Add(newDamageModifierParams);
                    }

                    foreach (var afflictionType in afflictionTypes) {
                        if (afflictionType.IsNullOrEmpty()) {
                            continue;
                        }

                        entry.TypeDamageModifierEntries.TryGetValue(afflictionType, out var damageModifierEntry);

                        var newDamageModifierElement = new XElement(damageModifierElement.Element);
                        newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.AfflictionIdentifiers, "");
                        newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.AfflictionTypes, afflictionType);
                        if (damageModifierEntry?.DamageMultiplier is null) {
                            newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.DamageMultiplier,
                                damageMultiplier * (damageModifierEntry?.DamageMultiplierScale ?? 1.0f));
                        } else {
                            newDamageModifierElement.SetAttributeValue(ContentXElementAttributes.DamageMultiplier, damageModifierEntry.DamageMultiplier);
                        }

                        limbElement.Element.Add(newDamageModifierElement);

                        var newDamageModifierParams = new RagdollParams.DamageModifierParams(
                            new ContentXElement(damageModifierElement.ContentPackage, newDamageModifierElement),
                            ragdollParams
                        );

                        damageModifierParamsForAddition.Add(newDamageModifierParams);
                    }

                    damageModifierParamsForRemoval.Add(damageModifierParams);
                }
                foreach (var damageModifierParams in damageModifierParamsForAddition) {
                    limbParams.DamageModifiers.Add(damageModifierParams);
                    limbParams.SubParams.Add(damageModifierParams);
                }
                foreach (var damageModifierParams in damageModifierParamsForRemoval) {
                    limbParams.RemoveDamageModifier(damageModifierParams);
                }
            }
        }

        Plugin.Logger.Log($"{nameof(HumanDerivedSpeciesDamageModifierModification)} applied.");
    }
}