# DesktopAvatar · 桌面分身

[English](README.en.md) | 简体中文

**桌面分身**是一个独立的 Windows 工具，用于在你的电脑上创建一个**隔离的第二桌面会话**，并在当前桌面的一个窗口中实时查看和操作它。

本项目从开源项目 [BetterGI（更好的原神）](https://github.com/babalae/better-genshin-impact) 中分离出「桌面分身」功能并独立打包而成，基于 BetterGI `0.69.0`（commit `f2a2c472`）。

> [!NOTE]
> 本软件不依赖、也不包含任何 BetterGI 的自动化功能，仅保留独立的桌面分身能力，可用于任何场景（第二工作区、演示、隔离测试环境等）。

## 功能

- **一键创建 / 注销桌面分身会话**：基于 Windows 子会话机制，创建一个与其他会话完全隔离的第二桌面
- **RDP 实时画面**：内嵌 RDP ActiveX 控件，在窗口中直接查看并操作分身桌面
- **观看模式**：仅显示分身画面，不转发本地鼠标键盘操作
- **窗口显示控制**：自适应窗口大小、1:1 像素显示、保持宽高比、可选桌面分辨率（720p / 1080p / 2K / 4K 等）
- **音频开关**：一键切换分身桌面的声音是否在本机播放
- **窗口置顶**
- **快捷键控制**：可选择将 Alt+Tab、Win 键等系统组合键发送到分身桌面；支持发送 Win+D 显示桌面、Win+Tab 切换窗口
- **以管理员权限启动程序**：在分身会话中启动任意程序（可选管理员权限提权）
- **保存登录密码**：在每次都要求输入 Windows 密码的电脑上（如使用 PIN 登录），可保存一次密码到 Windows 凭据管理器，之后自动登录
- **诊断与修复**：一键检查并修复影响分身启动的系统设置（远程桌面服务、RDP 补丁残留等）

## 运行环境

| 项目 | 要求 |
| --- | --- |
| 操作系统 | Windows 10 / Windows 11（x64） |
| .NET 运行时 | [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0/runtime) |
| 远程桌面服务 | 系统远程桌面服务需正常运行（诊断工具可自动检查并修复） |
| 硬件 | 不需要额外的 GPU 或虚拟机 |

> [!IMPORTANT]
> 多会话桌面功能在部分 Windows 家庭版上可能受限，建议使用专业版及以上版本。遇到问题时请先运行「诊断与修复」。

## 下载与运行

1. 从 [Releases](../../releases) 下载 `桌面分身.exe`（单文件，约 15 MB）
2. 安装 .NET 8 Desktop Runtime（如果尚未安装）
3. 双击运行，点击「启动」创建桌面分身

## 从源码构建

需要 .NET 8 SDK（或更高版本）：

```bash
dotnet build DesktopAvatar.csproj -c Debug        # 调试构建
dotnet publish DesktopAvatar.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
# 产物：bin\Release\net8.0-windows\win-x64\publish\桌面分身.exe
```

如需**自包含单文件**（目标机器无需安装 .NET）：

```bash
dotnet publish DesktopAvatar.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

### 关于版本信息

构建时会自动把以下信息嵌入程序集，并在「关于」窗口中展示：

- 分离自的 BetterGI 版本与 commit（见 `DesktopAvatar.csproj` 中的 `DesktopAvatarBaseVersion` / `DesktopAvatarBaseCommit`，重新基于新版本分离时请手动更新）
- 构建时间（MSBuild 自动生成）

## 技术栈

- .NET 8 / WPF（Fluent Design，[WPF-UI](https://wpfui.lepo.co/)）
- CommunityToolkit.Mvvm（MVVM 架构）
- Windows 子会话 API（WTS）+ RDP ActiveX（mstscax）
- Vanara P/Invoke 库

## 数据目录

- 日志：`%LocalAppData%\DesktopAvatar\logs\`
- 配置：`%LocalAppData%\DesktopAvatar\`（JSON 格式）

## 致谢与来源

本项目的「桌面分身」功能源自 [BetterGI（更好的原神）](https://github.com/babalae/better-genshin-impact)，感谢原作者 [huiyadanli（辉鸭蛋）](https://github.com/huiyadanli) 及所有社区贡献者。

## 许可证

本项目继承原项目的 [GPLv3](LICENSE) 许可证。
