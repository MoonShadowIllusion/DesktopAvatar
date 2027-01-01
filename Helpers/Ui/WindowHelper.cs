using System.Windows;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace DesktopAvatar.Helpers.Ui;

public static class WindowHelper
{
    /// <summary>
    /// 让程序的深浅色跟随系统：先按当前系统主题应用一次，再监听之后的主题变化。
    /// 只需要在主窗口显示后调用一次——主题是应用级的，其他窗口用动态资源会自动更新；
    /// <see cref="SystemThemeWatcher"/> 需要窗口句柄，所以必须在窗口显示之后调用。
    /// </summary>
    /// <param name="window">接收系统主题变化消息的窗口</param>
    public static void FollowSystemTheme(Window window)
    {
        try
        {
            ApplicationThemeManager.ApplySystemTheme();
            SystemThemeWatcher.Watch(window, WindowBackdropType.Auto, updateAccents: true);
        }
        catch
        {
            // 主题跟随失败时使用 App.xaml 中的默认主题，不影响功能。
        }
    }
}
