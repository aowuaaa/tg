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

namespace ThingsGateway.Gateway.Razor;

public enum GatewayMetricType
{
    [Description("变量实时值")]
    VariableValue,

    [Description("设备总数")]
    DeviceCount,

    [Description("在线设备数")]
    OnlineDeviceCount,

    [Description("变量总数")]
    VariableCount,

    [Description("在线变量数")]
    OnlineVariableCount,

    [Description("内存变量数")]
    MemoryVariableCount,

    [Description("设备在线率(%)")]
    OnlineDeviceRate,

    [Description("变量在线率(%)")]
    OnlineVariableRate,

    [Description("实时报警数")]
    AlarmCount,
}
