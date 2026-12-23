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

using YiZuTai.Control;

namespace ThingsGateway.Gateway.Razor.InjectionMolding;

[Category("注塑机")]
[DisplayName("注塑机")]
public class Model : BaseControl_WithBackground
{
    protected override Type GetViewType() => typeof(View);

    private string _DeviceName = string.Empty;
    [Category("注塑机")]
    [DisplayName("设备名称")]
    [Description("ThingsGateway 中的设备名称，用于读取实时状态与运行变量")]
    public virtual string DeviceName
    {
        get { return _DeviceName; }
        set
        {
            _DeviceName = value;
            RaisePropertyChanged();
        }
    }

    private string _MachineName = string.Empty;
    [Category("注塑机")]
    [DisplayName("显示名称")]
    [Description("机台卡片显示名称；留空时使用机台配置名称或设备名称")]
    [DefaultValue("")]
    public virtual string MachineName
    {
        get { return _MachineName; }
        set
        {
            _MachineName = value;
            RaisePropertyChanged();
        }
    }

    private string _StatusVariable = string.Empty;
    [Category("注塑机")]
    [DisplayName("状态变量")]
    [Description("可选；填写设备变量名后，卡片状态行显示该变量实时值；留空显示设备在线状态")]
    [DefaultValue("")]
    public virtual string StatusVariable
    {
        get { return _StatusVariable; }
        set
        {
            _StatusVariable = value;
            RaisePropertyChanged();
        }
    }

    private string _KeyMetricVariable = string.Empty;
    [Category("注塑机")]
    [DisplayName("关键指标变量")]
    [Description("可选；卡片上显示的变量名，例如周期或模次；留空时使用机台配置中的关键指标")]
    [DefaultValue("")]
    public virtual string KeyMetricVariable
    {
        get { return _KeyMetricVariable; }
        set
        {
            _KeyMetricVariable = value;
            RaisePropertyChanged();
        }
    }

    private string _KeyMetricLabel = string.Empty;
    [Category("注塑机")]
    [DisplayName("关键指标标签")]
    [Description("可选；关键指标显示名称，留空时使用变量名")]
    [DefaultValue("")]
    public virtual string KeyMetricLabel
    {
        get { return _KeyMetricLabel; }
        set
        {
            _KeyMetricLabel = value;
            RaisePropertyChanged();
        }
    }

    private string _KeyMetricUnit = string.Empty;
    [Category("注塑机")]
    [DisplayName("关键指标单位")]
    [Description("可选；留空时使用机台配置或变量的单位")]
    [DefaultValue("")]
    public virtual string KeyMetricUnit
    {
        get { return _KeyMetricUnit; }
        set
        {
            _KeyMetricUnit = value;
            RaisePropertyChanged();
        }
    }

    public Model()
    {
        Width = 240;
        Height = 130;
        Background = "#0D1C30";
        BackgroundOpacity = 0.9;
        Border = "#1F5B8E";
        BorderOpacity = 1;
        BorderThickness = 2;
        CornerRadius = 12;
    }
}
