using System;
using System.Collections.Generic;

namespace HtmlSerializerProject.Data
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector ParseSelector(string query)
        {
            string[] parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = new();
            Selector current = root;

            foreach (var part in parts)
            {
                string temp = part;
                Selector sel = new();

                int hashIndex = temp.IndexOf('#');
                if (hashIndex >= 0)
                {
                    sel.Id = temp.Substring(hashIndex + 1).Split('.')[0];
                    temp = temp.Substring(0, hashIndex) + (hashIndex + 1 < temp.Length ?
                        temp.Substring(hashIndex + 1 + sel.Id.Length) : "");
                }

                string[] classParts = temp.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (classParts.Length > 0)
                {
                    if (!string.IsNullOrEmpty(classParts[0]))
                        sel.TagName = classParts[0];
                    if (classParts.Length > 1)
                        sel.Classes.AddRange(classParts[1..]);
                }

                current.Child = sel;
                sel.Parent = current;
                current = sel;
            }

            return root.Child;
        }

        public override string ToString()
        {
            string classes = Classes.Count > 0 ? "." + string.Join(".", Classes) : "";
            string idPart = string.IsNullOrEmpty(Id) ? "" : $"#{Id}";
            return $"{TagName}{idPart}{classes}";
        }
    }
}
