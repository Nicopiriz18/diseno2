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

    [TestMethod]
    public void GetAll_Returns_Ok_With_Empty_List()
    {
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        mockService.Setup(service => service.GetAll()).Returns(new List<User>());
        var controller = new UsersController(mockService.Object);
        var result = controller.Get() as OkObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var users = result.Value as IEnumerable<User>;
        Assert.IsNotNull(users);
        Assert.AreEqual(0, users.Count());
        mockService.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(MockException))]
    public void GetAll_Throws_Exception()
    {
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        var controller = new UsersController(mockService.Object);
        controller.Get();
        mockService.VerifyAll();
    }

    [TestMethod]
    public void GetAll_Returns_Ok_With_Multiple_Users()
    {
        User user1 = new User
        {
            Id = 1,
            Username = "Test User 1",
            Email = "a@!.com",
            PasswordHash = "hashedpassword1"
        };
        User user2 = new User
        {
            Id = 2,
            Username = "Test User 2",
            Email = "b@!.com",
            PasswordHash = "hashedpassword2"
        };
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        mockService.Setup(service => service.GetAll()).Returns(new List<User> { user1, user2 });
        var controller = new UsersController(mockService.Object);
        var result = controller.Get() as OkObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var users = result.Value as IEnumerable<User>;
        Assert.IsNotNull(users);
        Assert.AreEqual(2, users.Count());
        Assert.AreEqual("Test User 1", users.First().Username);
        Assert.AreEqual("Test User 2", users.Last().Username);
        mockService.VerifyAll();
    }

    [TestMethod]
    public void GetUserById_Returns_Ok_With_User()
    {
        User user = new User
        {
            Id = 1,
            Username = "Test User",
            Email = "a@!.com",
            PasswordHash = "hashedpassword"
        };
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        mockService.Setup(service => service.GetById(1)).Returns(user);
        var controller = new UsersController(mockService.Object);
        var result = controller.GetById(1) as OkObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedUser = result.Value as User;
        Assert.IsNotNull(returnedUser);
        Assert.AreEqual("Test User", returnedUser.Username);
        mockService.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(MockException))]
    public void GetUserById_Throws_Exception()
    {
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        var controller = new UsersController(mockService.Object);
        controller.GetById(1);
        mockService.VerifyAll();
    }

    [TestMethod]
    public void GetUserById_Returns_NotFound()
    {
        var mockService = new Mock<IUserService>(MockBehavior.Strict);
        mockService.Setup(service => service.GetById(1)).Returns((User?)null);
        var controller = new UsersController(mockService.Object);
        var result = controller.GetById(1) as NotFoundResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        mockService.VerifyAll();
    }
}