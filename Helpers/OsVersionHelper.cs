using System;

namespace DesktopAvatar.Helpers;

public static class OsVersionHelper
{
    /// <summary>当前系统是否为 Windows 11（内部版本号 22000 起）。</summary>
    public static bool IsWindows11_OrGreater
    {
        get
        {
            var version = Environment.OSVersion.Version;
            return version.Build >= 22000;
        }
    }
}
