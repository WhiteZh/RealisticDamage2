using System.Collections.Immutable;
using Barotrauma;

namespace RealisticDamage2.Modifications;

internal class WeaponStatModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;
    
    private record Entry(
        String ItemIdentifier,
        Single DamageModifier = 1.0f,
        Single? ChamberTime = null,
        Single UnskilledChamberTimeCoefficient = 1.0f, // won't apply unless ChamberTime is set
        Single? Spread = null,
        Single UnskilledSpreadCoefficient = 1.0f // won't apply unless Spread is set
    );

    private readonly static ImmutableList<Entry> Modifications = [
        new(
            ItemIdentifier: ItemIdentifiers.AssaultRifle,
            Spread: 2.5f,
            UnskilledSpreadCoefficient: 4.0f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.HandCannon,
            DamageModifier: 0.9f,
            Spread: 1.0f,
            UnskilledSpreadCoefficient: 8.0f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.Rifle,
            Spread: 0.5f,
            UnskilledSpreadCoefficient: 4.0f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.Revolver,
            Spread: 2.0f,
            UnskilledSpreadCoefficient: 3.0f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.MachinePistol,
            Spread: 6.0f,
            UnskilledSpreadCoefficient: 2.0f,
            ChamberTime: 0.135f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.Smg,
            Spread: 3.5f,
            UnskilledSpreadCoefficient: 2.0f
        ),
        new(
            ItemIdentifier: ItemIdentifiers.Hmg,
            ChamberTime: 0.125f
        ),
    ];

    public void Go() {
        foreach (var modification in Modifications) {
            ItemPrefab.Prefabs.TryGet(modification.ItemIdentifier, out var itemPrefab);
            if (itemPrefab is null) {
                Plugin.Logger.LogWarning($"{nameof(WeaponStatModification)}: skipping {modification} as {modification.ItemIdentifier} does not exist.");
                continue;
            }

            try {
                var configElement = itemPrefab.ConfigElement ?? throw new ArgumentException();
                var rangedWeaponElement = configElement.GetChildElementIgnoreCase(ContentXElementNames.RangedWeapon) ?? throw new ArgumentException();

                rangedWeaponElement.SetAttributeValue(ContentXElementAttributes.WeaponDamageModifier, $"{modification.DamageModifier:F}");

                if (modification.ChamberTime is { } chamberTime) {
                    var unskilledChamberTime = chamberTime * modification.UnskilledChamberTimeCoefficient;

                    rangedWeaponElement.SetAttributeValue(ContentXElementAttributes.Reload, $"{chamberTime:F}");
                    rangedWeaponElement.SetAttributeValue(ContentXElementAttributes.ReloadNoSkill, $"{unskilledChamberTime:F}");
                }

                if (modification.Spread is { } spread) {
                    var unskilledSpread = spread * modification.UnskilledSpreadCoefficient;

                    rangedWeaponElement.SetAttributeValue(ContentXElementAttributes.Spread, $"{spread:F}");
                    rangedWeaponElement.SetAttributeValue(ContentXElementAttributes.UnskilledSpread, $"{unskilledSpread:F}");
                }
            } catch (ArgumentException e) {
                Plugin.Logger.LogError($"{nameof(WeaponStatModification)}: failed to apply {modification} as it refers to an invalid target.", e);
            }
        }

        Plugin.Logger.Log($"{nameof(WeaponStatModification)} applied.");
    }
}