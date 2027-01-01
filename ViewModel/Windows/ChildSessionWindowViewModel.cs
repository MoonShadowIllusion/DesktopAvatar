using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using DesktopAvatar.Core.Config;
using DesktopAvatar.Service.ChildSession;
using DesktopAvatar.View.Windows;
using DesktopAvatar.Helpers.Ui;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using Wpf.Ui.Controls;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

namespace DesktopAvatar.ViewModel.Windows;

public partial class ChildSessionWindowViewModel : ObservableObject
{
    private const double DefaultWindowWidth = 1280d;
    private const double SmallWindowWidth = 500d;

    private readonly ChildSessionService _childSessionService;
    private readonly DispatcherTimer _notificationTimer;
    private bool _startRequested;
    private bool _passwordPromptNotified;
    private ChildSessionDiagnosticsWindow? _diagnosticsWindow;
    private AboutWindow? _aboutWindow;

    [ObservableProperty]
    private bool _isDiagnosticsSuggested;

    [ObservableProperty]
    private Brush _connectionStatusBrush = Brushes.Red;

    [ObservableProperty]
    private string _connectionStatusToolTip = "桌面分身未启动";

    [ObservableProperty]
    private string _connectionStatusTitle = "桌面分身尚未启动";

    [ObservableProperty]
    private string _connectionStatusDescription = "点击“启动并连接”，程序将创建独立桌面并建立 RDP 连接。";

    [ObservableProperty]
    private string _rdpStatusText = "RDP 未连接";

    [ObservableProperty]
    private string _childSessionStatusText = "桌面分身会话未创建";

    [ObservableProperty]
    private bool _isRdpConnected;

    [ObservableProperty]
    private bool _isConnectionPromptVisible = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSessionInteractionEnabled))]
    private bool _isSessionClosing;

    [ObservableProperty]
    private bool _isTopmost;

    [ObservableProperty]
    private bool _isAdaptive = true;

    [ObservableProperty]
    private bool _isOneToOne;

    [ObservableProperty]
    private bool _keepAspectRatio = true;

    [ObservableProperty]
    private WindowPositionConfig? _normalWindowPosition;

    [ObservableProperty]
    private WindowPositionConfig? _smallWindowPosition;

    [ObservableProperty]
    private int _smallWindowResizeRequest;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowSizeModeMenuHeader))]
    [NotifyPropertyChangedFor(nameof(WindowSizeModeMenuToolTip))]
    [NotifyPropertyChangedFor(nameof(WindowResizeTargetWidth))]
    private bool _isSmallWindowMode;

    [ObservableProperty]
    private bool _sendSystemShortcutsToRemote = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WatchModeMenuHeader))]
    [NotifyPropertyChangedFor(nameof(WatchModeMenuToolTip))]
    private bool _isWatchModeEnabled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AudioButtonToolTip))]
    private bool _isAudioMuted;

    [ObservableProperty]
    private bool _isNotificationOpen;

    [ObservableProperty]
    private string _notificationTitle = "";

    [ObservableProperty]
    private string _notificationMessage = "";

    [ObservableProperty]
    private InfoBarSeverity _notificationSeverity = InfoBarSeverity.Informational;

    /// <summary>
    /// 当前通知是否附带“诊断与修复”入口。只跟随单条通知，
    /// 避免连接失败后其他无关通知（如静音、游戏鼠标切换）也显示诊断按钮。
    /// </summary>
    [ObservableProperty]
    private bool _isNotificationDiagnosticsVisible;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ToggleSendSystemShortcutsToRemoteCommand))]
    private bool _isSystemShortcutsReconnectPending;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ToggleAudioMutedCommand))]
    private bool _isAudioReconnectPending;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearSavedCredentialCommand))]
    private bool _hasSavedCredential;

    /// <summary>
    /// 当前选中的桌面分辨率，格式为“宽x高”，用于菜单勾选。
    /// </summary>
    public string ResolutionKey =>
        $"{_childSessionService.DesktopWidth}x{_childSessionService.DesktopHeight}";

    /// <summary>
    /// 当前桌面分辨率的宽高比，用于窗口保持宽高比与小窗缩放。
    /// </summary>
    public double AspectRatio =>
        (double)_childSessionService.DesktopWidth / _childSessionService.DesktopHeight;

    public string TopmostButtonToolTip => IsTopmost ? "取消置顶" : "置顶";

    public string AudioButtonToolTip => IsAudioMuted
        ? "开启桌面分身声音，不影响主桌面的其他程序；切换时会自动重新连接 RDP"
        : "关闭桌面分身声音，不影响主桌面的其他程序；切换时会自动重新连接 RDP";

    public string WindowSizeModeMenuHeader => IsSmallWindowMode ? "还原窗口" : "小窗模式";

    public string WindowSizeModeMenuToolTip => IsSmallWindowMode
        ? "将桌面分身窗口还原至默认大小"
        : "将桌面分身窗口缩放至小窗宽度，并按当前分辨率的比例同步缩小高度";

    public string WatchModeMenuHeader => IsWatchModeEnabled ? "控制模式" : "观看模式";

    public string WatchModeMenuToolTip => IsWatchModeEnabled
        ? "退出观看模式"
        : "桌面分身画面仅可观看，键鼠不会生效";

    public double WindowResizeTargetWidth => IsSmallWindowMode
        ? SmallWindowWidth
        : DefaultWindowWidth;

    public bool HasChildSession => _childSessionService.ChildSessionId is not null;

    public bool IsSessionInteractionEnabled => !IsSessionClosing;

    public ChildSessionWindowViewModel(ChildSessionService childSessionService)
    {
        _childSessionService = childSessionService;
        _isTopmost = _childSessionService.TopmostEnabled;
        _isAdaptive = _childSessionService.SmartSizingEnabled;
        _isOneToOne = !_isAdaptive;
        _keepAspectRatio = _childSessionService.KeepAspectRatio;
        _normalWindowPosition = _childSessionService.NormalWindowPosition;
        _smallWindowPosition = _childSessionService.SmallWindowPosition;
        _sendSystemShortcutsToRemote = _childSessionService.SendSystemShortcutsToRemote;
        _isAudioMuted = _childSessionService.AudioMuted;
        _hasSavedCredential = _childSessionService.HasSavedCredential;
        _notificationTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromSeconds(5)
        };
        _notificationTimer.Tick += OnNotificationTimerTick;
        _childSessionService.StateChanged += OnChildSessionStateChanged;
        _childSessionService.ConnectionFailed += OnChildSessionConnectionFailed;
        _childSessionService.SystemShortcutsReconnectCompleted +=
            OnSystemShortcutsReconnectCompleted;
        _childSessionService.AudioReconnectCompleted += OnAudioReconnectCompleted;
        _childSessionService.ResolutionReconnectCompleted += OnResolutionReconnectCompleted;
        UpdateConnectionStatus();
    }

    partial void OnNormalWindowPositionChanged(WindowPositionConfig? value)
    {
        _childSessionService.NormalWindowPosition = value;
    }

    partial void OnSmallWindowPositionChanged(WindowPositionConfig? value)
    {
        _childSessionService.SmallWindowPosition = value;
    }

    public async Task<bool> LogoffAndHideAsync(bool hide = true, uint? expectedSessionId = null)
    {
        if (IsSessionClosing)
        {
            return false;
        }

        IsSessionClosing = true;
        UpdateConnectionStatus();

        try
        {
            // 先让“正在关闭”状态完成渲染，再执行可能耗时的注销操作。
            await Dispatcher.Yield(DispatcherPriority.Render);
            await _childSessionService.LogoffAndHideAsync(expectedSessionId, hide);
            return true;
        }
        catch (Exception exception)
        {
            ShowError(exception);
            return false;
        }
        finally
        {
            IsSessionClosing = false;
            UpdateConnectionStatus();
        }
    }

    partial void OnIsTopmostChanged(bool value)
    {
        OnPropertyChanged(nameof(TopmostButtonToolTip));
    }

    /// <summary>
    /// 启动桌面分身的命令入口。直接尝试连接，失败后提供诊断按钮，
    /// 由用户主动打开诊断面板检查环境。
    /// </summary>
    [RelayCommand]
    private async Task StartAsync()
    {
        // 环境条件只在用户主动诊断时检查，避免挡住本来可以连上的用户。
        IsDiagnosticsSuggested = false;
        _startRequested = true;
        IsConnectionPromptVisible = false;

        try
        {
            await Dispatcher.Yield(DispatcherPriority.Background);
            await ExecuteAsync(_childSessionService.StartAsync, suggestDiagnosticsOnError: true);
        }
        finally
        {
            _startRequested = false;
            UpdateConnectionStatus();
        }
    }

    [RelayCommand]
    private void Hide()
    {
        Execute(_childSessionService.HideWindow);
    }

    [RelayCommand]
    private void SwitchWindow()
    {
        Execute(_childSessionService.ShowChildSessionTaskView);
    }

    /// <summary>
    /// 关闭桌面分身：确认后注销，其中的程序随之停止。本程序继续运行，可以再次启动。
    /// </summary>
    [RelayCommand]
    private async Task CloseSessionAsync()
    {
        var expectedSessionId = _childSessionService.ChildSessionId;
        if (expectedSessionId is null)
        {
            return;
        }

        var result = ThemedMessageBox.Show(
            "其中运行的软件都会关闭，没有保存的数据会丢失。是否关闭桌面分身？",
            "关闭桌面分身",
            MessageBoxButton.YesNo,
            ThemedMessageBox.MessageBoxIcon.Warning,
            MessageBoxResult.No,
            Application.Current.Windows.OfType<ChildSessionWindow>().FirstOrDefault());
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        // 窗口即主程序：注销后保持显示，回到“启动并连接”的提示界面。
        await LogoffAndHideAsync(hide: false, expectedSessionId: expectedSessionId);
    }

    /// <summary>
    /// 选择桌面分辨率；已连接时自动重新连接 RDP 使新分辨率生效。
    /// </summary>
    /// <param name="resolutionKey">分辨率，格式为“宽x高”</param>
    [RelayCommand]
    private void SelectResolution(string? resolutionKey)
    {
        if (!TryParseResolution(resolutionKey, out var width, out var height))
        {
            return;
        }

        if (width == _childSessionService.DesktopWidth
            && height == _childSessionService.DesktopHeight)
        {
            // 点击已选中的项时菜单会先把它反选，重新通知一次恢复勾选
            OnPropertyChanged(nameof(ResolutionKey));
            return;
        }

        try
        {
            var reconnectStarted = _childSessionService.SetDesktopSize(width, height);
            ShowNotification(
                reconnectStarted ? "正在应用分辨率" : "分辨率已保存",
                reconnectStarted
                    ? $"RDP 正在自动重新连接，连接完成后按 {width} × {height} 显示。"
                    : $"当前没有桌面分身会话，分辨率 {width} × {height} 将在下次连接时生效。",
                InfoBarSeverity.Informational);
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
        finally
        {
            OnPropertyChanged(nameof(ResolutionKey));
            OnPropertyChanged(nameof(AspectRatio));
            UpdateConnectionStatus();
        }
    }

    private static bool TryParseResolution(string? resolutionKey, out int width, out int height)
    {
        width = 0;
        height = 0;
        var parts = resolutionKey?.Split('x');
        return parts is { Length: 2 }
               && int.TryParse(parts[0], out width)
               && int.TryParse(parts[1], out height)
               && width > 0
               && height > 0;
    }

    [RelayCommand]
    private void UseAdaptive()
    {
        if (!Execute(() => _childSessionService.SetSmartSizing(true)))
        {
            return;
        }

        IsAdaptive = true;
        IsOneToOne = false;
        OnPropertyChanged(nameof(IsAdaptive));
        OnPropertyChanged(nameof(IsOneToOne));
    }

    [RelayCommand]
    private void UseOneToOne()
    {
        if (!Execute(() => _childSessionService.SetSmartSizing(false)))
        {
            return;
        }

        IsAdaptive = false;
        IsOneToOne = true;
        OnPropertyChanged(nameof(IsAdaptive));
        OnPropertyChanged(nameof(IsOneToOne));
    }

    [RelayCommand]
    private void ToggleSmallWindowMode()
    {
        IsSmallWindowMode = !IsSmallWindowMode;
        SmallWindowResizeRequest++;
    }

    [RelayCommand]
    private void ToggleKeepAspectRatio()
    {
        if (!Execute(() => _childSessionService.SetKeepAspectRatio(!KeepAspectRatio)))
        {
            return;
        }

        KeepAspectRatio = _childSessionService.KeepAspectRatio;
    }

    [RelayCommand(CanExecute = nameof(CanToggleSendSystemShortcutsToRemote))]
    private void ToggleSendSystemShortcutsToRemote()
    {
        try
        {
            var reconnectStarted = _childSessionService.SetSendSystemShortcutsToRemote(
                !SendSystemShortcutsToRemote);
            SendSystemShortcutsToRemote = _childSessionService.SendSystemShortcutsToRemote;
            IsSystemShortcutsReconnectPending = reconnectStarted;
            UpdateConnectionStatus();

            ShowNotification(
                reconnectStarted ? "正在应用设置" : "设置已保存",
                reconnectStarted
                    ? "RDP 正在自动重新连接，连接完成后系统组合键设置生效。"
                    : "当前没有桌面分身会话，系统组合键设置将在下次连接时生效。",
                InfoBarSeverity.Informational);
        }
        catch (Exception exception)
        {
            IsSystemShortcutsReconnectPending = false;
            SendSystemShortcutsToRemote = _childSessionService.SendSystemShortcutsToRemote;
            ShowNotification(
                "设置切换失败",
                exception.GetBaseException().Message,
                InfoBarSeverity.Error,
                TimeSpan.FromSeconds(8));
            UpdateConnectionStatus();
        }
    }

    private bool CanToggleSendSystemShortcutsToRemote()
    {
        return !IsSystemShortcutsReconnectPending;
    }

    [RelayCommand]
    private void ToggleWatchMode()
    {
        var enabled = !IsWatchModeEnabled;
        if (!Execute(() => _childSessionService.SetWatchModeEnabled(enabled)))
        {
            IsWatchModeEnabled = _childSessionService.WatchModeEnabled;
            return;
        }

        IsWatchModeEnabled = _childSessionService.WatchModeEnabled;
        ShowNotification(
            enabled ? "观看模式已开启" : "观看模式已关闭",
            enabled
                ? "本机键鼠不会对分身生效，但控制中心的组合键仍然生效。"
                : "本机键鼠恢复操作桌面分身。",
            enabled ? InfoBarSeverity.Informational : InfoBarSeverity.Success);
    }

    [RelayCommand(CanExecute = nameof(CanToggleAudioMuted))]
    private void ToggleAudioMuted()
    {
        try
        {
            var reconnectStarted = _childSessionService.SetAudioMuted(!IsAudioMuted);
            IsAudioMuted = _childSessionService.AudioMuted;
            IsAudioReconnectPending = reconnectStarted;
            UpdateConnectionStatus();

            ShowNotification(
                reconnectStarted ? "正在应用音频设置" : "音频设置已保存",
                reconnectStarted
                    ? "RDP 正在自动重新连接，连接完成后音频设置生效。"
                    : IsAudioMuted
                        ? "桌面分身将在下次连接时保持静音。"
                        : "桌面分身将在下次连接时播放声音。",
                InfoBarSeverity.Informational);
        }
        catch (Exception exception)
        {
            IsAudioReconnectPending = false;
            IsAudioMuted = _childSessionService.AudioMuted;
            ShowNotification(
                "音频设置切换失败",
                exception.GetBaseException().Message,
                InfoBarSeverity.Error,
                TimeSpan.FromSeconds(8));
            UpdateConnectionStatus();
        }
    }

    private bool CanToggleAudioMuted()
    {
        return !IsAudioReconnectPending;
    }

    [RelayCommand]
    private void ShowDesktop()
    {
        Execute(_childSessionService.ShowChildSessionDesktop);
    }

    [RelayCommand]
    private void ShowTaskView()
    {
        Execute(_childSessionService.ShowChildSessionTaskView);
    }

    [RelayCommand]
    private async Task LaunchExecutableAsync()
    {
        var fileDialog = new OpenFileDialog
        {
            Title = "选择要在 桌面分身中以管理员权限启动的程序",
            Filter = "Windows 程序 (*.exe)|*.exe",
            CheckFileExists = true,
            CheckPathExists = true,
            DereferenceLinks = true,
            Multiselect = false
        };

        if (fileDialog.ShowDialog() != true)
        {
            return;
        }

        var executablePath = Path.GetFullPath(fileDialog.FileName);
        await ExecuteAsync(() => _childSessionService.LaunchExecutableAsync(executablePath));
    }

    /// <summary>
    /// 部分电脑（如使用 PIN 登录）每次连接桌面分身都要求输入密码，
    /// 这里让用户输入一次，保存到 Windows 凭据管理器后自动登录。
    /// </summary>
    [RelayCommand]
    private void SaveCredential()
    {
        try
        {
            var owner = Application.Current.Windows.OfType<ChildSessionWindow>().FirstOrDefault()
                        ?? Application.Current.MainWindow;
            if (!_childSessionService.PromptAndSaveCredential(owner))
            {
                return;
            }

            ShowNotification(
                "登录密码已保存",
                IsRdpConnected
                    ? "下次连接桌面分身时将自动登录，无需再输入密码。"
                    : "连接桌面分身时将自动登录，无需再输入密码。",
                InfoBarSeverity.Success);
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
        finally
        {
            HasSavedCredential = _childSessionService.HasSavedCredential;
            UpdateConnectionStatus();
        }
    }

    [RelayCommand(CanExecute = nameof(HasSavedCredential))]
    private void ClearSavedCredential()
    {
        if (Execute(_childSessionService.ClearSavedCredential))
        {
            ShowNotification(
                "已清除登录密码",
                "之后连接桌面分身将使用系统默认的登录方式。",
                InfoBarSeverity.Informational);
        }

        HasSavedCredential = _childSessionService.HasSavedCredential;
    }

    [RelayCommand]
    private void ToggleTopmost()
    {
        if (!Execute(() => _childSessionService.SetTopmost(!IsTopmost)))
        {
            return;
        }

        IsTopmost = _childSessionService.TopmostEnabled;
    }

    private async Task ExecuteAsync(Func<Task> action, bool suggestDiagnosticsOnError = false)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            // 启动直接抛异常（例如系统缺少 Child Session API）时也要提供诊断入口：
            // 用户点击后再检查环境，帮助定位具体缺少的条件。
            if (suggestDiagnosticsOnError)
            {
                SuggestDiagnosticsOnFailure();
            }

            ShowError(exception);
        }
        finally
        {
            UpdateConnectionStatus();
        }
    }

    private bool Execute(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception exception)
        {
            ShowError(exception);
            return false;
        }
        finally
        {
            UpdateConnectionStatus();
        }
    }

    private void OnChildSessionStateChanged(object? sender, EventArgs e)
    {
        if (Application.Current.Dispatcher.CheckAccess())
        {
            UpdateConnectionStatus();
            return;
        }

        _ = Application.Current.Dispatcher.BeginInvoke(UpdateConnectionStatus);
    }

    /// <summary>
    /// 打开诊断与修复面板。已经打开时把它叫到前面，不重复创建。
    /// </summary>
    [RelayCommand]
    private void OpenDiagnostics()
    {
        if (_diagnosticsWindow is { IsLoaded: true } existing)
        {
            // 最小化时 Activate() 不会把窗口还原，用户点菜单会以为没反应。
            if (existing.WindowState == WindowState.Minimized)
            {
                existing.WindowState = WindowState.Normal;
            }

            existing.Activate();
            return;
        }

        var window = App.GetService<ChildSessionDiagnosticsWindow>();
        if (window is null)
        {
            return;
        }

        // 面板属于桌面分身窗口，挂上去后跟随它一起关闭。
        window.Owner = Application.Current.Windows.OfType<ChildSessionWindow>().FirstOrDefault()
                       ?? Application.Current.MainWindow;
        window.Closed += (_, _) => _diagnosticsWindow = null;
        _diagnosticsWindow = window;
        window.Show();
    }

    /// <summary>
    /// 打开关于窗口。已经打开时把它叫到前面，不重复创建。
    /// </summary>
    [RelayCommand]
    private void OpenAbout()
    {
        if (_aboutWindow is { IsLoaded: true } existing)
        {
            if (existing.WindowState == WindowState.Minimized)
            {
                existing.WindowState = WindowState.Normal;
            }

            existing.Activate();
            return;
        }

        var window = new AboutWindow
        {
            Owner = Application.Current.Windows.OfType<ChildSessionWindow>().FirstOrDefault()
                    ?? Application.Current.MainWindow
        };
        window.Closed += (_, _) => _aboutWindow = null;
        _aboutWindow = window;
        window.Show();
    }

    /// <summary>
    /// 启动失败时显示诊断入口，由用户点击后打开面板。
    ///
    /// 失败会被重试流程触发多次，这里只更新按钮的可见状态，
    /// 用户也可以通过菜单打开，不会反复抢焦点。
    /// </summary>
    private void SuggestDiagnosticsOnFailure()
    {
        IsDiagnosticsSuggested = true;
    }

    private void OnChildSessionConnectionFailed(
        object? sender,
        ChildSessionConnectionFailedEventArgs e)
    {
        _ = Application.Current.Dispatcher.BeginInvoke(
            DispatcherPriority.Normal,
            new Action(() =>
            {
                IsSystemShortcutsReconnectPending = false;
                IsAudioReconnectPending = false;
                UpdateConnectionStatus();
                ShowNotification(
                    "RDP 连接失败",
                    e.Message,
                    InfoBarSeverity.Error,
                    TimeSpan.FromSeconds(10),
                    showDiagnostics: true);

                // 失败原因往往在环境里（服务被禁用、被补丁接管等），
                // 提供诊断按钮，让用户主动检查，无需自己翻日志。
                SuggestDiagnosticsOnFailure();
            }));
    }

    private void OnSystemShortcutsReconnectCompleted(object? sender, EventArgs e)
    {
        _ = Application.Current.Dispatcher.BeginInvoke(
            DispatcherPriority.Normal,
            new Action(() =>
            {
                IsSystemShortcutsReconnectPending = false;
                UpdateConnectionStatus();
                ShowNotification(
                    "设置已生效",
                    SendSystemShortcutsToRemote
                        ? "系统组合键现在会发送到桌面分身。"
                        : "系统组合键现在会在本机生效。",
                    InfoBarSeverity.Success);
            }));
    }

    private void OnAudioReconnectCompleted(object? sender, EventArgs e)
    {
        _ = Application.Current.Dispatcher.BeginInvoke(
            DispatcherPriority.Normal,
            new Action(() =>
            {
                IsAudioReconnectPending = false;
                IsAudioMuted = _childSessionService.AudioMuted;
                UpdateConnectionStatus();
                ShowNotification(
                    IsAudioMuted ? "桌面分身已静音" : "桌面分身声音已开启",
                    IsAudioMuted
                        ? "仅桌面分身的声音已关闭，主桌面其他程序不受影响。"
                        : "桌面分身的声音已恢复。",
                    InfoBarSeverity.Success);
            }));
    }

    private void OnResolutionReconnectCompleted(object? sender, EventArgs e)
    {
        _ = Application.Current.Dispatcher.BeginInvoke(
            DispatcherPriority.Normal,
            new Action(() =>
            {
                UpdateConnectionStatus();
                ShowNotification(
                    "分辨率已生效",
                    $"桌面分身当前分辨率：{_childSessionService.DesktopWidth} × {_childSessionService.DesktopHeight}",
                    InfoBarSeverity.Success);
            }));
    }

    private void ShowNotification(
        string title,
        string message,
        InfoBarSeverity severity,
        TimeSpan? duration = null,
        bool showDiagnostics = false)
    {
        _notificationTimer.Stop();
        NotificationTitle = title;
        NotificationMessage = message;
        NotificationSeverity = severity;
        IsNotificationDiagnosticsVisible = showDiagnostics;
        IsNotificationOpen = true;
        _notificationTimer.Interval = duration ?? TimeSpan.FromSeconds(5);
        _notificationTimer.Start();
    }

    private void OnNotificationTimerTick(object? sender, EventArgs e)
    {
        _notificationTimer.Stop();
        IsNotificationOpen = false;
    }

    private void UpdateConnectionStatus()
    {
        var connectedState = _childSessionService.ConnectedState;
        var childSessionId = _childSessionService.ChildSessionId;
        IsTopmost = _childSessionService.TopmostEnabled;
        IsAdaptive = _childSessionService.SmartSizingEnabled;
        IsOneToOne = !IsAdaptive;
        KeepAspectRatio = _childSessionService.KeepAspectRatio;
        SendSystemShortcutsToRemote = _childSessionService.SendSystemShortcutsToRemote;
        IsWatchModeEnabled = _childSessionService.WatchModeEnabled;
        IsAudioMuted = _childSessionService.AudioMuted;
        HasSavedCredential = _childSessionService.HasSavedCredential;
        IsRdpConnected = connectedState == 1;
        IsConnectionPromptVisible = IsSessionClosing || connectedState == 0 && !_startRequested;

        if (IsSessionClosing)
        {
            ConnectionStatusBrush = Brushes.Orange;
            ConnectionStatusTitle = "正在关闭桌面分身";
            ConnectionStatusDescription = "正在断开 RDP 并注销桌面分身会话，此过程可能需要一些时间。";
            RdpStatusText = connectedState == 0 ? "RDP 已断开" : "正在断开 RDP";
            ChildSessionStatusText = childSessionId is null
                ? "正在确认桌面分身会话已注销"
                : $"正在注销桌面分身会话 {childSessionId.Value}";
            ConnectionStatusToolTip = "关闭期间已暂停桌面分身操作，完成后窗口会自动隐藏。";
            OnPropertyChanged(nameof(HasChildSession));
            return;
        }

        UpdatePasswordPromptNotification();

        if (IsRdpConnected)
        {
            IsDiagnosticsSuggested = false;
            ConnectionStatusBrush = Brushes.LimeGreen;
            ConnectionStatusTitle = "桌面分身已连接";
            ConnectionStatusDescription = "RDP 连接正常，可以直接在桌面分身中操作。";
        }
        else if (connectedState == 2)
        {
            ConnectionStatusBrush = childSessionId is null ? Brushes.Red : Brushes.DodgerBlue;
            ConnectionStatusTitle = "正在连接桌面分身";
            ConnectionStatusDescription = "正在创建或恢复 RDP 连接，请稍候。";
        }
        else if (childSessionId is not null)
        {
            ConnectionStatusBrush = Brushes.DodgerBlue;
            ConnectionStatusTitle = "桌面分身已启动，等待连接";
            ConnectionStatusDescription = "桌面分身会话仍在运行，点击“启动并连接”可重新建立 RDP 连接。";
        }
        else
        {
            ConnectionStatusBrush = Brushes.Red;
            ConnectionStatusTitle = "桌面分身尚未启动";
            ConnectionStatusDescription = "点击“启动并连接”，程序将创建独立桌面并建立 RDP 连接。";
        }

        RdpStatusText = connectedState switch
        {
            0 => "RDP 未连接",
            1 => "RDP 已连接",
            2 => "RDP 正在连接",
            _ => $"RDP 状态未知（{connectedState}）"
        };
        ChildSessionStatusText = childSessionId is null
            ? "桌面分身会话未创建"
            : $"桌面分身会话 {childSessionId.Value}";
        ConnectionStatusToolTip = _childSessionService.StatusText;
        OnPropertyChanged(nameof(HasChildSession));
    }

    /// <summary>
    /// 连接后迟迟没有登录完成，说明停在输入密码的界面：提示可以保存登录密码，
    /// 之后连接时会自动登录。每次连接只提示一次。
    /// </summary>
    private void UpdatePasswordPromptNotification()
    {
        if (!_childSessionService.IsWaitingForPassword)
        {
            _passwordPromptNotified = false;
            return;
        }

        if (_passwordPromptNotified)
        {
            return;
        }

        _passwordPromptNotified = true;
        ShowNotification(
            "需要输入 Windows 密码",
            "桌面分身停在输入密码的界面。可在「控制中心 → 更多 → 保存登录密码…」中保存密码，之后连接时会自动登录。",
            InfoBarSeverity.Informational,
            TimeSpan.FromSeconds(10));
    }

    private static void ShowError(Exception exception)
    {
        var actualException = exception.GetBaseException();
        var suggestion = actualException is System.ComponentModel.Win32Exception { NativeErrorCode: 5 }
            ? "\n\n操作被系统拒绝，请确认程序正在以管理员权限运行。"
            : string.Empty;

        ThemedMessageBox.Error(
            $"{actualException.Message}{suggestion}",
            "桌面分身");
    }
}
