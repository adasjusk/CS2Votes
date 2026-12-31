using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core;
namespace CS2Votes;

public sealed class MapEntry
{
    [JsonPropertyName("Id")] public ulong Id { get; set; }
    /// <summary>Display name shown to players.</summary>
    [JsonPropertyName("Name")] public string Name { get; set; } = "";
    [JsonPropertyName("MapName")] public string MapName { get; set; } = "";
    [JsonPropertyName("Stock")] public bool Stock { get; set; }
}

public sealed class EndMatchVoteConfig
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("UiMode")] public string UiMode { get; set; } = "Auto";
    [JsonPropertyName("VoteSeconds")] public int VoteSeconds { get; set; } = 20;
    [JsonPropertyName("ChangeDelaySeconds")] public int ChangeDelaySeconds { get; set; } = 6;
    [JsonPropertyName("ExcludeRecentMaps")] public int ExcludeRecentMaps { get; set; } = 1;
    [JsonPropertyName("MaxOptions")] public int MaxOptions { get; set; } = 10;
    [JsonPropertyName("AnnounceLastRound")] public bool AnnounceLastRound { get; set; } = true;
}

public sealed class RtvConfig
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Percent")] public float Percent { get; set; } = 0.6f;
    [JsonPropertyName("MinPlayers")] public int MinPlayers { get; set; } = 2;
    [JsonPropertyName("AllowAfterSeconds")] public int AllowAfterSeconds { get; set; } = 60;
    [JsonPropertyName("Mode")] public string Mode { get; set; } = "Now";
}

public sealed class ExtendConfig
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Percent")] public float Percent { get; set; } = 0.6f;
}

public sealed class VoteMapConfig
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Percent")] public float Percent { get; set; } = 0.5f;
    [JsonPropertyName("VoteSeconds")] public int VoteSeconds { get; set; } = 20;
    [JsonPropertyName("CooldownSeconds")] public int CooldownSeconds { get; set; } = 120;
    [JsonPropertyName("ChangeDelaySeconds")] public int ChangeDelaySeconds { get; set; } = 5;
    [JsonPropertyName("AllowAfterSeconds")] public int AllowAfterSeconds { get; set; } = 60;
    [JsonPropertyName("MenuSeconds")] public int MenuSeconds { get; set; } = 30;
}

public sealed class HudConfig
{
    [JsonPropertyName("LiftLines")] public int LiftLines { get; set; } = 5;
    [JsonPropertyName("ShowTimer")] public bool ShowTimer { get; set; } = true;
}

public sealed class PluginConfig : BasePluginConfig
{
    [JsonPropertyName("ConfigVersion")] public override int Version { get; set; } = 2;
    [JsonPropertyName("MapGroup")] public string MapGroup { get; set; } = "mg_deathmatch";
    [JsonPropertyName("MapGroupMaps")]
    public List<string> MapGroupMaps { get; set; } =
    [
        "de_dust2", "de_inferno", "de_mirage", "de_cbble", "de_overpass", "de_dust", "de_aztec", "de_nuke",
        "de_vertigo", "cs_militia", "cs_assault", "cs_office", "cs_italy", "de_stmarc", "de_sugarcane", "de_bank",
        "de_safehouse", "de_shortdust", "ar_shoots", "ar_baggage", "ar_monastery",
    ];
    [JsonPropertyName("ManageGamemodesFile")] public bool ManageGamemodesFile { get; set; } = false;
    [JsonPropertyName("Maps")]
    public List<MapEntry> Maps { get; set; } =
    [
        new() { Id = 3758986810, Name = "Dust2", MapName = "de_dust2" },
        new() { Id = 3711322683, Name = "Nuke", MapName = "de_nuke" },
        new() { Id = 3644811896, Name = "Office", MapName = "cs_office" },
        new() { Id = 3615968422, Name = "Mirage", MapName = "de_mirage" },
        new() { Id = 3608612434, Name = "Inferno", MapName = "de_inferno" },
    ];
    [JsonPropertyName("ChatPrefix")] public string ChatPrefix { get; set; } = "{orange}[Maps]{default}";
    [JsonPropertyName("DefaultLanguage")] public string DefaultLanguage { get; set; } = "en";
    [JsonPropertyName("PlainChatTriggers")] public bool PlainChatTriggers { get; set; } = true;
    [JsonPropertyName("EndMatchVote")] public EndMatchVoteConfig EndMatchVote { get; set; } = new();
    [JsonPropertyName("Rtv")] public RtvConfig Rtv { get; set; } = new();
    [JsonPropertyName("Extend")] public ExtendConfig Extend { get; set; } = new();
    [JsonPropertyName("VoteMap")] public VoteMapConfig VoteMap { get; set; } = new();
    [JsonPropertyName("Hud")] public HudConfig Hud { get; set; } = new();
}