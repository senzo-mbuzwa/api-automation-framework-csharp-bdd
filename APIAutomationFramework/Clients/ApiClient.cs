using RestSharp;
using APIAutomationFramework.Utilities;

namespace APIAutomationFramework.Clients
{
    public class ApiClient
    {
        private readonly RestClient _client;

        public ApiClient()
        {
            var settings = ConfigurationHelper.GetSettings();
            _client = new RestClient(settings.BaseUrl);
        }

        public async Task<RestResponse> GetAsync(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            return await _client.ExecuteAsync(request);
        }

        public async Task<RestResponse> PostAsync(string endpoint, object body)
        {
            var request = new RestRequest(endpoint, Method.Post);
            request.AddJsonBody(body);

            return await _client.ExecuteAsync(request);
        }
    }
}