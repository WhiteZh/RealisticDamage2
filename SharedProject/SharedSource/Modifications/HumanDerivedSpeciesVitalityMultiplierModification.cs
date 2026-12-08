using System.Collections.Immutable;
using Barotrauma;

namespace RealisticDamage2.Modifications;

internal class HumanDerivedSpeciesVitalityMultiplierModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;

    private record Entry(
        String LimbName,
        Single VitalityMultiplier
    );

    private readonly static ImmutableDictionary<String, Entry> Entries = new Entry[] {
        new(
            LimbName: "Head",
            VitalityMultiplier: 3.0f
        ),
        new(
            LimbName: "Torso",
            VitalityMultiplier: 1.1f
        ),
        new(
            LimbName: "LeftArm",
            VitalityMultiplier: 0.3f
        ),
        new(
            LimbName: "RightArm",
            VitalityMultiplier: 0.3f
        ),
        new(
            LimbName: "LeftLeg",
            VitalityMultiplier: 0.3f
        ),
        new(
            LimbName: "RightLeg",
            VitalityMultiplier: 0.3f
        ),
    }.ToImmutableDictionary(entry => entry.LimbName, entry => entry);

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
                plugin.Log($"{nameof(HumanDerivedSpeciesVitalityMultiplierModification)}: skipping Human as Neurotrauma is detected.");
                continue;
            }
            */

            if (Plugin.Config.HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing) {
                Plugin.Logger.LogDebug($"{nameof(HumanDerivedSpeciesVitalityMultiplierModification)}: processing {characterPrefab.Name} from {characterPrefab.ContentPackage?.Name ?? "<null>"}.");
            }

            foreach (var entry in Entries.Values) {
                try {
                    var healthElement = characterPrefab.ConfigElement.GetChildElementIgnoreCase(ContentXElementNames.Health)!;
                    var targetLimbElements = healthElement.Elements()
                        .Where(element => String.Equals(element.Name.ToString(), ContentXElementNames.Limb, StringComparison.InvariantCultureIgnoreCase))
                        .Where(element => String.Equals(element.GetAttributeString(ContentXElementAttributes.Name, ""), entry.LimbName, StringComparison.InvariantCultureIgnoreCase))
                        .ToList();
                    var targetLimbElement = targetLimbElements.Count == 1 ? targetLimbElements[0] : throw new ArgumentException();
                    var vitalityMultiplierElements = targetLimbElement.GetChildElementsIgnoreCase(ContentXElementNames.VitalityMultiplier);

                    foreach (var vitalityMultiplierElement in vitalityMultiplierElements) {
                        vitalityMultiplierElement.SetAttributeValue(ContentXElementAttributes.Multiplier, $"{entry.VitalityMultiplier:F}");
                    }
                } catch (Exception e) {
                    Plugin.Logger.LogError($"{nameof(HumanDerivedSpeciesVitalityMultiplierModification)}: failed to apply {entry} to {characterPrefab.Name}.", e);
                }
            }
        }

        Plugin.Logger.Log($"{nameof(HumanDerivedSpeciesVitalityMultiplierModification)} applied.");
    }
}