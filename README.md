<p align="center">
  <b>🇬🇧&nbsp;English</b> · <a href="docs/README.de.md">🇩🇪&nbsp;Deutsch&nbsp;(German)</a> · <a href="docs/README.es.md">🇪🇸&nbsp;Español&nbsp;(Spanish)</a> · <a href="docs/README.fr.md">🇫🇷&nbsp;Français&nbsp;(French)</a> · <a href="docs/README.it.md">🇮🇹&nbsp;Italiano&nbsp;(Italian)</a> · <a href="docs/README.nl.md">🇳🇱&nbsp;Nederlands&nbsp;(Dutch)</a> · <a href="docs/README.pl.md">🇵🇱&nbsp;Polski&nbsp;(Polish)</a> · <a href="docs/README.pt-BR.md">🇧🇷&nbsp;Português&nbsp;(Brasil)&nbsp;(Portuguese)</a> · <a href="docs/README.ru.md">🇷🇺&nbsp;Русский&nbsp;(Russian)</a> · <a href="docs/README.uk.md">🇺🇦&nbsp;Українська&nbsp;(Ukrainian)</a> · <a href="docs/README.tr.md">🇹🇷&nbsp;Türkçe&nbsp;(Turkish)</a> · <a href="docs/README.az.md">🇦🇿&nbsp;Azərbaycanca&nbsp;(Azerbaijani)</a> · <a href="docs/README.hr.md">🇭🇷&nbsp;Hrvatski&nbsp;(Croatian)</a> · <a href="docs/README.id.md">🇮🇩&nbsp;Bahasa&nbsp;Indonesia&nbsp;(Indonesian)</a> · <a href="docs/README.vi.md">🇻🇳&nbsp;Tiếng&nbsp;Việt&nbsp;(Vietnamese)</a> · <a href="docs/README.th.md">🇹🇭&nbsp;ไทย&nbsp;(Thai)</a> · <a href="docs/README.ja.md">🇯🇵&nbsp;日本語&nbsp;(Japanese)</a> · <a href="docs/README.ko.md">🇰🇷&nbsp;한국어&nbsp;(Korean)</a> · <a href="docs/README.zh-CN.md">🇨🇳&nbsp;简体中文&nbsp;(Chinese&nbsp;Simplified)</a> · <a href="docs/README.zh-TW.md">🇹🇼&nbsp;繁體中文&nbsp;(Chinese&nbsp;Traditional)</a> · <a href="docs/README.ar.md">🇸🇦&nbsp;العربية&nbsp;(Arabic)</a> · <a href="docs/README.he.md">🇮🇱&nbsp;עברית&nbsp;(Hebrew)</a> · <a href="docs/README.fa.md">🇮🇷&nbsp;فارسی&nbsp;(Persian)</a> · <a href="docs/README.hi.md">🇮🇳&nbsp;हिन्दी&nbsp;(Hindi)</a> · <a href="docs/README.ur.md">🇵🇰&nbsp;اردو&nbsp;(Urdu)</a> · <a href="docs/README.bn.md">🇧🇩&nbsp;বাংলা&nbsp;(Bengali)</a>
</p>

<p align="center">
  <img src="https://raw.githubusercontent.com/tjackenpacken/taskbar-groups/master/main/Icon.ico" alt="Logo" width="150" height="150" />
</p>
<h1 align="center">Taskbar Groups</h1>
<p align="center">
<a href="https://github.com/bigman2000/taskbar-groups-updated/issues"><img alt="Issues open" src="https://img.shields.io/github/issues-raw/bigman2000/taskbar-groups-updated?style=for-the-badge" height="20"/></a>
<a href="https://github.com/bigman2000/taskbar-groups-updated/"><img alt="Last commit" src="https://img.shields.io/github/last-commit/bigman2000/taskbar-groups-updated?style=for-the-badge" height="20"/></a>
<a href="https://github.com/bigman2000/taskbar-groups-updated/releases"><img alt="Latest version" src="https://img.shields.io/github/v/tag/bigman2000/taskbar-groups-updated?label=Latest%20Version&style=for-the-badge" height="20"/></a>
<a href="https://github.com/bigman2000/taskbar-groups-updated/blob/master/LICENSE"><img alt="License" src="https://img.shields.io/github/license/bigman2000/taskbar-groups-updated?style=for-the-badge" height="20"/></a>
</p>
<p align="center">
  <b>Taskbar Groups is a lightweight utility for Windows that lets users create groups of shortcuts on the taskbar.</b>
</p>
<p align="center">
  <a href="https://github.com/bigman2000/taskbar-groups-updated/releases">Download & Release Notes</a>
</p>

> ℹ️ **Note:** This project is an actively maintained fork of [tjackenpacken/taskbar-groups](https://github.com/tjackenpacken/taskbar-groups). The original repository has not been updated for a long time and appears abandoned, so this fork was created to fix bugs and add new features.

---

## 📖 Table of Contents

* ➤ Installation
* ➤ Creating your first group
* ➤ Screen/Window Documentation
  * Main Screen
  * Group Creation Screen
  * Extra Notes
* ➤ Image/Icon Caching
* ➤ Program Shortcuts
* ➤ Folder Structure
* ➤ Recent Updates
* ➤ License

---

## 🔽 How to download Taskbar Groups
1. Download the `.zip` file from the latest release (link above)
2. Unpack the `.zip` file at a desired location
3. Run `TaskbarGroups.exe` in the extracted folder

---

## 🛠️ Creating your first group
1. Click **"Add taskbar group"**
2. Give the group a name and select an icon
3. Click **"Add new shortcut"** and select `.exe` or `.lnk` files (or drag and drop `.exe`, `.lnk`, or folders into the shortcut area)
4. Save the group
5. Left-click on the group card to open the `Shortcuts` folder with your group shortcut selected
6. Right-click the highlighted shortcut and select **"Pin to taskbar"**

---

## 🖥️ Screen/Window Documentation
Below is documentation for each window and its components.

#### Main Screen
![Group overview screen](docs/images/en/main-screen.png)
Here is the main group configuration screen opened when launching `TaskbarGroups.exe`. You can create, import, search, sort, preview, edit, clone, export, or delete groups, and switch the UI language (26 languages supported).

#### Group Creation Screen
![Group creation screen](docs/images/en/group-screen.png)
Here is the group creation/editing screen where you configure your group:

* **Name the new group** — Insert any group name (including Unicode/Cyrillic characters, up to 49 characters).
* **Width** — Sets how many shortcuts appear per row (e.g., 12 shortcuts with width 6 displays 2 rows of 6).
* **Change Group Icon** — Click (+) or drag and drop `.png`, `.jpg`, `.ico`, `.exe`, or `.lnk` files to set the group icon.
* **Add new shortcuts** — Click (+) or drag and drop `.exe`, `.lnk`, `.url`, or folders. Supports Windows Store apps and Steam games.
* **Allow open-all shortcuts** — Enables launching every shortcut in the group at once using `Ctrl + Enter`.
* **Activate running window on click** — Switches to an already running window of the app instead of opening a new instance.
* **Show names / Icon size** — Optionally display shortcut labels under icons and choose between *Compact*, *Medium*, or *Large* icon sizes.
* **Working Directory, Executable Path & Arguments** — Select any shortcut item to edit its executable path (helpful when an app moves to a new folder on update), working directory, launch arguments, or custom icon (including extracting icons from `.exe`/`.dll` files).
* **Background Color & Opacity** — Choose Dark, Light, or Custom color and set transparency from 0% to 100%.

#### Extra Notes
For executables, icons are extracted directly. For `.lnk` shortcuts and Microsoft Store apps, the app resolves either the target icon or the Store app package icon automatically.

---

## 📦 Image/Icon Caching
Icon caching stores extracted icons locally inside `/config/<Group_Name>/Icons` so the launch popup opens instantaneously without re-extracting icons each time. Saving a group regenerates its icon cache.

---

## ⌨️ Program Shortcuts
* **Number keys `1`–`9`, `0`** — Launches the shortcut at position 1–10.
* **Arrow keys / `Enter` / `Esc`** — Navigate between shortcuts, launch the selected one, or close the popup.
* **`Ctrl + Enter`** — Opens all shortcuts in the group at once (when enabled in group settings).
* **Right-click on a shortcut** — Opens a context menu: *Switch to window*, *Close window*, *Open new instance*, *Run as administrator*, *Open file location*.

---

## 📁 Folder Structure Documentation
* **`/config`** — Stores configuration folders for each created group.
* **`/config/<Group_Name>/Icons`** — Local icon cache for all shortcuts in the group.
* **`/config/<Group_Name>/GroupIcon.ico / GroupImage.png`** — Generated icon files for the group shortcut.
* **`/config/<Group_Name>/ObjectData.xml`** — XML configuration storing shortcuts, appearance, and behavior settings.
* **`/config/lang.txt`** — Stores the selected UI language code.
* **`/JITComp`** — Stores compiled profile optimization data for faster startup.
* **`/Shortcuts`** — Contains generated `.lnk` shortcuts for pinning groups to the Windows taskbar.

---

## ✨ Recent Updates
* **Updates, Full Backup & Global Settings (`frmSettings`)**: Added one-click GitHub release updater, full `.tgbackup`/`.zip` backup and restore (all groups, custom icons, language, and settings), and a global settings dialog (Light/Dark configurator theme, card click action, startup update check, new-group defaults, icon cache rebuild, and `JITComp` cleanup).
* **Localization (26 Languages)**: Added full UI localization and a language selector in the main window, plus synchronized READMEs in all 26 languages.
* **Launch Panel (`frmMain`)**: Added tooltips, running-app detection, *Activate running window* option, right-click context menu, configurable icon sizes (*Compact*, *Medium*, *Large*), shortcut labels, Windows 11 rounded corners, and keyboard navigation.
* **Group Editor (`frmGroup`)**: Added drag-and-drop shortcut reordering with auto-scroll, executable path editing (with automatic working directory update), custom icon picker for `.exe`/`.dll`/images, and Unicode/Cyrillic group name support.
* **Main Window (`frmClient`)**: Fixed layout with independent scrolling, search & sorting, modern buttons, **Preview**, **Clone**, **Export**/**Import** (`.tgroup`/`.zip`), quick **Delete**, responsive multi-row icon wrapping inside group cards (no hidden icons), and 2D drag-and-drop icon reordering.

---

## 📜 License
This project is licensed under the [MIT License](https://github.com/bigman2000/taskbar-groups-updated/blob/master/LICENSE).

---
