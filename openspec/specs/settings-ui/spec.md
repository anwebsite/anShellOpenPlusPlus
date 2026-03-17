## ADDED Requirements

### Requirement: Main window with command list
The main window SHALL display a list of all loaded plugins (both built-in and custom) with columns: Icon, Name, Type (built-in/command), and Enabled status. The list SHALL reflect the current plugin order.

#### Scenario: Display loaded plugins
- **WHEN** user opens the program (double-click EXE)
- **THEN** the main window shows a list view of all plugins with their icon, name, type, and enabled/disabled status

### Requirement: Add custom command
The main window SHALL provide an "Add" button that opens the EditCommandForm dialog. Users SHALL be able to define a new command plugin by specifying: title, title_en, program path, arguments, working directory, icon, and target types (file/folder/both).

#### Scenario: Add new custom command
- **WHEN** user clicks "Add", fills in title="Open in VS Code", program="code", arguments="%path%", and clicks OK
- **THEN** a new plugin directory is created under `plugins/` with the corresponding `plugin.json`, and the command appears in the main list

### Requirement: Edit command
The main window SHALL provide an "Edit" button that opens the EditCommandForm dialog pre-filled with the selected plugin's configuration. Built-in plugins SHALL allow editing display properties (title, icon, enabled) but NOT the action handler.

#### Scenario: Edit custom command
- **WHEN** user selects a custom command and clicks "Edit"
- **THEN** the EditCommandForm opens with all fields pre-filled; changes are saved to the plugin's `plugin.json`

#### Scenario: Edit built-in plugin
- **WHEN** user selects a built-in plugin and clicks "Edit"
- **THEN** the EditCommandForm opens with action fields disabled/read-only; user can only change display name, icon, and enabled status

### Requirement: Delete command
The main window SHALL provide a "Delete" button that removes the selected custom command. Built-in plugins SHALL NOT be deletable but can be disabled.

#### Scenario: Delete custom command
- **WHEN** user selects a custom command and clicks "Delete", then confirms the dialog
- **THEN** the plugin directory is removed from `plugins/` and the command disappears from the list

#### Scenario: Attempt to delete built-in plugin
- **WHEN** user selects a built-in plugin and clicks "Delete"
- **THEN** system shows a message that built-in plugins cannot be deleted but can be disabled

### Requirement: Reorder commands
The main window SHALL provide "Move Up" and "Move Down" buttons to change the display order of commands. The order SHALL be persisted to config.json `pluginOrder` array.

#### Scenario: Move command up
- **WHEN** user selects a command and clicks "Move Up"
- **THEN** the command moves one position up in the list and the new order is saved to config.json

### Requirement: Install/Uninstall Shell buttons
The main window SHALL provide "Install to Shell" and "Uninstall from Shell" buttons. The current registration status SHALL be visually indicated (e.g., status label showing "Installed" or "Not installed").

#### Scenario: Install from UI
- **WHEN** user clicks "Install to Shell"
- **THEN** system registers all enabled plugins to the Windows context menu and updates the status indicator to "Installed"

#### Scenario: Uninstall from UI
- **WHEN** user clicks "Uninstall from Shell"
- **THEN** system removes all AnShellOpenPP registry entries and updates the status indicator to "Not installed"

### Requirement: Enable/Disable individual plugins
The main window SHALL allow users to enable or disable individual plugins via checkbox or toggle. Disabled plugins SHALL NOT be registered in the context menu.

#### Scenario: Disable a plugin
- **WHEN** user unchecks a plugin's enabled checkbox
- **THEN** the plugin is marked as disabled in config.json; if Shell is currently installed, a prompt asks "Re-register to apply changes?"
