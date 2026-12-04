namespace DesktopAvatar.Core.Config;

/// <summary>
/// 桌面分身独立版的应用配置根对象。
/// </summary>
public class AppConfig
{
    public ChildSessionConfig ChildSessionConfig { get; set; } = new();
}
