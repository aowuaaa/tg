//------------------------------------------------------------------------------
//  此代码版权声明为全文件覆盖，如有原作者特别声明，会在下方手动补充
//  此代码版权（除特别声明外的代码）归作者本人Diego所有
//  源代码使用协议遵循本仓库的开源协议及附加协议
//  Gitee源代码仓库：https://gitee.com/diego2098/ThingsGateway
//  Github源代码仓库：https://github.com/kimdiego2098/ThingsGateway
//  使用文档：https://thingsgateway.cn/
//  QQ群：605534569
//------------------------------------------------------------------------------

using YiZuTai;
using YiZuTai.Control;
using YiZuTai.Core;
using YiZuTai.Enums;
using YiZuTai.Model;

using ThingsGateway.Gateway.Razor.InjectionMolding;

using YztDateTime = YiZuTai.Sample.DataSources.DateTime;
using YztHyperLink = YiZuTai.Sample.HyperLinkSources.Link;
using YztHyperLinkTarget = YiZuTai.Sample.Enums.HyperLinkTarget;
using YztInput = YiZuTai.Sample.DataSources.Input;
using YztInjectionMachine = ThingsGateway.Gateway.Razor.InjectionMolding.Model;
using YztRectangle = YiZuTai.Sample.Controls.Rectangle.Model;
using YztRing = YiZuTai.Sample.Controls.Progress.Ring.Model;
using YztTextBlock = YiZuTai.Sample.Controls.TextBlock.Model;

namespace ThingsGateway.Gateway.Razor;

public static class GatewayDashboardSeed
{
    public static void EnsureDefaultScreen()
    {
        InjectionMachineRegistry.EnsureDefaultConfig();

        var ztFile = GetOrCreateScreen(GatewayDashboardConsts.DefaultScreenId, GatewayDashboardConsts.DefaultScreenName, "物联网关监控大屏默认模板");
        var layoutFile = GetOrCreateScreen(GatewayDashboardConsts.InjectionLayoutScreenId, GatewayDashboardConsts.InjectionLayoutScreenName, "注塑机排列图，可点击机台查看运行变量");

        var defaultKey = GatewayDashboardShareStore.GetOrCreateKey(ztFile.Id);
        var layoutKey = GatewayDashboardShareStore.GetOrCreateKey(layoutFile.Id);

        var contentFile = Path.Combine(ztFile.Folder, ZTFile.CONTENT_FILE);
        if (!File.Exists(contentFile))
            ztFile.SaveProject(CreateDefaultProject(layoutKey));
        else
            EnsureDefaultProjectNavigation(ztFile, layoutKey);

        var layoutContentFile = Path.Combine(layoutFile.Folder, ZTFile.CONTENT_FILE);
        if (!File.Exists(layoutContentFile))
            layoutFile.SaveProject(CreateInjectionLayoutProject(defaultKey));
    }

    private static void EnsureDefaultProjectNavigation(ZTFile ztFile, string layoutKey)
    {
        try
        {
            var contentFile = Path.Combine(ztFile.Folder, ZTFile.CONTENT_FILE);
            var content = File.ReadAllText(contentFile);
            if (content.Contains("InjectionLayoutButton", StringComparison.Ordinal) || content.Contains(layoutKey, StringComparison.Ordinal))
                return;

            var project = ztFile.OpenProject();
            if (project == null)
                return;
            project.Controls.Add(CreateNavButton("InjectionLayoutButton", 96, 922, 420, 56, "进入注塑机排列图 →", $"/screen/render/{layoutKey}", 20, "#06131F", "#38BDF8", "#7DD3FC"));
            project.Controls.Add(CreateText("InjectionLayoutTip", 540, 930, 360, 40, "点击查看全厂注塑机布局与机台运行变量", 16, "#5F8FB8", TextAnchor.start));
            ztFile.SaveProject(project);
        }
        catch
        {
        }
    }

    private static ZTFile GetOrCreateScreen(string id, string name, string description)
    {
        var file = ZTFileManager.Instance.Get(id);
        if (file != null)
            return file;

        file = new ZTFile
        {
            Id = id,
            Name = name,
            Description = description,
        };
        ZTFileManager.Instance.Add(file);
        return file;
    }

    private static Project CreateDefaultProject(string layoutKey)
    {
        var project = new Project
        {
            Width = 1920,
            Height = 1080,
            BodyColor = "#050B18",
            Background = "#050B18",
            BackgroundOpacity = 1,
            Stretch = Stretch.UniformToFill,
            StyleShotcut = "样式-深色",
        };

        project.Controls.Add(CreateRectangle("HeaderLine", 60, 116, 1800, 2, "#1E5B8C", 0.9, "#1E5B8C", 0, 0, 0.9));
        project.Controls.Add(CreateText("TitleText", 60, 26, 1120, 74, "ThingsGateway 物联网关监控大屏", 42, "#E8F5FF", TextAnchor.start, TextFontWeight.bold));
        project.Controls.Add(CreateText("SubtitleText", 62, 100, 1000, 28, "实时数据看板 · 组态设计 · 多端展示", 16, "#6F9FC8", TextAnchor.start));
        project.Controls.Add(CreateClockText("ClockText", 1320, 34, 540, 50, 26, "#6FE3FF"));

        CreateSummaryCard(project, 1, 60, 150, "设备总数", GatewayMetricType.DeviceCount, "#4FC3F7");
        CreateSummaryCard(project, 2, 520, 150, "在线设备", GatewayMetricType.OnlineDeviceCount, "#3DDC97");
        CreateSummaryCard(project, 3, 980, 150, "变量总数", GatewayMetricType.VariableCount, "#FFB74D");
        CreateSummaryCard(project, 4, 1440, 150, "在线变量", GatewayMetricType.OnlineVariableCount, "#BA68C8");

        project.Controls.Add(CreateRectangle("LeftPanel", 60, 330, 900, 680, "#0B192B", 0.88, "#1B4F72", 1.5, 12));
        project.Controls.Add(CreateRectangle("RightPanel", 960, 330, 900, 680, "#0B192B", 0.88, "#1B4F72", 1.5, 12));
        project.Controls.Add(CreateText("LeftPanelTitle", 90, 348, 800, 44, "实时变量与接入说明", 24, "#D8ECFF", TextAnchor.start, TextFontWeight.bold));
        project.Controls.Add(CreateText("RightPanelTitle", 990, 348, 800, 44, "设备与变量在线率", 24, "#D8ECFF", TextAnchor.start, TextFontWeight.bold));

        var guideLines = new[]
        {
            "1. 点击顶部“设计组态”，进入 YiZuTai 可视化设计器",
            "2. 拖入文本、环形进度、图表等控件，调整位置与样式",
            "3. 在属性面板选择数据源“网关数据”，配置指标类型或设备变量",
            "4. 选择“变量实时值”时，填写设备名称与变量名称",
            "5. 保存后，本页面与独立只读大屏会自动加载最新组态",
            "6. 点击“打开大屏”获取无需登录的只读展示链接",
        };
        for (var i = 0; i < guideLines.Length; i++)
        {
            project.Controls.Add(CreateText($"GuideLine{i + 1}", 96, 420 + i * 68, 820, 40, guideLines[i], 20, "#9CC4E8", TextAnchor.start));
        }

        project.Controls.Add(CreateRectangle("GuideDivider", 96, 848, 828, 1, "#1B4F72", 0.7, "#1B4F72", 0, 0, 0.7));
        project.Controls.Add(CreateText("GuideTip", 96, 872, 828, 40, "数据来源：ThingsGateway 运行态 GlobalData（设备、变量、内存变量、报警）", 18, "#5F8FB8", TextAnchor.start));

        project.Controls.Add(CreateRateRing("DeviceRateRing", 1010, 440, GatewayMetricType.OnlineDeviceRate, "#3DDC97"));
        project.Controls.Add(CreateText("DeviceRateLabel", 1010, 792, 330, 42, "设备在线率", 22, "#9CC4E8", TextAnchor.middle, TextFontWeight.bold));
        project.Controls.Add(CreateRateRing("VariableRateRing", 1490, 440, GatewayMetricType.OnlineVariableRate, "#4FC3F7"));
        project.Controls.Add(CreateText("VariableRateLabel", 1490, 792, 330, 42, "变量在线率", 22, "#9CC4E8", TextAnchor.middle, TextFontWeight.bold));
        project.Controls.Add(CreateText("RightTip", 1010, 900, 810, 36, "在线率按当前运行态设备 / 变量数量实时计算", 18, "#5F8FB8", TextAnchor.middle));

        project.Controls.Add(CreateNavButton("InjectionLayoutButton", 96, 922, 420, 56, "进入注塑机排列图 →", $"/screen/render/{layoutKey}", 20, "#06131F", "#38BDF8", "#7DD3FC"));
        project.Controls.Add(CreateText("InjectionLayoutTip", 540, 930, 360, 40, "点击查看全厂注塑机布局与机台运行变量", 16, "#5F8FB8", TextAnchor.start));

        project.Controls.Add(CreateText("FooterText", 60, 1024, 1800, 30, "ThingsGateway × YiZuTai · 大屏运行时由组态文件驱动，可在后台设计器中动态调整", 15, "#4E6C8A", TextAnchor.middle));

        return project;
    }

    private static Project CreateInjectionLayoutProject(string defaultKey)
    {
        var project = new Project
        {
            Width = 1920,
            Height = 1080,
            BodyColor = "#050B18",
            Background = "#050B18",
            BackgroundOpacity = 1,
            Stretch = Stretch.UniformToFill,
            StyleShotcut = "样式-深色",
        };

        project.Controls.Add(CreateRectangle("HeaderLine", 60, 116, 1800, 2, "#1E5B8C", 0.9, "#1E5B8C", 0, 0, 0.9));
        project.Controls.Add(CreateText("TitleText", 60, 26, 1200, 74, "全厂注塑机排列图", 42, "#E8F5FF", TextAnchor.start, TextFontWeight.bold));
        project.Controls.Add(CreateText("SubtitleText", 62, 100, 1200, 28, "点击机台查看运行变量 · 在设计器中拖拽调整位置与排布", 16, "#6F9FC8", TextAnchor.start));
        project.Controls.Add(CreateNavButton("BackHomeButton", 1560, 36, 300, 52, "← 返回总览", $"/screen/render/{defaultKey}", 18, "#E8F5FF", "#1F5B8E", "#4FC3F7"));

        project.Controls.Add(CreateRectangle("WorkshopArea", 80, 220, 1760, 760, "#081523", 0.55, "#1B4F72", 1.5, 16));
        project.Controls.Add(CreateText("WorkshopTip", 110, 238, 1600, 34, "车间机台布局（示例占位，请在属性中填写设备名称，或从工具箱继续拖入“注塑机”控件）", 16, "#5F8FB8", TextAnchor.start));

        var positions = new[]
        {
            (150d, 300d), (710d, 300d), (1270d, 300d),
            (150d, 540d), (710d, 540d), (1270d, 540d)
        };
        for (var i = 0; i < positions.Length; i++)
        {
            project.Controls.Add(CreateInjectionMachine($"InjectionMachine{i + 1}", positions[i].Item1, positions[i].Item2));
        }

        project.Controls.Add(CreateText("FooterText", 60, 1024, 1800, 30, "ThingsGateway × YiZuTai · 注塑机排列图可在后台设计器中可视化调整，保存后刷新大屏即可生效", 15, "#4E6C8A", TextAnchor.middle));

        return project;
    }

    private static YztTextBlock CreateNavButton(string name, double left, double top, double width, double height, string content, string url, double fontSize, string foreground, string background, string border)
    {
        var button = CreateText(name, left, top, width, height, content, fontSize, foreground, TextAnchor.middle, TextFontWeight.bold);
        button.Background = background;
        button.BackgroundOpacity = 1;
        button.Border = border;
        button.BorderOpacity = 1;
        button.BorderThickness = 2;
        button.CornerRadius = 10;
        button.HyperLinkSource = new YztHyperLink
        {
            Url = url,
            Target = YztHyperLinkTarget._self,
            WindowTitle = content,
            MaxMin = true,
        };
        return button;
    }

    private static YztInjectionMachine CreateInjectionMachine(string name, double left, double top)
    {
        return new YztInjectionMachine
        {
            Name = name,
            Left = left,
            Top = top,
            Width = 400,
            Height = 170,
        };
    }

    private static void CreateSummaryCard(Project project, int index, double left, double top, string label, GatewayMetricType metric, string accentColor)
    {
        const double width = 420;
        const double height = 140;
        project.Controls.Add(CreateRectangle($"Card{index}Bg", left, top, width, height, "#0D1C30", 0.9, "#1F5B8E", 2, 10, 0.85));
        project.Controls.Add(CreateText($"Card{index}Label", left + 24, top + 16, width - 48, 32, label, 20, "#8EB4D9", TextAnchor.start));
        project.Controls.Add(CreateMetricText($"Card{index}Value", left + 24, top + 52, width - 48, 68, metric, 44, accentColor, TextAnchor.start, TextFontWeight.bold));
    }

    private static YztRectangle CreateRectangle(string name, double left, double top, double width, double height, string background, double backgroundOpacity, string border, double borderThickness, double cornerRadius, double borderOpacity = 1)
    {
        return new YztRectangle
        {
            Name = name,
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            Background = background,
            BackgroundOpacity = backgroundOpacity,
            Border = border,
            BorderOpacity = borderOpacity,
            BorderThickness = borderThickness,
            CornerRadius = cornerRadius,
        };
    }

    private static YztTextBlock CreateText(string name, double left, double top, double width, double height, string content, double fontSize, string color, TextAnchor anchor, TextFontWeight weight = TextFontWeight.normal)
    {
        return new YztTextBlock
        {
            Name = name,
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            Format = "{value}",
            Value = new YztInput { Content = content },
            FontSize = fontSize,
            Foreground = color,
            TextAnchor = anchor,
            FontWeight = weight,
            BackgroundOpacity = 0,
            BorderThickness = 0,
        };
    }

    private static YztTextBlock CreateClockText(string name, double left, double top, double width, double height, double fontSize, string color)
    {
        return new YztTextBlock
        {
            Name = name,
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            Format = "{value}",
            Value = new YztDateTime { Format = "yyyy-MM-dd HH:mm:ss", Period = 1 },
            FontSize = fontSize,
            Foreground = color,
            TextAnchor = TextAnchor.end,
            FontWeight = TextFontWeight.bold,
            BackgroundOpacity = 0,
            BorderThickness = 0,
        };
    }

    private static YztTextBlock CreateMetricText(string name, double left, double top, double width, double height, GatewayMetricType metric, double fontSize, string color, TextAnchor anchor, TextFontWeight weight = TextFontWeight.normal)
    {
        return new YztTextBlock
        {
            Name = name,
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            Format = "{value}",
            Value = new GatewayMetricDataSource { Metric = metric, Period = 1 },
            FontSize = fontSize,
            Foreground = color,
            TextAnchor = anchor,
            FontWeight = weight,
            BackgroundOpacity = 0,
            BorderThickness = 0,
        };
    }

    private static YztRing CreateRateRing(string name, double left, double top, GatewayMetricType metric, string color)
    {
        return new YztRing
        {
            Name = name,
            Left = left,
            Top = top,
            Width = 330,
            Height = 330,
            MinValue = 0,
            MaxValue = 100,
            Value = new GatewayMetricDataSource { Metric = metric, Period = 1 },
            TextFormat = "{value}%",
            TextFontSize = 40,
            TextForeground = "#E6FFF6",
            ProgressForeground = color,
            Background = "#102A43",
            BackgroundOpacity = 0.9,
            BorderThickness = 0,
            InnerBackground = "#081523",
            InnerBackgroundOpacity = 1,
            InnerSize = 78,
        };
    }
}
