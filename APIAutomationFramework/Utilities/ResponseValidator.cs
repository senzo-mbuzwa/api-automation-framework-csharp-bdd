using APIAutomationFramework.Models;
using FluentAssertions;
using RestSharp;

namespace APIAutomationFramework.Utilities
{
    public static class ResponseValidator
    {
        public static void ValidateStatusCode(RestResponse response, int expectedStatusCode)
        {
            response.Should().NotBeNull();
            ((int)response.StatusCode).Should().Be(expectedStatusCode);
        }

        public static void ValidateResponseContains(RestResponse response, params string[] expectedValues)
        {
            response.Should().NotBeNull();
            response.Content.Should().NotBeNullOrWhiteSpace();

            foreach (var value in expectedValues)
            {
                response.Content!.Should().Contain(value);
            }
        }

        public static void ValidateUserResponse(UserResponse userResponse)
        {
            userResponse.Should().NotBeNull();
            userResponse.Id.Should().BeGreaterThan(0);
            userResponse.Name.Should().NotBeNullOrWhiteSpace();
            userResponse.Email.Should().NotBeNullOrWhiteSpace();
        }
    }
}