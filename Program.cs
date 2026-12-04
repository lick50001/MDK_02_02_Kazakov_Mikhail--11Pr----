using APIGigaChatImage.Classes;
using APIGigaChatImage.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace APIGigaChatImage
{
    internal class Program
    {
        private static readonly string ClientId = "01a23770-7a6a-7b60-9c20-c7dfb9e9b841";
        private static readonly string AuthorizationKey = "MDFhMjM3NzAtN2E2YS03YjYwLTljMjAtYzdkZmI5ZTliODQxOjk5NWY0NzBlLWVhNDItNDNjMC04ZmVhLTU4NWQ5NDZjYjNiNA==";

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            while (true)
            {
                Console.Write("\nЗапрос на генерацию изображения (или exit для выхода): ");
                string prompt = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(prompt))
                    continue;

                if (prompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                Console.WriteLine("Получение токена...");
                string token = await GetToken(ClientId, AuthorizationKey);
                if (string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("Не удалось получить токен.");
                    continue;
                }

                Console.WriteLine("Рисуем, подождите...");
                string fileId = await GenerateImage(token, prompt);
                if (string.IsNullOrEmpty(fileId))
                {
                    Console.WriteLine("Не удалось сгенерировать изображение.");
                    continue;
                }

                Console.WriteLine("Скачиваем изображение...");
                string filePath = await DownloadImage(token, fileId);
                if (!string.IsNullOrEmpty(filePath))
                {
                    WallpaperSetter.SetWallpaper(filePath);
                    Console.WriteLine($"Готово! Картинка сохранена и установлена на рабочий стол: {filePath}");
                }
                else
                {
                    Console.WriteLine("Не удалось скачать изображение.");
                }
            }
        }

        public static async Task<string> GetToken(string rqUID, string bearer)
        {
            string url = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";

            using (var handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (var client = new HttpClient(handler))
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("RqUID", rqUID);
                    request.Headers.Add("Authorization", $"Basic {bearer}");

                    request.Content = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")
                    });

                    try
                    {
                        HttpResponseMessage response = await client.SendAsync(request);
                        if (response.IsSuccessStatusCode)
                        {
                            string content = await response.Content.ReadAsStringAsync();
                            ResponseToken token = JsonConvert.DeserializeObject<ResponseToken>(content);
                            return token?.access_token;
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка авторизации ({response.StatusCode}): {await response.Content.ReadAsStringAsync()}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка сети при получении токена: {ex.Message}");
                    }
                }
            }

            return null;
        }

        public static async Task<string> GenerateImage(string token, string prompt)
        {
            string url = "https://gigachat.devices.sberbank.ru/api/v1/chat/completions";

            using (var handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromMinutes(3);

                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", $"Bearer {token}");

                    var data = new
                    {
                        model = "GigaChat",
                        messages = new[]
                        {
                            new { role = "system", content = "Ты — художник. Твоя задача — генерировать изображения по запросу пользователя." },
                            new { role = "user", content = $"Нарисуй: {prompt}" }
                        },
                        function_call = "auto"
                    };

                    string jsonContent = JsonConvert.SerializeObject(data);
                    request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    try
                    {
                        HttpResponseMessage response = await client.SendAsync(request);
                        string responseContent = await response.Content.ReadAsStringAsync();

                        if (response.IsSuccessStatusCode)
                        {
                            Match match = Regex.Match(responseContent, @"<img\s+src=\\?""([^\\""]+)");
                            if (match.Success)
                            {
                                return match.Groups[1].Value;
                            }
                            else
                            {
                                Console.WriteLine($"GigaChat не вернул картинку. Ответ сервера:\n{responseContent}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка API ({response.StatusCode}): {responseContent}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка сети: {ex.Message}");
                    }
                }
            }

            return null;
        }

        public static async Task<string> DownloadImage(string token, string fileId)
        {
            string url = $"https://gigachat.devices.sberbank.ru/api/v1/files/{fileId}/content";

            using (var handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (var client = new HttpClient(handler))
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("Accept", "application/jpg");
                    request.Headers.Add("Authorization", $"Bearer {token}");

                    try
                    {
                        HttpResponseMessage response = await client.SendAsync(request);
                        if (response.IsSuccessStatusCode)
                        {
                            byte[] imgBytes = await response.Content.ReadAsByteArrayAsync();
                            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                            string fullPath = Path.Combine(desktopPath, $"{fileId}.jpg");

                            await File.WriteAllBytesAsync(fullPath, imgBytes);
                            return fullPath;
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка скачивания ({response.StatusCode}): {await response.Content.ReadAsStringAsync()}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка сети при скачивании: {ex.Message}");
                    }
                }
            }

            return null;
        }
    }
}