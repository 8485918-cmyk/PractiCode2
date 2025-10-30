using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace HtmlSerializerProject.Services
{
    internal class HtmlLoader
    {
        private static readonly HttpClient client = new();

        public async Task<string> LoadAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty.", nameof(url));

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
