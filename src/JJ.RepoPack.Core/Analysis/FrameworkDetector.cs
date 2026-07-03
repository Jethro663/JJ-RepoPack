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
        var fileList = files.ToList();
        var fileNames = new HashSet<string>(fileList.Select(f => f.FileName), StringComparer.OrdinalIgnoreCase);
        var relPaths = new HashSet<string>(fileList.Select(f => f.RelativePath), StringComparer.OrdinalIgnoreCase);

        // .NET / C#
        if (fileNames.Any(n => n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)))
        {
            techs.Add(new DetectedTechnology { Name = ".NET / C#", Category = "Platform", Evidence = "*.csproj/*.sln found", Confidence = 100 });
            if (fileList.Any(f => f.Content.Contains("Microsoft.AspNetCore") || f.Content.Contains("[ApiController]") || f.Content.Contains("WebApplication.CreateBuilder")))
            {
                techs.Add(new DetectedTechnology { Name = "ASP.NET Core", Category = "Web Framework", Evidence = "AspNetCore references found", Confidence = 95 });
            }
            if (fileList.Any(f => f.Content.Contains("Microsoft.EntityFrameworkCore") || f.Content.Contains(": DbContext") || f.Content.Contains("DbSet<")))
            {
                techs.Add(new DetectedTechnology { Name = "Entity Framework Core", Category = "Database / ORM", Evidence = "DbContext / DbSet references found", Confidence = 90 });
            }
            if (fileList.Any(f => f.Content.Contains("Avalonia") || f.Content.Contains("Window") || f.Content.Contains("UserControl")))
            {
                techs.Add(new DetectedTechnology { Name = "Avalonia UI / WPF", Category = "Desktop UI", Evidence = "UI window/control references found", Confidence = 90 });
            }
        }

        // Node / JS / TS / Frontend Ecosystem
        if (fileNames.Contains("package.json") || fileNames.Any(n => n.StartsWith("tailwind.config") || n.StartsWith("next.config") || n.Equals("angular.json") || n.Equals("nest-cli.json")) || fileList.Any(f => f.Extension == ".ts" || f.Extension == ".js" || f.Extension == ".tsx" || f.Extension == ".jsx" || f.Extension == ".vue" || f.Extension == ".svelte" || f.Extension == ".prisma" || f.FileName.EndsWith(".js") || f.FileName.EndsWith(".ts") || f.FileName.EndsWith(".mjs")))
        {
            if (fileNames.Contains("package.json"))
                techs.Add(new DetectedTechnology { Name = "Node.js / JavaScript", Category = "Platform", Evidence = "package.json found", Confidence = 100 });
            else
                techs.Add(new DetectedTechnology { Name = "JavaScript / TypeScript", Category = "Language", Evidence = "*.ts/*.js/*.tsx/*.jsx files found", Confidence = 85 });

            var pkgFile = fileList.FirstOrDefault(f => f.FileName.Equals("package.json", StringComparison.OrdinalIgnoreCase));
            var pkgContent = pkgFile?.Content ?? "";

            if (pkgContent.Contains("\"next\"") || fileNames.Contains("next.config.js") || fileNames.Contains("next.config.mjs"))
                techs.Add(new DetectedTechnology { Name = "Next.js", Category = "Fullstack Web Framework", Evidence = "next dependency or config found", Confidence = 95 });
            else if (pkgContent.Contains("\"react\"") || fileList.Any(f => f.Extension == ".jsx" || f.Extension == ".tsx"))
                techs.Add(new DetectedTechnology { Name = "React", Category = "Frontend Web Library", Evidence = "react dependency or .jsx/.tsx found", Confidence = 90 });

            if (pkgContent.Contains("\"vue\"") || fileList.Any(f => f.Extension == ".vue"))
                techs.Add(new DetectedTechnology { Name = "Vue.js", Category = "Frontend Web Framework", Evidence = "vue dependency or .vue files found", Confidence = 90 });
            if (pkgContent.Contains("\"@angular/core\"") || fileNames.Contains("angular.json"))
                techs.Add(new DetectedTechnology { Name = "Angular", Category = "Frontend Web Framework", Evidence = "angular dependency or angular.json found", Confidence = 95 });
            if (pkgContent.Contains("\"svelte\"") || fileList.Any(f => f.Extension == ".svelte"))
                techs.Add(new DetectedTechnology { Name = "Svelte", Category = "Frontend Web Framework", Evidence = "svelte dependency or .svelte files found", Confidence = 90 });

            if (pkgContent.Contains("\"express\""))
                techs.Add(new DetectedTechnology { Name = "Express.js", Category = "Backend API Framework", Evidence = "express dependency found", Confidence = 90 });
            if (pkgContent.Contains("\"@nestjs/core\"") || fileNames.Contains("nest-cli.json"))
                techs.Add(new DetectedTechnology { Name = "NestJS", Category = "Backend API Framework", Evidence = "nestjs dependency or config found", Confidence = 95 });

            if (pkgContent.Contains("\"tailwindcss\"") || fileNames.Any(n => n.StartsWith("tailwind.config")))
                techs.Add(new DetectedTechnology { Name = "Tailwind CSS", Category = "Styling Framework", Evidence = "tailwindcss dependency or config found", Confidence = 90 });
            if (pkgContent.Contains("\"prisma\"") || fileList.Any(f => f.Extension == ".prisma"))
                techs.Add(new DetectedTechnology { Name = "Prisma ORM", Category = "Database / ORM", Evidence = "prisma dependency or schema found", Confidence = 90 });
        }

        // Python
        if (fileNames.Contains("requirements.txt") || fileNames.Contains("pyproject.toml") || fileList.Any(f => f.Extension.Equals(".py", StringComparison.OrdinalIgnoreCase)))
        {
            techs.Add(new DetectedTechnology { Name = "Python", Category = "Platform", Evidence = "Python scripts or config found", Confidence = 95 });
            if (fileList.Any(f => f.Content.Contains("fastapi") || f.Content.Contains("uvicorn")))
                techs.Add(new DetectedTechnology { Name = "FastAPI", Category = "Backend API Framework", Evidence = "fastapi import found", Confidence = 95 });
            if (fileList.Any(f => f.Content.Contains("django") || fileNames.Contains("manage.py")))
                techs.Add(new DetectedTechnology { Name = "Django", Category = "Fullstack Web Framework", Evidence = "django import or manage.py found", Confidence = 95 });
            if (fileList.Any(f => f.Content.Contains("import flask") || f.Content.Contains("from flask") || f.Content.Contains("Flask(__name__)")))
                techs.Add(new DetectedTechnology { Name = "Flask", Category = "Micro Web Framework", Evidence = "flask import found", Confidence = 95 });
            if (fileList.Any(f => f.Content.Contains("sqlalchemy") || f.Content.Contains("declarative_base")))
                techs.Add(new DetectedTechnology { Name = "SQLAlchemy", Category = "Database / ORM", Evidence = "sqlalchemy import found", Confidence = 90 });
        }

        // Rust
        if (fileNames.Contains("Cargo.toml"))
        {
            techs.Add(new DetectedTechnology { Name = "Rust", Category = "Platform", Evidence = "Cargo.toml found", Confidence = 100 });
            if (fileList.Any(f => f.Content.Contains("actix") || f.Content.Contains("axum") || f.Content.Contains("tokio")))
                techs.Add(new DetectedTechnology { Name = "Actix / Axum / Tokio", Category = "Async / Web Ecosystem", Evidence = "Rust async/web crate imports found", Confidence = 90 });
        }

        // Go
        if (fileNames.Contains("go.mod") || fileList.Any(f => f.Extension == ".go"))
        {
            techs.Add(new DetectedTechnology { Name = "Go", Category = "Platform", Evidence = "go.mod or *.go found", Confidence = 100 });
            if (fileList.Any(f => f.Content.Contains("gin-gonic/gin") || f.Content.Contains("gofiber/fiber") || f.Content.Contains("labstack/echo")))
                techs.Add(new DetectedTechnology { Name = "Gin / Fiber / Echo", Category = "Backend Web Framework", Evidence = "Go web framework package imports found", Confidence = 90 });
        }

        // Java / JVM
        if (fileNames.Contains("pom.xml") || fileNames.Contains("build.gradle") || fileNames.Contains("build.gradle.kts"))
        {
            techs.Add(new DetectedTechnology { Name = "Java / JVM", Category = "Platform", Evidence = "Maven/Gradle build file found", Confidence = 100 });
            if (fileList.Any(f => f.Content.Contains("org.springframework.boot") || f.Content.Contains("@SpringBootApplication")))
                techs.Add(new DetectedTechnology { Name = "Spring Boot", Category = "Backend Framework", Evidence = "Spring Boot annotations or imports found", Confidence = 95 });
        }

        return techs;
    }
}
