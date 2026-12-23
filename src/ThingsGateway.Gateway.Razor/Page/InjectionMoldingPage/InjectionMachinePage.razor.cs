//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using ThingsGateway.Gateway.Application;
using ThingsGateway.Gateway.Razor.InjectionMolding;

using YiZuTai.Core;

namespace ThingsGateway.Gateway.Razor;

public sealed class MachineVariableRow
{
    public string Label { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Value { get; set; } = "--";
    public bool IsOnline { get; set; }
    public string? Error { get; set; }
}

public partial class InjectionMachinePage
{
    [Parameter]
    public string Key { get; set; } = string.Empty;

    [Parameter]
    public string DeviceName { get; set; } = string.Empty;

    private bool _valid;
    private bool _deviceMissing;
    private string _title = string.Empty;
    private string _statusText = string.Empty;
    private bool _online;
    private InjectionMachineConfig? _config;
    private List<MachineVariableRow> _rows = new();
    private DateTime _lastRefresh = DateTime.Now;

    private System.Threading.Timer? _timer;
    private int _disposed;

    protected override void OnParametersSet()
    {
        _valid = GatewayDashboardShareStore.TryResolve(Key, out var ztFileId)
            && ZTFileManager.Instance.Get(ztFileId) != null;
        if (!_valid)
        {
            _deviceMissing = false;
            _rows = new();
            return;
        }

        var deviceName = DeviceName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(deviceName) || !GlobalData.TryGetDeviceRuntime(deviceName, out _))
        {
            _deviceMissing = true;
            _rows = new();
            return;
        }

        _deviceMissing = false;
        _config = InjectionMachineRegistry.FindByDevice(deviceName);
        _title = !string.IsNullOrWhiteSpace(_config?.Name) ? _config!.Name! : deviceName;
        Refresh();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (_timer == null && _valid && !_deviceMissing && Volatile.Read(ref _disposed) == 0)
        {
            _timer = new System.Threading.Timer(_ =>
            {
                if (Volatile.Read(ref _disposed) != 0)
                    return;
                try
                {
                    _ = InvokeAsync(() =>
                    {
                        if (Volatile.Read(ref _disposed) != 0)
                            return;
                        Refresh();
                        StateHasChanged();
                    });
                }
                catch
                {
                }
            }, null, 1000, 1000);
        }
    }

    private void Refresh()
    {
        _lastRefresh = DateTime.Now;
        if (!_valid || _deviceMissing)
            return;

        var deviceName = DeviceName?.Trim() ?? string.Empty;
        if (!GlobalData.TryGetDeviceRuntime(deviceName, out var device))
        {
            _deviceMissing = true;
            _rows = new();
            return;
        }

        _online = device.DeviceStatus == DeviceStatusEnum.OnLine;
        _statusText = InjectionMachineRuntimeHelper.GetStatusText(device);

        var rows = new List<MachineVariableRow>();
        if (_config != null && _config.Variables.Count > 0)
        {
            foreach (var variableConfig in _config.Variables)
            {
                if (string.IsNullOrWhiteSpace(variableConfig.Name))
                    continue;

                VariableRuntime? variable = null;
                try
                {
                    device.ReadOnlyVariableRuntimes?.TryGetValue(variableConfig.Name, out variable);
                }
                catch
                {
                }

                var label = !string.IsNullOrWhiteSpace(variableConfig.Label)
                    ? variableConfig.Label!
                    : !string.IsNullOrWhiteSpace(variable?.Description)
                        ? variable!.Description!
                        : variableConfig.Name;
                rows.Add(new MachineVariableRow
                {
                    Label = label,
                    Name = variableConfig.Name,
                    Unit = !string.IsNullOrWhiteSpace(variableConfig.Unit) ? variableConfig.Unit! : variable?.Unit ?? string.Empty,
                    Value = variable == null ? "--" : InjectionMachineRuntimeHelper.FormatValue(variable.Value, variableConfig.Format),
                    IsOnline = variable?.IsOnline ?? false,
                    Error = variable == null ? "变量未找到" : variable.LastErrorMessage,
                });
            }
        }
        else if (device.ReadOnlyVariableRuntimes != null)
        {
            foreach (var variable in device.ReadOnlyVariableRuntimes.Values.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
            {
                var label = !string.IsNullOrWhiteSpace(variable.Description) ? variable.Description! : variable.Name;
                rows.Add(new MachineVariableRow
                {
                    Label = label,
                    Name = variable.Name,
                    Unit = variable.Unit ?? string.Empty,
                    Value = InjectionMachineRuntimeHelper.FormatValue(variable.Value, null),
                    IsOnline = variable.IsOnline,
                    Error = variable.LastErrorMessage,
                });
            }
        }

        _rows = rows;
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;
        _timer?.Dispose();
        _timer = null;
    }
}
