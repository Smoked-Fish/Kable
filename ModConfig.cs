using BepInEx.Configuration;
using UnityEngine;

namespace Kable;

public static class ModConfig
{
    private static ConfigFile? _config;
    
    public static ConfigEntry<KeyCode> ToggleUIKey { get; private set; } = null!;

    public static void Initialize(ConfigFile config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        
        ToggleUIKey = Bind("Keybinds", "ToggleKey", KeyCode.F2, "Toggles the Main Menu UI");

        Log.Info("Configuration loaded");
    }

    private static ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, string description) =>
        _config!.Bind(section, key, defaultValue, description);
}
