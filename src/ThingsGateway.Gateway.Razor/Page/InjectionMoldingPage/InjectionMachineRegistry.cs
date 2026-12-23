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

namespace ThingsGateway.Gateway.Razor.InjectionMolding;

public sealed class InjectionMachineVariableConfig
{
    public string Name { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Unit { get; set; }
    public string? Format { get; set; }
}

public sealed class InjectionMachineConfig
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string? Workshop { get; set; }
    public string? Line { get; set; }
    public string? StatusVariable { get; set; }
    public string? KeyMetricVariable { get; set; }
    public string? KeyMetricLabel { get; set; }
    public string? KeyMetricUnit { get; set; }
    public string? KeyMetricFormat { get; set; }
    public List<InjectionMachineVariableConfig> Variables { get; set; } = new();
}

public sealed class InjectionMachineRegistryData
{
    public List<InjectionMachineConfig> Machines { get; set; } = new();
}

public static class InjectionMachineRegistry
{
    public const string ConfigFileName = "injection-machines.json";

    private static readonly object _sync = new();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private static InjectionMachineRegistryData? _cache;
    private static DateTime _lastWriteTimeUtc = DateTime.MinValue;

    public static string ConfigFilePath
    {
        get
        {
            var folder = ZTFileManager.Instance.GetDataFolder();
            if (string.IsNullOrWhiteSpace(folder))
                folder = Path.Combine("Data", "YiZuTai");
            return Path.Combine(folder, ConfigFileName);
        }
    }

    public static void EnsureDefaultConfig()
    {
        try
        {
            var file = ConfigFilePath;
            if (File.Exists(file))
                return;

            var folder = Path.GetDirectoryName(file);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            File.WriteAllText(file, JsonSerializer.Serialize(new InjectionMachineRegistryData(), JsonOptions));
            lock (_sync)
            {
                _cache = null;
                _lastWriteTimeUtc = DateTime.MinValue;
            }
        }
        catch
        {
        }
    }

    public static IReadOnlyList<InjectionMachineConfig> GetAll()
    {
        lock (_sync)
        {
            var file = ConfigFilePath;
            if (!File.Exists(file))
            {
                _cache = new InjectionMachineRegistryData();
                _lastWriteTimeUtc = DateTime.MinValue;
                return _cache.Machines;
            }

            var lastWrite = File.GetLastWriteTimeUtc(file);
            if (_cache != null && lastWrite == _lastWriteTimeUtc)
                return _cache.Machines;

            try
            {
                var data = JsonSerializer.Deserialize<InjectionMachineRegistryData>(File.ReadAllText(file), JsonOptions);
                _cache = data ?? new InjectionMachineRegistryData();
            }
            catch
            {
                _cache = new InjectionMachineRegistryData();
            }
            _lastWriteTimeUtc = lastWrite;
            return _cache.Machines;
        }
    }

    public static InjectionMachineConfig? FindByDevice(string? deviceName)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
            return null;

        return GetAll().FirstOrDefault(x =>
            string.Equals(x.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase)
            || string.Equals(x.Id, deviceName, StringComparison.OrdinalIgnoreCase));
    }

    public static InjectionMachineVariableConfig? FindVariableConfig(InjectionMachineConfig? config, string? variableName)
    {
        if (config == null || string.IsNullOrWhiteSpace(variableName))
            return null;
        return config.Variables.FirstOrDefault(x => string.Equals(x.Name, variableName, StringComparison.OrdinalIgnoreCase));
    }
}
