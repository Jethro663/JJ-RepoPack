using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace JJ.RepoPack.Core.Security;

public static class SecretDetector
{
    private static readonly HashSet<string> SensitiveFileNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ".env", ".env.local", ".env.production", ".env.development",
        "firebase-admin.json", "service-account.json", "credentials.json", "secrets.json"
    };

    private static readonly string[] SensitiveExtensions = new[]
    {
        ".pem", ".key", ".p12", ".pfx", ".sqlite", ".db"
    };

    private static readonly Regex SensitivePatterns = new(
        @"(?:API_KEY|SECRET_KEY|PRIVATE_KEY|DATABASE_URL|JWT_SECRET|AWS_ACCESS_KEY_ID|AWS_SECRET_ACCESS_KEY|SUPABASE_SERVICE_ROLE_KEY|FIREBASE_PRIVATE_KEY)\s*[:=]\s*[""'][A-Za-z0-9_\-\+\/]{12,}[""']",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsSensitiveFile(string fileName)
    {
        if (SensitiveFileNames.Contains(fileName) || fileName.StartsWith(".env.", StringComparison.OrdinalIgnoreCase))
            return true;
        foreach (var ext in SensitiveExtensions)
        {
            if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public static bool ContainsSensitiveContent(string content)
    {
        if (string.IsNullOrEmpty(content)) return false;
        return SensitivePatterns.IsMatch(content);
    }
}
