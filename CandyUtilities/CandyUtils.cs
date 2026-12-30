using HarmonyLib;
using LabApi.Features;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace CandyUtilities;

public sealed class CandyUtil : Plugin
{
    private EventHandler? _eventHandler;

    public static CandyUtil Instance { get; private set; } = null!;

    public override string Name => "Candy Utilities";
    public override string Author => "@obvEve";
    public override Version Version => new(2, 2, 0, 3);
    public override string Description => "Utils for SCP-330";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public Config Config { get; private set; } = null!;
    public Translation Translation { get; private set; } = null!;
    
    private Harmony Harmony { get; } = new("CandyUtils");

    public override void Enable()
    {
        Instance = this;
        _eventHandler = new EventHandler();

        Harmony.PatchAll();
    }

    public override void LoadConfigs()
    {
        Config = this.TryLoadConfig("config.yml", out Config? config)
            ? config
            : new Config();

        Translation = this.TryLoadConfig("translation.yml", out Translation? translation)
            ? translation
            : new Translation();
    }

    public override void Disable()
    {
        _eventHandler = null;
        Instance = null!;
    }
}