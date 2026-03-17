## Context

An Shell Open++ 是一个全新的开源项目，旨在复刻已停止更新的经典工具 Open++（打开加加）。该工具通过 Windows Explorer 右键菜单为用户提供常用的文件/文件夹操作快捷入口。

当前状态：空项目，从零构建。目标平台为 Windows 10+，使用经典右键菜单（非 Windows 11 新式菜单）。

约束条件：
- 必须 Portable，不依赖安装器
- 使用 .NET Framework 4.8（Windows 10+ 自带，无需额外安装运行时）
- Shell 集成使用注册表方式（HKCU），不使用 COM Shell Extension
- 所有菜单命令通过启动 EXE + 命令行参数执行

## Goals / Non-Goals

**Goals:**
- 提供可工作的 MVP，复刻 Open++ 核心功能
- Portable 架构：放任意目录，从 UI 安装/卸载 Shell
- 插件化设计：内置功能与自定义命令使用统一模型
- 安全的安装/卸载生命周期，含卸载脚本保险机制
- 中英文双语支持

**Non-Goals:**
- Windows 11 新右键菜单（IExplorerCommand）支持
- 动态菜单过滤（根据文件类型显示/隐藏菜单项）
- DLL 插件或脚本插件机制
- 自动更新功能
- 管理员权限功能（所有操作限 HKCU 范围）

## Decisions

### 1. Shell 集成方式：注册表 vs COM Shell Extension

**选择：注册表方式**

- 替代方案：SharpShell COM DLL — 可实现动态菜单、图标、文件类型过滤
- 选择理由：
  - 实现简单，快速达到可用状态
  - Portable 场景下更可控（安装/卸载就是写/删注册表）
  - 不会因 DLL 加载到 Explorer 进程导致稳定性问题
  - 不存在 .NET 版本与 Explorer 进程的兼容性问题
- 代价：菜单项是静态的，无法根据选中文件类型动态调整。所有注册的菜单项始终可见。

### 2. 执行模型：进程外执行

**选择：每次菜单点击启动 EXE 进程**

```
用户点击右键菜单项
  → Windows 启动 AnShellOpenPP.exe --exec <action> --path "<path>"
  → 程序执行操作（复制到剪贴板 / 打开终端 / 弹对话框等）
  → 进程退出
```

- 优点：隔离性好，崩溃不影响 Explorer，调试方便
- 代价：每次操作有进程启动开销（.NET Framework 冷启动约 200-500ms）
- 缓解：.NET Framework 4.8 是系统自带运行时，JIT 缓存后启动很快

### 3. 配置存储：JSON 文件

**选择：程序目录下的 config.json + plugins/ 目录**

- 替代方案：注册表存储配置、XML 文件、SQLite
- 选择理由：
  - JSON 易于人工编辑和版本控制
  - 跟随程序目录移动，符合 Portable 理念
  - Newtonsoft.Json 生态成熟
- config.json 存储：语言设置、注册路径记录、用户偏好
- plugins/ 存储：每个插件一个子目录，内含 plugin.json

### 4. 插件架构

**选择：统一 plugin.json 格式，两种 action 类型**

```
plugins/
├── copy-path/
│   ├── plugin.json       ← 元数据 + 行为定义
│   └── icon.ico          ← 可选图标
```

- `built-in` 类型：映射到程序内置的 C# Action Handler 类
- `command` 类型：直接执行命令行，支持变量展开
- 设计理由：内置功能也是插件，统一管理模型。用户添加自定义命令本质上就是创建一个 `command` 类型的插件。

### 5. 注册表结构

**选择：HKCU + SubCommands 子菜单模式**

```
HKCU\Software\Classes\*\shell\AnShellOpenPP\
├── (Default) = "An Shell Open++"
├── Icon = "<exe_path>,0"
├── SubCommands = ""
└── shell\
    ├── 001_open_terminal\
    │   ├── (Default) = "在此处打开终端"
    │   └── command\(Default) = "<exe_path>" --exec open-terminal --path "%V"
    └── 002_copy_path\
        ├── (Default) = "复制完整路径"
        └── command\(Default) = "<exe_path>" --exec copy-path --path "%1"
```

注册三个位置：
- `*\shell\` — 右键文件时显示
- `Directory\shell\` — 右键文件夹时显示
- `Directory\Background\shell\` — 右键文件夹空白处时显示

### 6. 卸载脚本策略

**选择：双位置保存**

- 位置 A：`{程序目录}\uninstall.cmd` — 随程序走
- 位置 B：`%APPDATA%\AnShellOpenPP\uninstall.cmd` — 保险备份
- 脚本内容自包含，纯 `reg delete` 命令，不依赖主程序
- 安装时生成/更新脚本，卸载时清理位置 B

### 7. i18n 方案

**选择：JSON 语言文件 + 运行时加载**

- `I18n/zh-CN.json` 和 `I18n/en-US.json` 作为嵌入资源
- 默认跟随 `CultureInfo.CurrentUICulture`
- 可在设置中手动切换语言
- 菜单文本在**注册时**写入注册表，切换语言后需重新注册 Shell

## Risks / Trade-offs

- **[静态菜单]** 注册表方式无法动态过滤菜单项 → 第一版接受所有菜单项始终可见，后续可升级为 COM Shell Extension
- **[进程启动延迟]** 每次菜单操作启动新进程 → .NET Framework 4.8 为系统自带运行时，启动开销可接受；需要即时反馈的操作（如复制路径）体验依然流畅
- **[路径硬编码]** 注册表中记录 EXE 绝对路径，移动程序后失效 → 启动时路径检测 + 提示重新注册
- **[HKCU 限制]** 仅对当前用户生效，无法全局安装 → 符合 Portable 定位，需要全局安装的场景可后续添加 HKLM 支持（需管理员权限）
- **[Newtonsoft.Json 依赖]** 需要打包额外 DLL → 单个 DLL 文件，体积小，可接受
