using System.Collections.Immutable;
using System.Xml.Linq;
using Barotrauma;

namespace RealisticDamage2.Modifications;

internal class ProjectileModification(Plugin plugin) {
    public readonly Plugin Plugin = plugin;

    private record AfflictionEntry(String Identifier, Single Strength, Boolean? MultiplyByMaxVitality = null);

    private record ExplosionEntry(
        Single? BallastFloraDamage = null,
        Single? Force = null,
        Single? ItemDamage = null,
        Single? Penetration = null,
        Single? Range = null,
        Single? SeverLimbsProbability = null,
        Single? StructureDamage = null,
        ImmutableList<AfflictionEntry>? Afflictions = null // delete existing then add
    );

    private record SpawnItemEntry(
        String SpawnItemIdentifier, // use this to locate
        Int32? Count = null,
        Single? AimSpread = null
    );

    private record Entry(
        String ItemIdentifier,
        Single? ItemDamage = null,
        Single? Penetration = null,
        Single? SeverLimbsProbability = null,
        Single? StructureDamage = null,
        Single? TargetForce = null,
        ImmutableList<AfflictionEntry>? Afflictions = null, // delete existing then add
        ImmutableList<ExplosionEntry>? Explosions = null, // ordered modification
        ImmutableList<SpawnItemEntry>? SpawnItems = null
    );

    private readonly static ImmutableList<Entry> Modifications = [
        #region chaingun.xml

        // .50 Subsonic round.
        // Although less deadly, they travel further in the water of Europa.
        new(
            ItemIdentifier: ItemIdentifiers.ChainGunBolt,
            ItemDamage: 12.0f,
            Penetration: 0.1f,
            // SeverLimbsProbability: 0.1f,
            StructureDamage: 10.0f,
            Afflictions: [
                new(AfflictionIdentifiers.GunshotWound, 35.0f),
                new(AfflictionIdentifiers.Bleeding, 21.0f),
                new(AfflictionIdentifiers.Stun, 0.5f),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.ChainGunBoltPhysicorium,
            ItemDamage: 18.0f,
            Penetration: 0.2f,
            // SeverLimbsProbability: 0.2f,
            StructureDamage: 20.0f,
            // TargetForce: 50.0f,
            Afflictions: [
                new(AfflictionIdentifiers.GunshotWound, 55.0f),
                new(AfflictionIdentifiers.Bleeding, 21.0f),
                new(AfflictionIdentifiers.Stun, 1.0f),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.ChainGunBoltShredder,
            ItemDamage: 18.0f,
            Penetration: 0.4f,
            // SeverLimbsProbability: 0.3f,
            StructureDamage: 25.0f,
            Afflictions: [
                new(AfflictionIdentifiers.GunshotWound, 35.0f),
                new(AfflictionIdentifiers.Bleeding, 33.0f),
                new(AfflictionIdentifiers.Stun, 1.0f),
            ]
        ),

        #endregion

        #region coilgun.xml

        // Instead of a solid bar of metal, general purpose coilgun bolts are structurally similar to honeycombs.
        // Near the tip of each of them exists a spherical cavity as an intentional structural weak point.
        // When a bolt contacts any surface, it fragments and expands.
        // Due to their length, these bolts often provide superior terminal ballistics than your M885A1, at the cost of armor-defeating capability and cover-penetration.
        // Additionally, their honeycomb-like structure makes them rather material-efficient and relatively lightweight.
        new(
            ItemIdentifier: ItemIdentifiers.CoilGunBolt,
            ItemDamage: 10.0f,
            Penetration: 0.1f,
            // SeverLimbsProbability: 0.25f,
            StructureDamage: 8.0f,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 50.0f),
                new(AfflictionIdentifiers.Bleeding, 35.0f),
                new(AfflictionIdentifiers.Stun, 0.2f),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.PhysicoriumBolt,
            ItemDamage: 15.0f,
            Penetration: 0.2f,
            // SeverLimbsProbability: 0.5f,
            StructureDamage: 12.0f,
            // TargetForce: 50.0f,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 80.0f),
                new(AfflictionIdentifiers.Bleeding, 35.0f),
                new(AfflictionIdentifiers.Stun, 0.4f),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.CoilGunBoltExplosive,
            ItemDamage: 10.0f,
            Penetration: 0.1f,
            // SeverLimbsProbability: 0.25f,
            StructureDamage: 10.0f,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 12.0f),
                new(AfflictionIdentifiers.Bleeding, 8.0f),
                new(AfflictionIdentifiers.Stun, 0.56f),
            ],
            Explosions: [
                new(
                    // Force: 10.0f,
                    ItemDamage: 250.0f,
                    // Range: 300.0f,
                    // SeverLimbsProbability: 0.25f,
                    StructureDamage: 6.0f,
                    Afflictions: [
                        new(AfflictionIdentifiers.ExplosionDamage, 24.0f),
                        new(AfflictionIdentifiers.Bleeding, 16.0f),
                        new(AfflictionIdentifiers.Stun, 1.12f),
                    ]
                ),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.CoilGunBoltPiercing,
            ItemDamage: 10.0f,
            Penetration: 0.8f,
            // SeverLimbsProbability: 0.1f,
            StructureDamage: 35.0f,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 30.0f),
                new(AfflictionIdentifiers.Bleeding, 60.0f),
                new(AfflictionIdentifiers.Stun, 0.1f),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.CoilGunHarpoon,
            ItemDamage: 10.0f,
            Penetration: 0.0f,
            // SeverLimbsProbability: 0.1f,
            StructureDamage: 25.0f,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 30),
                new(AfflictionIdentifiers.Bleeding, 60),
                new(AfflictionIdentifiers.Stun, 0.1f),
            ]
        ),

        #endregion

        #region pulselaser.xml

        new(
            ItemIdentifier: ItemIdentifiers.PulseLaserBolt,
            ItemDamage: 25,
            Penetration: 0.1f,
            // SeverLimbsProbability: 1.0f,
            StructureDamage: 50,
            // TargetForce: 100,
            Afflictions: [
                new(AfflictionIdentifiers.Burn, 300),
                new(AfflictionIdentifiers.Stun, 3),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.PulseLaserBoltTriLaser,
            ItemDamage: 17,
            Penetration: 0.1f,
            // SeverLimbsProbability: 1.0f,
            StructureDamage: 37.5f,
            // TargetForce: 70,
            Afflictions: [
                new(AfflictionIdentifiers.Burn, 225),
                new(AfflictionIdentifiers.Stun, 2.25f),
            ]
        ),

        #endregion

        #region railgun.xml

        new(
            ItemIdentifier: ItemIdentifiers.RailgunShell,
            ItemDamage: 100,
            Penetration: 0.5f,
            // SeverLimbsProbability: 2.5f,
            StructureDamage: 150,
            // TargetForce: 350,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 300),
                new(AfflictionIdentifiers.Bleeding, 30),
                new(AfflictionIdentifiers.Stun, 9),
            ],
            Explosions: [
                new(
                    // BallastFloraDamage: 200,
                    // Force: 100.0f,
                    ItemDamage: 200,
                    Penetration: 0.7f,
                    // Range: 1150.0f,
                    // SeverLimbsProbability: 5,
                    StructureDamage: 400,
                    Afflictions: [
                        new(AfflictionIdentifiers.ExplosionDamage, 350),
                        new(AfflictionIdentifiers.Bleeding, 100),
                        new(AfflictionIdentifiers.Stun, 15),
                    ]
                ),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.RailgunShellReducedDmg,
            ItemDamage: 100,
            Penetration: 0.4f,
            // SeverLimbsProbability: 0.8f,
            StructureDamage: 100,
            // TargetForce: 300,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 150),
                new(AfflictionIdentifiers.Bleeding, 30),
                new(AfflictionIdentifiers.Stun, 6),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.NuclearShell,
            ItemDamage: 50,
            Penetration: 0.6f,
            // SeverLimbsProbability: 5,
            StructureDamage: 100,
            // TargetForce: 1000,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 250),
                new(AfflictionIdentifiers.Bleeding, 50),
                new(AfflictionIdentifiers.Stun, 15),
            ],
            Explosions: [
                new(
                    // BallastFloraDamage: 1000,
                    // Force: 50.0f,
                    ItemDamage: 1000,
                    Penetration: 0.6f,
                    // Range: 1500,
                    // SeverLimbsProbability: 2,
                    StructureDamage: 600,
                    Afflictions: [
                        new(AfflictionIdentifiers.ExplosionDamage, 2000),
                        new(AfflictionIdentifiers.Burn, 1000),
                        new(AfflictionIdentifiers.RadiationSickness, 200),
                        new(AfflictionIdentifiers.Bleeding, 40),
                        new(AfflictionIdentifiers.Stun, 30),
                    ]
                ),
                new(
                    // Force: 0.0f,
                    // Range: 2000,
                    Afflictions: [
                        new(AfflictionIdentifiers.Emp, 50, MultiplyByMaxVitality: true),
                    ]
                ),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.AlienShell,
            ItemDamage: 150,
            Penetration: 0.6f,
            StructureDamage: 150,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 450),
                new(AfflictionIdentifiers.Bleeding, 45),
                new(AfflictionIdentifiers.Stun, 15),
            ],
            Explosions: [
                new(
                    ItemDamage: 200,
                    Penetration: 0.8f,
                    StructureDamage: 600,
                    Afflictions: [
                        new(AfflictionIdentifiers.ExplosionDamage, 700),
                        new(AfflictionIdentifiers.Bleeding, 200),
                        new(AfflictionIdentifiers.Stun, 15),
                    ]
                )
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.AlienShellReducedDmg,
            ItemDamage: 100,
            Penetration: 0.5f,
            StructureDamage: 100,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 240),
                new(AfflictionIdentifiers.Bleeding, 45),
                new(AfflictionIdentifiers.Stun, 12),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.RailgunCanisterShellPellet,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 100),
                new(AfflictionIdentifiers.Bleeding, 40),
                new(AfflictionIdentifiers.Stun, 4),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.RailgunHarpoon,
            Afflictions: [
                new(AfflictionIdentifiers.Laceration, 200),
                new(AfflictionIdentifiers.Bleeding, 200),
                new(AfflictionIdentifiers.Stun, 3),
            ]
        ),

        #endregion

        #region flakcannon.xml

        // new(
        //     ItemIdentifier: ItemIdentifiers.FlakShrapnel,
        //     Afflictions: [
        //         new(AfflictionIdentifiers.Laceration, 28),
        //         new(AfflictionIdentifiers.Bleeding, 15),
        //         new(AfflictionIdentifiers.Stun, 0.4f),
        //     ]
        // ),
        new(
            ItemIdentifier: ItemIdentifiers.FlakBolt,
            ItemDamage: 15,
            Penetration: 0.1f,
            StructureDamage: 30,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 70),
                new(AfflictionIdentifiers.Bleeding, 20),
                new(AfflictionIdentifiers.Stun, 4),
            ],
            SpawnItems: [
                new(
                    SpawnItemIdentifier: ItemIdentifiers.FlakShrapnel,
                    Count: 44
                ),
            ]
        ),
        // new(
        //     ItemIdentifier: ItemIdentifiers.FlakShrapnelDirectional,
        //     Afflictions: [
        //         new(AfflictionIdentifiers.Laceration, 60),
        //         new(AfflictionIdentifiers.Bleeding, 40),
        //         new(AfflictionIdentifiers.Stun, 4),
        //     ]
        // ),
        new(
            ItemIdentifier: ItemIdentifiers.FlakBoltDirectional,
            ItemDamage: 15,
            Penetration: 0.1f,
            StructureDamage: 30,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 70),
                new(AfflictionIdentifiers.Bleeding, 20),
                new(AfflictionIdentifiers.Stun, 4),
            ],
            SpawnItems: [
                new(
                    SpawnItemIdentifier: ItemIdentifiers.FlakShrapnelDirectional,
                    Count: 20
                ),
            ]
        ),
        // new(
        //     ItemIdentifier: ItemIdentifiers.FlakShrapnelPhysicorium,
        //     Afflictions: [
        //         new(AfflictionIdentifiers.Laceration, 76),
        //         new(AfflictionIdentifiers.Bleeding, 16),
        //         new(AfflictionIdentifiers.Stun, 0.4f),
        //     ]
        // ),
        new(
            ItemIdentifier: ItemIdentifiers.FlakBoltPhysicorium,
            ItemDamage: 15,
            Penetration: 0.1f,
            StructureDamage: 30,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 120),
                new(AfflictionIdentifiers.Bleeding, 30),
                new(AfflictionIdentifiers.Stun, 4),
            ],
            SpawnItems: [
                new(
                    SpawnItemIdentifier: ItemIdentifiers.FlakShrapnelPhysicorium,
                    Count: 24
                ),
            ]
        ),
        new(
            ItemIdentifier: ItemIdentifiers.FlakBoltExplosive,
            ItemDamage: 15,
            Penetration: 0.1f,
            StructureDamage: 30,
            Afflictions: [
                new(AfflictionIdentifiers.ExplosionDamage, 70),
                new(AfflictionIdentifiers.Bleeding, 20),
                new(AfflictionIdentifiers.Stun, 4),
            ],
            SpawnItems: [
                new(
                    SpawnItemIdentifier: ItemIdentifiers.FlakShrapnelExplosive,
                    Count: 16
                ),
            ]
        ),

        #endregion
    ];

    public void Go() {
        foreach (var modification in Modifications) {
            try {
                ItemPrefab.Prefabs.TryGet(modification.ItemIdentifier, out var itemPrefab);
                if (itemPrefab is null) {
                    Plugin.Logger.LogWarning($"{nameof(ProjectileModification)}: skipping {modification} as {modification.ItemIdentifier} does not exist.");
                    continue;
                }
                var configElement = itemPrefab.ConfigElement ?? throw new ArgumentException();
                var projectileElement = configElement.GetChildElementIgnoreCase(ContentXElementNames.Projectile) ?? throw new ArgumentException($"{ContentXElementNames.Projectile} element not found.");

                var attackElement = projectileElement.GetChildElementIgnoreCase(ContentXElementNames.Attack);
                if (modification.ItemDamage is not null) {
                    var itemDamage = modification.ItemDamage.Value;

                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    attackElement.SetAttributeValue(ContentXElementAttributes.ItemDamage, $"{itemDamage:F}");
                }
                if (modification.Penetration is not null) {
                    var penetration = modification.Penetration.Value;

                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    attackElement.SetAttributeValue(ContentXElementAttributes.Penetration, $"{penetration:F}");
                }
                if (modification.SeverLimbsProbability is not null) {
                    var severLimbsProbability = modification.SeverLimbsProbability.Value;

                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    attackElement.SetAttributeValue(ContentXElementAttributes.SeverLimbsProbability, $"{severLimbsProbability:F}");
                }
                if (modification.StructureDamage is not null) {
                    var structureDamage = modification.StructureDamage.Value;

                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    attackElement.SetAttributeValue(ContentXElementAttributes.StructureDamage, $"{structureDamage:F}");
                }
                if (modification.TargetForce is not null) {
                    var targetForce = modification.TargetForce.Value;

                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    attackElement.SetAttributeValue(ContentXElementAttributes.TargetForce, $"{targetForce:F}");
                }
                if (modification.Afflictions is not null) {
                    if (attackElement is null) {
                        throw new ArgumentException($"{ContentXElementNames.Attack} element not found.");
                    }

                    foreach (
                        var afflictionElement in
                        attackElement.Elements()
                            .Where(element => String.Equals(
                                element.Name.ToString(),
                                ContentXElementNames.Affliction,
                                StringComparison.InvariantCultureIgnoreCase
                            ))
                    ) {
                        afflictionElement.Remove();
                    }

                    foreach (var affliction in modification.Afflictions) {
                        var xEle = new XElement(
                            name: ContentXElementNames.Affliction,
                            new XAttribute(ContentXElementAttributes.Identifier, affliction.Identifier),
                            new XAttribute(ContentXElementAttributes.Strength, affliction.Strength)
                        );

                        if (affliction.MultiplyByMaxVitality is not null) {
                            xEle.Add(new XAttribute(ContentXElementAttributes.MultiplyByMaxVitality, affliction.MultiplyByMaxVitality.Value));
                        }

                        attackElement.Element.Add(xEle);
                    }
                }
                if (modification.Explosions is not null) {
                    var explosionStatusEffect = GetExplosionStatusEffect(projectileElement) ?? throw new ArgumentException("Explosion status effect not found.");
                    var explosionElements = explosionStatusEffect.Elements()
                        .Where(element => String.Equals(
                            element.Name.ToString(),
                            ContentXElementNames.Explosion,
                            StringComparison.InvariantCultureIgnoreCase
                        ))
                        .ToImmutableList();

                    if (explosionElements.Count != modification.Explosions.Count) {
                        throw new ArgumentException("Explosion element count mismatch.");
                    }

                    foreach (var (explosion, explosionElement) in Enumerable.Zip(modification.Explosions, explosionElements)) {
                        if (explosion.BallastFloraDamage is not null) {
                            var ballastFloraDamage = explosion.BallastFloraDamage.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.BallastFloraDamage, $"{ballastFloraDamage:F}");
                        }

                        if (explosion.Force is not null) {
                            var force = explosion.Force.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.Force, $"{force:F}");
                        }

                        if (explosion.ItemDamage is not null) {
                            var itemDamage = explosion.ItemDamage.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.ItemDamage, $"{itemDamage:F}");
                        }

                        if (explosion.Penetration is not null) {
                            var penetration = explosion.Penetration.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.Penetration, $"{penetration:F}");
                        }

                        if (explosion.Range is not null) {
                            var range = explosion.Range.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.Range, $"{range:F}");
                        }

                        if (explosion.SeverLimbsProbability is not null) {
                            var severLimbsProbability = explosion.SeverLimbsProbability.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.SeverLimbsProbability, $"{severLimbsProbability:F}");
                        }

                        if (explosion.StructureDamage is not null) {
                            var structureDamage = explosion.StructureDamage.Value;

                            explosionElement.SetAttributeValue(ContentXElementAttributes.StructureDamage, $"{structureDamage:F}");
                        }

                        if (explosion.Afflictions is not null) {
                            foreach (
                                var afflictionElement in
                                explosionElement.Elements()
                                    .Where(element => String.Equals(
                                        element.Name.ToString(),
                                        ContentXElementNames.Affliction,
                                        StringComparison.InvariantCultureIgnoreCase
                                    ))
                            ) {
                                afflictionElement.Remove();
                            }

                            foreach (var affliction in explosion.Afflictions) {
                                var xEle = new XElement(
                                    name: ContentXElementNames.Affliction,
                                    new XAttribute(ContentXElementAttributes.Identifier, affliction.Identifier),
                                    new XAttribute(ContentXElementAttributes.Strength, affliction.Strength)
                                );

                                if (affliction.MultiplyByMaxVitality is not null) {
                                    xEle.Add(new XAttribute(ContentXElementAttributes.MultiplyByMaxVitality, affliction.MultiplyByMaxVitality.Value));
                                }

                                explosionElement.Element.Add(xEle);
                            }
                        }
                    }
                }
                if (modification.SpawnItems is not null) {
                    var spawnItemElements = projectileElement.Elements()
                        .Where(element => String.Equals(element.Name.ToString(), ContentXElementNames.StatusEffect, StringComparison.InvariantCultureIgnoreCase))
                        .SelectMany<ContentXElement, ContentXElement>(element => element.GetChildElementsIgnoreCase(ContentXElementNames.SpawnItem))
                        .ToImmutableList();

                    foreach (var spawnItemModification in modification.SpawnItems) {
                        var candidates = spawnItemElements
                            .Where(element => element.GetAttribute(ContentXElementAttributes.Identifier)?.Value.ToString() == spawnItemModification.SpawnItemIdentifier)
                            .ToImmutableList();

                        switch (candidates.Count) {
                            case 0:
                                throw new ArgumentException($"No {ContentXElementNames.SpawnItem} element candidate found for {spawnItemModification}.");
                            case > 1:
                                throw new ArgumentException($"Multiple {ContentXElementNames.SpawnItem} element candidates found for {spawnItemModification}.");
                        }

                        var candidate = candidates[0];
                        if (spawnItemModification.AimSpread is not null) {
                            candidate.SetAttributeValue(ContentXElementAttributes.AimSpread, $"{spawnItemModification.AimSpread.Value:F}");
                        }
                        if (spawnItemModification.Count is not null) {
                            candidate.SetAttributeValue(ContentXElementAttributes.Count, spawnItemModification.Count.Value.ToString());
                        }
                    }
                }
            } catch (ArgumentException e) {
                Plugin.Logger.LogError($"{nameof(ProjectileModification)}: failed to apply {modification} as it refers to an invalid target. {e.Message}", e);
            }
        }
        Plugin.Logger.Log($"{nameof(ProjectileModification)} applied.");
    }

    /// <returns>StatusEffect element if found exactly once; null otherwise.</returns>
    /// <exception cref="ArgumentException">When <paramref name="projectileElement"/> is not Projectile.</exception>
    private static ContentXElement? GetExplosionStatusEffect(ContentXElement projectileElement) {
        if (!String.Equals(projectileElement.Name.ToString(), ContentXElementNames.Projectile, StringComparison.InvariantCultureIgnoreCase)) {
            throw new ArgumentException($"Argument {nameof(projectileElement)} is not an {ContentXElementNames.Projectile} element.");
        }

        var candidates = projectileElement.Elements()
            .Where(element => String.Equals(element.Name.ToString(), ContentXElementNames.StatusEffect, StringComparison.InvariantCultureIgnoreCase))
            .Where(element => element.GetChildElementIgnoreCase(ContentXElementNames.Explosion) is not null)
            .ToList();

        return candidates.Count == 1 ? candidates[0] : null;
    }
}