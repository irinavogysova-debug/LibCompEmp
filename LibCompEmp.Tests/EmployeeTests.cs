using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_ByCompanyId_Adds()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = factory.CreateCompany("Co");

        var e = repo.AddEmployee("Ivan", company.Id);

        Assert.NotNull(e);
        Assert.Single(company.Employees);
    }
}