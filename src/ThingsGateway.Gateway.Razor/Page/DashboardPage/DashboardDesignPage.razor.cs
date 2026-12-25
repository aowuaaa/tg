//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using Microsoft.AspNetCore.Components.Forms;

using YiZuTai.Core;

namespace ThingsGateway.Gateway.Razor;

public partial class DashboardDesignPage
{
    private const long MaxImageUploadBytes = 20 * 1024 * 1024;

    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".svg", ".gif", ".tif", ".bmp"
    };

    [Inject]
    [NotNull]
    private IStringLocalizer<ThingsGateway.Gateway.Razor._Imports>? GatewayLocalizer { get; set; }

    [Parameter]
    public string Id { get; set; } = string.Empty;

    private bool _uploading;
    private bool _uploadError;
    private string? _uploadMessage;

    private async Task OnUploadImageAsync(InputFileChangeEventArgs e)
    {
        _uploadMessage = null;
        _uploadError = false;

        var file = e.File;
        if (file == null)
            return;

        var ztFile = ZTFileManager.Instance.Get(Id);
        if (ztFile == null)
        {
            _uploadError = true;
            _uploadMessage = "上传失败：当前组态不存在";
            return;
        }

        var extension = Path.GetExtension(file.Name);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedImageExtensions.Contains(extension))
        {
            _uploadError = true;
            _uploadMessage = "仅支持 jpg/jpeg/png/svg/gif/tif/bmp 图片";
            return;
        }
        if (file.Size > MaxImageUploadBytes)
        {
            _uploadError = true;
            _uploadMessage = "图片大小不能超过 20MB";
            return;
        }

        _uploading = true;
        string? target = null;
        try
        {
            Directory.CreateDirectory(ztFile.ResourceFolder);
            var baseName = SanitizeFileName(Path.GetFileNameWithoutExtension(file.Name));
            if (string.IsNullOrWhiteSpace(baseName))
                baseName = "image";
            extension = extension.ToLowerInvariant();

            var fileName = baseName + extension;
            target = Path.Combine(ztFile.ResourceFolder, fileName);
            var index = 1;
            while (File.Exists(target))
            {
                fileName = $"{baseName}_{index}{extension}";
                target = Path.Combine(ztFile.ResourceFolder, fileName);
                index++;
            }

            await using (var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            await using (var input = file.OpenReadStream(MaxImageUploadBytes))
            {
                await input.CopyToAsync(output);
            }

            _uploadMessage = $"已上传：{fileName}（点击图片属性 → 选择图片即可选用）";
        }
        catch (Exception ex)
        {
            if (!string.IsNullOrEmpty(target) && File.Exists(target))
            {
                try { File.Delete(target); } catch { }
            }
            _uploadError = true;
            _uploadMessage = $"上传失败：{ex.Message}";
        }
        finally
        {
            _uploading = false;
        }
    }

    private static string SanitizeFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;

        var invalidChars = Path.GetInvalidFileNameChars();
        var chars = fileName.Trim().Select(c => invalidChars.Contains(c) || c == '.' ? '_' : c).ToArray();
        return new string(chars);
    }
}
