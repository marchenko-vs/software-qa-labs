using Allure.Commons;
using BlitzFlug.Data;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace IntegrationTests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class FlightITests
    {
        private readonly string _connectionString = "server=localhost,1433;database=TestDb;" +
            "Integrated Security=false;Trusted_Connection=false;TrustServerCertificate=true;" +
            "User Id=sa;Password=pass1234PASS";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightIntegrationSuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateMulFlights()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            var plane = new Plane(context)
            {
                Manufacturer = "test",
                Model = "777",
                EconomyClassNum = 200,
                BusinessClassNum = 10,
                FirstClassNum = 5
            };
            plane.Create();

            var flight1 = new Flight(context)
            {
                PlaneId = plane.Id,
                DeparturePoint = "dep1",
                ArrivalPoint = "arr1",
                DepartureDateTime = new DateTime(2023, 07, 15, 19, 30, 00),
                ArrivalDateTime = new DateTime(2023, 07, 15, 21, 30, 00),
            };
            var flight2 = new Flight(context)
            {
                PlaneId = plane.Id,
                DeparturePoint = "dep2",
                ArrivalPoint = "arr2",
                DepartureDateTime = new DateTime(2023, 07, 15, 19, 30, 00),
                ArrivalDateTime = new DateTime(2023, 07, 15, 21, 30, 00),
            };
            var flight3 = new Flight(context)
            {
                PlaneId = plane.Id,
                DeparturePoint = "dep3",
                ArrivalPoint = "arr3",
                DepartureDateTime = new DateTime(2023, 07, 15, 19, 30, 00),
                ArrivalDateTime = new DateTime(2023, 07, 15, 21, 30, 00),
            };

            // Act
            flight1.InsertFlight();
            flight2.InsertFlight();
            flight3.InsertFlight();

            List<Flight> flights = flight1.GetAllFlights().ToList();

            // Assert
            Assert.That(3, Is.EqualTo(flights.Count));

            transaction.Rollback();
        }
    }
}
