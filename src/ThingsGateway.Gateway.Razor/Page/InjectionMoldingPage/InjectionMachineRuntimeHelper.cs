//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using System.Globalization;

using ThingsGateway.Gateway.Application;

namespace ThingsGateway.Gateway.Razor.InjectionMolding;

public static class InjectionMachineRuntimeHelper
{
    public static string FormatValue(object? value, string? format)
    {
        if (value == null)
            return "--";

        try
        {
            if (!string.IsNullOrWhiteSpace(format))
            {
                if (format.Contains('{'))
                    return string.Format(CultureInfo.InvariantCulture, format, value);
                if (value is IFormattable formattable)
                    return formattable.ToString(format, CultureInfo.InvariantCulture);
            }

            return value switch
            {
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? "--",
            };
        }
        catch
        {
            return value.ToString() ?? "--";
        }
    }

    public static string GetStatusText(DeviceRuntime? device)
    {
        if (device == null)
            return "未找到设备";
        return device.DeviceStatus switch
        {
            DeviceStatusEnum.OnLine => "在线",
            DeviceStatusEnum.OffLine => "离线",
            DeviceStatusEnum.Pause => "暂停",
            _ => "初始化",
        };
    }

    public static string GetStatusColor(DeviceRuntime? device)
    {
        if (device == null)
            return "#8A9BB0";
        return device.DeviceStatus switch
        {
            DeviceStatusEnum.OnLine => "#3DDC97",
            DeviceStatusEnum.OffLine => "#FF6B6B",
            DeviceStatusEnum.Pause => "#FFB74D",
            _ => "#6FA8DC",
        };
    }
}
