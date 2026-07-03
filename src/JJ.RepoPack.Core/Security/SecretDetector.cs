using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace JJ.RepoPack.Core.Security;

public static class SecretDetector
{
    private static readonly HashSet<string> SensitiveFileNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ".env", ".env.local", ".env.production", ".env.development", ".env.test",
        "firebase-admin.json", "service-account.json", "credentials.json", "secrets.json",
        "secrets.yaml", "secrets.yml", "kubeconfig", ".htpasswd", "id_rsa", "id_ed25519"
    };

    private static readonly string[] SensitiveExtensions = new[]
    {
        ".pem", ".key", ".p12", ".pfx", ".jks", ".crt", ".der", ".cer", ".sqlite", ".db", ".kdbx"
    };

    private static readonly Regex SensitivePatterns = new(
        @"(?:-----BEGIN (?:RSA|OPENSSH|EC|DSA|PGP)?\s*PRIVATE KEY-----)|(?:(?:API_KEY|SECRET_KEY|PRIVATE_KEY|DATABASE_URL|JWT_SECRET|AWS_ACCESS_KEY_ID|AWS_SECRET_ACCESS_KEY|SUPABASE_SERVICE_ROLE_KEY|FIREBASE_PRIVATE_KEY|PASSWORD|SECRET_TOKEN|SECRET|TOKEN|CREDENTIAL|KEY|STRIPE_KEY|SK_LIVE|GHP)\s*[:=]\s*[""']?[A-Za-z0-9_\-\+\/=\$\.\!@#%\^\&\*]{8,}[""']?)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsSensitiveFile(string fileName)
    {
        var nameOnly = Path.GetFileName(fileName);
        if (SensitiveFileNames.Contains(nameOnly) || nameOnly.StartsWith(".env.", StringComparison.OrdinalIgnoreCase))
            return true;
        foreach (var ext in SensitiveExtensions)
        {
            if (nameOnly.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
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
