//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using System.ComponentModel;
using System.Globalization;

using YiZuTai.DataSource;

namespace ThingsGateway.Gateway.Razor;

[Category("物联网关")]
[DisplayName("网关数据")]
public class GatewayMetricDataSource : AbstractAutoRefreshOnTimerDataSource
{
    [Category("物联网关")]
    [DisplayName("指标类型")]
    [Description("选择要显示的网关运行指标，或选择“变量实时值”读取指定设备变量。")]
    public GatewayMetricType Metric { get; set; } = GatewayMetricType.DeviceCount;

    [Category("物联网关")]
    [DisplayName("设备名称")]
    [Description("指标类型为“变量实时值”时使用；留空时变量名称支持“设备名.变量名”或内存变量名。")]
    public string DeviceName { get; set; } = string.Empty;

    [Category("物联网关")]
    [DisplayName("变量名称")]
    [Description("指标类型为“变量实时值”时使用。")]
    public string VariableName { get; set; } = string.Empty;

    [Category("物联网关")]
    [DisplayName("值格式")]
    [Description("可选，使用 {0} 表示当前值，例如：{0} ℃。留空则直接显示原值。")]
    public string ValueFormat { get; set; } = "{0}";

    public GatewayMetricDataSource()
    {
        Period = 1;
        Value = "0";
    }

    public override void Start()
    {
        if (!IsRuning)
        {
            try
            {
                var value = GetCurrentValue();
                if (!string.Equals(Value, value, StringComparison.Ordinal))
                    Value = value;
            }
            catch
            {
            }
        }
        base.Start();
    }

    public override bool RefreshValue()
    {
        var value = GetCurrentValue();
        if (string.Equals(Value, value, StringComparison.Ordinal))
            return false;
        Value = value;
        return true;
    }

    private string GetCurrentValue()
    {
        try
        {
            return Metric switch
            {
                GatewayMetricType.VariableValue => GetVariableValue(),
                GatewayMetricType.DeviceCount => FormatValue(GlobalData.ReadOnlyIdDevices.Count.ToString(CultureInfo.InvariantCulture)),
                GatewayMetricType.OnlineDeviceCount => FormatValue(CountOnlineDevices().ToString(CultureInfo.InvariantCulture)),
                GatewayMetricType.VariableCount => FormatValue(GlobalData.ReadOnlyIdVariables.Count.ToString(CultureInfo.InvariantCulture)),
                GatewayMetricType.OnlineVariableCount => FormatValue(CountOnlineVariables().ToString(CultureInfo.InvariantCulture)),
                GatewayMetricType.MemoryVariableCount => FormatValue(GlobalData.MemoryVariableRuntimes.Count.ToString(CultureInfo.InvariantCulture)),
                GatewayMetricType.OnlineDeviceRate => FormatValue(GetOnlineDeviceRate()),
                GatewayMetricType.OnlineVariableRate => FormatValue(GetOnlineVariableRate()),
                GatewayMetricType.AlarmCount => FormatValue(GlobalData.ReadOnlyRealAlarmIdVariables.Count.ToString(CultureInfo.InvariantCulture)),
                _ => "--",
            };
        }
        catch
        {
            return FormatValue("--");
        }
    }

    private string GetVariableValue()
    {
        var variableName = VariableName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(variableName))
            return FormatValue("--");

        ThingsGateway.Gateway.Application.VariableRuntime? variable = null;
        var found = false;
        var deviceName = DeviceName?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(deviceName))
        {
            found = GlobalData.TryGetVariable(deviceName, variableName, out variable);
        }
        else
        {
            found = GlobalData.TryGetVariable(variableName, out variable);
        }

        if (!found || variable == null)
            return FormatValue("--");

        var value = variable.Value switch
        {
            null => "--",
            string s => s,
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => variable.Value.ToString() ?? "--",
        };
        return FormatValue(value);
    }

    private static int CountOnlineDevices()
    {
        return GlobalData.ReadOnlyIdDevices.Values.Count(device => device.DeviceStatus == DeviceStatusEnum.OnLine);
    }

    private static int CountOnlineVariables()
    {
        return GlobalData.ReadOnlyIdVariables.Values.Count(variable => variable.IsOnline);
    }

    private static string GetOnlineDeviceRate()
    {
        var total = GlobalData.ReadOnlyIdDevices.Count;
        if (total == 0)
            return "0.0";
        var online = CountOnlineDevices();
        return (online * 100d / total).ToString("F1", CultureInfo.InvariantCulture);
    }

    private static string GetOnlineVariableRate()
    {
        var total = GlobalData.ReadOnlyIdVariables.Count;
        if (total == 0)
            return "0.0";
        var online = CountOnlineVariables();
        return (online * 100d / total).ToString("F1", CultureInfo.InvariantCulture);
    }

    private string FormatValue(string value)
    {
        if (string.IsNullOrWhiteSpace(ValueFormat))
            return value;
        try
        {
            return string.Format(CultureInfo.InvariantCulture, ValueFormat, value);
        }
        catch (FormatException)
        {
            return value;
        }
    }
}
