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
    public class FlightRepositoryTests
    {
        private readonly string _connectionString = "server=localhost;database=TestDb;" +
            "Integrated Security=true; Trusted_Connection=true;TrustServerCertificate=true;";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestException()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IFlightRepository<Flight> repo = new FlightRepository(context);
            var flight = new Flight(context)
            {
                PlaneId = 5,
                DeparturePoint = "DeparturePoint",
                ArrivalDateTime = DateTime.Now,
                ArrivalPoint = "ArrivalPoint",
                DepartureDateTime = DateTime.Now
            };

            // Act
            repo.Create(flight);

            // Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }
    }
}
