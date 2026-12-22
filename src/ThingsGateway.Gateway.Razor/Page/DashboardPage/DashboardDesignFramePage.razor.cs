//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using Microsoft.AspNetCore.Components.Authorization;

using YiZuTai.Core;

namespace ThingsGateway.Gateway.Razor;

public partial class DashboardDesignFramePage
{
    [Inject]
    [NotNull]
    private IStringLocalizer<ThingsGateway.Gateway.Razor._Imports>? GatewayLocalizer { get; set; }

    [Inject]
    [NotNull]
    private AuthenticationStateProvider? AuthenticationStateProvider { get; set; }

    [Parameter]
    public string Id { get; set; } = string.Empty;

    private bool _unauthorized;
    private bool _missing;

    protected override async Task OnParametersSetAsync()
    {
        var state = await AuthenticationStateProvider!.GetAuthenticationStateAsync();
        _unauthorized = state.User?.Identity?.IsAuthenticated != true;
        _missing = !_unauthorized && ZTFileManager.Instance.Get(Id) == null;
    }
}
