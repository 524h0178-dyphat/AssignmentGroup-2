using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BLL;
using DAL;

namespace Assignment2_Exer1.Tests
{
    [TestClass]
    public class ItemServiceTests
    {
        private ItemService _itemService = null!;

        [TestInitialize]
        public void SetUp()
        {
            // ItemService uses ItemRepository which uses DAL.AssignmentDbContext
            _itemService = new ItemService();
        }

        [TestMethod]
        public void GetAllItems_ReturnsListOfItems()
        {
            // Act
            var items = _itemService.GetAllItems();

            // Assert
            Assert.IsNotNull(items);
            Assert.IsTrue(items.Count > 0, "Should return some initial seed data.");
        }

        [TestMethod]
        public void AddItem_NegativePrice_ThrowsException()
        {
            // Arrange
            var item = new Item
            {
                ItemName = "Invalid Item",
                Size = "M",
                Price = -10.0m
            };

            // Act
            try
            {
                _itemService.AddItem(item);
                Assert.Fail("Expected exception was not thrown.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Giá sản phẩm không được nhỏ hơn 0", ex.Message);
            }
        }

        [TestMethod]
        public void AddItem_ValidItem_AddsSuccessfully()
        {
            // Arrange
            var item = new Item
            {
                ItemName = "Test Item Added",
                Size = "L",
                Price = 50.0m
            };

            // Act
            _itemService.AddItem(item);
            var items = _itemService.GetAllItems();
            var addedItem = items.FirstOrDefault(i => i.ItemName == "Test Item Added");

            // Assert
            Assert.IsNotNull(addedItem);
            Assert.AreEqual(50.0m, addedItem.Price);

            // Cleanup to not affect other tests
            _itemService.DeleteItem(addedItem.ItemID);
        }

        [TestMethod]
        public void UpdateItem_NegativePrice_ThrowsException()
        {
            // Arrange
            var item = new Item
            {
                ItemID = 1,
                ItemName = "Update Item",
                Size = "M",
                Price = -5.0m
            };

            // Act
            try
            {
                _itemService.UpdateItem(item);
                Assert.Fail("Expected exception was not thrown.");
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Giá sản phẩm không được nhỏ hơn 0", ex.Message);
            }
        }
    }
}
