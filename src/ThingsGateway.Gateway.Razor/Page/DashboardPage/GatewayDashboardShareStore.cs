//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using System.Text.Json;

using YiZuTai.Core;

namespace ThingsGateway.Gateway.Razor;

public sealed class GatewayDashboardShareEntry
{
    public string Key { get; set; } = string.Empty;
    public string ZtFileId { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}

public static class GatewayDashboardShareStore
{
    private static readonly object _sync = new();
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };
    private static Dictionary<string, GatewayDashboardShareEntry>? _entries;

    public static string GetOrCreateKey(string ztFileId)
    {
        lock (_sync)
        {
            var entries = Load();
            var existed = entries.Values.FirstOrDefault(x => x.Enabled && string.Equals(x.ZtFileId, ztFileId, StringComparison.Ordinal));
            if (existed != null)
                return existed.Key;

            string key;
            do
            {
                key = Guid.NewGuid().ToString("N");
            }
            while (entries.ContainsKey(key));

            entries[key] = new GatewayDashboardShareEntry
            {
                Key = key,
                ZtFileId = ztFileId,
                Enabled = true,
            };
            Save(entries);
            return key;
        }
    }

    public static string? GetKey(string ztFileId)
    {
        lock (_sync)
        {
            return Load().Values.FirstOrDefault(x => x.Enabled && string.Equals(x.ZtFileId, ztFileId, StringComparison.Ordinal))?.Key;
        }
    }

    public static bool TryResolve(string? key, out string ztFileId)
    {
        ztFileId = string.Empty;
        if (string.IsNullOrWhiteSpace(key))
            return false;

        lock (_sync)
        {
            if (!Load().TryGetValue(key, out var entry) || entry == null || !entry.Enabled)
                return false;
            if (string.IsNullOrWhiteSpace(entry.ZtFileId))
                return false;

            ztFileId = entry.ZtFileId;
            return true;
        }
    }

    private static Dictionary<string, GatewayDashboardShareEntry> Load()
    {
        if (_entries != null)
            return _entries;

        var entries = new Dictionary<string, GatewayDashboardShareEntry>(StringComparer.Ordinal);
        var file = GetFilePath();
        if (File.Exists(file))
        {
            try
            {
                var list = JsonSerializer.Deserialize<List<GatewayDashboardShareEntry>>(File.ReadAllText(file), _jsonOptions);
                if (list != null)
                {
                    foreach (var entry in list)
                    {
                        if (string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.ZtFileId))
                            continue;
                        entries[entry.Key] = entry;
                    }
                }
            }
            catch
            {
            }
        }

        _entries = entries;
        return entries;
    }

    private static void Save(Dictionary<string, GatewayDashboardShareEntry> entries)
    {
        var file = GetFilePath();
        var folder = Path.GetDirectoryName(file);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);
        var list = entries.Values.OrderBy(x => x.ZtFileId, StringComparer.Ordinal).ToList();
        File.WriteAllText(file, JsonSerializer.Serialize(list, _jsonOptions));
    }

    private static string GetFilePath()
    {
        return Path.Combine(ZTFileManager.Instance.GetDataFolder(), GatewayDashboardConsts.ShareFileName);
    }
}
