using System.Windows;

namespace DesktopAvatar.Helpers.Ui;

/// <summary>
/// 消息框封装：保持与原桌面分身代码一致的调用签名，内部用系统 MessageBox 呈现。
/// </summary>
public static class ThemedMessageBox
{
    public enum MessageBoxIcon
    {
        Info,
        Warning,
        Error,
        Question
    }

    public static MessageBoxResult Show(
        string message,
        string title,
        MessageBoxButton buttons = MessageBoxButton.OK,
        MessageBoxIcon icon = MessageBoxIcon.Info,
        MessageBoxResult defaultResult = MessageBoxResult.None,
        Window? owner = null)
    {
        var image = icon switch
        {
            MessageBoxIcon.Warning => MessageBoxImage.Warning,
            MessageBoxIcon.Error => MessageBoxImage.Error,
            MessageBoxIcon.Question => MessageBoxImage.Question,
            _ => MessageBoxImage.Information
        };

        var result = owner is not null
            ? MessageBox.Show(owner, message, title, buttons, image)
            : MessageBox.Show(message, title, buttons, image);

        return result == MessageBoxResult.None ? defaultResult : result;
    }

    public static MessageBoxResult Question(
        string message,
        string title,
        MessageBoxButton buttons = MessageBoxButton.YesNo,
        MessageBoxResult defaultResult = MessageBoxResult.No)
    {
        return Show(message, title, buttons, MessageBoxIcon.Question, defaultResult);
    }

    public static void Error(string message, string title)
    {
        _ = Show(message, title, MessageBoxButton.OK, MessageBoxIcon.Error);
    }
}
