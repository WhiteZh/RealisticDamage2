using System.Collections.Immutable;
using System.Xml.Linq;
using Barotrauma;
using Microsoft.Xna.Framework;

namespace RealisticDamage2.Modifications;

internal class WeaponReloadModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;

    private record Entry(
        String ItemIdentifier,
        Single ReloadTime,
        Single? ReloadingAimAngle = null,
        Vector2? ReloadingAimPosition = null,
        Single? ReloadingHoldAngle = null,
        Vector2? ReloadingHoldPosition = null,
        Single? ReloadedAimAngle = null,
        Vector2? ReloadedAimPosition = null,
        Single? ReloadedHoldAngle = null,
        Vector2? ReloadedHoldPosition = null,
        Vector2? Handle1 = null,
        Vector2? Handle2 = null,
        ImmutableList<WeaponSlot>? Slots = null
    );

    private readonly static ImmutableList<Entry> Modifications = [
        new(
            ItemIdentifier: ItemIdentifiers.NuclearGun,
            ReloadTime: 1.2f,
            ReloadingAimAngle: 45.0f,
            ReloadingAimPosition: new(35.0f, 10.0f)
        ),
        new(
            ItemIdentifier: ItemIdentifiers.StunGun,
            ReloadTime: 1.2f,
            ReloadingAimAngle: 45.0f,
            ReloadingAimPosition: new(35.0f, 0.0f),
            ReloadingHoldPosition: new(25.0f, -20.0f)
        ),
        new(
            ItemIdentifier: ItemIdentifiers.ScrapCannon,
            ReloadTime: 1.8f,
            ReloadingAimAngle: 45.0f,
            ReloadingAimPosition: new(35.0f, 10.0f),
            ReloadedAimPosition: new(45, -5)
        ),
    ];

    // Note: Vector2.X decreases => towards character, Vector2.Y decreases => downwards
    private readonly static Vector2 ReloadingAimPositionToReloadingHoldPositionOffset = new(-5.0f, -30.0f);

    public void Go() {
        foreach (var modification in Modifications) {
            ItemPrefab.Prefabs.TryGet(modification.ItemIdentifier, out var itemPrefab);
            if (itemPrefab is null) {
                Plugin.Logger.LogWarning($"{nameof(WeaponReloadModification)}: skipping {modification} as {modification.ItemIdentifier} does not exist.");
                continue;
            }

            try {
                var configElement = itemPrefab.ConfigElement ?? throw new ArgumentException();
                var holdableElement = configElement.GetChildElementIgnoreCase(ContentXElementNames.Holdable) ?? throw new ArgumentException();
                var itemContainerElement = configElement.GetChildElementIgnoreCase(ContentXElementNames.ItemContainer) ?? throw new ArgumentException();
                var containableElement = itemContainerElement.GetChildElementIgnoreCase(ContentXElementNames.Containable) ?? throw new ArgumentException();

                var reloadedAimAngle = modification.ReloadedAimAngle
                                       ?? holdableElement.GetAttribute(ContentXElementAttributes.AimAngle)?.Value.TryToSingle()
                                       ?? 0.0f;
                var reloadedAimPosition = modification.ReloadedAimPosition
                                          ?? holdableElement.GetAttribute(ContentXElementAttributes.AimPosition)?.Value.TryToVector2FromXmlRepresentation()
                                          ?? new(0.0f, 0.0f);
                var reloadedHoldAngle = modification.ReloadedHoldAngle
                                        ?? holdableElement.GetAttribute(ContentXElementAttributes.HoldAngle)?.Value.TryToSingle()
                                        ?? 0.0f;
                var reloadedHoldPosition = modification.ReloadedHoldPosition
                                           ?? holdableElement.GetAttribute(ContentXElementAttributes.HoldPosition)?.Value.TryToVector2FromXmlRepresentation()
                                           ?? new(0.0f, 0.0f);
                var reloadingAimAngle = modification.ReloadingAimAngle ?? reloadedAimAngle;
                var reloadingAimPosition = modification.ReloadingAimPosition ?? reloadedAimPosition;
                var reloadingHoldAngle = modification.ReloadingHoldAngle ?? reloadingAimAngle;
                var reloadingHoldPosition = modification.ReloadingHoldPosition ?? reloadingAimPosition + ReloadingAimPositionToReloadingHoldPositionOffset;

                holdableElement.SetAttributeValue(ContentXElementAttributes.AimAngle, $"{reloadedAimAngle:F}");
                holdableElement.SetAttributeValue(ContentXElementAttributes.AimPosition, reloadedAimPosition.ToXmlRepresentation());
                holdableElement.SetAttributeValue(ContentXElementAttributes.HoldAngle, $"{reloadedHoldAngle:F}");
                holdableElement.SetAttributeValue(ContentXElementAttributes.HoldPosition, reloadedHoldPosition.ToXmlRepresentation());

                containableElement.Element.Add(new XElement(
                    name: ContentXElementNames.StatusEffect,
                    new XAttribute(ContentXElementAttributes.AllowAccess, "false"),
                    new XAttribute(ContentXElementAttributes.AimAngle, $"{reloadingAimAngle:F}"),
                    new XAttribute(ContentXElementAttributes.AimPosition, reloadingAimPosition.ToXmlRepresentation()),
                    new XAttribute(ContentXElementAttributes.Condition, "0"),
                    new XAttribute(ContentXElementAttributes.Delay, "0.01"),
                    new XAttribute(ContentXElementAttributes.HoldAngle, $"{reloadingHoldAngle:F}"),
                    new XAttribute(ContentXElementAttributes.HoldPosition, reloadingHoldPosition.ToXmlRepresentation()),
                    new XAttribute(ContentXElementAttributes.SetValue, "true"),
                    new XAttribute(ContentXElementAttributes.Target, "This"),
                    new XAttribute(ContentXElementAttributes.Type, "OnInserted"),
                    new XElement(
                        name: ContentXElementNames.Conditional,
                        new XAttribute(ContentXElementAttributes.IsPlayer, "true"),
                        new XAttribute(ContentXElementAttributes.TargetContainer, "true")
                    )
                ));
                containableElement.Element.Add(new XElement(
                    name: ContentXElementNames.StatusEffect,
                    new XAttribute(ContentXElementAttributes.AllowAccess, "true"),
                    new XAttribute(ContentXElementAttributes.AimAngle, $"{reloadedAimAngle:F}"),
                    new XAttribute(ContentXElementAttributes.AimPosition, reloadedAimPosition.ToXmlRepresentation()),
                    new XAttribute(ContentXElementAttributes.Condition, "100"),
                    new XAttribute(ContentXElementAttributes.Delay, $"{modification.ReloadTime:F}"),
                    new XAttribute(ContentXElementAttributes.HoldAngle, $"{reloadedHoldAngle:F}"),
                    new XAttribute(ContentXElementAttributes.HoldPosition, reloadedHoldPosition.ToXmlRepresentation()),
                    new XAttribute(ContentXElementAttributes.SetValue, "true"),
                    new XAttribute(ContentXElementAttributes.Target, "This"),
                    new XAttribute(ContentXElementAttributes.Type, "OnInserted"),
                    new XElement(
                        name: ContentXElementNames.Conditional,
                        new XAttribute(ContentXElementAttributes.IsPlayer, "true"),
                        new XAttribute(ContentXElementAttributes.TargetContainer, "true")
                    )
                ));

                if (modification.Handle1 is not null) {
                    throw new NotImplementedException();
                }
                if (modification.Handle2 is not null) {
                    throw new NotImplementedException();
                }
                if (modification.Slots is not null) {
                    throw new NotImplementedException();
                }
            } catch (ArgumentException e) {
                Plugin.Logger.LogError($"{nameof(WeaponReloadModification)}: failed to apply {modification} as it refers to an invalid target.", e);
            }
        }

        Plugin.Logger.Log($"{nameof(WeaponReloadModification)} applied.");
    }
}