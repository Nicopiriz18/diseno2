using Microsoft.AspNetCore.Mvc;
using MyApp.Namespace;

namespace Parque.WebApi.Tests;
using Moq;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void  GetAll_Returns_Ok_With_Users()
    {
        User user = new User
        {
            Id = 1,
            Username = "Test User",
            Email = "a@!.com",
            PasswordHash = "hashedpassword"
        };
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        mockService.Setup(service => service.GetAll()).Returns(new List<User> { user });
        var controller = new UsersController(mockService.Object);
        var result = controller.Get() as OkObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var users = result.Value as IEnumerable<User>;
        Assert.IsNotNull(users);
        Assert.AreEqual(1, users.Count());
        Assert.AreEqual("Test User", users.First().Username);
        mockService.VerifyAll();
        
    }
}