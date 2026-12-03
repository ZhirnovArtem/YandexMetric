using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace MetrikaApiDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string oauthToken = "ТУТ ТОКЕН ВАШЕГО СЧЁТЧИКА";
            string counterId = "ТУТ ID ВАШЕГО СЧЁТЧИКА";
            string dateFrom = "2026-12-01";
            string dateTo = "2026-12-31";
            string url =
                $"https://api-metrika.yandex.net/stat/v1/data" +
                $"?ids={counterId}" +
                $"&metrics=ym:s:visits,ym:s:users,ym:s:pageviews" +
                $"&date1={dateFrom}" +
                $"&date2={dateTo}" +
                $"&lang=ru";
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("OAuth", oauthToken);
            client.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                Console.WriteLine("Запрос к API Метрики...");
                Console.WriteLine($"URL: {url}");
                Console.WriteLine(new string('-', 60));
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(json);
                Console.WriteLine("Итоговые значения за период:");
                JsonElement totals = doc.RootElement.GetProperty("totals");
                Console.WriteLine($"  Визиты:    {totals[0]}");
                Console.WriteLine($"  Посетители: {totals[1]}");
                Console.WriteLine($"  Просмотры: {totals[2]}");
                Console.WriteLine(new string('-', 60));
                Console.WriteLine("Полный ответ API:");
                Console.WriteLine(JsonSerializer.Serialize(
                    JsonDocument.Parse(json).RootElement,
                    new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP ошибка: {ex.Message}");
                Console.WriteLine("Проверьте токен (401) и доступ к счётчику (403).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}