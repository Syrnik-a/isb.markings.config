using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;
using iSBMarkingConfig.Utils;

namespace iSBMarkingConfig.Services
{
    public static class MarkingsService 
    {
        private static readonly string M_COMMAND_GET_STATUS = "api/v1/status";
        private static readonly string M_COMMAND_LOCAL_INIT = "api/v1/init";

        public static bool GetStatus(string url, string login, string password, out string msg)
        {
            msg = "";

            using (HttpClient client = new HttpClient())
            {
                Uri _url = new Uri(new Uri(url), M_COMMAND_GET_STATUS);

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(login + ":" + password)));
                client.DefaultRequestHeaders.Add("User-Agent", "curl/8.4.0");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromMilliseconds(5000);

                HttpResponseMessage response = null;

                try
                {
                    response = AsyncHelper.RunSync(async () => await client.GetAsync(_url));
                    response.EnsureSuccessStatusCode();
                    string responseBody = AsyncHelper.RunSync(async () => await response.Content.ReadAsStringAsync());

                    dynamic json = JsonConvert.DeserializeObject(responseBody);

                    string status = json.status;

                    if (status == "ready") return true;

                    if (status == "not_configured")
                    {
                        msg = "Требуется настройка ЛМ";
                        return false;
                    }

                    if (status == "initialization")
                    {
                        msg = "Выполняется инициализация ЛМ";
                        return false;
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    msg = ex.Message;
                    return false;
                }

            }

        }

        public static bool Init(string url, string login, string password, string token, out string msg)
        {
            msg = string.Empty;

            using (HttpClient client = new HttpClient())
            {
                Uri _url = new Uri(new Uri(url), M_COMMAND_LOCAL_INIT);

                var data = new JObject
                {
                    { "token", token }
                };

                string request = data.ToString();

                var content = new StringContent(request, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(login + ":" + password)));
                client.DefaultRequestHeaders.Add("User-Agent", "curl/8.4.0");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromMilliseconds(5000);

                HttpResponseMessage response = null;

                try
                {
                    response = AsyncHelper.RunSync(async () => await client.PostAsync(_url, content));

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        if (response.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            msg = "Ошибка авторизации";
                            return false;
                        }

                        msg = response.ReasonPhrase;

                        return false;
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    msg = ex.Message;

                    return false;
                }
            }
        }

    }
}
