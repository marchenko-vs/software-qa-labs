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
    public class PlaneRepositoryTests
    {
        private readonly string _connectionString = "server=localhost;database=TestDb;" +
            "Integrated Security=true; Trusted_Connection=true;TrustServerCertificate=true;";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestRead()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            // Act
            repo.Create(plane);
            repo.Save();
            var createdPlanes = repo.ReadAll().ToList();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(createdPlanes[0].Id, Is.Not.Zero);
                Assert.That(createdPlanes[0].Manufacturer, Is.EqualTo(plane.Manufacturer));
                Assert.That(createdPlanes[0].Model, Is.EqualTo(plane.Model));
                Assert.That(createdPlanes[0].EconomyClassNum, Is.EqualTo(plane.EconomyClassNum));
                Assert.That(createdPlanes[0].BusinessClassNum, Is.EqualTo(plane.BusinessClassNum));
                Assert.That(createdPlanes[0].FirstClassNum, Is.EqualTo(plane.FirstClassNum));
            });

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutManufacturer()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane = new Plane(context)
            {
                Manufacturer = null!,
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            repo.Create(plane);

            // Act and Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutModel()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = null!,
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            repo.Create(plane);

            // Act and Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadAll()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane1 = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };
            var plane2 = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };
            var plane3 = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            // Act
            repo.Create(plane1);
            repo.Create(plane2);
            repo.Create(plane3);
            repo.Save();

            var users = repo.ReadAll();

            // Assert
            Assert.That(users.Count, Is.EqualTo(3));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestDelete()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            // Act
            repo.Create(plane);
            repo.Save();
            var createdPlanes = repo.ReadAll().ToList();
            repo.Delete(createdPlanes[0].Id);
            repo.Save();
            var nullPlane = repo.Read(createdPlanes[0].Id);

            // Assert
            Assert.That(nullPlane, Is.Null);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestUpdate()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IPlaneRepository<Plane> repo = new PlaneRepository(context);
            var plane = new Plane(context)
            {
                Manufacturer = "Manufacturer",
                Model = "Model",
                EconomyClassNum = 100,
                BusinessClassNum = 20,
                FirstClassNum = 10
            };

            // Act
            repo.Create(plane);
            repo.Save();
            var createdPlanes = repo.ReadAll().ToList();
            createdPlanes[0].Manufacturer = "Updated";
            repo.Update(createdPlanes[0]);
            repo.Save();
            var updatedPlane = repo.Read(createdPlanes[0].Id);

            // Assert
            Assert.That(createdPlanes[0].Manufacturer, Is.EqualTo(updatedPlane.Manufacturer));

            transaction.Rollback();
        }
    }
}
