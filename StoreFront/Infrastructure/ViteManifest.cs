using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebApplication2.Infrastructure;

// Reads the manifest Vite writes on `npm run build` so Razor views can find the
// current hashed asset filenames. Not registered in DI on purpose: this keeps
// the React build fully decoupled from the ASP.NET build (see _ViteScripts.cshtml).
public static class ViteManifest
{
    private static readonly ConcurrentDictionary<string, Dictionary<string, ViteManifestEntry>> Cache = new();

    public static ViteManifestEntry? GetEntry(IWebHostEnvironment env, string entryKey)
    {
        var manifest = Cache.GetOrAdd(env.WebRootPath, Load);
        return manifest.TryGetValue(entryKey, out var entry) ? entry : null;
    }

    private static Dictionary<string, ViteManifestEntry> Load(string webRootPath)
    {
        var path = Path.Combine(webRootPath, "react-dist", ".vite", "manifest.json");

        if (!File.Exists(path))
            return new Dictionary<string, ViteManifestEntry>();

        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<Dictionary<string, ViteManifestEntry>>(json)
               ?? new Dictionary<string, ViteManifestEntry>();
    }
}

public class ViteManifestEntry
{
    [JsonPropertyName("file")]
    public string File { get; set; } = "";

    [JsonPropertyName("css")]
    public List<string>? Css { get; set; }
}
