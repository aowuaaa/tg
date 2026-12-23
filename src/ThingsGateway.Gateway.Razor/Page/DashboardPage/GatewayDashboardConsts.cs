//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

namespace ThingsGateway.Gateway.Razor;

public static class GatewayDashboardConsts
{
    public const string ResourcePrefix = "YiZuTai";
    public static readonly string DataFolder = Path.Combine("Data", "YiZuTai");
    public const string DefaultScreenId = "gateway-overview";
    public const string DefaultScreenName = "物联网关监控大屏";
    public const string InjectionLayoutScreenId = "injection-layout";
    public const string InjectionLayoutScreenName = "注塑机排列图";
    public const string ShareFileName = "dashboard-shares.json";
}
