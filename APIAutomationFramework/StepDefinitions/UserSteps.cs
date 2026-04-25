using APIAutomationFramework.Clients;
using APIAutomationFramework.Models;
using APIAutomationFramework.Utilities;
using Reqnroll;
using RestSharp;
using System.Text.Json;

namespace APIAutomationFramework.StepDefinitions
{
    [Binding]
    public class UserSteps
    {
        private readonly ApiClient _apiClient;
        private RestResponse? _response;
        private UserResponse? _userResponse;

        public UserSteps()
        {
            _apiClient = new ApiClient();
        }

        [Given(@"the API is available")]
        public void GivenTheAPIIsAvailable()
        {
            // Placeholder for future health checks or API availability checks
        }

        [When(@"I send a GET request to retrieve a single user")]
        public async Task WhenISendAGETRequestToRetrieveASingleUser()
        {
            var settings = ConfigurationHelper.GetSettings();
            _response = await _apiClient.GetAsync(settings.SingleUserEndpoint);
        }

        [When(@"I send a POST request to create a user")]
        public async Task WhenISendAPOSTRequestToCreateAUser()
        {
            var settings = ConfigurationHelper.GetSettings();

            var createUserRequest = new CreateUserRequest
            {
                Name = "Senzo",
                Job = "QA Engineer"
            };

            _response = await _apiClient.PostAsync(settings.UsersEndpoint, createUserRequest);
        }

        [When(@"I send a GET request to retrieve a non-existent user")]
        public async Task WhenISendAGETRequestToRetrieveANonExistentUser()
        {
            var settings = ConfigurationHelper.GetSettings();
            _response = await _apiClient.GetAsync(settings.InvalidUserEndpoint);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            Console.WriteLine($"Status Code: {_response!.StatusCode}");
            Console.WriteLine($"Response Content: {_response!.Content}");

            ResponseValidator.ValidateStatusCode(_response!, expectedStatusCode);
        }

        [Then(@"the user data should be returned")]
        public void ThenTheUserDataShouldBeReturned()
        {
            _userResponse = JsonSerializer.Deserialize<UserResponse>(_response!.Content!);

            ResponseValidator.ValidateUserResponse(_userResponse!);
        }

        [Then(@"the created user should be returned")]
        public void ThenTheCreatedUserShouldBeReturned()
        {
            ResponseValidator.ValidateResponseContains(_response!, "Senzo", "QA Engineer");
        }
    }
}