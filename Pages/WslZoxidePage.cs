using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Windows.System;

namespace WslZoxideCmdPal.Pages;

internal sealed partial class WslZoxidePage : DynamicListPage
{
    private static readonly string CacheDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WslZoxideCmdPal");

    private static readonly string CacheFilePath = Path.Combine(CacheDir, "cache.json");

    private readonly WslZoxideSettings _settings;
    private volatile ZoxideCachePayload _cache = new(string.Empty, []);
    private IListItem[] _items = [];
    private CancellationTokenSource? _refreshCts;
    private string _currentQuery = string.Empty;

    public WslZoxidePage(WslZoxideSettings settings)
    {
        _settings = settings;
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "WSL Zoxide";
        Name = "Open WSL Directory";
        PlaceholderText = "Search zoxide directories in WSL2...";

        // 1. Load last known state from disk immediately (0 ms cold start)
        _cache = LoadCacheFromDisk();
        ApplyFilter();

        // 2. Refresh live data from WSL2 in the background
        _ = RefreshCacheAsync();
    }

    public override void UpdateSearchText(string oldSearch, string newSearch)
    {
        _currentQuery = newSearch ?? string.Empty;
        ApplyFilter();

        if (string.IsNullOrEmpty(oldSearch) && string.IsNullOrEmpty(newSearch))
        {
            _ = RefreshCacheAsync();
        }
    }

    public override IListItem[] GetItems() => _items;

    private void ApplyFilter()
    {
        var snapshot = _cache;
        var q = _currentQuery.Trim();
        var maxResults = _settings.MaxResults;

        List<ZoxideEntry> results;

        if (string.IsNullOrEmpty(q))
        {
            results = [.. snapshot.Entries.Take(maxResults)];
        }
        else
        {
            var terms = q.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var scored = new List<(ZoxideEntry Entry, int Score, int FrecencyIndex)>(snapshot.Entries.Length);

            for (var i = 0; i < snapshot.Entries.Length; i++)
            {
                var entry = snapshot.Entries[i];
                var totalScore = 0;
                var matchedAll = true;

                foreach (var term in terms)
                {
                    var termSpan = term.AsSpan();
                    var nameScore = FuzzyMatcher.Score(termSpan, entry.Name.AsSpan());
                    var pathScore = FuzzyMatcher.Score(termSpan, entry.Path.AsSpan());

                    // Weight folder name matches 2x higher than parent directory matches
                    var best = nameScore >= 0
                        ? Math.Max(nameScore * 2, pathScore)
                        : pathScore;

                    if (best < 0)
                    {
                        matchedAll = false;
                        break;
                    }

                    totalScore += best;
                }

                if (matchedAll)
                {
                    scored.Add((entry, totalScore, i));
                }
            }

            // Highest fuzzy score first; break ties by zoxide frecency order
            scored.Sort(static (a, b) =>
            {
                var cmp = b.Score.CompareTo(a.Score);
                return cmp != 0 ? cmp : a.FrecencyIndex.CompareTo(b.FrecencyIndex);
            });

            var count = Math.Min(scored.Count, maxResults);
            results = new List<ZoxideEntry>(count);
            for (var i = 0; i < count; i++)
                results.Add(scored[i].Entry);
        }

        _items = new IListItem[results.Count];
        for (var i = 0; i < results.Count; i++)
        {
            _items[i] = BuildListItem(results[i], snapshot.DefaultDistro);
        }

        RaiseItemsChanged(_items.Length);
    }

    private ListItem BuildListItem(ZoxideEntry entry, string distro)
    {
        var effectiveDistro = string.IsNullOrEmpty(_settings.WslDistroOverride)
            ? distro
            : _settings.WslDistroOverride;

        var moreCommands = new List<CommandContextItem>
        {
            new(new CopyTextCommand(entry.Path))
            {
                Title = "Copy Linux Path",
            },
            new(new AnonymousCommand(() => _ = RefreshCacheAsync())
            {
                Name = "Refresh Zoxide Cache",
                Result = CommandResult.KeepOpen(),
            })
            {
                Title = "Refresh Zoxide Cache",
            }
        };

        if (!string.IsNullOrWhiteSpace(effectiveDistro))
        {
            moreCommands.Insert(0, new CommandContextItem(new OpenVsCodeCommand(effectiveDistro, entry.Path))
            {
                Title = "Open in VS Code (WSL)",
            });

            moreCommands.Insert(1, new CommandContextItem(new OpenExplorerCommand(effectiveDistro, entry.Path))
            {
                Title = "Open in Windows Explorer",
                RequestedShortcut = KeyChordHelpers.FromModifiers(ctrl: true, vkey: VirtualKey.E),
            });
        }

        return new ListItem(new OpenAlacrittyCommand(_settings, effectiveDistro, entry.Path))
        {
            Title = entry.Name,
            Subtitle = entry.Path,
            MoreCommands = [.. moreCommands],
        };
    }

    internal async Task<int> RefreshCacheAsync()
    {
        _refreshCts?.Cancel();
        _refreshCts?.Dispose();
        var cts = new CancellationTokenSource();
        _refreshCts = cts;

        try
        {
            var fresh = await Task.Run(() => FetchAllFromWsl(cts.Token), cts.Token);
            if (!cts.IsCancellationRequested && fresh.Entries.Length > 0)
            {
                _cache = fresh;
                ApplyFilter();
                SaveCacheToDisk(fresh);
                return fresh.Entries.Length;
            }
        }
        catch (OperationCanceledException) { }

        return 0;
    }

    private ZoxideCachePayload FetchAllFromWsl(CancellationToken ct)
    {
        var distroOverride = _settings.WslDistroOverride;

        var distroArgs = string.IsNullOrEmpty(distroOverride)
            ? "-- sh -lc \"echo $WSL_DISTRO_NAME\""
            : $"-d \"{distroOverride}\" -- sh -lc \"echo $WSL_DISTRO_NAME\"";

        var distro = RunProcess("wsl.exe", distroArgs, ct).Trim();

        var zoxideArgs = string.IsNullOrEmpty(distroOverride)
            ? "-- zoxide query -l"
            : $"-d \"{distroOverride}\" -- zoxide query -l";

        var output = RunProcess("wsl.exe", zoxideArgs, ct);

        var entries = output
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p =>
            {
                var trimmed = p.TrimEnd('/');
                var name = Path.GetFileName(trimmed);
                return new ZoxideEntry(
                    Path: p,
                    Name: string.IsNullOrEmpty(name) ? p : name,
                    LowerPath: p.ToLowerInvariant()
                );
            })
            .ToArray();

        return new ZoxideCachePayload(distro, entries);
    }

    private static string RunProcess(string fileName, string arguments, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        try
        {
            using var process = Process.Start(psi);
            if (process is null) return string.Empty;

            using var reg = ct.Register(() =>
            {
                try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { }
            });

            var stdout = process.StandardOutput.ReadToEnd();
            process.WaitForExit(3000);
            return stdout;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static ZoxideCachePayload LoadCacheFromDisk()
    {
        try
        {
            if (!File.Exists(CacheFilePath))
                return new ZoxideCachePayload(string.Empty, []);

            var json = File.ReadAllText(CacheFilePath);
            return JsonSerializer.Deserialize(json, ZoxideJsonContext.Default.ZoxideCachePayload)
                ?? new ZoxideCachePayload(string.Empty, []);
        }
        catch
        {
            return new ZoxideCachePayload(string.Empty, []);
        }
    }

    private static void SaveCacheToDisk(ZoxideCachePayload payload)
    {
        try
        {
            Directory.CreateDirectory(CacheDir);
            var tmpPath = CacheFilePath + ".tmp";
            var json = JsonSerializer.Serialize(payload, ZoxideJsonContext.Default.ZoxideCachePayload);
            File.WriteAllText(tmpPath, json);
            File.Move(tmpPath, CacheFilePath, overwrite: true);
        }
        catch { }
    }
}
