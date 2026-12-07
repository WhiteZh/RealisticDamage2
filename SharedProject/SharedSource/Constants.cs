namespace RealisticDamage2;

public static class EventNames {
    public const String CharacterGiveJobItems = "character.giveJobItems";
    public const String CharacterCreated = "character.created";
    public const String CharacterApplyDamage = "character.applyDamage";
}

public static class AfflictionIdentifiers {
    public const String InternalDamage = "internaldamage";
    public const String BluntTrauma = "blunttrauma";
    public const String Laceration = "lacerations";
    public const String BiteWounds = "bitewounds";
    public const String GunshotWound = "gunshotwound";
    public const String OrganDamage = "organdamage";
    public const String ExplosionDamage = "explosiondamage";

    public const String Bleeding = "bleeding";
    public const String Stun = "stun";
    public const String Burn = "burn";
    public const String RadiationSickness = "radiationsickness";
    public const String Emp = "emp";

    public const String NeurotraumaLuaLess = "luabotomy";
}

public static class ItemIdentifiers {
    public const String HandCannon = "handcannon";
    public const String Rifle = "rifle";
    public const String NuclearGun = "nucleargun";
    public const String AssaultRifle = "assaultrifle";
    public const String Revolver = "revolver";
    public const String MachinePistol = "machinepistol";
    public const String Smg = "smg";
    public const String Hmg = "hmg";
    public const String DeadeyeCarbine = "smgunique";
    public const String StunGun = "stungun";
    public const String ScrapCannon = "scrapcannon";

    public const String HmgMagazine = "hmgmagazine";

    public const String AssaultRifleRound = "assaultrifleround";
    public const String SmgRound = "smground";
    public const String DepletedFuelBolt = "depletedfuelbolt";
    public const String NuclearGunBolt = "nucleargunbolt";
    public const String HandCannonRound = "handcannonround";
    public const String RifleBullet = "riflebullet";
    public const String RevolverRound = "revolverround";

    public const String ChainGunBolt = "chaingunbolt";
    public const String ChainGunBoltPhysicorium = "chaingunboltphysicorium";
    public const String ChainGunBoltShredder = "chaingunboltshredder";

    public const String NotSuppressor = "notsuppressor";

    public const String CoilGunBolt = "coilgunbolt";
    public const String CoilGunBoltExplosive = "coilgunboltexplosive";
    public const String CoilGunBoltPiercing = "coilgunboltpiercing";
    public const String CoilGunHarpoon = "coilgunharpoon";
    public const String PhysicoriumBolt = "physicoriumbolt";

    public const String FlakBolt = "flakbolt";
    public const String FlakShrapnel = "flakshrapnel";
    public const String FlakBoltDirectional = "flakboltdirectional";
    public const String FlakShrapnelDirectional = "flakshrapneldirectional";
    public const String FlakBoltExplosive = "flakboltexplosive";
    public const String FlakShrapnelExplosive = "flakshrapnelexplosive";
    public const String FlakBoltPhysicorium = "flakboltphysicorium";
    public const String FlakShrapnelPhysicorium = "flakshrapnelphysicorium";

    public const String PulseLaserBolt = "pulselaserbolt";
    public const String PulseLaserBoltTriLaser = "pulselaserbolttrilaser";

    public const String AlienShell = "alienshell";
    public const String AlienShellReducedDmg = "alienshell_reduceddmg";
    public const String NuclearShell = "nuclearshell";
    public const String RailgunCanisterShell = "railguncanistershell";
    public const String RailgunCanisterShellPellet = "railguncanistershellpellet";
    public const String RailgunHarpoon = "railgunharpoon";
    public const String RailgunShell = "railgunshell";
    public const String RailgunShellReducedDmg = "railgunshell_reduceddmg";

    public const String EkAlienRifle = "ek_alienrifle";
    public const String EkBattleRifle = "ek_battlerifle";
    public const String EkBeastSsl = "ek_beast_ssl";
    public const String EkSslRound = "ek_ssl_round";
    public const String EkDartGun = "ek_dartgun";
    public const String EkDoubleShotgun = "ek_double_shotgun";
    public const String EkDrumLmg = "ek_drumlmg";
    public const String EkDrumLmgAlienRound = "ek_drumlmg_alienround";
    public const String EkDrumLmgRound = "ek_drumlmg_round";
    public const String EkFlameThrower = "ek_flamethrower";
    public const String EkFlareGun = "ek_flaregun";
    public const String EkGaussPistol = "ek_gausspistol";
    public const String EkGaussRifle = "ek_gaussrifle";
    public const String EkHandgun = "ek_handgun";
    public const String EkHandgunAlienRound = "ek_handgun_alienround";
    public const String EkHandgunRiotRound = "ek_handgun_riot_round";
    public const String EkHandgunRound = "ek_handgun_round";
    public const String EkLaserPistol = "ek_laserpistol";
    public const String EkLaserPistolRound = "ek_laserpistol_round";
    public const String EkLaserRifle = "ek_laserrifle";
    public const String EkLaserRifleRound = "ek_laserrifle_round";
    public const String EkMicroDartGun = "ek_micro_dartgun";
    public const String EkMiniSmg = "ek_mini_smg";
    public const String EkMiniSmgAlienMag = "ek_mini_smg_alienmag";
    public const String EkMiniSmgMag = "ek_mini_smg_mag";
    public const String EkMiniSmgRiotMag = "ek_mini_smg_riot_mag";
    public const String EkPipeRifle = "ek_piperifle";
    public const String EkPipeRound = "ek_piperound";
    public const String EkPipeRoundAlien = "ek_piperound_alien";
    public const String EkRevolver = "ek_revolver";
    public const String EkRevolverAmmo = "ek_revolverammo";
    public const String EkRevolverAmmoPhysicorium = "ek_revolverammo_physicorium";
    public const String EkRevolverAmmoRiot = "ek_revolverammo_riot";
    public const String EkRocketLauncher = "ek_rocketlauncher";
    public const String EkSmg = "ek_smg";
    public const String EkSmgAlienRound = "ek_smg_alienround";
    public const String EkSmgRound = "ek_smg_round";
    public const String EkTacticalShotgun = "ek_tactical_shotgun";
    public const String EkTazer = "ek_tazer";
    public const String EkTorpedoRifle = "ek_torpedorifle";

    public const String EkChainGunBoltExplosive = "ek_chaingunboltexplosive";
    public const String EkChainGunBoltHeavy = "ek_chaingunboltheavy";
    public const String EkCoilGunBoltLaser = "ek_coilgunbolt_laser";
    public const String EkCoilGunBoltHeavy = "ek_coilgunboltheavy";
    public const String EkCoilGunBoltHighVelocity = "ek_coilgunbolthighvelocity";
    public const String EkPulseLaserPlasmaBolt = "ek_pulselaserplasmabolt";
    public const String EkRailgunFlechettePellet = "ek_railgun_flechette_pellet";
    public const String EkRailgunHalfShell = "ek_railgun_halfshell";
    public const String EkRailgunHalfShellAlien = "ek_railgun_halfshell_alien";
    public const String EkRailgunHalfshellPiercingSlug = "ek_railgun_halfshell_piercingslug";
    public const String EkRailShellArmorPiercing = "ek_railshell_armorpiercing";
    public const String EkRailShellChaff = "ek_railshell_chaff";
    public const String EkRailShellDecoy = "ek_railshell_decoy";
    public const String EkRailShellFlak = "ek_railshell_flak";
    public const String EkRailShellFlakSmartFuse = "ek_railshell_flak_smartfuse";
    public const String EkRailShellFlare = "ek_railshell_flare";
    public const String EkRailShellFlechette = "ek_railshell_flechette";
    public const String EkRailShellFusion = "ek_railshell_fusion";
    public const String EkRailShellFusionSmartFuse = "ek_railshell_fusion_smartfuse";
    public const String EkRailShellHighVelocity = "ek_railshell_highvelocity";
    public const String EkRailShellHoming = "ek_railshell_homing";
    public const String EkRailShellHyperVelocity = "ek_railshell_hypervelocity";
    public const String EkRailShellIncendiary = "ek_railshell_incendiary";
    public const String EkRailShellNuclearDecoy = "ek_railshell_nucleardecoy";
    public const String EkRailShellNuclearHoming = "ek_railshell_nuclearhoming";
    public const String EkRailShellPiercingSlug = "ek_railshell_piercingslug";
    public const String EkRailShellUltraVelocity = "ek_railshell_ultravelocity";
    public const String EkgunneryAutocannonArmorPiercingRound = "ekgunnery_autocannonarmorpiercinground";
    public const String EkgunneryAutocannonExplosiveRound = "ekgunnery_autocannonexplosiveround";
    public const String EkgunneryAutocannonFlakRound = "ekgunnery_autocannonflakround";
    public const String EkgunneryAutocannonFlakRoundSmartFuse = "ekgunnery_autocannonflakround_smartfuse";
    public const String EkgunneryAutocannonFlareRound = "ekgunnery_autocannonflareround";
    public const String EkgunneryAutocannonFlechetteRound = "ekgunnery_autocannonflechetteround";
    public const String EkgunneryAutocannonPhysicoriumRound = "ekgunnery_autocannonphysicoriumround";
    public const String EkgunneryAutocannonPiercingRound = "ekgunnery_autocannonpiercinground";
    public const String EkgunneryAutocannonRound = "ekgunnery_autocannonround";
    public const String EkgunneryChaingunPhysicoriumRound = "ekgunnery_chaingunphysicoriumround";
    public const String EkgunneryChaingunPiercingExplosiveRound = "ekgunnery_chaingunpiercingexplosiveround";
    public const String EkgunneryChaingunPiercingRound = "ekgunnery_chaingunpiercinground";
    public const String EkgunneryChaingunRound = "ekgunnery_chaingunround";
    public const String EkgunneryHeavyRailgunBoardingShell = "ekgunnery_heavyrailgunboardingshell";
    public const String EkgunneryHeavyRailgunFlechettePellet = "ekgunnery_heavyrailgunflechettepellet";
    public const String EkgunneryHeavyRailgunFlechetteShell = "ekgunnery_heavyrailgunflechetteshell";
    public const String EkgunneryHeavyRailgunShell = "ekgunnery_heavyrailgunshell";
    public const String EkgunneryHeavyRailgunShellNuclear = "ekgunnery_heavyrailgunshellnuclear";
    public const String EkgunneryMediumSslRocketAp = "ekgunnery_mediumsslrocket_ap";
    public const String EkgunneryMediumSslRocketHe = "ekgunnery_mediumsslrocket_he";
    public const String EkgunneryMircoSslAmmo = "ekgunnery_mircosslammo";
    public const String EkgunneryMircoSslPhysicoriumAmmo = "ekgunnery_mircosslphysicoriumammo";
    public const String EkgunneryMircoSslPiercingAmmo = "ekgunnery_mircosslpiercingammo";
    public const String EkgunnerySmallSslArmorPiercingRound = "ekgunnery_smallsslarmorpiercinground";
    public const String EkgunnerySmallSslExplosiveRound = "ekgunnery_smallsslexplosiveround";
    public const String EkgunnerySmallSslPhysicoriumRound = "ekgunnery_smallsslphysicoriumround";
    public const String EkgunnerySmallSslPiercingRound = "ekgunnery_smallsslpiercinground";
    public const String EkgunnerySmallSslRound = "ekgunnery_smallsslround";
}

public static class ContentXElementNames {
    public const String ItemContainer = "ItemContainer";
    public const String Effect = "Effect";
    public const String Containable = "Containable";
    public const String StatusEffect = "StatusEffect";
    public const String SpawnItem = "SpawnItem";
    public const String Health = "health";
    public const String Limb = "Limb";
    public const String VitalityMultiplier = "VitalityMultiplier";
    public const String Conditional = "Conditional";
    public const String Holdable = "Holdable";
    public const String RangedWeapon = "RangedWeapon";
    public const String Projectile = "Projectile";
    public const String Attack = "Attack";
    public const String Explosion = "Explosion";
    public const String Affliction = "Affliction";
}

public static class ContentXElementAttributes {
    public const String MaxVitalityDecrease = "maxvitalitydecrease";
    public const String Items = "items";
    public const String Condition = "condition";
    public const String Target = "target";
    public const String Type = "type";
    public const String Identifiers = "identifiers";
    public const String SpawnPosition = "spawnposition";
    public const String Multiplier = "multiplier";
    public const String Name = "name";
    public const String AllowAccess = "AllowAccess";
    public const String AimAngle = "aimangle";
    public const String AimPosition = "aimpos";
    public const String Delay = "delay";
    public const String HoldAngle = "holdangle";
    public const String HoldPosition = "holdpos";
    public const String SetValue = "setvalue";
    public const String IsPlayer = "isplayer";
    public const String TargetContainer = "targetcontainer";
    public const String Slots = "slots";
    public const String Handle1 = "handle1";
    public const String Handle2 = "handle2";
    public const String Reload = "reload";
    public const String ReloadNoSkill = "reloadnoskill";
    public const String WeaponDamageModifier = "weapondamagemodifier";
    public const String Spread = "spread";
    public const String UnskilledSpread = "unskilledspread";
    public const String ItemDamage = "itemdamage";
    public const String Penetration = "penetration";
    public const String SeverLimbsProbability = "severlimbsprobability";
    public const String StructureDamage = "structuredamage";
    public const String TargetForce = "targetforce";
    public const String Identifier = "identifier";
    public const String Strength = "strength";
    public const String BallastFloraDamage = "ballastfloradamage";
    public const String Force = "force";
    public const String Range = "range";
    public const String MultiplyByMaxVitality = "multiplybymaxvitality";
    public const String AimSpread = "aimspread";
    public const String Count = "count";
    public const String Humanoid = "Humanoid";
    public const String HasInfo = "HasInfo";
    public const String AfflictionIdentifiers = "AfflictionIdentifiers";
    public const String AfflictionTypes = "AfflictionTypes";
    public const String DamageMultiplier = "DamageMultiplier";
}