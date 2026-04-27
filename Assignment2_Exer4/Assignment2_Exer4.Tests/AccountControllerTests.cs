using System.Linq;
using Assignment2_Exer4.Controllers;
using Assignment2_Exer4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Assignment2_Exer4.Tests
{
    public class AccountControllerTests
    {
        private AssignmentDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AssignmentDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            var context = new AssignmentDbContext(options);

            context.Users.Add(new User { Username = "admin", Password = "123" });
            context.SaveChanges();

            return context;
        }

        [Fact]
        public void Login_ValidCredentials_RedirectsToHome()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new AccountController(context);

            // Act
            var result = controller.Login("admin", "123") as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Index", result.ActionName);
            Assert.Equal("Home", result.ControllerName);
        }

        [Fact]
        public void Login_InvalidCredentials_ReturnsViewWithError()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new AccountController(context);

            // Act
            var result = controller.Login("admin", "wrongpassword") as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Sai tài khoản hoặc mật khẩu!", controller.ViewBag.Error);
        }
    }
}
