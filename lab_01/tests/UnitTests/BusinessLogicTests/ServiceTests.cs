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
    public class ServiceTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestDeleteServiceFromTicket()
        {
            // Arrange
            int ticketId = 5, serviceId = 10;
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.DeleteFromTicket(ticketId, serviceId)).Callback(DeleteStub);
            var service = new Service(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => service.RemoveFromTicket(ticketId, serviceId));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetActiveServices()
        {
            // Arrange
            int ticketId = 5;
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.ReadByTicketId(ticketId))
                .Returns(GetServicesByTicketIdStub(ticketId));
            var service = new Service(mock.Object);

            // Act
            List<Service> services = service.GetActiveServices(ticketId).ToList<Service>();

            // Assert
            Assert.That(services.Count, Is.Not.Zero);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestAddService()
        {
            // Arrange
            int ticketId = 5, serviceId = 10;
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.Update(new Service())).Callback(InsertStub);
            var service = new Service(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => service.AddToTicket(ticketId, serviceId));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestAddServiceFailed()
        {
            // Arrange
            int ticketId = 5, serviceId = 10;
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.AddToTicket(ticketId, serviceId)).Callback(InsertStubFailed);
            var service = new Service(mock.Object);

            // Act and Assert
            Assert.Throws<Exception>(() => service.AddToTicket(ticketId, serviceId));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetServicesEconomyClass()
        {
            // Arrange
            string className = "эконом";
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.ReadEconomyClass())
                .Returns(GetEconomyClassServicesStub());
            var service = new Service(mock.Object);

            // Act
            List<Service> services = service.GetServicesByClass(className).ToList<Service>();

            // Assert
            Assert.That(services.Count, Is.Not.Zero);
            foreach (var item in services)
            {
                Assert.That(item.EconomyClass, Is.EqualTo(true));
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetServicesBusinessClass()
        {
            // Arrange
            string className = "бизнес";
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.ReadBusinessClass())
                .Returns(GetBusinessClassServicesStub());
            var service = new Service(mock.Object);

            // Act
            List<Service> services = service.GetServicesByClass(className).ToList<Service>();

            // Assert
            Assert.That(services.Count, Is.Not.Zero);
            foreach (var item in services)
            {
                Assert.That(item.BusinessClass, Is.EqualTo(true));
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetServicesFirstClass()
        {
            // Arrange
            string className = "первый";
            var mock = new Mock<IServiceRepository<Service>>();
            mock.Setup(repo => repo.ReadFirstClass())
                .Returns(GetFirstClassServicesStub());
            var service = new Service(mock.Object);

            // Act
            List<Service> services = service.GetServicesByClass(className).ToList<Service>();

            // Assert
            Assert.That(services.Count, Is.Not.Zero);
            foreach (var item in services)
            {
                Assert.That(item.FirstClass, Is.EqualTo(true));
            }
        }

        private static void InsertStub() { }

        private static void InsertStubFailed() => throw new Exception();

        private static void DeleteStub() { }

        private static List<Service> GetServicesByTicketIdStub(int ticketId) =>
            new List<Service>() { new Service() { Id = 3 },
                                  new Service() { Id = 7 },
                                  new Service() { Id = 9 },};

        private static List<Service> GetEconomyClassServicesStub() =>
            new() { new Service() { EconomyClass = true },
                    new Service() { EconomyClass = true },
                    new Service() { EconomyClass = true },};

        private static List<Service> GetBusinessClassServicesStub() =>
            new() { new Service() { BusinessClass = true },
                    new Service() { BusinessClass = true },
                    new Service() { BusinessClass = true },};

        private static List<Service> GetFirstClassServicesStub() =>
            new() { new Service() { FirstClass = true },
                    new Service() { FirstClass = true },
                    new Service() { FirstClass = true },};
    }
}
