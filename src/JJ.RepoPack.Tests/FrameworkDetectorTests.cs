using System;
using System.Collections.Generic;
using System.Linq;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using Xunit;

namespace JJ.RepoPack.Tests;

public class FrameworkDetectorTests
{
    private static List<DetectedTechnology> Detect(params ScannedFile[] files)
    {
        foreach (var f in files)
        {
            if (string.IsNullOrEmpty(f.Extension) && !string.IsNullOrEmpty(f.FileName))
                f.Extension = System.IO.Path.GetExtension(f.FileName);
        }
        return FrameworkDetector.DetectTechnologies("/test", files);
    }

    [Fact]
    public void DetectsDotNetPlatform()
    {
        var techs = Detect(new ScannedFile { FileName = "app.csproj", RelativePath = "app.csproj", Content = "" });
        var dotNet = techs.FirstOrDefault(t => t.Name == ".NET / C#");
        Assert.NotNull(dotNet);
        Assert.Equal(100, dotNet.Confidence);
        Assert.Equal("Platform", dotNet.Category);
    }

    [Fact]
    public void DetectsAspNetCore()
    {
        var techs = Detect(
            new ScannedFile { FileName = "app.csproj", RelativePath = "app.csproj", Content = "" },
            new ScannedFile { FileName = "Program.cs", RelativePath = "Program.cs", Content = "var builder = WebApplication.CreateBuilder(args);" }
        );
        var aspNet = techs.FirstOrDefault(t => t.Name == "ASP.NET Core");
        Assert.NotNull(aspNet);
        Assert.Equal(95, aspNet.Confidence);
    }

    [Fact]
    public void DetectsEntityFrameworkCore()
    {
        var techs = Detect(
            new ScannedFile { FileName = "app.csproj", RelativePath = "app.csproj", Content = "" },
            new ScannedFile { FileName = "AppDbContext.cs", RelativePath = "AppDbContext.cs", Content = "public class AppDbContext : DbContext { public DbSet<User> Users { get; set; } }" }
        );
        var ef = techs.FirstOrDefault(t => t.Name == "Entity Framework Core");
        Assert.NotNull(ef);
        Assert.Equal(90, ef.Confidence);
    }

    [Fact]
    public void DetectsAvaloniaWpf()
    {
        var techs = Detect(
            new ScannedFile { FileName = "app.csproj", RelativePath = "app.csproj", Content = "" },
            new ScannedFile { FileName = "MainWindow.axaml.cs", RelativePath = "MainWindow.axaml.cs", Content = "using Avalonia.Controls;\npublic class MainWindow : Window {}" }
        );
        var ui = techs.FirstOrDefault(t => t.Name == "Avalonia UI / WPF");
        Assert.NotNull(ui);
        Assert.Equal(90, ui.Confidence);
    }

    [Fact]
    public void DetectsNodePlatform()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"name\": \"app\" }" });
        var node = techs.FirstOrDefault(t => t.Name == "Node.js / JavaScript");
        Assert.NotNull(node);
        Assert.Equal(100, node.Confidence);
    }

    [Fact]
    public void DetectsJavaScriptTypeScript()
    {
        var techs = Detect(new ScannedFile { FileName = "app.ts", RelativePath = "src/app.ts", Extension = ".ts", Content = "const x: number = 10;" });
        var ts = techs.FirstOrDefault(t => t.Name == "JavaScript / TypeScript");
        Assert.NotNull(ts);
        Assert.Equal(85, ts.Confidence);
    }

    [Fact]
    public void DetectsNextJs_PackageJson()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"next\": \"14.0.0\" } }" });
        var next = techs.FirstOrDefault(t => t.Name == "Next.js");
        Assert.NotNull(next);
        Assert.Equal(95, next.Confidence);
    }

    [Fact]
    public void DetectsNextJs_Config()
    {
        var techs = Detect(new ScannedFile { FileName = "next.config.js", RelativePath = "next.config.js", Content = "module.exports = {};" });
        var next = techs.FirstOrDefault(t => t.Name == "Next.js");
        Assert.NotNull(next);
        Assert.Equal(95, next.Confidence);
    }

    [Fact]
    public void DetectsReact_PackageJson()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"react\": \"18.0.0\" } }" });
        var react = techs.FirstOrDefault(t => t.Name == "React");
        Assert.NotNull(react);
        Assert.Equal(90, react.Confidence);
    }

    [Fact]
    public void DetectsReact_JsxTsxFiles()
    {
        var techs = Detect(new ScannedFile { FileName = "App.tsx", RelativePath = "src/App.tsx", Extension = ".tsx", Content = "export default () => <div>Hello</div>;" });
        var react = techs.FirstOrDefault(t => t.Name == "React");
        Assert.NotNull(react);
        Assert.Equal(90, react.Confidence);
    }

    [Fact]
    public void DetectsVue_PackageJson()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"vue\": \"3.0.0\" } }" });
        var vue = techs.FirstOrDefault(t => t.Name == "Vue.js");
        Assert.NotNull(vue);
        Assert.Equal(90, vue.Confidence);
    }

    [Fact]
    public void DetectsVue_VueFiles()
    {
        var techs = Detect(new ScannedFile { FileName = "App.vue", RelativePath = "src/App.vue", Extension = ".vue", Content = "<template><div>Vue</div></template>" });
        var vue = techs.FirstOrDefault(t => t.Name == "Vue.js");
        Assert.NotNull(vue);
        Assert.Equal(90, vue.Confidence);
    }

    [Fact]
    public void DetectsAngular()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"@angular/core\": \"17.0.0\" } }" });
        var angular = techs.FirstOrDefault(t => t.Name == "Angular");
        Assert.NotNull(angular);
        Assert.Equal(95, angular.Confidence);
    }

    [Fact]
    public void DetectsSvelte()
    {
        var techs = Detect(new ScannedFile { FileName = "App.svelte", RelativePath = "src/App.svelte", Extension = ".svelte", Content = "<h1>Hello Svelte</h1>" });
        var svelte = techs.FirstOrDefault(t => t.Name == "Svelte");
        Assert.NotNull(svelte);
        Assert.Equal(90, svelte.Confidence);
    }

    [Fact]
    public void DetectsExpress()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"express\": \"4.18.0\" } }" });
        var express = techs.FirstOrDefault(t => t.Name == "Express.js");
        Assert.NotNull(express);
        Assert.Equal(90, express.Confidence);
    }

    [Fact]
    public void DetectsNestJs()
    {
        var techs = Detect(new ScannedFile { FileName = "package.json", RelativePath = "package.json", Content = "{ \"dependencies\": { \"@nestjs/core\": \"10.0.0\" } }" });
        var nest = techs.FirstOrDefault(t => t.Name == "NestJS");
        Assert.NotNull(nest);
        Assert.Equal(95, nest.Confidence);
    }

    [Fact]
    public void DetectsTailwind()
    {
        var techs = Detect(new ScannedFile { FileName = "tailwind.config.js", RelativePath = "tailwind.config.js", Content = "module.exports = {};" });
        var tailwind = techs.FirstOrDefault(t => t.Name == "Tailwind CSS");
        Assert.NotNull(tailwind);
        Assert.Equal(90, tailwind.Confidence);
    }

    [Fact]
    public void DetectsPrisma()
    {
        var techs = Detect(new ScannedFile { FileName = "schema.prisma", RelativePath = "prisma/schema.prisma", Extension = ".prisma", Content = "datasource db {}" });
        var prisma = techs.FirstOrDefault(t => t.Name == "Prisma ORM");
        Assert.NotNull(prisma);
        Assert.Equal(90, prisma.Confidence);
    }

    [Fact]
    public void DetectsPythonPlatform()
    {
        var techs = Detect(new ScannedFile { FileName = "requirements.txt", RelativePath = "requirements.txt", Content = "fastapi==0.100.0" });
        var py = techs.FirstOrDefault(t => t.Name == "Python");
        Assert.NotNull(py);
        Assert.Equal(95, py.Confidence);
    }

    [Fact]
    public void DetectsFastApi()
    {
        var techs = Detect(
            new ScannedFile { FileName = "main.py", RelativePath = "main.py", Extension = ".py", Content = "from fastapi import FastAPI\napp = FastAPI()" }
        );
        var fastapi = techs.FirstOrDefault(t => t.Name == "FastAPI");
        Assert.NotNull(fastapi);
        Assert.Equal(95, fastapi.Confidence);
    }

    [Fact]
    public void DetectsDjango()
    {
        var techs = Detect(new ScannedFile { FileName = "manage.py", RelativePath = "manage.py", Extension = ".py", Content = "# Django manage.py" });
        var django = techs.FirstOrDefault(t => t.Name == "Django");
        Assert.NotNull(django);
        Assert.Equal(95, django.Confidence);
    }

    [Fact]
    public void DetectsFlask()
    {
        var techs = Detect(new ScannedFile { FileName = "app.py", RelativePath = "app.py", Extension = ".py", Content = "from flask import Flask\napp = Flask(__name__)" });
        var flask = techs.FirstOrDefault(t => t.Name == "Flask");
        Assert.NotNull(flask);
        Assert.Equal(95, flask.Confidence);
    }

    [Fact]
    public void DetectsSqlAlchemy()
    {
        var techs = Detect(new ScannedFile { FileName = "models.py", RelativePath = "models.py", Extension = ".py", Content = "import sqlalchemy\nBase = declarative_base()" });
        var sql = techs.FirstOrDefault(t => t.Name == "SQLAlchemy");
        Assert.NotNull(sql);
        Assert.Equal(90, sql.Confidence);
    }

    [Fact]
    public void DetectsRustPlatformAndAsync()
    {
        var techs = Detect(
            new ScannedFile { FileName = "Cargo.toml", RelativePath = "Cargo.toml", Content = "[dependencies]\ntokio = \"1.0\"" },
            new ScannedFile { FileName = "main.rs", RelativePath = "src/main.rs", Extension = ".rs", Content = "use tokio::main;" }
        );
        var rust = techs.FirstOrDefault(t => t.Name == "Rust");
        var tokio = techs.FirstOrDefault(t => t.Name == "Actix / Axum / Tokio");
        Assert.NotNull(rust);
        Assert.Equal(100, rust.Confidence);
        Assert.NotNull(tokio);
        Assert.Equal(90, tokio.Confidence);
    }

    [Fact]
    public void DetectsGoPlatformAndWeb()
    {
        var techs = Detect(
            new ScannedFile { FileName = "go.mod", RelativePath = "go.mod", Content = "module myapp\nrequire github.com/gin-gonic/gin v1.8.0" },
            new ScannedFile { FileName = "main.go", RelativePath = "main.go", Extension = ".go", Content = "import \"github.com/gin-gonic/gin\"" }
        );
        var go = techs.FirstOrDefault(t => t.Name == "Go");
        var gin = techs.FirstOrDefault(t => t.Name == "Gin / Fiber / Echo");
        Assert.NotNull(go);
        Assert.Equal(100, go.Confidence);
        Assert.NotNull(gin);
        Assert.Equal(90, gin.Confidence);
    }

    [Fact]
    public void DetectsJavaPlatformAndSpringBoot()
    {
        var techs = Detect(
            new ScannedFile { FileName = "pom.xml", RelativePath = "pom.xml", Content = "<project></project>" },
            new ScannedFile { FileName = "Application.java", RelativePath = "src/Application.java", Content = "import org.springframework.boot.SpringApplication;\n@SpringBootApplication" }
        );
        var java = techs.FirstOrDefault(t => t.Name == "Java / JVM");
        var spring = techs.FirstOrDefault(t => t.Name == "Spring Boot");
        Assert.NotNull(java);
        Assert.Equal(100, java.Confidence);
        Assert.NotNull(spring);
        Assert.Equal(95, spring.Confidence);
    }
}
