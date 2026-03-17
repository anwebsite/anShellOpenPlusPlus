## ADDED Requirements

### Requirement: Copy full path
The system SHALL copy the full absolute path of the selected file or folder to the clipboard.

#### Scenario: Copy file path
- **WHEN** user invokes "Copy Full Path" on `C:\docs\report.pdf`
- **THEN** `C:\docs\report.pdf` is placed on the system clipboard

#### Scenario: Copy folder path
- **WHEN** user invokes "Copy Full Path" on `C:\docs\projects`
- **THEN** `C:\docs\projects` is placed on the system clipboard

### Requirement: Copy short path
The system SHALL copy the 8.3 short path of the selected file or folder to the clipboard.

#### Scenario: Copy short path for file with long name
- **WHEN** user invokes "Copy Short Path" on a file with a long name
- **THEN** the 8.3 format path (e.g., `C:\DOCUME~1\REPORT~1.PDF`) is placed on the clipboard

### Requirement: Open terminal here
The system SHALL open a terminal window with the working directory set to the selected folder or the parent folder of the selected file. The terminal SHALL be Windows Terminal if available, otherwise cmd.exe.

#### Scenario: Open terminal from folder
- **WHEN** user invokes "Open Terminal Here" on folder `C:\projects`
- **THEN** a terminal window opens with working directory `C:\projects`

#### Scenario: Open terminal from file
- **WHEN** user invokes "Open Terminal Here" on file `C:\projects\readme.md`
- **THEN** a terminal window opens with working directory `C:\projects`

#### Scenario: Windows Terminal available
- **WHEN** Windows Terminal (`wt.exe`) is available on the system
- **THEN** Windows Terminal is launched instead of cmd.exe

### Requirement: Run with arguments
The system SHALL display a dialog allowing the user to enter command-line arguments, then execute the selected file with those arguments.

#### Scenario: Run executable with arguments
- **WHEN** user invokes "Run with Arguments" on `C:\tools\app.exe`
- **THEN** a dialog appears with an input field for arguments; upon confirmation, the program runs with the provided arguments

### Requirement: File hash calculation
The system SHALL calculate and display hash values (MD5, SHA1, SHA256) for the selected file.

#### Scenario: Calculate hash for file
- **WHEN** user invokes "File Hash" on a file
- **THEN** a dialog displays MD5, SHA1, and SHA256 hash values with a copy button for each

### Requirement: Register DLL
The system SHALL register the selected DLL file using `regsvr32`.

#### Scenario: Register DLL successfully
- **WHEN** user invokes "Register DLL" on a valid COM DLL file
- **THEN** system executes `regsvr32 "<path>"` and displays the result

### Requirement: Unregister DLL
The system SHALL unregister the selected DLL file using `regsvr32 /u`.

#### Scenario: Unregister DLL
- **WHEN** user invokes "Unregister DLL" on a registered DLL file
- **THEN** system executes `regsvr32 /u "<path>"` and displays the result

### Requirement: Modify file attributes
The system SHALL display a dialog to view and modify file attributes (Read-only, Hidden, System, Archive) for the selected file or folder.

#### Scenario: Toggle read-only attribute
- **WHEN** user opens the file attributes dialog and toggles the "Read-only" checkbox, then clicks OK
- **THEN** the file's read-only attribute is set or cleared accordingly

### Requirement: Modify file timestamps
The system SHALL display a dialog to view and modify file timestamps (Created, Modified, Accessed) for the selected file or folder.

#### Scenario: Change modification time
- **WHEN** user opens the timestamp dialog, changes the "Modified" date, and clicks OK
- **THEN** the file's last write time is updated to the specified value

### Requirement: Copy shortcut target
The system SHALL copy the target path of a .lnk shortcut file to the clipboard.

#### Scenario: Copy shortcut target path
- **WHEN** user invokes "Copy Shortcut Target" on a `.lnk` file
- **THEN** the target path of the shortcut is placed on the clipboard

### Requirement: Locate shortcut target
The system SHALL open Windows Explorer and select the target file of a .lnk shortcut.

#### Scenario: Locate shortcut target in Explorer
- **WHEN** user invokes "Locate Shortcut Target" on a `.lnk` file
- **THEN** Windows Explorer opens with the target file selected
