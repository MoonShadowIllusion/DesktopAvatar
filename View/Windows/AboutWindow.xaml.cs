using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;
using DesktopAvatar.Helpers.Ui;

namespace DesktopAvatar.View.Windows;

/// <summary>
/// 关于窗口：信息来自原项目 BetterGI 的 AboutWindow。
/// </summary>
public partial class AboutWindow
{
    public AboutWindow()
    {
        InitializeComponent();
        SourceInitialized += (s, e) => WindowHelper.TryApplySystemBackdrop(this);

        Line1.Text = "备案信息";
        Line2.Text = "软著编号：软登字15156950号";
        Line3.Text = "发证日期： 2025SR0500752";

        var metadata = Assembly.GetExecutingAssembly()
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .ToDictionary(a => a.Key, a => a.Value);
        metadata.TryGetValue("BaseVersion", out var baseVersion);
        metadata.TryGetValue("BaseCommit", out var baseCommit);
        metadata.TryGetValue("BuildTime", out var buildTime);

        BaseInfoTextBlock.Text = $"基于 BetterGI {baseVersion ?? "未知版本"}（commit {baseCommit ?? "未知"}）";
        BuildTimeTextBlock.Text = $"构建时间：{buildTime ?? "未知"}";
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
