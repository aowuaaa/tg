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

using Microsoft.JSInterop;

using ThingsGateway.Gateway.Application;

using YiZuTai.Components;
using YiZuTai.Model;

namespace ThingsGateway.Gateway.Razor.InjectionMolding;

public partial class View
{
    private System.Threading.Timer? _timer;
    private int _disposed;

    private string _title = "注塑机";
    private string _subtitle = string.Empty;
    private string _statusText = "未配置";
    private string _statusColor = "#8A9BB0";
    private string _metricLabel = string.Empty;
    private string _metricText = string.Empty;

    private double TitleFontSize => Math.Clamp((ControlModel?.Width ?? 240) / 12, 12, 22);
    private double SubFontSize => Math.Clamp((ControlModel?.Width ?? 240) / 20, 10, 13);
    private double SmallFontSize => Math.Clamp((ControlModel?.Width ?? 240) / 24, 10, 12);
    private double MetricFontSize => Math.Clamp((ControlModel?.Height ?? 130) / 5.5, 14, 30);

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (!ZTContext.DesignMode)
            RefreshSnapshot();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (firstRender && !ZTContext.DesignMode)
        {
            RefreshSnapshot();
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
                        RefreshSnapshot();
                        StateHasChanged();
                    });
                }
                catch
                {
                }
            }, null, 1000, 1000);
        }
    }

    private void RefreshSnapshot()
    {
        var deviceName = ControlModel?.DeviceName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(deviceName))
        {
            _title = "注塑机";
            _subtitle = "请配置设备名称";
            _statusText = "未配置";
            _statusColor = "#8A9BB0";
            _metricLabel = string.Empty;
            _metricText = string.Empty;
            return;
        }

        var config = InjectionMachineRegistry.FindByDevice(deviceName);
        GlobalData.TryGetDeviceRuntime(deviceName, out var device);

        _title = !string.IsNullOrWhiteSpace(ControlModel!.MachineName)
            ? ControlModel.MachineName.Trim()
            : !string.IsNullOrWhiteSpace(config?.Name)
                ? config!.Name
                : deviceName;
        _subtitle = deviceName;
        _statusColor = InjectionMachineRuntimeHelper.GetStatusColor(device);
        _statusText = InjectionMachineRuntimeHelper.GetStatusText(device);

        var statusVariable = !string.IsNullOrWhiteSpace(ControlModel.StatusVariable)
            ? ControlModel.StatusVariable.Trim()
            : config?.StatusVariable;
        if (device != null && !string.IsNullOrWhiteSpace(statusVariable))
        {
            if (GlobalData.TryGetVariable(deviceName, statusVariable, out var statusVar))
            {
                var variableConfig = InjectionMachineRegistry.FindVariableConfig(config, statusVariable);
                var text = InjectionMachineRuntimeHelper.FormatValue(statusVar.Value, variableConfig?.Format);
                if (text != "--")
                    _statusText = text;
            }
            else
            {
                _statusText = "状态变量未找到";
            }
        }

        var metricVariable = !string.IsNullOrWhiteSpace(ControlModel.KeyMetricVariable)
            ? ControlModel.KeyMetricVariable.Trim()
            : config?.KeyMetricVariable;
        if (!string.IsNullOrWhiteSpace(metricVariable))
        {
            var variableConfig = InjectionMachineRegistry.FindVariableConfig(config, metricVariable);
            _metricLabel = !string.IsNullOrWhiteSpace(ControlModel.KeyMetricLabel)
                ? ControlModel.KeyMetricLabel.Trim()
                : !string.IsNullOrWhiteSpace(config?.KeyMetricLabel)
                    ? config!.KeyMetricLabel!
                    : !string.IsNullOrWhiteSpace(variableConfig?.Label)
                        ? variableConfig!.Label!
                        : metricVariable;

            var unit = !string.IsNullOrWhiteSpace(ControlModel.KeyMetricUnit)
                ? ControlModel.KeyMetricUnit.Trim()
                : !string.IsNullOrWhiteSpace(config?.KeyMetricUnit)
                    ? config!.KeyMetricUnit!
                    : variableConfig?.Unit ?? string.Empty;
            var format = !string.IsNullOrWhiteSpace(config?.KeyMetricFormat)
                ? config!.KeyMetricFormat
                : variableConfig?.Format;

            if (GlobalData.TryGetVariable(deviceName, metricVariable, out var metricVar))
            {
                _metricText = InjectionMachineRuntimeHelper.FormatValue(metricVar.Value, format);
                if (!string.IsNullOrWhiteSpace(unit) && _metricText != "--")
                    _metricText = $"{_metricText} {unit}";
            }
            else
            {
                _metricText = "--";
            }
        }
        else
        {
            _metricLabel = string.Empty;
            _metricText = string.Empty;
        }
    }

    private async Task OnMachineClickAsync()
    {
        var deviceName = ControlModel?.DeviceName?.Trim();
        if (string.IsNullOrWhiteSpace(deviceName) || ZTContext?.ZTFile == null || string.IsNullOrWhiteSpace(ZTContext.ZTFile.Id))
            return;

        try
        {
            var key = GatewayDashboardShareStore.GetOrCreateKey(ZTContext.ZTFile.Id);
            var url = $"/screen/machine/{Uri.EscapeDataString(key)}/{Uri.EscapeDataString(deviceName)}";
            var title = string.IsNullOrWhiteSpace(_title) ? deviceName : _title;
            var options = new
            {
                type = 2,
                maxmin = true,
                shade = 0.35,
                shadeClose = true,
                area = new[] { "82vw", "82vh" },
                title = $"{title} - 运行变量",
                content = url
            };
            await ZTContext.JSRuntime.InvokeVoidAsync("eval", $"layer.open({JsonSerializer.Serialize(options)})");
        }
        catch
        {
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;
        _timer?.Dispose();
        _timer = null;
    }
}
