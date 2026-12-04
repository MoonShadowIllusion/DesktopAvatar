using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using DesktopAvatar.Helpers.Ui;
using DesktopAvatar.View.Controls.ChildSession;
using DesktopAvatar.ViewModel.Windows;
using Wpf.Ui.Controls;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

namespace DesktopAvatar.View.Windows;

public partial class ChildSessionWindow : FluentWindow
{
    private readonly ChildSessionWindowViewModel _viewModel;
    private bool _closeRequestInProgress;

    internal RdpActiveXHost RdpHost { get; } = new();

    internal bool AllowClose { get; set; }

    public ChildSessionWindow(ChildSessionWindowViewModel viewModel)
    {
        DataContext = _viewModel = viewModel;
        InitializeComponent();
        RdpFormsHost.Child = RdpHost;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        WindowHelper.TryApplySystemBackdrop(this);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (AllowClose || Dispatcher.HasShutdownStarted)
        {
            base.OnClosing(e);
            return;
        }

        e.Cancel = true;
        base.OnClosing(e);

        if (_closeRequestInProgress)
        {
            return;
        }

        if (!_viewModel.HasChildSession)
        {
            // 没有分身会话，直接退出程序。否则主窗口只是被隐藏，
            // ShutdownMode=OnMainWindowClose 永远不会触发，进程会一直驻留后台。
            Hide();
            AllowClose = true;
            Close();
            return;
        }

        var result = ThemedMessageBox.Show(
            "关闭会注销桌面分身并退出程序，其中所有正在运行的软件都会被关闭，未保存的数据会丢失。\n\n选择「是」注销并退出；选择「否」仅隐藏窗口（RDP 连接保持不变，可从任务栏/重新运行恢复）。",
            "关闭 桌面分身",
            MessageBoxButton.YesNo,
            ThemedMessageBox.MessageBoxIcon.Warning,
            MessageBoxResult.No,
            this);
        if (result != MessageBoxResult.Yes)
        {
            Hide();
            return;
        }

        _closeRequestInProgress = true;

        // 先隐藏再关闭：连接中的 RDP ActiveX（AxHost/mstscax）销毁会同步阻塞 UI 线程，
        // 提前 Hide() 让窗口立即消失，控件销毁在无可见界面的情况下完成。
        // App.OnExit -> ChildSessionService.Dispose 以 wait:false 发起会话注销（系统后台完成）。
        Hide();
        AllowClose = true;
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        RdpFormsHost.Child = null;
        RdpHost.Dispose();
        base.OnClosed(e);
    }
}
