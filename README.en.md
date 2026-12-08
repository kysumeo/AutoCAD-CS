# AutoCAD-CS

[Русский](README.md) | **[English](README.en.md)** | [简体中文](README.zh-CN.md)

CS 1.6 in AutoCAD (a simplified CS 1.6 engine + AutoCAD’s vector renderer). Dust 2 map. Current version: **1.2.1**, a small update to 1.2.0.

[Download 1.2.1 for AutoCAD 2020–2027](https://github.com/mihonder/AutoCAD-CS/releases/download/v1.2.1/CS16-v1.2.1-AutoCAD2020-2027.zip) · [Update notes](https://github.com/mihonder/AutoCAD-CS/releases/latest)

## New in 1.2.1

- Controls return after Alt+Tab if the game was active before switching windows. Startup and manual pauses are preserved; previous key presses and mouse clicks are not replayed.
- After `CS16`, press **F6** or enter **`CS16START`** to start playing. The prompt is updated in all three languages.

## New in 1.2.0

- Added Simplified Chinese: **L** or **H → 5** selects RU / EN / 简体中文. English is the default.
- **H → 1** sets difficulty; **H → 2** selects 1–19 bots with automatic team balancing.
- **H → 3** toggles team outlines: blue allies, red enemies. Off by default.
- **H → 4** sets interface size from 1 to 4; **4** is the maximum and the default.
- **H → 6** sets mouse sensitivity from 1 to 100, default 10. **Enter** applies, **Backspace** deletes a digit, **Esc** cancels.
- Removed actor hatching, optimized frame preparation, fixed text overlaps and AutoCAD state restoration on exit.

## Quick start

1. Download **`CS16-v1.2.1-AutoCAD2020-2027.zip`** using the link above. Fully close AutoCAD before updating if another version was loaded.
2. Extract the complete archive. Spaces in the path are allowed; loading depends on AutoCAD's trusted-location policy.
3. Open a separate, blank drawing in AutoCAD and enter **`_APPLOAD`**.
4. Select **`CS16.lsp`** from the root of the extracted archive, click “Load”, then “Close”.
5. Enter **`CS16`** in the command line and press Enter.
6. The game opens paused. Press **F6** or enter **`CS16START`** to start playing.

The game starts in English. **L → 1** selects Russian, **L → 2** English, and **L → 3** Simplified Chinese.

With `SECURELOAD=2`, use the included **CS16.bundle**: close AutoCAD, copy the complete folder into `%PROGRAMDATA%\Autodesk\ApplicationPlugins` (administrator access may be required), restart AutoCAD and type `CS16`. Do not additionally load the portable LSP. Security settings remain unchanged; managed environments may require administrator installation. The ZIP's `README.txt` includes full Russian, English and Chinese instructions.

## Compatibility

Four modules are provided for the full version of AutoCAD on Windows x64.

| AutoCAD | Module runtime | API |
| --- | --- | --- |
| 2020 | .NET Framework 4.7 | 23.1 |
| 2021–2024 | .NET Framework 4.8 | 24.0 |
| 2025–2026 | .NET 8 | 25.0 |
| 2027 | .NET 10 | 26.0 |

All four modules compile against their respective Autodesk SDKs. Game logic is tested independently of AutoCAD on .NET Framework, .NET 8 and .NET 10.

AutoCAD 2025.1.4 and 2026.1.2 move to .NET 10; the 2025–2026 module still targets .NET 8 and is also tested on .NET 10. These are standalone checks, not certification in every AutoCAD host. Use a Windows version supported by your AutoCAD release. Chinese requires an installed CJK font (Arial Unicode MS, Microsoft YaHei or SimSun). Portable loading from paths outside the system code page is not guaranteed in AutoCAD 2020 or with `LISPSYS=0`; use the bundle installation.

AutoCAD LT, macOS and Windows x86 are outside the project's current scope.

**Windows 11 and Smart App Control:** the game's `AutoCADCS.dll` modules do not have an Authenticode digital signature. With Smart App Control enabled, Windows may block them from loading even when the checksum matches the official release. A signed build is not currently planned. See [issue #17](https://github.com/mihonder/AutoCAD-CS/issues/17).

## Controls

| Keys | Action |
| --- | --- |
| F6 | Capture or release keyboard and mouse input |
| CS16START | Enable game controls after launching CS16 |
| Esc | Go back in a menu or pause |
| Hold Esc | Release input |
| WASD, Shift | Run, walk |
| Ctrl, Space | Crouch, jump |
| Left mouse button, right mouse button | Fire, use scope when available |
| 1 / 2 / 3, mouse wheel | Select a weapon |
| B / И, then number keys | Buy weapons |
| R | Reload |
| G, E | Drop, pick up a weapon |
| H / Р | Settings: 1 difficulty, 2 bot count, 3 team outlines, 4 interface size, 5 language, 6 mouse sensitivity |
| M / Ь | Choose T or CT; bots balance the teams |
| L | Change language |
| Tab | Scoreboard |
| F5 | New round |
| After death: tap Space | Switch spectator mode |
| After death: hold Space for 1.2 seconds | Restart the round |

To close the game and restore the drawing view, release input with **F6**, then enter **`CS16STOP`**.

Team outlines are off by default. **H → 3** enables blue outlines for allies and red outlines for enemies, with no coloured fills. Colours follow your current T/CT team. The setting persists between rounds during the current game session.

For version **1.2.0**, thanks to [XT512](https://github.com/XT512) for the Simplified Chinese translation! Translation source: [PR #5](https://github.com/mihonder/AutoCAD-CS/pull/5).

H → 2 selects 1–19 bots with 1/2; press 3 to apply and restart. Auto-balance includes the player. An odd total gives a random team the extra slot. Default: 9 bots, making 5 vs 5 including you.

H → 4 selects interface size 1–4; 4 is the maximum and the default. Preferences persist between rounds in the current session.

H → 5 also opens the language selector available on L. H → 6 shows the current mouse sensitivity: type a whole number from 1 to 100 and press Enter. 10 preserves the original sensitivity; 20 doubles it. Backspace deletes a digit and Esc cancels. Multi-digit values and the numeric keypad are supported.

Actors retain their outlines and detail lines; body hatching is removed in both colour modes. Map hatching is unchanged.

## Terms of use

This is an unofficial, noncommercial fan project, not affiliated with or endorsed by Valve or Autodesk. This third-party plug-in executes inside AutoCAD at the user's risk and is provided as is, without warranties, to the extent permitted by law. Save important drawings and follow your organization's installation policies.

Original code is covered by [PolyForm Noncommercial 1.0.0](LICENSE.txt), not an OSI open-source license. Game materials and contributions with unconfirmed license consent are excluded; see [THIRD-PARTY.txt](THIRD-PARTY.txt).

## Report a bug

[Open an Issue](https://github.com/mihonder/AutoCAD-CS/issues/new/choose): include your AutoCAD and Windows versions, describe the problem and how to reproduce it.
