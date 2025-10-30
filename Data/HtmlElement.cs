using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HtmlSerializerProject.Services;

namespace HtmlSerializerProject.Data
{
    internal class HtmlElement
    {
        public string TagName { get; set; }
        public Dictionary<string, string> Attributes { get; set; } = new();
        public List<HtmlElement> Children { get; set; } = new();
        public HtmlElement Parent { get; set; }
        public string InnerText { get; set; } = string.Empty;

        public HtmlElement(string tagName)
        {
            TagName = tagName;
        }

        public IEnumerable<HtmlElement> Descendants()
        {
            foreach (var child in Children)
            {
                yield return child;
                foreach (var desc in child.Descendants())
                    yield return desc;
            }
        }

        public string ToHtml()
        {
            var sb = new StringBuilder();
            sb.Append($"<{TagName}");

            foreach (var attr in Attributes)
                sb.Append($" {attr.Key}=\"{attr.Value}\"");

            if (HtmlHelper.Instance.IsSelfClosing(TagName))
            {
                sb.Append(" />");
                return sb.ToString();
            }

            sb.Append(">");

            if (!string.IsNullOrEmpty(InnerText))
                sb.Append(InnerText);

            foreach (var child in Children)
                sb.Append(child.ToHtml());

            sb.Append($"</{TagName}>");
            return sb.ToString();
        }
    }
}
