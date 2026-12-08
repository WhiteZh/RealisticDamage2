using Barotrauma;
using Barotrauma.Networking;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;
using RealisticDamage2.Modifications;

namespace RealisticDamage2;

public partial class Plugin : IBarotraumaPlugin {
    private IDebugConsole? _debugConsole = null;
    internal IDebugConsole DebugConsole => _debugConsole ?? throw new InvalidOperationException("plugin not yet loaded");

    private ISettingsService? _settingsService = null;
    internal ISettingsService SettingsService => _settingsService ?? throw new InvalidOperationException("plugin not yet loaded");

    private ISimpleHookService? _hookService = null;
    internal ISimpleHookService HookService => _hookService ?? throw new InvalidOperationException("plugin not yet loaded");

    private IHarmonyProvider? _harmonyProvider = null;
    internal IHarmonyProvider HarmonyProvider => _harmonyProvider ?? throw new InvalidOperationException("plugin not yet loaded");

    internal readonly PluginLogger Logger;

    public readonly PluginConfig Config;

    public Plugin() {
        Logger = new(this);
        Config = new(this);
    }

    public void Init() {
        Logger.LogStrongImportant("Plugin loaded");

        _debugConsole = PluginServiceProvider.GetService<IDebugConsole>();
        _settingsService = PluginServiceProvider.GetService<ISettingsService>();
        _hookService = PluginServiceProvider.GetService<ISimpleHookService>();
        _harmonyProvider = PluginServiceProvider.GetService<IHarmonyProvider>();
        
        new AfflictionApplicationModification(this).Go();
        new ContainerModification(this).Go();
        new HumanDerivedSpeciesDamageModifierModification(this).Go();
        new HumanDerivedSpeciesVitalityMultiplierModification(this).Go();
        new WeaponReloadModification(this).Go();
        new WeaponStatModification(this).Go();
        new ProjectileModification(this).Go();

        Config.RegisterConfigs();

        InitProjectSpecific();
    }

    public partial void InitProjectSpecific();

    public void Dispose() {
        Logger.LogWeakImportant("Plugin unloaded");
    }

    public void OnContentLoaded() {
    }


    internal sealed class PluginLogger(Plugin plugin) {
        public readonly Plugin Plugin = plugin;
        
        public void Log(String message, Color? color = null) {
            Plugin.DebugConsole.NewMessage(message, color);
        }

        public void LogStrongImportant(String message) {
            Plugin.DebugConsole.NewMessage(message, Color.Lime);
        }

        public void LogWeakImportant(String message) {
            Plugin.DebugConsole.NewMessage(message, Color.LimeGreen);
        }

        public void LogError(String message, Exception? exception = null) {
            Plugin.DebugConsole.ThrowError(message, exception);
        }

        public void LogWarning(String message) {
            Plugin.DebugConsole.AddWarning(message);
        }

        public void LogDebug(String message) {
            Plugin.DebugConsole.NewMessage(message, Color.Purple);
        }
    }

    public sealed class PluginConfig {
        public readonly Plugin Plugin;

        private readonly static SettingIsAllowedToSetDelegate ServerAuthoritySettingIsAllowedToSet =
            (setting, client) => client == null || client.Permissions.HasFlag(ClientPermissions.ConsoleCommands);

        internal PluginConfig(Plugin plugin) {
            Plugin = plugin;
        }

        internal void RegisterConfigs() {
            Plugin.SettingsService.RegisterSetting(
                new BooleanSetting(
                    $"{nameof(RealisticDamage2)}.{nameof(HumanDerivedSpeciesDamageModifierModificationLogProcessing)}".ToIdentifier(),
                    false,
                    nameof(HumanDerivedSpeciesDamageModifierModificationLogProcessing)
                ) {
                    ShowInUI = true,
                    ToolTip = nameof(HumanDerivedSpeciesDamageModifierModificationLogProcessing),
                    SyncMode = SettingSyncMode.NoSync,
                }
            );

            Plugin.SettingsService.RegisterSetting(
                new BooleanSetting(
                    $"{nameof(RealisticDamage2)}.{nameof(HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing)}".ToIdentifier(),
                    false,
                    nameof(HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing)
                ) {
                    ShowInUI = true,
                    ToolTip = nameof(HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing),
                    SyncMode = SettingSyncMode.NoSync,
                }
            );

            Plugin.SettingsService.RegisterSetting(
                new BooleanSetting(
                    $"{nameof(RealisticDamage2)}.{nameof(AfflictionApplicationModificationLogApplication)}".ToIdentifier(),
                    false,
                    nameof(AfflictionApplicationModificationLogApplication)
                ) {
                    ShowInUI = true,
                    ToolTip = nameof(AfflictionApplicationModificationLogApplication),
                    SyncMode = SettingSyncMode.ServerAuthority,
                    IsAllowedToSet = ServerAuthoritySettingIsAllowedToSet,
                }
            );
        }

        public Boolean HumanDerivedSpeciesDamageModifierModificationLogProcessing {
            get {
                var setting = Plugin.SettingsService.RetrieveSetting<BooleanSetting>(
                    $"{nameof(RealisticDamage2)}.{nameof(HumanDerivedSpeciesDamageModifierModificationLogProcessing)}".ToIdentifier()
                );

                return setting?.Value ?? false;
            }
        }

        public Boolean HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing {
            get {
                var setting = Plugin.SettingsService.RetrieveSetting<BooleanSetting>(
                    $"{nameof(RealisticDamage2)}.{nameof(HumanDerivedSpeciesVitalityMultiplierModificationLogProcessing)}".ToIdentifier()
                );

                return setting?.Value ?? false;
            }
        }

        public Boolean AfflictionApplicationModificationLogApplication {
            get {
                var setting = Plugin.SettingsService.RetrieveSetting<BooleanSetting>(
                    $"{nameof(RealisticDamage2)}.{nameof(AfflictionApplicationModificationLogApplication)}".ToIdentifier()
                );

                return setting?.Value ?? false;
            }
        }
    }
}