using System;
using System.IO;
using System.Collections.Generic;
using HtmlSerializerProject.Services;
using HtmlSerializerProject.Data;

class Program
{
    static void Main()
    {
        string html = File.ReadAllText("test.html");

        var serializer = new HtmlSerializer();
        HtmlElement root = serializer.Parse(html);

        var selector1 = Selector.ParseSelector("p.text");
        var selector2 = Selector.ParseSelector("div#main.wrapper");
        var selector3 = Selector.ParseSelector("div.nested span");
        var selector4 = Selector.ParseSelector("img");

        List<Selector> selectors = new() { selector1, selector2, selector3, selector4 };

        foreach (var sel in selectors)
        {
            var result = root.Query(sel);
            Console.WriteLine($"Results for selector: {sel}");
            foreach (var el in result)
                Console.WriteLine(el.ToHtml());
        }
    }
}
