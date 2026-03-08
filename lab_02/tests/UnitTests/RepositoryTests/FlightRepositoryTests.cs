using Allure.Commons;
using BlitzFlug.Data;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace UnitTests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class FlightRepositoryTests
    {
        private readonly string _connectionString = "server=localhost,1433;database=TestDb;" +
            "Integrated Security=false;Trusted_Connection=false;TrustServerCertificate=true;" +
            "User Id=sa;Password=pass1234PASS";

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
