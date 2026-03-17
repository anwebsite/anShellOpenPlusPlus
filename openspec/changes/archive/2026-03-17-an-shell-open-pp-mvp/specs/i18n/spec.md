## ADDED Requirements

### Requirement: Language file format
The system SHALL use JSON files for language strings. Each language SHALL have a separate JSON file (e.g., `zh-CN.json`, `en-US.json`) embedded as resources in the assembly.

#### Scenario: Language file structure
- **WHEN** the program loads a language file
- **THEN** it reads a flat JSON object where keys are string identifiers and values are the translated text

### Requirement: Automatic language detection
The system SHALL detect the system UI language on startup via `CultureInfo.CurrentUICulture`. If the detected language matches a supported language (zh-CN or en-US), that language SHALL be used. Otherwise, en-US SHALL be the fallback.

#### Scenario: Chinese system
- **WHEN** the program starts on a system with `CurrentUICulture` of `zh-CN`
- **THEN** all UI strings are displayed in Chinese

#### Scenario: Unsupported language system
- **WHEN** the program starts on a system with `CurrentUICulture` of `fr-FR`
- **THEN** all UI strings fall back to English (en-US)

### Requirement: Manual language switch
The system SHALL provide a language selector in the main window (e.g., dropdown or menu). Changing the language SHALL immediately update all UI strings in the current window.

#### Scenario: Switch language
- **WHEN** user changes the language from Chinese to English via the selector
- **THEN** all UI labels, buttons, and messages update to English immediately and the preference is saved to config.json

### Requirement: Context menu language
Context menu item titles SHALL be written in the selected language at registration time. Changing the UI language SHALL NOT automatically update already-registered context menu titles.

#### Scenario: Register in Chinese
- **WHEN** user installs Shell with language set to Chinese
- **THEN** context menu items display Chinese titles (e.g., "复制完整路径")

#### Scenario: Language changed after registration
- **WHEN** user changes language from Chinese to English without re-registering
- **THEN** context menu items still display Chinese titles; the UI shows a hint "Re-register to update menu language"
