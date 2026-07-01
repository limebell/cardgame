using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using CardGame.Contracts;
using Newtonsoft.Json;
using UnityEngine;

namespace CardGame.Client.Network
{
    public sealed class ApiClient
    {
        private const string _versionHeader = "Client-Version";
        private readonly HttpClient _httpClient;

        public ApiClient(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };

            _httpClient.DefaultRequestHeaders.Add(_versionHeader, Application.version);
        }

        public async Task<T> GetJsonAsync<T>(string path)
        {
            using var response = await _httpClient.GetAsync(path);
            await EnsureSuccessOrThrowVersionMismatchAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return Deserialize<T>(json);
        }

        public async Task PostJsonAsync<TRequest>(string path, TRequest requestBody)
        {
            using var content = CreateJsonContent(requestBody);
            using var response = await _httpClient.PostAsync(path, content);
            await EnsureSuccessOrThrowVersionMismatchAsync(response);
        }

        public async Task<TResponse> PostJsonAsync<TRequest, TResponse>(
            string path,
            TRequest requestBody)
        {
            using var content = CreateJsonContent(requestBody);
            using var response = await _httpClient.PostAsync(path, content);
            await EnsureSuccessOrThrowVersionMismatchAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return Deserialize<TResponse>(json);
        }

        public void SetAccessToken(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
        }

        public void ClearAccessToken()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        private static StringContent CreateJsonContent<T>(T value)
        {
            var json = JsonConvert.SerializeObject(value);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private static async Task EnsureSuccessOrThrowVersionMismatchAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.UpgradeRequired)
            {
                var body = await response.Content.ReadAsStringAsync();
                var updateRequired = Deserialize<ClientUpdateRequiredResponse>(body);
                Debug.LogError($"Client version mismatch. Expected: {updateRequired.RequiredVersion}, Actual: {updateRequired.CurrentVersion}");

                // TODO: Show update required dialog
                throw new ClientVersionMismatchException(
                    updateRequired.RequiredVersion,
                    updateRequired.CurrentVersion);
            }

            response.EnsureSuccessStatusCode();
        }

        private static T Deserialize<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json) ??
                throw new Exception("Failed to deserialize response body");
        }
    }
}
