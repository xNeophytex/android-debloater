namespace AndroidDebloater.Core.Models;

/// <summary>
/// Ein einzelnes platform-tools-Archiv aus dem offiziellen
/// Google-SDK-Manifest (die Windows-ZIP).
/// </summary>
/// <param name="FileName">Dateiname der ZIP (z. B. "platform-tools_r37.0.1-win.zip").</param>
/// <param name="SizeBytes">Dateigröße laut Manifest.</param>
/// <param name="Sha1">Offizielle SHA-1-Prüfsumme (40 Hex-Zeichen) laut Manifest.</param>
public sealed record AdbReleaseArchive(
    string FileName,
    long SizeBytes,
    string Sha1);

/// <summary>
/// Eine platform-tools-Version mit den zugehörigen Archiven, wie sie aus
/// dem offiziellen SDK-Manifest (repository2-1.xml) gelesen wurde.
/// </summary>
/// <param name="Version">Versionsnummer, z. B. "37.0.1".</param>
/// <param name="Revision">Revisionsnummer aus dem Manifest, z. B. "37.0.1".</param>
/// <param name="Archives">Archivliste (nur Windows).</param>
public sealed record PlatformToolsRelease(
    string Version,
    string Revision,
    IReadOnlyList<AdbReleaseArchive> Archives);
