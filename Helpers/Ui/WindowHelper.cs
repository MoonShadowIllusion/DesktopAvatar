using System.Windows;
using Wpf.Ui.Appearance;

namespace DesktopAvatar.Helpers.Ui;

public static class WindowHelper
{
    /// <summary>
    /// 尝试为窗口应用系统主题背景。FluentWindow 通过 XAML 中的 WindowBackdropType
    /// 附加属性自行处理背景材质，这里只负责同步应用主题，失败不影响功能。
    /// </summary>
    public static void TryApplySystemBackdrop(Window window)
    {
        try
        {
            ApplicationThemeManager.ApplySystemTheme();
        }
        catch
        {
            // 主题应用失败时使用默认主题，不阻塞窗口初始化。
        }
    }
}
