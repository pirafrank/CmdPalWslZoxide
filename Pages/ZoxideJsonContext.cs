using System.Text.Json.Serialization;

namespace WslZoxideCmdPal.Pages;

internal sealed record ZoxideEntry(string Path, string Name, string LowerPath);

internal sealed record ZoxideCachePayload(string DefaultDistro, ZoxideEntry[] Entries);

[JsonSourceGenerationOptions(WriteIndented = false)]
[JsonSerializable(typeof(ZoxideCachePayload))]
internal sealed partial class ZoxideJsonContext : JsonSerializerContext
{
}
