# Building and Running GastrOS (C# / WinForms) on Linux with Mono

This guide documents how to compile and run the original 2009–2012 C#/.NET 3.5 WinForms **GastrOS** application (originally by Koray Atalag, University of Auckland — upstream [`atalagk/GastrOS`](https://github.com/atalagk/GastrOS), GPL-3.0) natively on Linux using **Mono** (no Wine required).

Tested on **Debian 13 (trixie)** x86_64 with **Mono 6.12.0.199**. The same steps apply to Ubuntu 22.04 / 24.04 and other Debian-based distributions.

---

## 1. Prerequisites (Ubuntu / Debian)

```bash
sudo apt-get update
sudo apt-get install -y \
  mono-complete \
  libgdiplus \
  libsqlite3-0 \
  fonts-dejavu-core \
  libgtk2.0-0t64
```

`libgtk2.0-0t64` (named `libgtk2.0-0` on Ubuntu 22.04 and other releases before the 64-bit `time_t` transition) provides `libgtk-x11-2.0.so.0`. Mono WinForms uses it for the GTK theme; without it Mono prints `Gtk not found (missing LD_LIBRARY_PATH to libgtk-x11-2.0.so.0?), using built-in colorscheme`. The library is found through the normal dynamic linker path, so neither `LD_LIBRARY_PATH` nor `MONO_THEME` needs to be set. `fonts-dejavu-core` provides the DejaVu Sans font used for the `LockEditForm` button labels (see patch 7).

Optional (only needed for headless execution / automated screenshots):

```bash
sudo apt-get install -y xvfb fluxbox xdotool scrot
```

---

## 2. Clone and Build

```bash
git clone https://github.com/erik-sundvalls-bots/GastrOS.git
cd GastrOS
xbuild /p:Configuration=Release Gastros/src/Wrapper/Wrapper.csproj
```

> **Note:** `xbuild` prints a deprecation warning in Mono 6.12, but works reliably with the Visual Studio 2008 / .NET 3.5 `ToolsVersion="3.5"` project files without needing to migrate to SDK-style `.csproj` files.

The compiled application and its runtime assets (`Knowledge/`, `data/gastros.db`, `GastrOs.Wrapper.exe.config`, and all DLLs) are placed in:

```text
Gastros/src/Wrapper/bin/Release/
```

---

## 3. Running GastrOS

### On a Linux desktop (X11 / XWayland)

```bash
cd Gastros/src/Wrapper/bin/Release
mono GastrOs.Wrapper.exe
```

Or use the included helper script:

```bash
./run-gastros.sh
```

### Headless (under Xvfb)

```bash
xvfb-run -a -s '-screen 0 1280x900x24' bash -c '
  fluxbox >/dev/null 2>&1 &
  sleep 1
  cd Gastros/src/Wrapper/bin/Release
  mono GastrOs.Wrapper.exe
'
```

### Quick-start directly into an UpperGIS examination

Edit `Gastros/src/Wrapper/bin/Release/GastrOs.Wrapper.exe.config` and change:

```xml
<WrapperSettings startupMode="normal" ... />
```

to:

```xml
<WrapperSettings startupMode="test" ... />
```

This invokes the built-in `MainApp.LightweightTest()` entry point, which opens sample Examination #3 (Upper Gastrointestinal Endoscopy) directly.

---

## 4. Minimal Linux / Mono Patches Applied

All changes on branch `linux-mono-build` (merged into `main`) are kept minimal and documented below:

1. **Case-sensitive file paths on Linux**
   - `Gastros/src/SDE/SDE.csproj`: `Support\AomHelper.cs` → `Support\AOMHelper.cs`
   - `Gastros/src/Wrapper/Wrapper.csproj`: `GastrOs.Wrapper.DataObjects.Patient.datasource` → `GastrOS.Wrapper.DataObjects.Patient.datasource`
2. **Bundled Unity assembly `HintPath`s**
   - `Gastros/src/Wrapper/Wrapper.csproj`: added `HintPath` pointing to `..\..\lib\Microsoft.Practices.Unity.dll` and `Microsoft.Practices.Unity.Configuration.dll`.
3. **Native Linux SQLite driver (`Mono.Data.Sqlite`)**
   - Upstream ships a Windows mixed-mode C++/CLI `System.Data.SQLite.DLL` + Win32 `sqlite3.dll`.
   - Added `Gastros/src/Wrapper/Helpers/MonoSqliteDriver.cs` (a 26-line NHibernate `DriverBase` subclass using Mono's built-in `Mono.Data.Sqlite`, which calls the system `libsqlite3.so.0`).
   - Updated `Gastros/src/Wrapper/configs/app.config` to use `GastrOs.Wrapper.Helpers.MonoSqliteDriver, GastrOs.Wrapper` and forward-slash path `Data Source=data/gastros.db;Version=3`.
4. **Cross-platform `ReportForm` (replacing Windows-only `Microsoft.ReportViewer`)**
   - `Microsoft.ReportViewer.WinForms` (v9.0, VS 2008) is not part of Mono and is not bundled in `Gastros/lib/`.
   - Replaced `ReportViewer` in `Gastros/src/Wrapper/Forms/DataEntry/ReportForm.cs` and `ReportForm.Designer.cs` with a WinForms `RichTextBox` report viewer (with **Copy Text**, **Save .txt...**, and **Close** buttons) that displays all fields from `ReportExam` used by `Report2.rdlc`.
5. **Cross-platform `PostBuildEvent`**
   - `Gastros/src/Wrapper/Wrapper.csproj`: guarded the Windows `copy`/`robocopy` commands with `Condition=" '$(OS)' == 'Windows_NT' "` and added a Unix equivalent that copies `Knowledge/` and `data/gastros.db` into `$(TargetDir)`.
6. **Mono WinForms runtime compatibility guards**
   - `Gastros/src/Wrapper/Forms/DataEntry/ExaminationView.cs` & `Forms/Patient/PatientView.cs`: clamp null/`DateTime.MinValue` dates before binding to `DateTimePicker` (Mono strictly enforces `MinDate..MaxDate` during `Binding.PushData`).
   - `Gastros/src/SDE_WinForms/MultiChoiceWidget.cs`, `Generic/BoxPanel.cs`, `SplasherWidget.cs`: guard `Control.Text` against `null` (Mono's `XplatUIX11.CreateWindow` throws `ArgumentNullException` on null window text) and show the `Site(s)` splash dialog via `ShowDialog(FindForm())` on Unix so it stays open inside modal `LockEditForm` windows.
   - `Gastros/src/Wrapper/Forms/EntryScreen.Designer.cs`: explicit button `BackColor`/`ForeColor` so buttons remain legible on Mono's built-in theme against the black background.
7. **Visible `LockEditForm` button labels on Unix**
   - `Gastros/src/SDE_WinForms/Generic/LockEditForm.cs`: on Unix only (`Environment.OSVersion.Platform == PlatformID.Unix`), the OK/Edit/Save/Delete/Report/Cancel buttons are given a DejaVu Sans (or Liberation Sans) font of the same size and style. If neither font is installed, the original font is kept. Windows is unaffected.
   - Root cause: this was **not** a resource problem. A probe of `GuiDictionary`/`ResourceManager` shows the neutral `LocalisedGuiStrings.resources` embedded by `xbuild` returns OK/Edit/Save/Delete/Report/Cancel for en-NZ, en-US, en and the invariant culture, and the `tr-TR` satellite assembly returns Tamam/Değiştir/Kaydet/Sil/Rapor Yaz/İptal. The strings were set on the buttons but Mono's Linux text rendering did not paint them in the default WinForms button font. Changing the button font makes them visible.

---

## 5. Known Issues & Limitations on Linux / Mono

Fixed in v0.2-linux-mono:

- ~~**Built-in WinForms theme / `Gtk not found` warning.**~~ Fixed: install `libgtk2.0-0t64` (or `libgtk2.0-0`), as listed in section 1 and in the CI workflow. The warning no longer appears in the log.
- ~~**Empty button labels on `LockEditForm` bottom bar.**~~ Fixed by patch 7. Labels now show under en-NZ, en-US, tr-TR and the invariant UI culture.

Remaining:

- **RDLC print layout:** Reports render as formatted rich text rather than Microsoft ReportViewer's RDLC print preview, and can be copied or saved as `.txt`.
- **`WrapperConfig.Save()`:** On exit, GastrOS writes its current `WrapperSettings` back to `GastrOs.Wrapper.exe.config`.
- **`language="invariant"`:** GastrOS resolves its report formatter by the configured `language`, and only named languages are registered, so the invariant culture can only be exercised as the UI culture, not via the config attribute.

---

## 6. License & Credits

GastrOS is copyright © 2009–2012 Koray Atalag / The University of Auckland and licensed under the **GNU General Public License v3.0** (see [`LICENSE`](LICENSE)).

For a browser-based HTML/TypeScript recreation driven by the same openEHR operational templates and GUI directives, see [`erik-sundvalls-bots/gastros-web`](https://github.com/erik-sundvalls-bots/gastros-web).
