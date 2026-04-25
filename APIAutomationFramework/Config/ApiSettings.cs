namespace APIAutomationFramework.Config
{
    public class ApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string UsersEndpoint { get; set; } = string.Empty;
        public string SingleUserEndpoint { get; set; } = string.Empty;
        public string InvalidUserEndpoint { get; set; } = string.Empty;
    }
}