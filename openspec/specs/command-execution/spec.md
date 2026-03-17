## ADDED Requirements

### Requirement: CLI exec mode
The system SHALL support a `--exec <plugin-name> --path "<file-or-folder-path>"` command-line mode. In this mode, the program SHALL execute the specified plugin action without displaying any UI (unless the action itself requires a dialog), then exit.

#### Scenario: Execute built-in action from CLI
- **WHEN** the program is launched with `--exec copy-path --path "C:\test\file.txt"`
- **THEN** the system copies "C:\test\file.txt" to the clipboard and exits with code 0

#### Scenario: Unknown plugin name
- **WHEN** the program is launched with `--exec nonexistent --path "C:\test"`
- **THEN** the system displays an error message box and exits with code 1

#### Scenario: Missing path argument
- **WHEN** the program is launched with `--exec copy-path` without a `--path` argument
- **THEN** the system displays an error message and exits with code 1

### Requirement: Variable expansion
The system SHALL support variable expansion in plugin `action.arguments` and `action.program` fields. Supported variables: `%path%` (full path), `%dir%` (parent directory), `%file%` (filename without extension), `%filename%` (filename with extension), `%ext%` (extension with dot).

#### Scenario: Expand variables for a file
- **WHEN** a command plugin with arguments `--input "%path%" --name "%file%"` is invoked for `C:\docs\report.pdf`
- **THEN** arguments are expanded to `--input "C:\docs\report.pdf" --name "report"`

#### Scenario: Expand variables for a folder
- **WHEN** a command plugin with arguments `"%path%"` is invoked for `C:\docs\projects`
- **THEN** `%path%` expands to `C:\docs\projects`, `%dir%` expands to `C:\docs`, `%file%` and `%filename%` expand to `projects`, `%ext%` expands to empty string

### Requirement: GUI mode (default)
The system SHALL open the management UI when launched without `--exec` arguments. This is the default mode for double-clicking the EXE.

#### Scenario: Normal launch
- **WHEN** the program is launched without command-line arguments
- **THEN** the main management window (MainForm) is displayed

#### Scenario: Single instance
- **WHEN** the program is already running in GUI mode and user launches it again without arguments
- **THEN** the existing window is brought to the foreground instead of opening a new instance
