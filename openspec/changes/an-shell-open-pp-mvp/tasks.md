## 1. Project Setup

- [x] 1.1 Create .NET Framework 4.8 WinForms solution `AnShellOpenPP.sln` with project `AnShellOpenPP`
- [x] 1.2 Add Newtonsoft.Json NuGet package dependency
- [x] 1.3 Create project directory structure: `Core/`, `Shell/`, `Actions/`, `I18n/`, `Resources/icons/`
- [x] 1.4 Create `plugins/` directory with subdirectories for all built-in plugins

## 2. I18n Foundation

- [x] 2.1 Create `I18n/zh-CN.json` and `I18n/en-US.json` with all UI strings (labels, buttons, messages, menu titles)
- [x] 2.2 Implement `I18n/Lang.cs` — language loader, auto-detect via `CultureInfo.CurrentUICulture`, fallback to en-US, manual switch support, persist preference to config.json

## 3. Plugin System Core

- [x] 3.1 Implement `Core/PluginInfo.cs` — data model for plugin.json (name, title, title_en, version, author, icon, context, action)
- [x] 3.2 Implement `Core/PluginManager.cs` — scan `plugins/` directory, load and validate plugin.json files, manage plugin order from config.json, enable/disable state
- [x] 3.3 Create all built-in plugin.json files: `copy-path`, `copy-short-path`, `open-terminal`, `run-with-args`, `file-hash`, `register-dll`, `unregister-dll`, `file-attributes`, `file-timestamps`, `copy-shortcut-target`, `locate-shortcut-target`

## 4. Variable Expansion & Command Execution

- [x] 4.1 Implement `Core/VariableExpander.cs` — expand `%path%`, `%dir%`, `%file%`, `%filename%`, `%ext%` from a given file/folder path
- [x] 4.2 Implement `Core/CommandExecutor.cs` — dispatch `--exec` calls to built-in handlers or external commands, handle errors with message boxes

## 5. Shell Registration

- [x] 5.1 Implement `Shell/ShellRegistrar.cs` — write/delete registry keys under HKCU for `*\shell\`, `Directory\shell\`, `Directory\Background\shell\`; register each enabled plugin as sub-command with title (localized), icon, and command line
- [x] 5.2 Implement `Shell/UninstallScriptGenerator.cs` — generate self-contained `uninstall.cmd` at program directory and `%APPDATA%\AnShellOpenPP\`
- [x] 5.3 Implement path change detection — on startup compare current EXE path with `registeredPath` in config.json, prompt if mismatch

## 6. Built-in Action Handlers

- [x] 6.1 Implement `Actions/CopyPathAction.cs` — copy full path to clipboard
- [x] 6.2 Implement `Actions/CopyShortPathAction.cs` — copy 8.3 short path to clipboard via `GetShortPathName` P/Invoke
- [x] 6.3 Implement `Actions/OpenTerminalAction.cs` — open Windows Terminal (wt.exe) or fallback to cmd.exe in the target directory
- [x] 6.4 Implement `Actions/RunWithArgsAction.cs` — show input dialog for arguments, then execute the file with provided arguments
- [x] 6.5 Implement `Actions/FileHashAction.cs` — calculate and display MD5, SHA1, SHA256 with copy buttons
- [x] 6.6 Implement `Actions/RegisterDllAction.cs` — run `regsvr32 "<path>"` and show result
- [x] 6.7 Implement `Actions/UnregisterDllAction.cs` — run `regsvr32 /u "<path>"` and show result
- [x] 6.8 Implement `Actions/FileAttributeAction.cs` — dialog to view/modify file attributes (read-only, hidden, system, archive)
- [x] 6.9 Implement `Actions/FileTimestampAction.cs` — dialog to view/modify created/modified/accessed timestamps
- [x] 6.10 Implement `Actions/CopyShortcutTargetAction.cs` — resolve .lnk target and copy to clipboard
- [x] 6.11 Implement `Actions/LocateShortcutTargetAction.cs` — resolve .lnk target and open Explorer with it selected

## 7. Program Entry Point

- [x] 7.1 Implement `Program.cs` — parse command-line args, route to `--exec` mode (CommandExecutor) or GUI mode (MainForm), single-instance check for GUI mode

## 8. Settings UI

- [x] 8.1 Implement `MainForm.cs` — main window with ListView showing plugins (icon, name, type, enabled), toolbar with Add/Edit/Delete/MoveUp/MoveDown buttons, Install/Uninstall Shell buttons, registration status indicator, language selector
- [x] 8.2 Implement `EditCommandForm.cs` — dialog for adding/editing custom commands: title, title_en, program path (with browse button), arguments, working directory, icon, target types (file/folder checkboxes); for built-in plugins, disable action fields

## 9. Config Persistence

- [x] 9.1 Implement config.json read/write — store `registeredPath`, `pluginOrder`, `disabledPlugins`, `language` settings; auto-create with defaults if missing

## 10. Integration Testing

- [ ] 10.1 Manual test: build, launch GUI, verify plugin list loads correctly
- [ ] 10.2 Manual test: install Shell, verify context menu appears in Explorer with all enabled plugins
- [ ] 10.3 Manual test: right-click file → each built-in action works correctly
- [ ] 10.4 Manual test: add custom command, re-register, verify it appears in context menu
- [ ] 10.5 Manual test: uninstall Shell, verify context menu is removed; run uninstall.cmd from %APPDATA%, verify cleanup
- [ ] 10.6 Manual test: move program to different directory, launch, verify path change detection prompt
