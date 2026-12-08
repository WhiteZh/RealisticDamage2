using System.Collections.Immutable;
using System.Xml.Linq;
using Barotrauma;

namespace RealisticDamage2.Modifications;

internal class ContainerModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;
    
    private record Entry(
        String ContainerIdentifier,
        ImmutableList<String> ContaineeIdentifiers, // first containee used as spawn containee
        Boolean IsReplacingOriginalContainees = true
    );

    private readonly static ImmutableList<Entry> Modifications = [
        new(
            ContainerIdentifier: ItemIdentifiers.HmgMagazine,
            ContaineeIdentifiers: [ItemIdentifiers.AssaultRifleRound]
        ),

        new(
            ContainerIdentifier: ItemIdentifiers.EkMiniSmgMag,
            ContaineeIdentifiers: [ItemIdentifiers.EkHandgunRound]
        ),
        new(
            ContainerIdentifier: ItemIdentifiers.EkMiniSmgAlienMag,
            ContaineeIdentifiers: [ItemIdentifiers.EkHandgunAlienRound]
        ),
        new(
            ContainerIdentifier: ItemIdentifiers.EkMiniSmgRiotMag,
            ContaineeIdentifiers: [ItemIdentifiers.EkHandgunRiotRound]
        ),
    ];

    public void Go() {
        foreach (var modification in Modifications) {
            if (
                !ItemPrefab.Prefabs.ContainsKey(modification.ContainerIdentifier) ||
                !modification.ContaineeIdentifiers.All(identifier => ItemPrefab.Prefabs.ContainsKey(identifier))
            ) {
                Plugin.Logger.LogWarning($"{nameof(ContainerModification)}: skipping {modification} as one or multiple referenced items does not exist.");
                continue;
            }

            var containerItem = ItemPrefab.Prefabs[modification.ContainerIdentifier];
            try {
                var itemContainerElement = containerItem.ConfigElement.GetChildElementIgnoreCase(ContentXElementNames.ItemContainer) ?? throw new ArgumentException();
                var containeeIdentifiersJointString = String.Join(",", modification.ContaineeIdentifiers);

                var containableElements = itemContainerElement.Elements()
                    .Where(childElement => String.Equals(
                        childElement.Name.ToString(),
                        ContentXElementNames.Containable,
                        StringComparison.InvariantCultureIgnoreCase
                    )).ToList();
                if (containableElements.Count == 0) {
                    throw new ArgumentException();
                }
                if (modification.IsReplacingOriginalContainees) {
                    foreach (var containableElement in containableElements) {
                        containableElement.Remove();
                    }
                }

                itemContainerElement.Element.Add(new XElement(
                    name: ContentXElementNames.Containable,
                    new XAttribute(ContentXElementAttributes.Items, containeeIdentifiersJointString)
                ));

                var filledOnSpawnStatusEffectSpawnItemElement = itemContainerElement.Elements().Select(element => {
                    if (
                        !String.Equals(element.Name.ToString(), ContentXElementNames.StatusEffect, StringComparison.InvariantCultureIgnoreCase) ||
                        element.GetAttributeInt(ContentXElementAttributes.Condition, 0) != -1 ||
                        !String.Equals(element.GetAttributeString(ContentXElementAttributes.Target, "").Trim(), "This", StringComparison.InvariantCultureIgnoreCase) ||
                        !String.Equals(element.GetAttributeString(ContentXElementAttributes.Type, "").Trim(), "OnUse", StringComparison.InvariantCultureIgnoreCase)
                    ) {
                        return null;
                    }

                    if (element.GetChildElementIgnoreCase(ContentXElementNames.SpawnItem) is { } candidate) {
                        return String.Equals(
                            candidate.GetAttributeString(ContentXElementAttributes.SpawnPosition, "").Trim(),
                            "ThisInventory",
                            StringComparison.InvariantCultureIgnoreCase
                        ) ? candidate : null;
                    }

                    return null;
                }).FirstOrDefault(it => it is not null);

                filledOnSpawnStatusEffectSpawnItemElement?.SetAttributeValue(ContentXElementAttributes.Identifiers, modification.ContaineeIdentifiers[0]);
            } catch (ArgumentException) {
                Plugin.Logger.LogError(
                    $"{nameof(ContainerModification)}.{nameof(Modifications)} contains {nameof(Entry)} where " +
                    $"{nameof(Entry.ContainerIdentifier)} refers to an {nameof(ItemPrefab)} that is not a valid target: " +
                    $"{modification.ContainerIdentifier}."
                );
            }
        }

        Plugin.Logger.Log($"{nameof(ContainerModification)} applied.");
    }
}