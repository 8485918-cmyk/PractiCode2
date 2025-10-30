using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace HtmlSerializerProject.Services
{
    internal class HtmlHelper
    {
        private static readonly Lazy<HtmlHelper> lazy =
            new(() => new HtmlHelper());

        public static HtmlHelper Instance => lazy.Value;

        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }

        private HtmlHelper()
        {
            string baseDir = AppContext.BaseDirectory;

            string allTagsPath = Path.Combine(baseDir, "Data", "AllTags.json");
            string selfClosingPath = Path.Combine(baseDir, "Data", "SelfClosingTags.json");

            if (!File.Exists(allTagsPath) || !File.Exists(selfClosingPath))
                throw new FileNotFoundException("JSON files not found in Data directory.");

            string allTagsJson = File.ReadAllText(allTagsPath);
            AllTags = JsonSerializer.Deserialize<string[]>(allTagsJson);

            string selfClosingJson = File.ReadAllText(selfClosingPath);
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(selfClosingJson);
        }

        public bool IsValidTag(string tagName) => Array.Exists(AllTags, t => t.Equals(tagName, StringComparison.OrdinalIgnoreCase));
        public bool IsSelfClosing(string tagName) => Array.Exists(SelfClosingTags, t => t.Equals(tagName, StringComparison.OrdinalIgnoreCase));
    }
}
