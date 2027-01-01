using System.Windows;
using DesktopAvatar.ViewModel.Windows;

namespace DesktopAvatar.View.Windows;

/// <summary>
/// 桌面分身的诊断与修复面板。
///
/// 入口有两个：控制中心 → 更多 → 诊断与修复…，以及启动失败后的诊断按钮。
/// 仅在用户主动打开面板后进行环境检查。
/// 检查与修复都在服务层完成，这里只负责显示。
/// 深浅色由主窗口统一跟随系统（WindowHelper.FollowSystemTheme），本窗口通过动态资源自动更新。
/// </summary>
public partial class ChildSessionDiagnosticsWindow
{
    /// <summary>
    /// 用视图模型构造窗口。
    /// </summary>
    /// <param name="viewModel">诊断面板的视图模型。</param>
    public ChildSessionDiagnosticsWindow(ChildSessionDiagnosticsWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    /// <summary>
    /// 关闭按钮：面板不保存任何状态，关掉即可。
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
