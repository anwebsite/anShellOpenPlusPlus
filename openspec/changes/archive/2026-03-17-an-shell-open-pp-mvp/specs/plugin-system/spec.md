## ADDED Requirements

### Requirement: Load plugins from plugins directory
The system SHALL scan the `plugins/` directory relative to the EXE path on startup. Each subdirectory containing a valid `plugin.json` file SHALL be loaded as a plugin.

#### Scenario: Valid plugins loaded
- **WHEN** the program starts and `plugins/` contains subdirectories with valid `plugin.json` files
- **THEN** all valid plugins are loaded and available for registration and execution

#### Scenario: Invalid plugin ignored
- **WHEN** a subdirectory in `plugins/` contains a malformed or missing `plugin.json`
- **THEN** that plugin is skipped and the program continues loading other plugins without error

### Requirement: Plugin definition format
Each plugin SHALL be defined by a `plugin.json` file with the following required fields: `name` (string, unique identifier), `title` (string, display name in Chinese), `title_en` (string, display name in English), `version` (string), `action` (object with `type` and handler details). Optional fields: `author`, `icon` (relative path to .ico file), `context` (object with `targets` array and `extensions` array).

#### Scenario: Minimal plugin definition
- **WHEN** a `plugin.json` contains only required fields (`name`, `title`, `title_en`, `version`, `action`)
- **THEN** the plugin is loaded successfully with default context (targets: ["file", "folder"], extensions: ["*"])

#### Scenario: Full plugin definition
- **WHEN** a `plugin.json` contains all fields including `icon` and `context`
- **THEN** the plugin is loaded with the specified icon and context filters

### Requirement: Built-in action type
Plugins with `action.type` set to `"built-in"` SHALL map to a C# handler class via the `action.handler` field. The handler name SHALL correspond to a registered Action class in the program.

#### Scenario: Built-in handler execution
- **WHEN** a built-in plugin is invoked with `--exec <plugin-name>`
- **THEN** the system locates the corresponding C# handler class and executes it with the provided path arguments

#### Scenario: Unknown built-in handler
- **WHEN** a plugin references an `action.handler` that does not exist in the program
- **THEN** the system logs an error and displays a message box to the user

### Requirement: Command action type
Plugins with `action.type` set to `"command"` SHALL execute an external program. The `action.program` field specifies the executable path and `action.arguments` specifies the command-line arguments. Both fields SHALL support variable expansion.

#### Scenario: Command plugin execution
- **WHEN** a command plugin is invoked with `--exec <plugin-name> --path "C:\test\file.txt"`
- **THEN** the system expands variables in `program` and `arguments`, then starts the external process

### Requirement: Plugin ordering
Plugins SHALL be displayed in the context menu in the order they appear in a `plugin-order` array in config.json. Plugins not listed in the array SHALL appear after the ordered ones, sorted alphabetically by name.

#### Scenario: Custom order defined
- **WHEN** config.json contains a `pluginOrder` array with ["open-terminal", "copy-path"]
- **THEN** the context menu shows "open-terminal" first, then "copy-path", then any remaining plugins alphabetically

#### Scenario: No custom order
- **WHEN** config.json does not contain a `pluginOrder` array
- **THEN** all plugins are displayed alphabetically by name
