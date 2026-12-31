using System.Globalization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Cvars;
using Microsoft.Extensions.Logging;

namespace CS2Votes;

// one extension per map
public sealed partial class CS2Votes
{
    private readonly HashSet<ulong> _extendVoters = [];
    // limits before the extension
    private (int Rounds, float Minutes)? _extendBase;
    private static float TimeLimit =>
        float.TryParse(ConVar.Find("mp_timelimit")?.StringValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var minutes) ? minutes : 0;
    private int ExtendNeeded(int humans) => Math.Max(1, (int)Math.Ceiling(humans * Config.Extend.Percent));
    private void DoExtend(CCSPlayerController player)
    {
        if (!Config.Extend.Enabled)
            Reply(player, "extend.disabled");
        else if (MatchIsEnding || _rtvPassed)
            Reply(player, "rtv.too_late");
        else if (_extendBase != null)
            Reply(player, "extend.already");
        else if (IsWarmup)
            Reply(player, "rtv.warmup");
        else if (MaxRounds <= 0 && TimeLimit <= 0)
            Reply(player, "extend.no_limit");
        else
        {
            if (_extendVoters.Add(player.SteamID))
                Broadcast("extend.voted", player.PlayerName, _extendVoters.Count, ExtendNeeded(Humans().Count));
            CheckExtendThreshold();
        }
    }

    private void CheckExtendThreshold()
    {
        if (_extendBase != null || _rtvPassed || MatchIsEnding || _extendVoters.Count == 0)
            return;
        var here = Humans().Select(p => p.SteamID).ToHashSet();
        _extendVoters.IntersectWith(here);
        if (_extendVoters.Count == 0 || _extendVoters.Count < ExtendNeeded(here.Count))
            return;

        var (rounds, minutes) = (MaxRounds, TimeLimit);
        _extendBase = (rounds, minutes);
        SetLimits(rounds * 2, minutes * 2);
        Broadcast("extend.passed");
        Logger.LogInformation("Map extended: mp_maxrounds {Rounds}, mp_timelimit {Minutes}", rounds * 2, minutes * 2);
    }

    private void RestoreExtend()
    {
        _extendVoters.Clear();
        if (_extendBase is not { } old)
            return;
        _extendBase = null;
        SetLimits(old.Rounds, old.Minutes);
    }

    private static void SetLimits(int rounds, float minutes)
    {
        if (rounds > 0)
            Server.ExecuteCommand($"mp_maxrounds {rounds}");
        if (minutes > 0)
            Server.ExecuteCommand($"mp_timelimit {minutes.ToString(CultureInfo.InvariantCulture)}");
    }
}