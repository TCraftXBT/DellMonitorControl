# DellMonitorControl

一个轻量级、免安装、零外部依赖的 Windows 原生 **Dell 显示器控制工具**（基于 DDC/CI 硬件通信协议），支持快速切换输入源、PBP/PIP 分屏模式、副画面输入源、画面/USB KVM 交换、全局快捷键以及 **简体中文 / 繁體中文 / English** 三语即时切换。

> **English Summary**: A lightweight, standalone, zero-dependency native Windows utility to control Dell monitors via DDC/CI — switch main input (`0x60`), toggle PBP/PIP layouts (`0xE9`), set sub-window input (`0xE8`), swap video (`0xE5`) & USB KVM (`0xE7`), bind global hotkeys, control from the system tray or CLI, with instant **English / 简体中文 / 繁體中文** UI switching. Download `DellMonitorControl.exe` from **[Releases](../../releases)**.

## 下载使用 / Download

前往本仓库的 **[Releases](../../releases)** 页面，直接下载 `DellMonitorControl.exe`（单文件约 80 KB，无需安装额外运行库，Windows 10/11 开箱即用）或便携压缩包。

> 使用前请确保在 Dell 显示器 OSD 菜单中已开启 **DDC/CI**（通常默认开启）。

## 主要功能 / Features

- **本机显示输出信号断开 / 重连 (Windows CCD)**：一键停止本机显卡向指定显示器输出信号（等同于 Windows 显示设置“断开此显示器的连接”，解决双主机共用显示器时另一台电脑窗口仍停留在不可见副屏的问题），支持随时一键重连或全部重连（内置保护机制，防止误断开最后一个活动屏幕）。
- **多语言界面 (i18n)**：内置 **简体中文 / 繁體中文 / English**，首次启动自动匹配系统语言，并可在底部栏实时切换（配置自动持久化）。
- **多显示器自动识别**：自动读取显示器 `Capabilities` 字符串解析真实型号（例如 `P3421W`、`U2723QE`、`U3824DW`、`Dell E2423H` 等）及每台显示器支持的输入端口与 PBP/PIP 能力。
- **主画面输入源切换 (VCP `0x60`)**：支持 USB-C (`0x1B`)、DisplayPort 1/2 (`0x0F`/`0x10`)、HDMI 1/2 (`0x11`/`0x12`)、VGA (`0x01`) 等。
- **PBP / PIP 分屏控制 (VCP `0xE9`)**：一键开启/关闭 PBP 50/50 分屏 (`0x24`)、PIP 小窗口 (`0x21`)、PIP 大窗口 (`0x22`)，并支持切换 PIP 大小 (`0x01`) 与位置 (`0x02`)。
- **副画面输入源设置 (VCP `0xE8`)**：在 PBP/PIP 模式下独立指定副窗口或右侧画面输入源。
- **一键交换与 USB KVM 切换**：支持主/副画面视频交换 (`0xE5`) 与 USB 上行 KVM 切换 (`0xE7`)，参数可在「高级 VCP」窗口微调以适配不同固件。
- **快捷场景预设与全局热键**：可将任意「主输入 + PBP/PIP 模式 + 副输入」组合保存为预设，并绑定全局快捷键（如 `Ctrl + Alt + 1`）。
- **系统托盘与开机自启**：关闭窗口自动最小化到托盘，托盘右键菜单可快速切换各显示器参数，支持一键开机自启。
- **命令行 (CLI) 自动化**：支持脚本 / 快捷方式 / Stream Deck 静默控制。

## 命令行示例 / CLI Usage

查看已连接显示器与当前 VCP 状态：
```powershell
.\DellMonitorControl.exe --list | Out-String
.\DellMonitorControl.exe --list --lang en | Out-String
```

切换 `P3421W` 到 PBP 50/50 分屏（主屏 USB-C，副屏 HDMI 1）：
```powershell
.\DellMonitorControl.exe --monitor P3421W --input usbc --pbp pbp --sub hdmi1
```

退出 PBP 恢复单屏 USB-C：
```powershell
.\DellMonitorControl.exe --monitor P3421W --pbp off --input usbc
```

交换主/副画面或切换 USB KVM：
```powershell
.\DellMonitorControl.exe --monitor P3421W --swap-video
.\DellMonitorControl.exe --monitor P3421W --swap-usb
```

断开或重新连接本机 Windows 到某一台显示器的视频信号输出：
```powershell
.\DellMonitorControl.exe --outputs | Out-String
.\DellMonitorControl.exe --disconnect P3421W
.\DellMonitorControl.exe --reconnect P3421W
.\DellMonitorControl.exe --reconnect all
```

## 常用 Dell DDC/CI VCP 码参考

| VCP 码 | 功能 | 常用值 |
| --- | --- | --- |
| `0x60` | 主画面输入源 (Main Input) | `0x1B` USB-C, `0x0F` DP1, `0x10` DP2, `0x11` HDMI1, `0x12` HDMI2, `0x01` VGA |
| `0xE9` | PBP / PIP 模式 (Layout) | `0x00` Off, `0x21` PIP Small, `0x22` PIP Large, `0x24` PBP 50/50, `0x01` PIP Size, `0x02` PIP Pos |
| `0xE8` | 副画面输入源 (Sub Input) | 同 `0x60` |
| `0xE5` | 交换主/副视频源 (Swap Video) | 默认 `0xF001`（可在高级 VCP 中自定义） |
| `0xE7` | 切换 USB KVM (Swap USB) | 默认 `0xFF00`（可在高级 VCP 中自定义） |

## 从源码编译 / Build from Source

本项目不依赖外部 SDK 或 NuGet 包，直接使用 Windows 自带的 `.NET Framework 4.x` 编译器（`csc.exe`）即可编译：

```powershell
.\build.ps1
```

编译产物位于根目录 `DellMonitorControl.exe`，用户配置文件保存在 `%APPDATA%\DellMonitorControl\config.json`。

## 开源协议 / License

本项目基于 [MIT License](LICENSE) 开源。
