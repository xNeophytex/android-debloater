# Android Debloater

**Sprache wählen / Choose language:** [<kbd>English</kbd>](#english) · [<kbd>Deutsch</kbd>](#deutsch)

![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg) ![Platform: Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?logo=windows&logoColor=white) ![Latest release](https://img.shields.io/github/v/release/xNeophytex/android-debloater) ![Downloads](https://img.shields.io/github/downloads/xNeophytex/android-debloater/total)

<img width="1000" alt="Android Debloater main window" src="assets/screenshot.png" />

*The main window: the ADB and device cards on top, the package list below.*
*Das Hauptfenster: oben die ADB- und Gerät-Karten, darunter die Paketliste.*

## English

A Windows desktop app that helps you clean up an
Android device over ADB, **without root**. It lists the installed apps and
helps you remove or disable unwanted preinstalled software (bloatware) in a
way that is transparent and reversible.

> **Requirements:** Windows 10 / 11 (64-bit) · an Android device with USB debugging enabled · ADB (downloaded automatically on first start)

### Download

Windows 10 / 11 (64-bit), no .NET installation needed. Two downloads are offered
on the releases page; pick one:

- **Portable ZIP** — unpack and start `AndroidDebloater.exe`, nothing is installed.
- **Installer** — `AndroidDebloater-Setup-<version>.exe` with a Start menu entry
  and a normal uninstall.

ADB is not included: on the first start the app offers to download it from
Google with one click. Details are in [INSTALL.md](INSTALL.md), how to use the app
is in [USER-GUIDE.md](USER-GUIDE.md). The downloads are not code-signed, so
Windows may show a warning on the first start.

### Features

- List installed apps (system and user) with sizes and status
- Classify packages as safe / caution / critical, based on real signals (no guessing)
- Remove apps reversibly, or disable them
- Select several apps of a category and apply a batch action (disable, uninstall, enable, remove) to all of them at once
- Restore removed apps, or undo all changes of a session
- Export the list (HTML / CSV / Markdown)
- Detect ADB automatically; download it with one click if it is missing
- English and German interface (follows the Windows language by default)
- Light and dark mode


### Requirements

- Windows 10 / 11 (64-bit);
- An Android device with USB debugging enabled
- ADB (the app downloads it for you)

### Disclaimer

Not affiliated with, endorsed by, or a product of Google LLC.
"Android" is a trademark of Google LLC.
Use at your own risk: removing the wrong package can break your device
(up to a factory reset).

### License

MIT — see [LICENSE](LICENSE).

### Support

If this tool saved you some time or you enjoy using it, consider buying me a coffee!

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20me-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white)](https://ko-fi.com/xneophytex)

## Deutsch

Eine Windows-Desktop-App, die ein Android-Gerät über ADB aufräumt — **ohne
Root**. Sie listet die installierten Apps auf und hilft, unerwünschte
vorinstallierte Software (Bloatware) transparent und umkehrbar zu entfernen
oder zu deaktivieren.

> **Voraussetzungen:** Windows 10 / 11 (64 Bit) · ein Android-Gerät mit aktiviertem USB-Debugging · ADB (wird beim ersten Start automatisch heruntergeladen)

### Download

Windows 10 / 11 (64 Bit), keine .NET-Installation nötig. Auf der Release-Seite
werden zwei Varianten angeboten; wähle eine:

- **Portables ZIP** — entpacken und `AndroidDebloater.exe` starten, nichts wird installiert.
- **Installer** — `AndroidDebloater-Setup-<Version>.exe` mit Startmenü-Eintrag
  und normaler Deinstallation.

ADB ist nicht enthalten: beim ersten Start bietet die App an, es mit einem Klick
von Google herunterzuladen. Details stehen in [INSTALL.md](INSTALL.md), die
Bedienung in [USER-GUIDE.de.md](USER-GUIDE.de.md). Die Downloads sind nicht
code-signiert, daher kann Windows beim ersten Start eine Warnung anzeigen.

### Funktionen

- Installierte Apps (System und Benutzer) mit Größe und Status auflisten
- Pakete anhand echter Signale als sicher / vorsichtig / kritisch einstufen (kein Raten)
- Apps umkehrbar entfernen oder deaktivieren
- Mehrere Apps einer Kategorie markieren und eine Sammelaktion (deaktivieren, deinstallieren, aktivieren, entfernen) auf alle auf einmal anwenden
- Entfernte Apps wiederherstellen oder alle Änderungen einer Sitzung rückgängig machen
- Die Liste exportieren (HTML / CSV / Markdown)
- ADB automatisch erkennen; bei Fehlen mit einem Klick herunterladen
- Englische und deutsche Oberfläche (folgt standardmäßig der Windows-Sprache)
- Heller und dunkler Modus

### Voraussetzungen

- Windows 10 / 11 (64 Bit)
- Ein Android-Gerät mit aktiviertem USB-Debugging
- ADB (die App lädt es für dich herunter)

### Haftungsausschluss

Nicht mit Google LLC verbunden, von ihr unterstützt oder ein Produkt von ihr.
„Android" ist eine Marke von Google LLC.
Benutzung auf eigene Gefahr: das Entfernen des falschen Pakets kann dein Gerät
beschädigen (bis hin zum Zurücksetzen auf den Werkszustand).

### Lizenz

MIT — siehe [LICENSE](LICENSE).

### Unterstützung

Wenn dir dieses Tool Zeit gespart hat oder gefällt, freue ich mich über einen kleinen Kaffee!

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20me-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white)](https://ko-fi.com/xneophytex)
