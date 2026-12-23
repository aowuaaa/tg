//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

using YiZuTai.Core;
using YiZuTai.Model;

namespace ThingsGateway.Gateway.Razor;

public partial class DashboardPage
{
    [Inject]
    [NotNull]
    private IStringLocalizer<ThingsGateway.Gateway.Razor._Imports>? GatewayLocalizer { get; set; }

    [Inject]
    [NotNull]
    private NavigationManager? NavigationManager { get; set; }

    [Inject]
    [NotNull]
    private IJSRuntime? JSRuntime { get; set; }

    [SupplyParameterFromQuery(Name = "id")]
    public string? Id { get; set; }

    private List<ZTFile> _screens = new();
    private string? _selectedId;
    private bool _copied;

    protected override void OnInitialized()
    {
        _screens = ZTFileManager.Instance.Query(null)
            .OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        if (!string.IsNullOrWhiteSpace(Id) && _screens.Any(x => string.Equals(x.Id, Id, StringComparison.Ordinal)))
        {
            _selectedId = Id;
        }
        else if (_screens.Any(x => string.Equals(x.Id, GatewayDashboardConsts.DefaultScreenId, StringComparison.Ordinal)))
        {
            _selectedId = GatewayDashboardConsts.DefaultScreenId;
        }
        else
        {
            _selectedId = _screens.FirstOrDefault()?.Id;
        }
    }

    private void SelectScreen(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return;
        _selectedId = id;
        _copied = false;
    }

    private string? ShareKey => string.IsNullOrEmpty(_selectedId) ? null : GatewayDashboardShareStore.GetOrCreateKey(_selectedId!);

    private string SharePath => string.IsNullOrEmpty(ShareKey) ? string.Empty : $"/screen/{ShareKey}";

    private string ShareUrl => string.IsNullOrEmpty(SharePath) ? string.Empty : $"{NavigationManager!.BaseUri.TrimEnd('/')}{SharePath}";

    private string DesignPath => string.IsNullOrEmpty(_selectedId) ? string.Empty : $"/gateway/dashboard/design/{Uri.EscapeDataString(_selectedId)}";

    private string FramePath => string.IsNullOrEmpty(_selectedId) ? string.Empty : $"/gateway/dashboard/frame/{Uri.EscapeDataString(_selectedId)}";

    private async Task CopyShareLinkAsync()
    {
        if (string.IsNullOrEmpty(ShareUrl))
            return;
        try
        {
            await JSRuntime!.InvokeVoidAsync("gatewayDashboard.copyText", ShareUrl);
            _copied = true;
        }
        catch
        {
            _copied = false;
        }
    }
}
