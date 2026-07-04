using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Security;
using Xunit;

namespace JJ.RepoPack.Tests;

public class SecurityAndIgnoreTests : IDisposable
{
    private readonly string _testDir;

    public SecurityAndIgnoreTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_SecIgnore_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
            try { Directory.Delete(_testDir, true); } catch { }
    }

    [Fact]
    public void SecretDetector_IsSensitiveFile_EnvFiles()
    {
        Assert.True(SecretDetector.IsSensitiveFile(".env"));
        Assert.True(SecretDetector.IsSensitiveFile(".env.local"));
        Assert.True(SecretDetector.IsSensitiveFile(".env.production"));
        Assert.True(SecretDetector.IsSensitiveFile(".env.test"));
    }

    [Fact]
    public void SecretDetector_IsSensitiveFile_PemAndKeyFiles()
    {
        Assert.True(SecretDetector.IsSensitiveFile("id_rsa.pem"));
        Assert.True(SecretDetector.IsSensitiveFile("private.key"));
        Assert.True(SecretDetector.IsSensitiveFile("cert.crt"));
        Assert.True(SecretDetector.IsSensitiveFile("server.der"));
    }

    [Fact]
    public void SecretDetector_IsSensitiveFile_CredentialsJson()
    {
        Assert.True(SecretDetector.IsSensitiveFile("credentials.json"));
        Assert.True(SecretDetector.IsSensitiveFile("secrets.yaml"));
        Assert.True(SecretDetector.IsSensitiveFile("secrets.yml"));
        Assert.True(SecretDetector.IsSensitiveFile("service-account.json"));
    }

    [Fact]
    public void SecretDetector_IsSensitiveFile_P12AndPfx()
    {
        Assert.True(SecretDetector.IsSensitiveFile("mycert.p12"));
        Assert.True(SecretDetector.IsSensitiveFile("keystore.pfx"));
        Assert.True(SecretDetector.IsSensitiveFile("keystore.jks"));
    }

    [Fact]
    public void SecretDetector_IsSensitiveFile_KubeConfig()
    {
        Assert.True(SecretDetector.IsSensitiveFile("kubeconfig"));
        Assert.True(SecretDetector.IsSensitiveFile(".htpasswd"));
    }

    [Fact]
    public void SecretDetector_ContainsSensitiveContent_StripeLiveKey()
    {
        Assert.True(SecretDetector.ContainsSensitiveContent("const STRIPE_KEY = \"mock_secret_token_abcdef1234567890abcdef1234567890\";"));
    }

    [Fact]
    public void SecretDetector_ContainsSensitiveContent_RsaPrivateKey()
    {
        Assert.True(SecretDetector.ContainsSensitiveContent("-----BEGIN RSA PRIVATE KEY-----\nMIIEogIBAAKCAQ...\n-----END RSA PRIVATE KEY-----"));
        Assert.True(SecretDetector.ContainsSensitiveContent("-----BEGIN OPENSSH PRIVATE KEY-----"));
    }

    [Fact]
    public void SecretDetector_ContainsSensitiveContent_AwsAccessKeyId()
    {
        Assert.True(SecretDetector.ContainsSensitiveContent("AWS_ACCESS_KEY_ID=AKIAIOSFODNN7EXAMPLE"));
    }

    [Fact]
    public void SecretDetector_ContainsSensitiveContent_GenericPasswordToken()
    {
        Assert.True(SecretDetector.ContainsSensitiveContent("password = \"SuperSecretPassword123!@#$\";"));
        Assert.True(SecretDetector.ContainsSensitiveContent("secret_token=\"ghp_1234567890abcdefghijklmnopqrstuvwxyz1234\""));
    }

    [Fact]
    public void SecretDetector_ContainsSensitiveContent_SafeCodeReturnsFalse()
    {
        Assert.False(SecretDetector.ContainsSensitiveContent("public class UserService { public string GetName() => \"John\"; }"));
        Assert.False(SecretDetector.ContainsSensitiveContent("var config = new Config { Port = 8080 };"));
    }

    [Fact]
    public void FileTypeRegistry_IsKnownTextFile_StandardExtensions()
    {
        Assert.True(FileTypeRegistry.IsKnownTextFile("app.cs"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("script.py"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("index.html"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("style.css"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("data.json"));
    }

    [Fact]
    public void FileTypeRegistry_IsKnownTextFile_SpecialFilenames()
    {
        Assert.True(FileTypeRegistry.IsKnownTextFile("Dockerfile"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("Makefile"));
        Assert.True(FileTypeRegistry.IsKnownTextFile(".gitignore"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("README"));
    }

    [Fact]
    public void FileTypeRegistry_IsKnownTextFile_BinaryExtensionsReturnFalse()
    {
        Assert.False(FileTypeRegistry.IsKnownTextFile("image.png"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("archive.zip"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("program.exe"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("library.dll"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("video.mp4"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_SimpleFilename()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        matcher.AddPattern("temp.txt");
        Assert.True(matcher.IsExcludedFile("temp.txt", "temp.txt"));
        Assert.False(matcher.IsExcludedFile("main.cs", "main.cs"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_GlobExtension()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        matcher.AddPattern("*.log");
        matcher.AddPattern("*.tmp");
        Assert.True(matcher.IsExcludedFile("error.log", "error.log"));
        Assert.True(matcher.IsExcludedFile("cache.tmp", "cache.tmp"));
        Assert.False(matcher.IsExcludedFile("app.cs", "app.cs"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_DirectoryWildcard()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        matcher.AddPattern("node_modules");
        matcher.AddPattern("bin");
        Assert.True(matcher.IsExcludedDirectory("node_modules", "node_modules"));
        Assert.False(matcher.IsExcludedDirectory("src", "src"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_CommentsAndEmptyLinesIgnored()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        matcher.AddPattern("# Comment");
        matcher.AddPattern("");
        matcher.AddPattern("old.bak");
        Assert.True(matcher.IsExcludedFile("old.bak", "old.bak"));
        Assert.False(matcher.IsExcludedFile("# Comment", "# Comment"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_DefaultExcludedDirs()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        Assert.True(matcher.IsExcludedDirectory(".git", ".git"));
        Assert.True(matcher.IsExcludedDirectory("node_modules", "node_modules"));
        Assert.True(matcher.IsExcludedDirectory("bin", "bin"));
        Assert.True(matcher.IsExcludedDirectory("obj", "obj"));
        Assert.False(matcher.IsExcludedDirectory("src", "src"));
    }

    [Fact]
    public void IgnoreMatcher_Matches_DefaultExcludedSuffixes()
    {
        var matcher = new IgnoreMatcher(_testDir, false, false);
        Assert.True(matcher.IsExcludedFile("app.min.js", "app.min.js"));
        Assert.True(matcher.IsExcludedFile("lib.dll", "lib.dll"));
        Assert.True(matcher.IsExcludedFile("archive.zip", "archive.zip"));
        Assert.False(matcher.IsExcludedFile("app.js", "app.js"));
    }

    [Fact]
    public async Task RepositoryScanner_RespectsJjignoreFile()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".jjignore"), "secret_dir/\n*.ignore");
        Directory.CreateDirectory(Path.Combine(_testDir, "secret_dir"));
        await File.WriteAllTextAsync(Path.Combine(_testDir, "secret_dir", "file.cs"), "class Secret {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.ignore"), "class Ignore {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.cs"), "class App {}");

        var scanner = new RepositoryScanner(new ScanOptions { RootPath = _testDir, RespectJjignore = true });
        var info = await scanner.ScanAsync();

        Assert.Contains(info.Files, f => f.FileName == "app.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "file.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "app.ignore");
    }

    [Fact]
    public async Task RepositoryScanner_RespectsGitignoreFile()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".gitignore"), "cache/\n*.tmp");
        Directory.CreateDirectory(Path.Combine(_testDir, "cache"));
        await File.WriteAllTextAsync(Path.Combine(_testDir, "cache", "temp.cs"), "class Temp {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "cache.tmp"), "cache");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "main.cs"), "class Main {}");

        var scanner = new RepositoryScanner(new ScanOptions { RootPath = _testDir, RespectGitignore = true });
        var info = await scanner.ScanAsync();

        Assert.Contains(info.Files, f => f.FileName == "main.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "temp.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "cache.tmp");
    }

    [Fact]
    public async Task RepositoryScanner_ExcludesBinaryFilesByDefault()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "code.cs"), "class Code {}");
        await File.WriteAllBytesAsync(Path.Combine(_testDir, "image.png"), new byte[] { 1, 2, 3, 4, 0 });

        var scanner = new RepositoryScanner(new ScanOptions { RootPath = _testDir });
        var info = await scanner.ScanAsync();

        Assert.Contains(info.Files, f => f.FileName == "code.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "image.png");
    }

    [Fact]
    public async Task RepositoryScanner_ExcludesSensitiveFilesByDefault()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.cs"), "class App {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".env"), "SECRET=123");

        var scanner = new RepositoryScanner(new ScanOptions { RootPath = _testDir, ExcludeSensitiveFiles = true });
        var info = await scanner.ScanAsync();

        Assert.Contains(info.Files, f => f.FileName == "app.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == ".env");
        Assert.Contains(".env", info.ExcludedSensitiveFiles);
    }

    [Fact]
    public async Task RepositoryScanner_IncludeLargeFlagWorks()
    {
        var hugeCode = "class Huge {\n" + new string('/', 150_000) + "\n}";
        await File.WriteAllTextAsync(Path.Combine(_testDir, "huge.cs"), hugeCode);

        var scanner = new RepositoryScanner(new ScanOptions { RootPath = _testDir, SummarizeLargeFiles = true, LargeFileThreshold = 30_000 });
        var info = await scanner.ScanAsync();

        var file = info.Files.FirstOrDefault(f => f.FileName == "huge.cs");
        Assert.NotNull(file);
        Assert.True(file.IsSummarized);
    }
}
