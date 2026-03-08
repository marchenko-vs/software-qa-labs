using Allure.Commons;
using BlitzFlug.Data;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using MathNet.Numerics;
using MathNet.Numerics.Providers.LinearAlgebra;
using MathNet.Numerics.Random;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace UnitTests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class ServiceRepositoryTests
    {
        private readonly string _connectionString = "server=localhost;database=TestDb;" +
            "Integrated Security=true; Trusted_Connection=true;TrustServerCertificate=true;";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestRead()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service = new Service(context)
            {
                Name = "test",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service);
            repo.Save();
            var createdService = repo.ReadAll().ToList();

            // Assert
            Assert.That(createdService[0].Name, Is.EqualTo("test"));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadAll()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service1 = new Service(context)
            {
                Name = "test1",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };
            Service service2 = new Service(context)
            {
                Name = "test2",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service1);
            repo.Create(service2);
            repo.Save();
            var createdService = repo.ReadAll().ToList();

            // Assert
            Assert.That(createdService.Count, Is.EqualTo(2));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutName()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service = new Service(context)
            {
                Name = null!,
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service);

            // Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadEconomyClass()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service1 = new Service(context)
            {
                Name = "test1",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = false,
                FirstClass = false
            };
            Service service2 = new Service(context)
            {
                Name = "test2",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = false
            };
            Service service3 = new Service(context)
            {
                Name = "test3",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = true,
                FirstClass = true
            };
            Service service4 = new Service(context)
            {
                Name = "test4",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service1);
            repo.Create(service2);
            repo.Create(service3);
            repo.Create(service4);
            repo.Save();
            var createdServices = repo.ReadEconomyClass().ToList();

            // Assert
            Assert.That(createdServices.Count, Is.EqualTo(2));
            Assert.That(createdServices[0].EconomyClass, Is.EqualTo(true));
            Assert.That(createdServices[0].EconomyClass, Is.EqualTo(true));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadBusinessClass()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service1 = new Service(context)
            {
                Name = "test1",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = false,
                FirstClass = false
            };
            Service service2 = new Service(context)
            {
                Name = "test2",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = false
            };
            Service service3 = new Service(context)
            {
                Name = "test3",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = true,
                FirstClass = true
            };
            Service service4 = new Service(context)
            {
                Name = "test4",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service1);
            repo.Create(service2);
            repo.Create(service3);
            repo.Create(service4);
            repo.Save();
            var createdServices = repo.ReadBusinessClass().ToList();

            // Assert
            Assert.That(createdServices.Count, Is.EqualTo(1));
            Assert.That(createdServices[0].BusinessClass, Is.EqualTo(true));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("ServiceRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadFirstClass()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IServiceRepository<Service> repo = new ServiceRepository(context);
            Service service1 = new Service(context)
            {
                Name = "test1",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = false,
                FirstClass = false
            };
            Service service2 = new Service(context)
            {
                Name = "test2",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = false
            };
            Service service3 = new Service(context)
            {
                Name = "test3",
                Price = 1000,
                EconomyClass = false,
                BusinessClass = true,
                FirstClass = true
            };
            Service service4 = new Service(context)
            {
                Name = "test4",
                Price = 1000,
                EconomyClass = true,
                BusinessClass = false,
                FirstClass = true
            };

            // Act
            repo.Create(service1);
            repo.Create(service2);
            repo.Create(service3);
            repo.Create(service4);
            repo.Save();
            var createdServices = repo.ReadFirstClass().ToList();

            // Assert
            Assert.That(createdServices.Count, Is.EqualTo(2));
            Assert.That(createdServices[0].FirstClass, Is.EqualTo(true));
            Assert.That(createdServices[0].FirstClass, Is.EqualTo(true));

            transaction.Rollback();
        }
    }
}
