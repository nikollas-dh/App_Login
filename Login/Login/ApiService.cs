using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Login
{
    public static class ApiService<T> where T : class
    {
        private static HttpClient client;

        public static HttpClient Client
        {
            get
            {
                client = new HttpClient();
                client.BaseAddress = new Uri("http://localhost:5285");
                return client;
            }
        }
        public static async Task<T> get(string url)
        {
            var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JsonSerializer.Deserialize<T>(content);
            return json;
        }

        public static async Task<List<T>> getlist(string url)
        {
            var response = await Client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JsonSerializer.Deserialize<List<T>>(content);
            return json;
        }
        public static async Task<T> post(string url, T obj)
        {
            var jsonP = JsonSerializer.Serialize(obj);
            var contentP = new StringContent(jsonP, Encoding.UTF8, "Application/json");

            var response = await Client.PostAsync(url, contentP);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            if (content == null || content == "")
            {
                return null;
            }
            var json = JsonSerializer.Deserialize<T>(content);
            return json;
        }
        
    }
}
