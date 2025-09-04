using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Domain.Helpers
{
    public sealed class HttpServiceHelper
    {
        private static readonly Lazy<HttpServiceHelper> _instance = new(() => new HttpServiceHelper());

        private readonly HttpClient _httpClient;

        public static HttpServiceHelper Instance => _instance.Value;

        private HttpServiceHelper()
        {
            _httpClient = new HttpClient();
        }

        public async Task<(bool isSuccess, string? Result, string? Error)> GetAsync(string url)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();

                return (true, result, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool isSuccess, string? Result, string? Error)> PostAsync(string url, string jsonBody)
        {
            try
            {
                using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                using var response = await _httpClient.PostAsync(url, content);

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();

                return (true, result, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }
    }
}
