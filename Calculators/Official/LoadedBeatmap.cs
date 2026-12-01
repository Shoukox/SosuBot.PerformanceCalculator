using osu.Framework.Audio.Track;
using osu.Framework.Graphics.Textures;
using osu.Game.Beatmaps;
using osu.Game.Rulesets;
using osu.Game.Rulesets.Mods;
using osu.Game.Skinning;

namespace SosuBot.PerformanceCalculator;

public class LoadedBeatmap : WorkingBeatmap
{
    private readonly IBeatmap _beatmap;
    private (string Ruleset, string Mods, IBeatmap Beatmap)? _playable;

    public LoadedBeatmap(IBeatmap beatmap) : base(beatmap.BeatmapInfo, null)
    {
        _beatmap = beatmap;
    }

    /// <summary>
    /// Converts the beatmap once per ruleset and mod combination. The difficulty calculator converts the beatmap it
    /// is given again, so without this every calculation held two converted copies at once, which for long beatmaps
    /// was more than a third of the memory it needed.
    /// </summary>
    public override IBeatmap GetPlayableBeatmap(IRulesetInfo ruleset, IReadOnlyList<Mod> mods,
        CancellationToken cancellationToken)
    {
        string modsKey = string.Join(';', mods.Select(mod => mod.Acronym + mod.SettingDescription).Order());
        if (_playable is { } playable && playable.Ruleset == ruleset.ShortName && playable.Mods == modsKey)
            return playable.Beatmap;

        IBeatmap converted = base.GetPlayableBeatmap(ruleset, mods, cancellationToken);
        _playable = (ruleset.ShortName, modsKey, converted);
        return converted;
    }

    public override Stream? GetStream(string storagePath)
    {
        return null;
    }

    public override Texture? GetBackground()
    {
        return null;
    }

    protected override IBeatmap GetBeatmap()
    {
        return _beatmap;
    }

    protected override Track? GetBeatmapTrack()
    {
        return null;
    }

    protected override ISkin? GetSkin()
    {
        return null;
    }
}
