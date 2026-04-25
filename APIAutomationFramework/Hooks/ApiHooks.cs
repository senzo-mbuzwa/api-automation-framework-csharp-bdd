using Reqnroll;

namespace APIAutomationFramework.Hooks
{
    [Binding]
    public class ApiHooks
    {
        private readonly ScenarioContext _scenarioContext;

        public ApiHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            Console.WriteLine($"Starting Scenario: {_scenarioContext.ScenarioInfo.Title}");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            if (_scenarioContext.TestError == null)
            {
                Console.WriteLine($"Scenario Passed: {_scenarioContext.ScenarioInfo.Title}");
            }
            else
            {
                Console.WriteLine($"Scenario Failed: {_scenarioContext.ScenarioInfo.Title}");
                Console.WriteLine($"Error: {_scenarioContext.TestError.Message}");
            }
        }
    }
}