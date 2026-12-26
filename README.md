# Not Defteri (Windows 10)

A **dark-themed, feature-for-feature recreation of the Windows 10 Notepad**. It is a standalone native
`notepad.exe` replacement: no DLL injection, and no system files are patched or replaced. It uses Windows'
supported `Image File Execution Options` hook, the same approach as the Task Manager Dark Mode project.

Everything that launches Notepad opens Not Defteri instead: `Win+R` -> `notepad`, "Open with" / "Edit",
and `notepad file.txt` from a command line or another program.

## Download

The built **`NotDefteri-Setup.exe`** is included in this repository (and attached to the [latest release](https://github.com/mudoss/Not-Defteri/releases/latest)). Run it — it needs administrator permission once — and it installs Not Defteri with `NotDefteri.exe + NotDefteriLauncher.exe`.

## Install

1. Extract the folder and double-click **`Activate Not Defteri.cmd`** (asks for administrator permission once).
   It compiles the source with the C# compiler that ships with Windows (.NET Framework 4.x), so nothing needs to be downloaded.
2. To restore the original Notepad at any time, run **`Revert to Windows Notepad.cmd`**
   (a copy is also placed in the install folder).

`build.ps1` options: `-Shell Apply | Revert | Clean`, `-NoBuild`.

What the installer does: copies two executables to `%ProgramFiles%\NotDefteri` and writes a `Debugger` value under
`HKLM\...\Image File Execution Options\notepad.exe` (both the 64-bit and 32-bit registry views).
A previously existing `Debugger` (for example a Notepad++ replacement) is saved and restored on Revert.

## Screenshot

![Not Defteri](screenshot.png)

## Features

- **Language follows Windows:** Turkish UI on a Turkish system (using Windows 10 Turkish Notepad terminology), English otherwise.
  Translations live in `src/Loc.cs`.
- **File:** New, New Window, Open, Save, Save As (with **Encoding** selection), Page Setup, Print, Exit
- **Edit:** Undo, Cut / Copy / Paste / Delete, Search with Bing, Find / Find Next / Find Previous
  (Match case, Wrap around, Up/Down), Replace / Replace All, Go To, Select All, Time/Date (F5)
- **Format:** Word Wrap, Font
- **View:** Zoom (Ctrl +/-/0, Ctrl+mouse wheel, 10-500%), Status Bar (Ln/Col, zoom, line ending, encoding)
- **Help:** View Help, About
- Detects and saves ANSI / UTF-16 LE / UTF-16 BE / UTF-8 / UTF-8 with BOM, and preserves CRLF / LF / CR line endings
  (click the status bar fields to change them)
- `.LOG` on the first line, Ctrl+Backspace word delete, 8-character tab stops, drag and drop to open
- Command line: `notepad file`, `/p`, `/pt`, `/a`, `/w`; prompts to create the file if it does not exist
- Printing with header/footer codes `&f &d &t &p &l &c &r`
- Dark title bar, menus, status bar, scroll bars and all custom dialogs
- Settings are stored in `HKCU\Software\NotDefteri`; on first run the original Notepad's font, word wrap and margins are imported

## Differences from the original

- The **Open/Save**, **Font** and **Print** windows are Windows common dialogs, drawn by the system, so they cannot be made dark.
- Undo is single-level (like the Windows 10 Notepad's EDIT control).
- No "Show Unicode control characters", IME / reconversion, or "Send Feedback".
- Page Setup has no printer paper-source (tray) selection and no preview.
- Added beyond the original: change encoding and line endings from the status bar.

## Troubleshooting

The error log is at `%APPDATA%\NotDefteri\errors.log`. The target is Windows 10; the Microsoft Store Notepad on Windows 11 works differently.
Independent open-source project, not affiliated with or endorsed by Microsoft Corporation. "Windows" and "Notepad" are
trademarks of Microsoft Corporation. License: MIT.
