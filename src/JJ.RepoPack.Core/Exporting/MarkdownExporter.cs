using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Exporting;

public class MarkdownExporter
{
    private readonly ExportOptions _options;

    public MarkdownExporter(ExportOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<string> GenerateExportAsync(ProjectInfo info)
    {
        return Task.FromResult(TemplateEngine.RenderTemplate(info, _options));
    }

    public async Task ExportToFileAsync(ProjectInfo info)
    {
        var markdown = await GenerateExportAsync(info);
        var outPath = Path.GetFullPath(_options.OutputPath);
        var dir = Path.GetDirectoryName(outPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        await File.WriteAllTextAsync(outPath, markdown, Encoding.UTF8);
    }
}
