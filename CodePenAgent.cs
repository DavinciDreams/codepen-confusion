using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CodePenAgentFramework
{
    // Models for each tool's input
    public class CreatePenInput
    {
        public string Html { get; set; }
        public string Css { get; set; }
        public string Js { get; set; }
        public string Editors { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class EmbedPenInput
    {
        public string PenId { get; set; }
        public string Username { get; set; }
        public int? Height { get; set; }
        public string DefaultTab { get; set; }
        public bool? Editable { get; set; }
        public bool? Preview { get; set; }
        public bool? ClickToLoad { get; set; }
        public string ThemeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class OEmbedPenInput
    {
        public string PenUrl { get; set; }
        public string Format { get; set; } = "json";
        public bool? Fetch { get; set; }
        public string Callback { get; set; }
    }

    public class UrlExtensionsInput
    {
        public string PenUrl { get; set; }
        public string ExtensionType { get; set; }
        public string CodeType { get; set; }
        public string ScreenshotSize { get; set; }
        public string Layout { get; set; }
        public string Editors { get; set; }
    }

    // Main agent/skill class
    public class CodePenAgent
    {
        public CodePenAgent()
        {
            // CodePen Prefill API: https://blog.codepen.io/documentation/api/prefill/
            var url = "https://codepen.io/pen/define";
            var payload = new
            {
                title = string.Empty,
                description = string.Empty,
                editors = string.Empty,
                html = string.Empty,
                css = string.Empty,
                js = string.Empty
            };
            var json = JsonSerializer.Serialize(payload);
            using var client = new HttpClient();
            var content = new StringContent($"{{\"data\":{json}}}", Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"CodePen Prefill failed: {response.StatusCode}");
            // CodePen returns a redirect to the new pen
            var location = response.Headers.Location?.ToString();
            return location ?? "";
        }

        // Generate embed code for a pen
        public string EmbedPen(EmbedPenInput input)
        {
            // See: https://blog.codepen.io/documentation/embedded-pens/
            var user = input.Username ?? "";
            var penId = input.PenId ?? "";
            var height = input.Height ?? 300;
            var defaultTab = input.DefaultTab ?? "result";
            var editable = input.Editable == true ? "true" : "false";
            var preview = input.Preview == true ? "true" : "false";
            var clickToLoad = input.ClickToLoad == true ? "true" : "false";
            var themeId = string.IsNullOrEmpty(input.ThemeId) ? "" : $" data-theme-id=\"{input.ThemeId}\"";
            var title = string.IsNullOrEmpty(input.Title) ? "" : $" data-title=\"{input.Title}\"";
            var desc = string.IsNullOrEmpty(input.Description) ? "" : $" data-description=\"{input.Description}\"";
            return $"<p class=\"codepen\" data-height=\"{height}\" data-theme-id=\"{themeId}\" data-default-tab=\"{defaultTab}\" data-editable=\"{editable}\" data-preview=\"{preview}\" data-click-to-load=\"{clickToLoad}\" data-slug-hash=\"{penId}\" data-user=\"{user}\"{title}{desc}></p>\n<script async src=\"https://cpwebassets.codepen.io/assets/embed/ei.js\"></script>";
        }

        // Get OEmbed data or URL
        public async Task<string> OEmbedPenAsync(OEmbedPenInput input)
        {
            // See: https://blog.codepen.io/documentation/api/oembed/
            var url = $"https://codepen.io/api/oembed?url={Uri.EscapeDataString(input.PenUrl)}&format={input.Format ?? "json"}";
            if (!string.IsNullOrEmpty(input.Callback))
                url += $"&callback={input.Callback}";
            if (input.Fetch == true)
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException($"CodePen oEmbed failed: {response.StatusCode}");
                return await response.Content.ReadAsStringAsync();
            }
            return url;
        }

        // Access code, screenshot, or editor layout
        public async Task<string> UrlExtensionsAsync(UrlExtensionsInput input)
        {
            // See: https://blog.codepen.io/documentation/api/url-extensions/
            // extensionType: code, screenshot, editor
            if (input.ExtensionType == "code")
            {
                // e.g. https://codepen.io/user/pen/slug/hash.html
                var ext = input.CodeType ?? "html";
                return $"{input.PenUrl}.{ext}";
            }
            if (input.ExtensionType == "screenshot")
            {
                // e.g. https://codepen.io/user/pen/slug/image/large.png
                var size = input.ScreenshotSize ?? "large";
                return $"{input.PenUrl}/image/{size}.png";
            }
            if (input.ExtensionType == "editor")
            {
                // e.g. https://codepen.io/user/pen/slug/editor/left?editors=1100
                var layout = input.Layout ?? "left";
                var editors = input.Editors ?? "1100";
                return $"{input.PenUrl}/editor/{layout}?editors={editors}";
            }
            return input.PenUrl;
        }

        // Create a pen
        public async Task<string> CreatePenAsync(CreatePenInput input)
        {
            // See: https://blog.codepen.io/documentation/api/prefill/
            var url = "https://codepen.io/pen/define";
            var payload = new
            {
                title = input.Title ?? string.Empty,
                description = input.Description ?? string.Empty,
                editors = input.Editors ?? string.Empty,
                html = input.Html ?? string.Empty,
                css = input.Css ?? string.Empty,
                js = input.Js ?? string.Empty
            };
            var json = JsonSerializer.Serialize(payload);
            using var client = new HttpClient();
            var content = new StringContent($"{{\"data\":{json}}}", Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"CodePen Prefill failed: {response.StatusCode}");
            // CodePen returns a redirect to the new pen
            var location = response.Headers.Location?.ToString();
            return location ?? "";
        }
    }
}
