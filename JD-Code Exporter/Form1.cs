using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JD_Code_Exporter
{
    public partial class Form1 : Form
    {
        private static readonly HashSet<string> DefaultExcludedDirectories =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".git",
                ".vs",
                ".idea",
                ".vscode",
                "node_modules",
                "packages",
                "bin",
                "obj",
                "dist",
                "build",
                ".next",
                ".nuxt",
                "coverage",
                "out",
                "target",
                "vendor",
                "__pycache__",
                ".venv",
                "venv",
                "storybook-static"
            };

        private static readonly string[] ExcludedPathFragments =
        {
            "\\drizzle\\meta\\",
            "/drizzle/meta/"
        };

        private static readonly HashSet<string> DefaultExcludedFileNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "package-lock.json",
                "yarn.lock",
                "pnpm-lock.yaml",
                "composer.lock",
                "poetry.lock",
                "gemfile.lock",
                ".ds_store"
            };

        private static readonly string[] GeneratedFileSuffixes =
        {
            ".designer.cs",
            ".g.cs",
            ".g.i.cs",
            ".generated.cs",
            ".generated.ts",
            ".generated.js"
        };

        public Form1()
        {
            InitializeComponent();

            chkJava.Checked = true;
            chkJs.Checked = true;
            chkJsx.Checked = true;
            chkCss.Checked = true;
            chkHtml.Checked = true;
            chkNodeModules.Checked = true;
            chkJson.Checked = true;
            chkTs.Checked = true;
            chkPython.Checked = true;

            if (cmbExportMode != null)
            {
                cmbExportMode.SelectedIndex = 0;
                UpdateExportModeDescription();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder containing code files";
                folderDialog.ShowNewFolderButton = false;
                folderDialog.RootFolder = Environment.SpecialFolder.Desktop;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void BrowseWithFileDialog()
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Select folder containing code files";
                fileDialog.ValidateNames = false;
                fileDialog.CheckFileExists = false;
                fileDialog.CheckPathExists = true;
                fileDialog.FileName = "Select Folder";

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = Path.GetDirectoryName(fileDialog.FileName);
                    txtFolderPath.Text = selectedPath;
                }
            }
        }

        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            BrowseWithFileDialog();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFolderPath.Text) || !Directory.Exists(txtFolderPath.Text))
            {
                MessageBox.Show("Please select a valid folder first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var extensions = GetSelectedExtensions();
            if (extensions.Count == 0)
            {
                MessageBox.Show("Please select at least one file type.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                btnExport.Enabled = false;
                progressBar.Style = ProgressBarStyle.Marquee;
                progressBar.Value = 0;
                lblStatus.Text = "Collecting candidate files...";
                Application.DoEvents();

                string rootPath = txtFolderPath.Text;
                string exportMode = cmbExportMode?.SelectedItem?.ToString() ?? "Smart Ordering";

                var candidateFiles = await CollectCandidateFiles(rootPath, extensions);
                if (candidateFiles.Count == 0)
                {
                    MessageBox.Show("No matching files found in the selected folder.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Ready - No matching files found";
                    return;
                }

                lblStatus.Text = $"Analyzing {candidateFiles.Count} files...";
                var scannedFiles = await AnalyzeFiles(candidateFiles, rootPath);
                if (scannedFiles.Count == 0)
                {
                    MessageBox.Show("No readable files were found after filtering.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Ready - No readable files found";
                    return;
                }

                var projectInfo = BuildProjectInfo(scannedFiles, rootPath);
                string outputPath = GetSaveFilePath();
                if (string.IsNullOrEmpty(outputPath))
                {
                    lblStatus.Text = "Export cancelled";
                    return;
                }

                lblStatus.Text = "Preparing AI-ready export...";
                var orderedFiles = OrderFiles(scannedFiles, projectInfo, exportMode);
                string exportContent = await BuildExportContent(orderedFiles, projectInfo);
                int estimatedTokens = EstimateTokens(exportContent.Length);

                if (estimatedTokens > 160000)
                {
                    var result = MessageBox.Show(
                        "TOKEN WARNING\n\n" +
                        $"Estimated tokens after filtering: ~{estimatedTokens:N0}\n" +
                        "This export is still likely to be too large for many AI context windows.\n\n" +
                        "Suggestions:\n" +
                        "• Narrow the selected file types\n" +
                        "• Export a smaller folder\n" +
                        "• Use API First or By Feature mode\n\n" +
                        "Continue anyway?",
                        "Token Budget Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        lblStatus.Text = "Export cancelled";
                        return;
                    }
                }

                lblStatus.Text = $"Writing export for {orderedFiles.Count} files...";
                await WriteExport(outputPath, exportContent);

                MessageBox.Show(
                    $"Successfully exported {orderedFiles.Count} files.\n\n" +
                    $"Location: {outputPath}\n" +
                    $"Estimated tokens: ~{estimatedTokens:N0}\n" +
                    $"Export mode: {exportMode}",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Ready - Export Complete!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during export: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error occurred";
            }
            finally
            {
                btnExport.Enabled = true;
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }

        private List<string> GetSelectedExtensions()
        {
            var extensions = new List<string>();

            if (chkJava.Checked) extensions.Add(".java");
            if (chkJs.Checked) extensions.Add(".js");
            if (chkJsx.Checked) extensions.Add(".jsx");
            if (chkCss.Checked) extensions.Add(".css");
            if (chkHtml.Checked) extensions.Add(".html");
            if (chkJson.Checked) extensions.Add(".json");
            if (chkTs.Checked) extensions.Add(".ts");
            if (chkTsx.Checked) extensions.Add(".tsx");
            if (chkCsharp.Checked) extensions.Add(".cs");
            if (chkPython.Checked) extensions.Add(".py");

            return extensions;
        }

        private async Task<List<string>> CollectCandidateFiles(string rootPath, List<string> extensions)
        {
            return await Task.Run(() =>
            {
                var allowedExtensions = new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);
                var collected = new List<string>();
                var pendingDirectories = new Stack<string>();
                pendingDirectories.Push(rootPath);

                while (pendingDirectories.Count > 0)
                {
                    string currentDirectory = pendingDirectories.Pop();

                    try
                    {
                        foreach (var directory in Directory.EnumerateDirectories(currentDirectory))
                        {
                            if (!IsExcludedDirectory(directory))
                            {
                                pendingDirectories.Push(directory);
                            }
                        }

                        foreach (var file in Directory.EnumerateFiles(currentDirectory))
                        {
                            string extension = Path.GetExtension(file);
                            if (!allowedExtensions.Contains(extension))
                            {
                                continue;
                            }

                            if (IsExcludedFile(file))
                            {
                                continue;
                            }

                            collected.Add(file);
                        }
                    }
                    catch
                    {
                        // Skip directories that cannot be enumerated.
                    }
                }

                return collected;
            });
        }

        private bool IsExcludedDirectory(string directoryPath)
        {
            string directoryName = Path.GetFileName(directoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (chkNodeModules.Checked && string.Equals(directoryName, "node_modules", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (DefaultExcludedDirectories.Contains(directoryName))
            {
                return true;
            }

            string normalizedPath = directoryPath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            return ExcludedPathFragments.Any(fragment =>
                normalizedPath.IndexOf(fragment.Replace('/', Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private bool IsExcludedFile(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            string lowerFileName = fileName.ToLowerInvariant();

            if (DefaultExcludedFileNames.Contains(fileName))
            {
                return true;
            }

            if (GeneratedFileSuffixes.Any(suffix => lowerFileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (lowerFileName.EndsWith(".min.js", StringComparison.OrdinalIgnoreCase) ||
                lowerFileName.EndsWith(".map", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return ExcludedPathFragments.Any(fragment =>
                filePath.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private async Task<List<ScannedFile>> AnalyzeFiles(List<string> files, string rootPath)
        {
            return await Task.Run(() =>
            {
                var scannedFiles = new ConcurrentBag<ScannedFile>();
                var options = new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount)
                };

                Parallel.ForEach(files, options, file =>
                {
                    try
                    {
                        string content = File.ReadAllText(file);
                        if (string.IsNullOrWhiteSpace(content))
                        {
                            return;
                        }

                        string relativePath = GetRelativePath(rootPath, file);
                        var lines = GetLines(content);
                        var imports = ExtractImports(content);
                        var symbols = ExtractSymbols(content, Path.GetExtension(file));
                        var role = DetermineFileRole(relativePath, Path.GetFileName(file), content);
                        var endpoints = ExtractApiRoutes(content, relativePath, Path.GetFileNameWithoutExtension(file));

                        scannedFiles.Add(new ScannedFile
                        {
                            FullPath = file,
                            RelativePath = relativePath,
                            Extension = Path.GetExtension(file).ToLowerInvariant(),
                            FileName = Path.GetFileName(file),
                            DirectoryPath = Path.GetDirectoryName(relativePath) ?? string.Empty,
                            Content = content,
                            LineCount = lines.Length,
                            CharacterCount = content.Length,
                            Role = role,
                            Imports = imports,
                            Symbols = symbols,
                            Endpoints = endpoints,
                            IsEntryPoint = IsEntryPoint(relativePath, Path.GetFileName(file), content)
                        });
                    }
                    catch
                    {
                        // Skip unreadable files.
                    }
                });

                return scannedFiles
                    .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            });
        }

        private ProjectInfo BuildProjectInfo(List<ScannedFile> files, string rootPath)
        {
            var info = new ProjectInfo
            {
                RootPath = rootPath,
                TotalFiles = files.Count,
                TotalLines = files.Sum(f => f.LineCount),
                FilesByType = files
                    .GroupBy(f => f.Extension)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase),
                DetectedTechnologies = files
                    .SelectMany(f => DetectTechnologies(f.Content, f.FileName))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(t => t)
                    .ToList(),
                ApiEndpoints = files
                    .SelectMany(f => f.Endpoints)
                    .OrderBy(e => e.Path)
                    .ThenBy(e => e.Method)
                    .ToList(),
                EntryPoints = files
                    .Where(f => f.IsEntryPoint)
                    .Select(f => f.RelativePath)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(p => p)
                    .ToList(),
                ProjectStructure = files
                    .GroupBy(f =>
                    {
                        var parts = f.RelativePath.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        return parts.Length > 1 ? parts[0] : "Root";
                    }, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase)
            };

            return info;
        }

        private IEnumerable<string> DetectTechnologies(string content, string fileName)
        {
            var detected = new List<string>();
            string lowerFileName = fileName.ToLowerInvariant();

            if (content.Contains("express()") || content.Contains("require('express')") || content.Contains("from 'express'"))
                detected.Add("Express.js");
            if (content.Contains("fastify()") || content.Contains("require('fastify')"))
                detected.Add("Fastify");
            if (content.Contains("@nestjs/") || content.Contains("@Module("))
                detected.Add("NestJS");
            if (content.Contains("org.springframework") || content.Contains("@SpringBootApplication"))
                detected.Add("Spring Boot");

            if (content.Contains("from 'react'") || content.Contains("import React"))
                detected.Add("React");
            if (content.Contains("from 'vue'") || content.Contains("new Vue("))
                detected.Add("Vue.js");
            if (content.Contains("from 'next") || lowerFileName == "next.config.js")
                detected.Add("Next.js");
            if (content.Contains("@angular/"))
                detected.Add("Angular");

            if (content.Contains("prisma") || lowerFileName.Contains("prisma"))
                detected.Add("Prisma ORM");
            if (content.Contains("sequelize"))
                detected.Add("Sequelize");
            if (content.Contains("typeorm") || content.Contains("@Entity("))
                detected.Add("TypeORM");
            if (content.Contains("mongoose") || content.Contains("Schema("))
                detected.Add("Mongoose (MongoDB)");
            if (content.Contains("pg") || content.Contains("postgres"))
                detected.Add("PostgreSQL");

            if (content.Contains("jsonwebtoken") || content.Contains("jwt.sign"))
                detected.Add("JWT Authentication");
            if (content.Contains("passport"))
                detected.Add("Passport.js");
            if (content.Contains("bcrypt"))
                detected.Add("bcrypt");

            if (content.Contains("redux") || content.Contains("createStore"))
                detected.Add("Redux");
            if (content.Contains("zustand"))
                detected.Add("Zustand");
            if (content.Contains("@tanstack/react-query"))
                detected.Add("React Query");

            if (content.Contains("describe(") || lowerFileName.Contains(".test.") || lowerFileName.Contains(".spec."))
                detected.Add("Unit Testing");

            return detected;
        }

        private List<ApiEndpoint> ExtractApiRoutes(string content, string relativePath, string fallbackController)
        {
            var endpoints = new List<ApiEndpoint>();

            var expressPatterns = new[]
            {
                @"router\.(get|post|put|patch|delete|all)\s*\(\s*['""]([^'""]+)['""]",
                @"app\.(get|post|put|patch|delete|all)\s*\(\s*['""]([^'""]+)['""]"
            };

            foreach (var pattern in expressPatterns)
            {
                foreach (Match match in Regex.Matches(content, pattern, RegexOptions.IgnoreCase))
                {
                    string method = match.Groups[1].Value.ToUpperInvariant();
                    string path = match.Groups[2].Value;
                    string line = GetContainingLine(content, match.Index);
                    string controller = ExtractControllerName(line, fallbackController);
                    string middleware = ExtractMiddlewareName(line);

                    endpoints.Add(new ApiEndpoint
                    {
                        Method = method,
                        Path = path,
                        File = relativePath,
                        Controller = controller,
                        Middleware = middleware
                    });
                }
            }

            foreach (Match match in Regex.Matches(content, @"@(GetMapping|PostMapping|PutMapping|DeleteMapping|PatchMapping|RequestMapping)\s*\(\s*['""]([^'""]+)['""]"))
            {
                string annotation = match.Groups[1].Value;
                string method = annotation.Replace("Mapping", string.Empty).ToUpperInvariant();
                if (method == "REQUEST")
                {
                    method = "ALL";
                }

                endpoints.Add(new ApiEndpoint
                {
                    Method = method,
                    Path = match.Groups[2].Value,
                    File = relativePath,
                    Controller = fallbackController
                });
            }

            return endpoints;
        }

        private string ExtractControllerName(string line, string fallbackController)
        {
            var controllerMatch = Regex.Match(line, @"([\w\.]+)\s*\)");
            return controllerMatch.Success ? controllerMatch.Groups[1].Value : fallbackController;
        }

        private string ExtractMiddlewareName(string line)
        {
            var middlewareMatch = Regex.Match(line, @"\(\s*['""][^'""]+['""],\s*([^,\)]+),");
            return middlewareMatch.Success ? middlewareMatch.Groups[1].Value.Trim() : string.Empty;
        }

        private string GetContainingLine(string content, int index)
        {
            int start = content.LastIndexOf('\n', Math.Max(0, index - 1));
            int end = content.IndexOf('\n', index);
            start = start < 0 ? 0 : start + 1;
            end = end < 0 ? content.Length : end;
            return content.Substring(start, end - start).Trim();
        }

        private bool IsEntryPoint(string relativePath, string fileName, string content)
        {
            string lowerFileName = fileName.ToLowerInvariant();

            if (lowerFileName == "server.js" || lowerFileName == "index.js" || lowerFileName == "app.js" ||
                lowerFileName == "main.ts" || lowerFileName == "main.js" ||
                lowerFileName == "app.tsx" || lowerFileName == "app.jsx" ||
                lowerFileName == "index.tsx" || lowerFileName == "index.jsx" ||
                lowerFileName == "program.cs" || lowerFileName == "startup.cs")
            {
                return true;
            }

            if (lowerFileName == "package.json")
            {
                return Regex.IsMatch(content, @"""main""\s*:\s*""([^""]+)""");
            }

            return relativePath.IndexOf("main.", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string DetermineFileRole(string relativePath, string fileName, string content)
        {
            string lowerPath = relativePath.Replace('\\', '/').ToLowerInvariant();
            string lowerFile = fileName.ToLowerInvariant();

            if (lowerFile.EndsWith(".test.js") || lowerFile.EndsWith(".spec.js") ||
                lowerFile.EndsWith(".test.ts") || lowerFile.EndsWith(".spec.ts") ||
                lowerFile.EndsWith(".test.tsx") || lowerFile.EndsWith(".spec.tsx"))
                return "Test";

            if (GeneratedFileSuffixes.Any(suffix => lowerFile.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)))
                return "Generated";

            if (lowerFile == "package.json" || lowerFile.EndsWith(".config.js") || lowerFile.EndsWith(".config.ts") ||
                lowerFile == "tsconfig.json" || lowerFile == "app.config" || lowerFile == "web.config")
                return "Config";

            if (IsEntryPoint(relativePath, fileName, content))
                return "Entry Point";

            if (lowerPath.Contains("/routes/") || Regex.IsMatch(content, @"\b(router|app)\.(get|post|put|patch|delete|all)\b"))
                return "Route";

            if (lowerPath.Contains("/controllers/") || lowerFile.Contains("controller"))
                return "Controller";

            if (lowerPath.Contains("/services/") || lowerFile.Contains("service"))
                return "Service";

            if (lowerPath.Contains("/models/") || lowerPath.Contains("/schemas/") || lowerPath.Contains("/entities/") ||
                lowerFile.Contains("model") || lowerFile.Contains("schema") || lowerFile.Contains("entity"))
                return "Model/Schema";

            if (lowerPath.Contains("/components/"))
                return "Component";

            if (lowerPath.Contains("/pages/") || lowerPath.Contains("/views/"))
                return "Page/View";

            if (lowerFile.EndsWith(".css") || lowerFile.EndsWith(".scss") || lowerFile.EndsWith(".sass"))
                return "Style";

            if (lowerFile.EndsWith(".json"))
                return "Data/Config";

            return "Source";
        }

        private List<string> ExtractImports(string content)
        {
            var imports = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Match match in Regex.Matches(content, @"^\s*import\s+.*?from\s+['""]([^'""]+)['""]", RegexOptions.Multiline))
            {
                imports.Add(match.Groups[1].Value);
            }

            foreach (Match match in Regex.Matches(content, @"require\s*\(\s*['""]([^'""]+)['""]\s*\)"))
            {
                imports.Add(match.Groups[1].Value);
            }

            foreach (Match match in Regex.Matches(content, @"^\s*using\s+([A-Za-z0-9_\.]+)\s*;", RegexOptions.Multiline))
            {
                imports.Add(match.Groups[1].Value);
            }

            return imports.Take(8).ToList();
        }

        private List<string> ExtractSymbols(string content, string extension)
        {
            var symbols = new List<string>();
            var patterns = new[]
            {
                @"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\binterface\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\benum\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\bfunction\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\b(?:public|private|protected|internal|static|async|\s)+\s*(?:sealed\s+|partial\s+)?(?:class|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\bconst\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*\(",
                @"\bexport\s+default\s+function\s+([A-Za-z_][A-Za-z0-9_]*)"
            };

            foreach (var pattern in patterns)
            {
                foreach (Match match in Regex.Matches(content, pattern))
                {
                    string symbol = match.Groups[1].Value;
                    if (!string.IsNullOrWhiteSpace(symbol) && !symbols.Contains(symbol))
                    {
                        symbols.Add(symbol);
                    }

                    if (symbols.Count >= 6)
                    {
                        return symbols;
                    }
                }
            }

            if ((extension == ".tsx" || extension == ".jsx") && symbols.Count == 0)
            {
                foreach (Match match in Regex.Matches(content, @"\b([A-Z][A-Za-z0-9_]*)\s*=\s*\("))
                {
                    string symbol = match.Groups[1].Value;
                    if (!symbols.Contains(symbol))
                    {
                        symbols.Add(symbol);
                    }
                }
            }

            return symbols.Take(6).ToList();
        }

        private async Task<string> BuildExportContent(List<ScannedFile> orderedFiles, ProjectInfo info)
        {
            return await Task.Run(() =>
            {
                var builder = new StringBuilder(capacity: Math.Max(4096, orderedFiles.Sum(f => f.CharacterCount) + 16384));

                WriteProjectHeader(builder, info, orderedFiles);

                foreach (var file in orderedFiles)
                {
                    WriteFileSection(builder, file, orderedFiles);
                }

                builder.AppendLine();
                builder.AppendLine("<!-- END OF EXPORT -->");
                return builder.ToString();
            });
        }

        private async Task WriteExport(string outputPath, string exportContent)
        {
            await Task.Run(() =>
            {
                File.WriteAllText(outputPath, exportContent, Encoding.UTF8);
            });
        }

        private void WriteProjectHeader(StringBuilder builder, ProjectInfo info, List<ScannedFile> orderedFiles)
        {
            builder.AppendLine("# Project Overview");
            builder.AppendLine();
            builder.AppendLine($"- Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- Source: `{info.RootPath}`");
            builder.AppendLine($"- Files exported: {info.TotalFiles}");
            builder.AppendLine($"- Total lines: {info.TotalLines:N0}");
            builder.AppendLine();

            builder.AppendLine("## How To Read This Export");
            builder.AppendLine();
            builder.AppendLine("- Start with the entry points, API surface, and file manifest.");
            builder.AppendLine("- Each file section includes role, major symbols, dependencies, and related files before raw code.");
            builder.AppendLine("- Files are ordered using the selected export mode to give an AI useful reading order.");
            builder.AppendLine();

            if (info.DetectedTechnologies.Any())
            {
                builder.AppendLine("## Detected Stack");
                builder.AppendLine();
                foreach (var tech in info.DetectedTechnologies)
                {
                    builder.AppendLine($"- {tech}");
                }
                builder.AppendLine();
            }

            if (info.EntryPoints.Any())
            {
                builder.AppendLine("## Entry Points");
                builder.AppendLine();
                foreach (var entry in info.EntryPoints)
                {
                    builder.AppendLine($"- `{entry}`");
                }
                builder.AppendLine();
            }

            if (info.ApiEndpoints.Any())
            {
                builder.AppendLine("## API Surface");
                builder.AppendLine();
                foreach (var group in info.ApiEndpoints
                    .GroupBy(e => e.Path.Split('/').ElementAtOrDefault(1) ?? "Other")
                    .OrderBy(g => g.Key))
                {
                    builder.AppendLine($"### {group.Key}");
                    foreach (var endpoint in group.OrderBy(e => e.Path).ThenBy(e => e.Method))
                    {
                        builder.Append($"- `{endpoint.Method}` `{endpoint.Path}`");
                        if (!string.IsNullOrWhiteSpace(endpoint.Controller))
                        {
                            builder.Append($" -> `{endpoint.Controller}`");
                        }

                        if (!string.IsNullOrWhiteSpace(endpoint.Middleware))
                        {
                            builder.Append($" | middleware: `{endpoint.Middleware}`");
                        }

                        builder.AppendLine($" | file: `{endpoint.File}`");
                    }
                    builder.AppendLine();
                }
            }

            if (info.ProjectStructure.Any())
            {
                builder.AppendLine("## Directory Summary");
                builder.AppendLine();
                foreach (var entry in info.ProjectStructure.OrderByDescending(kvp => kvp.Value))
                {
                    builder.AppendLine($"- `{entry.Key}/` : {entry.Value} files");
                }
                builder.AppendLine();
            }

            builder.AppendLine("## File Manifest");
            builder.AppendLine();
            builder.AppendLine("| File | Role | Lines | Symbols | Imports |");
            builder.AppendLine("| --- | --- | ---: | --- | --- |");
            foreach (var file in orderedFiles)
            {
                builder.AppendLine(
                    $"| `{file.RelativePath}` | {file.Role} | {file.LineCount} | {EscapeTable(JoinOrPlaceholder(file.Symbols, ", "))} | {EscapeTable(JoinOrPlaceholder(file.Imports, ", "))} |");
            }
            builder.AppendLine();
            builder.AppendLine("# Code");
            builder.AppendLine();
        }

        private void WriteFileSection(StringBuilder builder, ScannedFile file, List<ScannedFile> allFiles)
        {
            builder.AppendLine($"## {file.RelativePath}");
            builder.AppendLine();
            builder.AppendLine($"- Role: {file.Role}");
            builder.AppendLine($"- Lines: {file.LineCount}");
            builder.AppendLine($"- Why included: {BuildWhyItMatters(file)}");
            builder.AppendLine($"- Key symbols: {JoinOrPlaceholder(file.Symbols, ", ")}");
            builder.AppendLine($"- Top imports: {JoinOrPlaceholder(file.Imports, ", ")}");

            var relatedFiles = FindRelatedFiles(file, allFiles);
            builder.AppendLine($"- Related files: {JoinOrPlaceholder(relatedFiles, ", ")}");

            if (file.Endpoints.Any())
            {
                builder.AppendLine($"- Endpoints: {string.Join(", ", file.Endpoints.Select(e => $"{e.Method} {e.Path}"))}");
            }

            builder.AppendLine();
            builder.AppendLine("```" + GetLanguageTag(file.Extension));
            builder.AppendLine(file.Content.TrimEnd());
            builder.AppendLine("```");
            builder.AppendLine();
        }

        private string BuildWhyItMatters(ScannedFile file)
        {
            switch (file.Role)
            {
                case "Entry Point":
                    return "Likely starting point or application bootstrap.";
                case "Config":
                    return "Defines runtime, build, or dependency configuration.";
                case "Route":
                    return "Defines request routing or endpoint registration.";
                case "Controller":
                    return "Coordinates request handling and feature orchestration.";
                case "Service":
                    return "Holds reusable business logic or integration logic.";
                case "Model/Schema":
                    return "Defines persistent data shape or validation contracts.";
                case "Component":
                    return "Represents reusable UI behavior.";
                case "Page/View":
                    return "Represents a top-level screen or rendered page.";
                case "Style":
                    return "Defines presentation and styling behavior.";
                case "Data/Config":
                    return "Provides structured configuration or static data used by code.";
                case "Test":
                    return "Describes expected behavior or regression coverage.";
                default:
                    return "Relevant source code selected by the exporter.";
            }
        }

        private List<string> FindRelatedFiles(ScannedFile file, List<ScannedFile> allFiles)
        {
            var related = new List<string>();
            var comparison = StringComparison.OrdinalIgnoreCase;
            string baseName = Path.GetFileNameWithoutExtension(file.FileName);

            foreach (var import in file.Imports)
            {
                string normalizedImport = import.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                var match = allFiles.FirstOrDefault(candidate =>
                    candidate.RelativePath.EndsWith(normalizedImport, comparison) ||
                    candidate.RelativePath.EndsWith(normalizedImport + candidate.Extension, comparison) ||
                    Path.GetFileNameWithoutExtension(candidate.FileName).Equals(Path.GetFileNameWithoutExtension(normalizedImport), comparison));

                if (match != null && !related.Contains(match.RelativePath))
                {
                    related.Add(match.RelativePath);
                }
            }

            if (related.Count < 3)
            {
                foreach (var candidate in allFiles.Where(candidate =>
                    !candidate.RelativePath.Equals(file.RelativePath, comparison) &&
                    Path.GetFileNameWithoutExtension(candidate.FileName).IndexOf(baseName, comparison) >= 0))
                {
                    if (!related.Contains(candidate.RelativePath))
                    {
                        related.Add(candidate.RelativePath);
                    }

                    if (related.Count >= 3)
                    {
                        break;
                    }
                }
            }

            return related.Take(3).ToList();
        }

        private List<ScannedFile> OrderFiles(List<ScannedFile> files, ProjectInfo info, string exportMode)
        {
            switch (exportMode)
            {
                case "By Feature":
                    return files
                        .OrderBy(f => GetTopLevelFolder(f.RelativePath), StringComparer.OrdinalIgnoreCase)
                        .ThenBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "By Layer":
                    return files
                        .OrderBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "API First":
                    return files
                        .OrderBy(f => f.Endpoints.Any() ? 0 : 1)
                        .ThenBy(f => f.Role == "Controller" ? 0 : 1)
                        .ThenBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "Flat (Original)":
                    return files
                        .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "Smart Ordering":
                default:
                    return files
                        .OrderBy(f => GetSmartPriority(f))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();
            }
        }

        private int GetSmartPriority(ScannedFile file)
        {
            if (file.Role == "Config") return 0;
            if (file.Role == "Entry Point") return 1;
            if (file.Role == "Model/Schema") return 2;
            if (file.Role == "Route") return 3;
            if (file.Role == "Controller") return 4;
            if (file.Role == "Service") return 5;
            if (file.Role == "Component" || file.Role == "Page/View") return 6;
            if (file.Role == "Source") return 7;
            if (file.Role == "Data/Config") return 8;
            if (file.Role == "Style") return 9;
            if (file.Role == "Test") return 10;
            return 11;
        }

        private int GetRolePriority(string role)
        {
            switch (role)
            {
                case "Route": return 0;
                case "Controller": return 1;
                case "Service": return 2;
                case "Model/Schema": return 3;
                case "Component": return 4;
                case "Page/View": return 5;
                case "Config": return 6;
                case "Entry Point": return 7;
                case "Source": return 8;
                case "Data/Config": return 9;
                case "Style": return 10;
                case "Test": return 11;
                default: return 12;
            }
        }

        private string GetTopLevelFolder(string relativePath)
        {
            var parts = relativePath.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 ? parts[0] : "Root";
        }

        private string GetSaveFilePath()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Markdown Files|*.md|Text Files|*.txt|All Files|*.*";
                saveDialog.DefaultExt = "md";
                saveDialog.Title = "Save exported code files";
                saveDialog.OverwritePrompt = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    return saveDialog.FileName;
                }
            }

            return null;
        }

        private int EstimateTokens(int characterCount)
        {
            return Math.Max(1, characterCount / 4);
        }

        private string GetRelativePath(string rootPath, string fullPath)
        {
            if (!rootPath.EndsWith(Path.DirectorySeparatorChar.ToString()) &&
                !rootPath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
            {
                rootPath += Path.DirectorySeparatorChar;
            }

            Uri rootUri = new Uri(rootPath);
            Uri fileUri = new Uri(fullPath);
            return Uri.UnescapeDataString(rootUri.MakeRelativeUri(fileUri).ToString()).Replace('/', Path.DirectorySeparatorChar);
        }

        private string[] GetLines(string content)
        {
            return content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        }

        private string JoinOrPlaceholder(IEnumerable<string> values, string separator)
        {
            var materialized = values.Where(v => !string.IsNullOrWhiteSpace(v)).Take(6).ToList();
            return materialized.Count == 0 ? "(none)" : string.Join(separator, materialized);
        }

        private string EscapeTable(string value)
        {
            return value.Replace("|", "\\|");
        }

        private string GetLanguageTag(string extension)
        {
            switch (extension)
            {
                case ".js": return "javascript";
                case ".jsx": return "jsx";
                case ".ts": return "typescript";
                case ".tsx": return "tsx";
                case ".cs": return "csharp";
                case ".java": return "java";
                case ".py": return "python";
                case ".css": return "css";
                case ".html": return "html";
                case ".json": return "json";
                default: return string.Empty;
            }
        }

        private void cmbExportMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateExportModeDescription();
        }

        private void UpdateExportModeDescription()
        {
            if (lblExportModeDesc == null || cmbExportMode == null)
            {
                return;
            }

            switch (cmbExportMode.SelectedItem?.ToString())
            {
                case "Smart Ordering":
                    lblExportModeDesc.Text =
                        "Builds an AI-friendly reading order with config, entry points, architecture files, and implementation grouped first.\n" +
                        "Best for: Whole-project AI analysis with richer context and less noise.";
                    break;

                case "By Feature":
                    lblExportModeDesc.Text =
                        "Groups files by top-level feature folders while still adding manifest and per-file context.\n" +
                        "Best for: Feature-specific AI debugging and focused review.";
                    break;

                case "By Layer":
                    lblExportModeDesc.Text =
                        "Groups files by architecture layer such as routes, controllers, services, and models.\n" +
                        "Best for: Understanding data flow and backend structure.";
                    break;

                case "API First":
                    lblExportModeDesc.Text =
                        "Prioritizes files that define endpoints, then moves into controllers and related logic.\n" +
                        "Best for: API review, docs, and backend handoff to AI tools.";
                    break;

                case "Flat (Original)":
                    lblExportModeDesc.Text =
                        "Exports files alphabetically with the new manifest and context sections but without smart reordering.\n" +
                        "Best for: Minimal ordering assumptions.";
                    break;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void chkJava_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_2(object sender, EventArgs e) { }
        private void chkNodeModules_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_3(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_4(object sender, EventArgs e) { }
    }

    public class ProjectInfo
    {
        public string RootPath { get; set; }
        public int TotalFiles { get; set; }
        public int TotalLines { get; set; }
        public Dictionary<string, int> FilesByType { get; set; }
        public List<string> DetectedTechnologies { get; set; }
        public List<ApiEndpoint> ApiEndpoints { get; set; }
        public List<string> EntryPoints { get; set; }
        public Dictionary<string, int> ProjectStructure { get; set; }
    }

    public class ApiEndpoint
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string File { get; set; }
        public string Controller { get; set; }
        public string Middleware { get; set; }
    }

    public class ScannedFile
    {
        public string FullPath { get; set; }
        public string RelativePath { get; set; }
        public string Extension { get; set; }
        public string FileName { get; set; }
        public string DirectoryPath { get; set; }
        public string Content { get; set; }
        public int LineCount { get; set; }
        public int CharacterCount { get; set; }
        public string Role { get; set; }
        public List<string> Imports { get; set; }
        public List<string> Symbols { get; set; }
        public List<ApiEndpoint> Endpoints { get; set; }
        public bool IsEntryPoint { get; set; }
    }
}
