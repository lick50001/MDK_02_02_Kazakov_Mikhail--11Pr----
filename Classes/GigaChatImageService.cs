using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;
using APIGigaChatImage.Models;
using APIGigaChatImage.Models.Response;

namespace APIGigaChatImage.Classes
{
    public class GigaChatImageService
    {
        public static async Task<string?> GetToken(string rqUID, string bearer)
        {
            string? ReturnToken = null;
            string Url = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("RqUID", rqUID);
                    Request.Headers.Add("Authorization", $"Basic {bearer}");

                    var Data = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")
                    };

                    Request.Content = new FormUrlEncodedContent(Data);

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();
                        ResponseToken? Token = JsonConvert.DeserializeObject<ResponseToken>(ResponseContent);
                        ReturnToken = Token?.access_token;
                    }
                }
            }

            return ReturnToken;
        }

        public static async Task<string?> GenerateImage(string token, string prompt)
        {
            string Url = "https://gigachat.devices.sberbank.ru/api/v1/chat/completions";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                    Request.Headers.Add("Accept", "application/json");
                    Request.Headers.Add("Authorization", $"Bearer {token}");

                    Request DataRequest = new Request()
                    {
                        model = "GigaChat",
                        function_call = "auto",
                        messages = new List<Request.Message>()
                        {
                            new Request.Message()
                            {
                                role = "system",
                                content = "Ты — художник. Генерируй изображения по описанию пользователя."
                            },
                            new Request.Message()
                            {
                                role = "user",
                                content = prompt
                            }
                        }
                    };

                    string JsonContent = JsonConvert.SerializeObject(DataRequest);
                    Request.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        string ResponseContent = await Response.Content.ReadAsStringAsync();
                        ResponseMessage? result = JsonConvert.DeserializeObject<ResponseMessage>(ResponseContent);
                        string content = result?.choices != null && result.choices.Count > 0
                            ? result.choices[0].message.content
                            : string.Empty;

                        var match = Regex.Match(content, @"<img\s+src=""([^""]+)""");
                        if (match.Success)
                        {
                            return match.Groups[1].Value;
                        }
                    }
                }
            }

            return null;
        }

        public static async Task<string?> DownloadImage(string token, string fileId, string outputPath)
        {
            string Url = $"https://gigachat.devices.sberbank.ru/api/v1/files/{fileId}/content";

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, Url);

                    Request.Headers.Add("Accept", "application/jpg");
                    Request.Headers.Add("Authorization", $"Bearer {token}");

                    HttpResponseMessage Response = await Client.SendAsync(Request);

                    if (Response.IsSuccessStatusCode)
                    {
                        byte[] imageBytes = await Response.Content.ReadAsByteArrayAsync();
                        await File.WriteAllBytesAsync(outputPath, imageBytes);
                        return Path.GetFullPath(outputPath);
                    }
                }
            }

            return null;
        }
    }
}
