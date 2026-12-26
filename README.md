# Not Defteri

A dark, feature-for-feature recreation of the Windows 10 Notepad: a standalone `notepad.exe` replacement that uses the
supported `Image File Execution Options` hook — no DLL injection, no system files patched. Everything that launches
Notepad opens Not Defteri instead. The UI language follows Windows (Turkish or English).

![Not Defteri](screenshot.png)

## Features

- File: New, New Window, Open, Save, Save As (with encoding), Page Setup, Print, Exit
- Edit: Undo, Cut / Copy / Paste / Delete, Find / Replace, Go To, Select All, Time/Date (F5)
- Format: Word Wrap, Font — View: zoom 10–500%, status bar (Ln/Col, zoom, line ending, encoding)
- Detects and saves ANSI / UTF-16 / UTF-8, preserves CRLF / LF / CR line endings (click the status bar to change)
- Dark title bar, menus, status bar, scroll bars and all custom dialogs; settings in `HKCU\Software\NotDefteri`

## Download

**`NotDefteri-Setup.exe`** is in this repository and on the [Releases](https://github.com/mudoss/Not-Defteri/releases/latest) page.
Run it (administrator once) to install `NotDefteri.exe` + `NotDefteriLauncher.exe`.
`Revert to Windows Notepad.cmd` restores the original Notepad.

## Build

```bat
build.bat
```

compiles `src\*.cs` with the .NET Framework 4.x `csc.exe`; `setup-olustur.bat` also builds the setup.

## License

[MIT](LICENSE)
