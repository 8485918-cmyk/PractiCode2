using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using HtmlSerializerProject.Data;

namespace HtmlSerializerProject.Services
{
    internal class HtmlSerializer
    {
        private static readonly Regex tagRegex =
            new(@"<(?<name>[a-zA-Z0-9]+)(?<attrs>[^>]*)>|</(?<endName>[a-zA-Z0-9]+)>|(?<text>[^<]+)",
                RegexOptions.Compiled);

        public HtmlElement Parse(string html)
        {
            Stack<HtmlElement> stack = new();
            HtmlElement root = new HtmlElement("document");
            stack.Push(root);

            foreach (Match match in tagRegex.Matches(html))
            {
                if (match.Groups["name"].Success)
                {
                    var element = new HtmlElement(match.Groups["name"].Value);

                    string attrs = match.Groups["attrs"].Value;
                    var attrRegex = new Regex(@"([a-zA-Z0-9\-]+)\s*=\s*""([^""]*)""");
                    foreach (Match a in attrRegex.Matches(attrs))
                        element.Attributes[a.Groups[1].Value] = a.Groups[2].Value;

                    element.Parent = stack.Peek();
                    stack.Peek().Children.Add(element);

                    if (!HtmlHelper.Instance.IsSelfClosing(element.TagName))
                        stack.Push(element);
                }
                else if (match.Groups["endName"].Success)
                    if (stack.Count > 1)
                        stack.Pop();
                    else if (match.Groups["text"].Success)
                    {
                        string text = match.Groups["text"].Value.Trim();
                        if (text.Length > 0)
                            stack.Peek().InnerText += text;
                    }
            }

            return root;
        }

        public string Serialize(HtmlElement element)
        {
            StringBuilder sb = new();
            SerializeElement(element, sb);
            return sb.ToString();
        }

        private void SerializeElement(HtmlElement element, StringBuilder sb)
        {
            if (element.TagName == "document")
            {
                foreach (var child in element.Children)
                    SerializeElement(child, sb);
                return;
            }

            sb.Append($"<{element.TagName}");
            foreach (var attr in element.Attributes)
                sb.Append($" {attr.Key}=\"{attr.Value}\"");

            if (HtmlHelper.Instance.IsSelfClosing(element.TagName))
            {
                sb.Append(" />");
                return;
            }

            sb.Append(">");

            if (!string.IsNullOrEmpty(element.InnerText))
                sb.Append(element.InnerText);

            foreach (var child in element.Children)
                SerializeElement(child, sb);

            sb.Append($"</{element.TagName}>");
        }
    }
}
