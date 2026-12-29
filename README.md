# Not Defteri

Not Defteri is a clean, dark-mode text editor for Windows.

## What It Is Used For
Not Defteri is a lightweight plain text editor modeled after Windows Notepad, featuring a modern dark theme for distraction-free note-taking and coding.

---

## Program Features

- **📝 Fast Text Editing**: Instant file opening and editing.
- **🌙 Modern Dark UI**: Easy on the eyes during late-night work.
- **💾 Standard File Support**: Open, edit, and save `.txt` files seamlessly.
- **🔎 Find & replace**: Find (`Ctrl+F`), Find next (`F3`), Replace (`Ctrl+H`) and Go To line (`Ctrl+G`).
- **🧾 Encoding and line endings**: open and save UTF-8, UTF-8 with BOM, UTF-16 LE / BE or ANSI, with Windows (CRLF), Unix (LF) or Macintosh (CR) line endings — click the encoding or line-ending text in the status bar to change it.
- **🖋️ Formatting**: word wrap, choose the font, zoom in / out, insert the current time and date (`F5`), page setup and printing.
- **🧰 Extras**: Bing search for the selected text (`Ctrl+E`), right-to-left text and Unicode control characters from the right-click menu.
- **🪄 Replaces Windows Notepad**: the installer makes Notepad (`notepad.exe`) open Not Defteri instead; uninstalling restores the original Notepad.

---

## Screenshots / Previews

![Preview](screenshot.png)

---

## How to Use

1. Launch Not Defteri.
2. Type notes or open existing text files.
3. Save your documents easily.

---

## Download & Install

1. Download `NotDefteri-Setup.exe` from the [Releases](https://github.com/mudoss/Not-Defteri/releases) page and run it (administrator permission is required); `NotDefteri.exe` is the portable copy and `NotDefteriLauncher.exe` is the small launcher the setup uses.
2. The installer adds desktop and Start menu shortcuts and redirects `notepad.exe` to Not Defteri. `Revert to Windows Notepad.cmd` (or uninstalling from **Settings > Apps**) puts the original Notepad back.
3. Runs on Windows 10 and Windows 11 — the .NET Framework 4.x it needs is already part of Windows.

Settings are stored in `%APPDATA%\NotDefteri`.

## Keyboard Shortcuts

| Keys | Action |
|---|---|
| `Ctrl+N` / `Ctrl+Shift+N` | New document / new window |
| `Ctrl+O` | Open |
| `Ctrl+S` / `Ctrl+Shift+S` | Save / Save as |
| `Ctrl+P` | Print |
| `Ctrl+Z` / `Ctrl+X` / `Ctrl+C` / `Ctrl+V` / `Ctrl+A` | Undo / cut / copy / paste / select all |
| `Ctrl+F` / `F3` / `Shift+F3` | Find / find next / find previous |
| `Ctrl+H` | Replace |
| `Ctrl+G` | Go to line (word wrap off) |
| `F5` | Insert time and date |
| `Ctrl+Plus` / `Ctrl+Minus` / `Ctrl+0` | Zoom in / out / reset |
| `Ctrl+E` | Search the selection with Bing |
| `Del` | Delete the selection |

---

## License

Not Defteri is licensed under the **PolyForm Noncommercial License 1.0.0** — see [LICENSE](LICENSE) or <https://polyformproject.org/licenses/noncommercial/1.0.0>.

- **Allowed:** personal and other non-commercial use (study, hobby projects, private entertainment, research, non-commercial organizations).
- **Not allowed:** commercial use, commercial distribution, or selling the software.

Copyright (c) 2026 mudoss. For commercial licensing, contact the author.
