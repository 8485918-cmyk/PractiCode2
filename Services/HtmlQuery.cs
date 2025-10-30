using System.Collections.Generic;
using System.Linq;
using HtmlSerializerProject.Data;

namespace HtmlSerializerProject.Services
{
    internal static class HtmlQuery
    {
        public static List<HtmlElement> Query(this HtmlElement element, Selector selector)
        {
            HashSet<HtmlElement> resultSet = new();
            QueryRecursive(element, selector, resultSet);
            return resultSet.ToList();
        }

        private static void QueryRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> resultSet)
        {
            foreach (var child in element.Children)
            {
                if (Matches(child, selector))
                {
                    if (selector.Child == null)
                        resultSet.Add(child);
                    else
                        QueryRecursive(child, selector.Child, resultSet);
                }

                QueryRecursive(child, selector, resultSet);
            }
        }

        private static bool Matches(HtmlElement element, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) && element.TagName != selector.TagName)
                return false;

            if (!string.IsNullOrEmpty(selector.Id))
                if (!element.Attributes.TryGetValue("id", out var id) || id != selector.Id)
                    return false;

            foreach (var cls in selector.Classes)
                if (!element.Attributes.TryGetValue("class", out var classAttr) || !classAttr.Split(' ').Contains(cls))
                    return false;

            return true;
        }
    }
}
