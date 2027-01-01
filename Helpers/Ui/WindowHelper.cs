using System.Windows;
using Wpf.Ui.Appearance;

namespace DesktopAvatar.Helpers.Ui;

public static class WindowHelper
{
    /// <summary>
    /// 是否正在应用系统主题。
    ///
    /// <see cref="ApplicationThemeManager.ApplySystemTheme"/> 每次调用都会触发
    /// <see cref="ApplicationThemeManager.Changed"/>，主题没有变化时也一样。
    /// 诊断面板在 Changed 里重新应用主题，如果没有这个闸门，就会一路递归下去
    /// 直到栈溢出（进程以 0xc00000fd 直接退出）。
    /// </summary>
    private static bool _applyingSystemTheme;

    /// <summary>
    /// 尝试为窗口应用系统主题背景。FluentWindow 通过 XAML 中的 WindowBackdropType
    /// 附加属性自行处理背景材质，这里只负责同步应用主题，失败不影响功能。
    /// </summary>
    public static void TryApplySystemBackdrop(Window window)
    {
        if (_applyingSystemTheme)
        {
            return;
        }

        try
        {
            _applyingSystemTheme = true;
            ApplicationThemeManager.ApplySystemTheme();
        }
        catch
        {
            // 主题应用失败时使用默认主题，不阻塞窗口初始化。
        }
        finally
        {
            _applyingSystemTheme = false;
        }
    }
}
