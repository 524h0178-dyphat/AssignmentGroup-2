using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assignment2_Exer4.Controllers;
using Assignment2_Exer4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Assignment2_Exer4.Tests
{
    public class ItemsControllerTests
    {
        private AssignmentDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AssignmentDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            var context = new AssignmentDbContext(options);

            // Seed dummy items
            context.Items.Add(new Item { ItemID = 1, ItemName = "Test Item 1", Size = "M", Price = 10.5m });
            context.Items.Add(new Item { ItemID = 2, ItemName = "Test Item 2", Size = "L", Price = 20.0m });
            context.SaveChanges();

            return context;
        }

        [Fact]
        public async Task Index_ReturnsViewResult_WithListOfItems()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new ItemsController(context);

            // Act
            var result = await controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Item>>(viewResult.ViewData.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public async Task Details_IdIsNull_ReturnsNotFound()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new ItemsController(context);

            // Act
            var result = await controller.Details(null);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Details_ItemExists_ReturnsViewWithItem()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new ItemsController(context);

            // Act
            var result = await controller.Details(1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<Item>(viewResult.ViewData.Model);
            Assert.Equal(1, model.ItemID);
            Assert.Equal("Test Item 1", model.ItemName);
        }

        [Fact]
        public async Task Create_ValidModelState_RedirectsToIndex()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new ItemsController(context);
            var newItem = new Item { ItemID = 3, ItemName = "New Item", Size = "S", Price = 5.0m };

            // Act
            var result = await controller.Create(newItem);

            // Assert
            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectToActionResult.ActionName);
            Assert.Equal(3, context.Items.Count());
        }
    }
}
