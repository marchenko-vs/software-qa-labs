using Allure.Commons;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using Moq;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace UnitTests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class OrderTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("OrderSuite")]
        [AllureSubSuite("Assert")]
        public void TestDeleteTicketFromOrder()
        {
            // Arrange
            int ticketId = 19;
            var mock = new Mock<IOrderRepository<Order>>();
            mock.Setup(repo => repo.DeleteTicketFromOrder(ticketId))
                .Callback(DeleteStub);
            var order = new Order(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => order.DeleteTicketFromOrder(ticketId));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("OrderSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetOrdersHistory()
        {
            // Arrange
            int userId = 19;
            var mock = new Mock<IOrderRepository<Order>>();
            mock.Setup(repo => repo.ReadByUserId(userId))
                .Returns(GetOrderByUserIdStub(userId));
            var order = new Order(mock.Object) { UserId = userId };

            // Act
            var orders = order.GetOrdersHistory().ToList<Order>();

            // Assert
            Assert.That(orders.Count, Is.Not.Zero);
            foreach (var item in orders)
            {
                Assert.That(userId, Is.EqualTo(item.UserId));
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("OrderSuite")]
        [AllureSubSuite("Assert")]
        public void TestPurchaseOrder()
        {
            // Arrange
            int userId = 2;
            var currentUser = SingletonUser.GetInstance(new User() { Id = 2 });
            var mock = new Mock<IOrderRepository<Order>>();
            mock.Setup(repo => repo.ReadByUserId(userId))
                .Returns(GetOrderByUserIdStub(userId));
            mock.Setup(repo => repo.Update(new Order())).Callback(UpdateStub);
            var order = new Order(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => order.PurchaseOrder());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("OrderSuite")]
        [AllureSubSuite("Assert")]
        public void TestClearOrder()
        {
            // Arrange
            int userId = 2;
            var currentUser = SingletonUser.GetInstance(new User() { Id = 2 });
            var mock = new Mock<IOrderRepository<Order>>();
            mock.Setup(repo => repo.ReadByUserId(userId))
                .Returns(GetOrderByUserIdStub(userId));
            mock.Setup(repo => repo.Update(new Order())).Callback(UpdateStub);
            var order = new Order(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => order.ClearOrder());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("OrderSuite")]
        [AllureSubSuite("Assert")]
        public void TestAddTicketToOrder()
        {
            // Arrange
            int userId = 2;
            var currentUser = SingletonUser.GetInstance(new User() { Id = 2 });
            var mock = new Mock<IOrderRepository<Order>>();
            mock.Setup(repo => repo.ReadByUserId(userId))
                .Returns(GetOrderByUserIdStub(userId));
            mock.Setup(repo => repo.Create(userId)).Callback(InsertStub);
            var order = new Order(mock.Object) { UserId = userId };

            // Act and Assert
            Assert.DoesNotThrow(() => order.AddTicketToOrder());
        }

        private static void DeleteStub() { }
        private static void UpdateStub() { }

        private static void InsertStub() { }

        private static List<Order> GetOrderByUserIdStub(int userId) =>
            new List<Order>() { new Order() { UserId = userId },
                                new Order() { UserId = userId },
                                new Order() { UserId = userId },};
    }
}
