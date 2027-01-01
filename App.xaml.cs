using System;
using System.IO;
using System.Windows;
using DesktopAvatar.Helpers.Ui;
using DesktopAvatar.Service;
using DesktopAvatar.Service.ChildSession;
using DesktopAvatar.Service.Interface;
using DesktopAvatar.ViewModel.Windows;
using DesktopAvatar.View.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;

namespace DesktopAvatar;

public partial class App : Application
{
    private static ServiceProvider? _serviceProvider;

    /// <summary>获取 DI 服务；容器尚未就绪或未注册时返回 null。</summary>
    public static T? GetService<T>() where T : class
        => _serviceProvider?.GetService<T>();

    /// <summary>获取日志器；容器尚未就绪时返回空实现，不抛异常。</summary>
    public static ILogger<T> GetLogger<T>() where T : class
        => _serviceProvider?.GetService<ILogger<T>>() ?? NullLogger<T>.Instance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DesktopAvatar");
        Directory.CreateDirectory(dataDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                Path.Combine(dataDirectory, "logs", "app-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddSerilog(Log.Logger, dispose: true));
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<ChildSessionService>();
        services.AddSingleton<ChildSessionWindowViewModel>();
        services.AddSingleton<ChildSessionWindow>();
        services.AddSingleton<ChildSessionDiagnosticsWindowViewModel>();
        services.AddSingleton<ChildSessionDiagnosticsWindow>();
        _serviceProvider = services.BuildServiceProvider();

        var window = _serviceProvider.GetRequiredService<ChildSessionWindow>();
        MainWindow = window;
        window.Show();

        // 深浅色跟随系统，并在运行中系统主题变化时自动更新
        WindowHelper.FollowSystemTheme(window);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.GetService<ChildSessionService>()?.Dispose();
        _serviceProvider?.Dispose();
        _serviceProvider = null;
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
