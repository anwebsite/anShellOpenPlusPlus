## Why

Open++（打开加加）是一款经典的 Windows 右键菜单增强工具，但已停止更新多年，不兼容现代 Windows 系统。目前没有一个功能等价的开源替代品。An Shell Open++ 旨在以开源方式复刻 Open++ 的核心功能，为 Windows 用户提供一个可自由定制右键菜单的现代工具。

## What Changes

这是一个全新项目，从零构建：

- 新建 C# / .NET Framework 4.8 / WinForms 项目
- 实现 Portable 设计，程序可放置于任意目录运行
- 通过注册表方式集成到 Windows Explorer 右键菜单（HKCU，无需管理员权限）
- 提供管理 UI（MainForm）用于配置命令、安装/卸载 Shell 注册
- 支持 `--exec` 命令行模式，右键菜单点击时无 UI 执行命令
- 实现插件化架构，内置功能与自定义命令使用统一的 plugin.json 格式
- 内置功能：复制路径、打开终端、文件校验值、带参数运行、注册 DLL 等
- 提供卸载脚本双保险（程序目录 + %APPDATA%）
- 启动时检测路径变更，防止注册表指向失效路径
- 支持中英文双语界面

## Capabilities

### New Capabilities

- `shell-registration`: Shell 注册/卸载管理，包括注册表读写、路径检测、卸载脚本生成
- `plugin-system`: 插件加载与管理，统一的 plugin.json 格式，支持 built-in 和 command 两种 action 类型
- `command-execution`: 命令分发与执行引擎，变量展开（%path%、%dir%、%file%、%ext%），--exec CLI 模式
- `builtin-actions`: 内置功能集合（复制路径、打开终端、文件校验值、带参数运行、注册 DLL、修改属性等）
- `settings-ui`: WinForms 管理界面，命令列表管理、编辑对话框、安装/卸载操作
- `i18n`: 中英文双语支持，JSON 语言文件，跟随系统语言或手动切换

### Modified Capabilities

（无，这是全新项目）

## Impact

- **新增代码**：整个 C# 解决方案（约 15-20 个源文件）
- **系统交互**：写入 HKCU 注册表项（用户级，不影响系统）
- **文件系统**：程序目录下生成 config.json、plugins/ 目录；%APPDATA%\AnShellOpenPP\ 下存放卸载脚本备份
- **依赖**：.NET Framework 4.8（Windows 10+ 自带）、Newtonsoft.Json（NuGet）
- **兼容性**：目标 Windows 10+，经典右键菜单；Windows 11 新菜单支持不在本次范围
