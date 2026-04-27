using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BLL;

namespace Assignment2_Exer1.Tests
{
    [TestClass]
    public class UserServiceTests
    {
        private UserService _userService = null!;

        [TestInitialize]
        public void SetUp()
        {
            // UserService uses UserRepository which uses DAL.AssignmentDbContext
            // App.config has the connection string to LocalDB.
            _userService = new UserService();
        }

        [TestMethod]
        public void Login_ValidCredentials_ReturnsTrue()
        {
            // Arrange
            string username = "admin";
            string password = "admin123";

            // Act
            bool result = _userService.Login(username, password);

            // Assert
            Assert.IsTrue(result, "Valid credentials should return true.");
        }

        [TestMethod]
        public void Login_InvalidPassword_ReturnsFalse()
        {
            // Arrange
            string username = "admin";
            string password = "wrongpassword";

            // Act
            bool result = _userService.Login(username, password);

            // Assert
            Assert.IsFalse(result, "Invalid password should return false.");
        }

        [TestMethod]
        public void Login_EmptyUsernameOrPassword_ReturnsFalse()
        {
            // Arrange
            string username = "";
            string password = "admin123";

            // Act
            bool result = _userService.Login(username, password);

            // Assert
            Assert.IsFalse(result, "Empty username should return false.");
        }
    }
}
