## ADDED Requirements

### Requirement: Install Shell Extension via registry
The system SHALL register context menu entries under HKCU when the user clicks "Install to Shell" in the settings UI. Registration SHALL cover three registry locations: `*\shell\` (files), `Directory\shell\` (folders), and `Directory\Background\shell\` (folder background). Each enabled plugin SHALL be registered as a sub-command under the `AnShellOpenPP` parent menu entry.

#### Scenario: First-time installation
- **WHEN** user clicks "Install to Shell" and no prior registration exists
- **THEN** system creates registry keys under all three locations with the parent menu entry "An Shell Open++" and sub-commands for each enabled plugin, using the current EXE path

#### Scenario: Re-installation after path change
- **WHEN** user clicks "Install to Shell" and prior registration points to a different path
- **THEN** system removes old registry entries and creates new ones with the current EXE path

### Requirement: Uninstall Shell Extension via registry
The system SHALL remove all context menu registry entries when the user clicks "Uninstall from Shell" in the settings UI.

#### Scenario: Clean uninstall
- **WHEN** user clicks "Uninstall from Shell"
- **THEN** system removes all `AnShellOpenPP` registry keys from `*\shell\`, `Directory\shell\`, and `Directory\Background\shell\` under HKCU

### Requirement: Generate uninstall script
The system SHALL generate a self-contained `uninstall.cmd` script upon installation. The script SHALL contain only `reg delete` commands and SHALL NOT depend on the main program. The script SHALL be written to two locations: the program directory and `%APPDATA%\AnShellOpenPP\`.

#### Scenario: Script generation on install
- **WHEN** user successfully installs the Shell extension
- **THEN** system generates `uninstall.cmd` in the program directory AND in `%APPDATA%\AnShellOpenPP\`

#### Scenario: Running uninstall script after program deletion
- **WHEN** user runs `%APPDATA%\AnShellOpenPP\uninstall.cmd` after the program has been deleted
- **THEN** all AnShellOpenPP registry entries are removed and a success message is displayed

### Requirement: Detect path change on startup
The system SHALL check on startup whether the current EXE path matches the registered path stored in config.json. If they differ, the system SHALL prompt the user.

#### Scenario: Path mismatch detected
- **WHEN** user launches the program and the current EXE path differs from the registered path in config.json
- **THEN** system displays a dialog asking "Program path has changed. Re-register Shell extension?" with Yes/No options

#### Scenario: No registration exists
- **WHEN** user launches the program and no registered path is recorded in config.json
- **THEN** system starts normally without any path-related prompts

### Requirement: Record registration state
The system SHALL persist the registered EXE path in config.json after successful installation and clear it after uninstallation.

#### Scenario: Path recorded after install
- **WHEN** Shell extension is installed successfully
- **THEN** config.json contains the current EXE absolute path as `registeredPath`

#### Scenario: Path cleared after uninstall
- **WHEN** Shell extension is uninstalled successfully
- **THEN** config.json `registeredPath` is set to null or removed
