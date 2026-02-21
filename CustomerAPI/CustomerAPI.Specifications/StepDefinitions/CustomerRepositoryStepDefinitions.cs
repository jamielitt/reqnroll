using NUnit.Framework;
using Reqnroll;

namespace CustomerAPI.Specifications.StepDefinitions;

[Binding]
public class CustomerRepositoryStepDefinitions(ScenarioContext scenarioContext)
{
    [Given("the test runs")]
    public void GivenTheTestRuns()
    {
    }

    [When("HelloWorld is called")]
    public void WhenHelloWorldIsCalled()
    {
        CustomerRepository repository = new CustomerRepository();
        var result = repository.HelloWorld();
        scenarioContext["HelloWorld"] = result;
    }

    [Then("ensure that the text says {string}")]
    public void ThenEnsureThatTheTextSays(string p0)
    {
        var result = scenarioContext["HelloWorld"];
        Assert.That(result, Is.EqualTo(p0));
    }
}