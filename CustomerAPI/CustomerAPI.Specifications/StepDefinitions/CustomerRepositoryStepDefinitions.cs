using NUnit.Framework;
using Reqnroll;

namespace CustomerAPI.Specifications.StepDefinitions;

[Binding]
public class CustomerRepositoryStepDefinitions
{
    [Given("the test runs")]
    public void GivenTheTestRuns()
    {
        //ScenarioContext.StepIsPending();
    }

    [When("HelloWorld is called")]
    public void WhenHelloWorldIsCalled()
    {
        CustomerRepository repository = new CustomerRepository();
        var result = repository.HelloWorld();
        ScenarioContext.Current["HelloWorld"] = result;
    }

    [Then("ensure that the text says {string}")]
    public void ThenEnsureThatTheTextSays(string p0)
    {
        var result = ScenarioContext.Current["HelloWorld"];
        Assert.That(result, Is.EqualTo(p0));
    }
}