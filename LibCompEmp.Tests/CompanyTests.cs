using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        Assert.Null(repo.AddCompany("TestCo"));
    }

    [Fact]
    public void AddCompany_WithFactory_AddsCompany()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var result = repo.AddCompany("TestCo");
        Assert.NotNull(result);
        Assert.Single(ctx.Companies);
    }
}