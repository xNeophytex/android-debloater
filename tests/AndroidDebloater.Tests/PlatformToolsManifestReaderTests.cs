using AndroidDebloater.Core.Models;
using AndroidDebloater.Core.Services;

namespace AndroidDebloater.Tests;

public class PlatformToolsManifestReaderTests
{
    private const string SampleManifest = """
        <?xml version="1.0" encoding="UTF-8"?>
        <sdk:sdk-repository xmlns:sdk="http://schemas.android.com/repository/android/generic/01">
          <remotePackage path="platform-tools">
            <revision>
              <major>37</major>
              <minor>0</minor>
              <micro>1</micro>
            </revision>
            <archives>
              <archive>
                <complete>
                  <size>8044989</size>
                  <checksum>E03E78B1D80B396F1C3358E31251CB31740E1110</checksum>
                  <url>platform-tools_r37.0.1-win.zip</url>
                </complete>
                <host-os>windows</host-os>
              </archive>
            </archives>
          </remotePackage>
        </sdk:sdk-repository>
        """;

    private const string ArchiveWithoutHostManifest = """
        <?xml version="1.0" encoding="UTF-8"?>
        <sdk:sdk-repository xmlns:sdk="http://schemas.android.com/repository/android/generic/01">
          <remotePackage path="platform-tools">
            <revision>
              <major>37</major>
              <minor>0</minor>
              <micro>1</micro>
            </revision>
            <archives>
              <archive>
                <complete>
                  <size>8044989</size>
                  <checksum>e03e78b1d80b396f1c3358e31251cb31740e1110</checksum>
                  <url>platform-tools_r37.0.1-win.zip</url>
                </complete>
              </archive>
            </archives>
          </remotePackage>
        </sdk:sdk-repository>
        """;

    [Fact]
    public void Parse_ReadsVersion()
    {
        var release = PlatformToolsManifestReader.Parse(SampleManifest);

        Assert.Equal("37.0.1", release.Version);
    }

    [Fact]
    public void Parse_ReadsWindowsArchive()
    {
        var release = PlatformToolsManifestReader.Parse(SampleManifest);

        var archive = Assert.Single(release.Archives);
        Assert.Equal("platform-tools_r37.0.1-win.zip", archive.FileName);
    }

    [Fact]
    public void Parse_ReadsWindowsArchiveDetails_AndLowercasesChecksum()
    {
        var release = PlatformToolsManifestReader.Parse(SampleManifest);

        var windows = release.Archives[0];

        Assert.Equal("platform-tools_r37.0.1-win.zip", windows.FileName);
        Assert.Equal(8044989, windows.SizeBytes);
        Assert.Equal("e03e78b1d80b396f1c3358e31251cb31740e1110", windows.Sha1);
    }

    [Fact]
    public void Parse_Throws_WhenPackageMissing()
    {
        const string manifest = "<sdk:sdk-repository xmlns:sdk=\"http://example\" />";

        Assert.Throws<InvalidDataException>(() => PlatformToolsManifestReader.Parse(manifest));
    }

    [Fact]
    public void Parse_Throws_WhenArchiveHasNoHostOs()
    {
        Assert.Throws<InvalidDataException>(
            () => PlatformToolsManifestReader.Parse(ArchiveWithoutHostManifest));
    }

    [Fact]
    public void SelectArchive_PicksWindowsArchive()
    {
        var release = PlatformToolsManifestReader.Parse(SampleManifest);

        var archive = AdbInstaller.SelectArchive(release);

        Assert.Equal("platform-tools_r37.0.1-win.zip", archive.FileName);
    }
}
