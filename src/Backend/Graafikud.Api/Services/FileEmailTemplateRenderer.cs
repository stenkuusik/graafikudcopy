using System.Net;
using Graafikud.Api.Interfaces;

namespace Graafikud.Api.Services
{
    public class FileEmailTemplateRenderer : IEmailTemplateRenderer
    {
        private readonly IWebHostEnvironment _environment;

        public FileEmailTemplateRenderer(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public string Render(string templateName, IReadOnlyDictionary<string, string> placeholders)
        {
            var fileName = templateName.EndsWith(".html", StringComparison.OrdinalIgnoreCase)
                ? templateName
                : $"{templateName}.html";

            var fullPath = Path.Combine(_environment.ContentRootPath, "EmailTemplates", fileName);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Email template not found: {fullPath}");
            }

            var html = File.ReadAllText(fullPath);
            foreach (var placeholder in placeholders)
            {
                var encodedValue = WebUtility.HtmlEncode(placeholder.Value ?? string.Empty);
                html = html.Replace($"{{{{{placeholder.Key}}}}}", encodedValue, StringComparison.Ordinal);
            }

            return html;
        }
    }
}
