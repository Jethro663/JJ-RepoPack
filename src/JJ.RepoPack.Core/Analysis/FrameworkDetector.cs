using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class FrameworkDetector
{
    public static List<DetectedTechnology> DetectTechnologies(string rootPath, IEnumerable<ScannedFile> files)
    {
        var techs = new List<DetectedTechnology>();
        var fileNames = new HashSet<string>(files.Select(f => f.FileName), StringComparer.OrdinalIgnoreCase);
        var relPaths = new HashSet<string>(files.Select(f => f.RelativePath), StringComparer.OrdinalIgnoreCase);

        // .NET / C#
        if (fileNames.Any(n => n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)))
        {
            techs.Add(new DetectedTechnology { Name = ".NET / C#", Category = "Platform", Evidence = "*.csproj/*.sln found" });
            if (files.Any(f => f.Content.Contains("Microsoft.AspNetCore") || f.Content.Contains("[ApiController]") || f.Content.Contains("WebApplication.CreateBuilder")))
            {
                techs.Add(new DetectedTechnology { Name = "ASP.NET Core", Category = "Web Framework", Evidence = "AspNetCore references found" });
            }
            if (files.Any(f => f.Content.Contains("Avalonia") || f.Content.Contains("Window") || f.Content.Contains("UserControl")))
            {
                techs.Add(new DetectedTechnology { Name = "Avalonia UI / WPF", Category = "Desktop UI", Evidence = "UI window/control references found" });
            }
        }

        // Node / JS / TS
        if (fileNames.Contains("package.json"))
        {
            techs.Add(new DetectedTechnology { Name = "Node.js / JavaScript", Category = "Platform", Evidence = "package.json found" });
            var pkgFile = files.FirstOrDefault(f => f.FileName.Equals("package.json", StringComparison.OrdinalIgnoreCase));
            if (pkgFile != null)
            {
                if (pkgFile.Content.Contains("\"next\""))
                    techs.Add(new DetectedTechnology { Name = "Next.js", Category = "Fullstack Web", Evidence = "next dependency in package.json" });
                else if (pkgFile.Content.Contains("\"react\""))
                    techs.Add(new DetectedTechnology { Name = "React", Category = "Frontend Web", Evidence = "react dependency in package.json" });

                if (pkgFile.Content.Contains("\"vue\""))
                    techs.Add(new DetectedTechnology { Name = "Vue.js", Category = "Frontend Web", Evidence = "vue dependency in package.json" });
                if (pkgFile.Content.Contains("\"express\"") || pkgFile.Content.Contains("\"fastify\""))
                    techs.Add(new DetectedTechnology { Name = "Node Web API", Category = "Backend API", Evidence = "express/fastify in package.json" });
            }
        }

        // Python
        if (fileNames.Contains("requirements.txt") || fileNames.Contains("pyproject.toml") || files.Any(f => f.Extension.Equals(".py", StringComparison.OrdinalIgnoreCase)))
        {
            techs.Add(new DetectedTechnology { Name = "Python", Category = "Platform", Evidence = "Python scripts/config found" });
            if (files.Any(f => f.Content.Contains("fastapi") || f.Content.Contains("uvicorn")))
                techs.Add(new DetectedTechnology { Name = "FastAPI", Category = "Backend API", Evidence = "fastapi import found" });
            else if (files.Any(f => f.Content.Contains("django") || f.Content.Contains("flask")))
                techs.Add(new DetectedTechnology { Name = "Django / Flask", Category = "Web Framework", Evidence = "django/flask import found" });
        }

        // Rust / Go / Java
        if (fileNames.Contains("Cargo.toml"))
            techs.Add(new DetectedTechnology { Name = "Rust", Category = "Platform", Evidence = "Cargo.toml found" });
        if (fileNames.Contains("go.mod"))
            techs.Add(new DetectedTechnology { Name = "Go", Category = "Platform", Evidence = "go.mod found" });
        if (fileNames.Contains("pom.xml") || fileNames.Contains("build.gradle"))
            techs.Add(new DetectedTechnology { Name = "Java / JVM", Category = "Platform", Evidence = "Maven/Gradle build file found" });

        return techs;
    }
}
