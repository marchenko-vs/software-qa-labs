using Allure.Commons;
using BlitzFlug.Data;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace E2ETests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class E2EClass
    {
        private readonly string _connectionString = "server=localhost,1433;database=TestDb;" +
            "Integrated Security=false;Trusted_Connection=false;TrustServerCertificate=true;" +
            "User Id=sa;Password=pass1234PASS";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("MainUseCaseSuite")]
        [AllureSubSuite("Assert")]
        public void TestRegLoginBuyTicket()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            string email = "test@gmail.com";
            string password = "qwerty";
            var user = new User(context);
            var plane = new Plane(context)
            {
                Manufacturer = "test",
                Model = "777",
                EconomyClassNum = 200,
                BusinessClassNum = 10,
                FirstClassNum = 5
            };
            plane.Create();
            var flight = new Flight(context)
            {
                PlaneId = plane.Id,
                DeparturePoint = "dep1",
                ArrivalPoint = "arr1",
                DepartureDateTime = new DateTime(2023, 07, 15, 19, 30, 00),
                ArrivalDateTime = new DateTime(2023, 07, 15, 21, 30, 00),
            };
            flight.InsertFlight();
            var ticket = new Ticket(context)
            {
                FlightId = flight.Id,
                OrderId = 0,
                Row = 1,
                Place = 'A',
                Class = "первый",
                Refund = true,
                Price = 10000
            };
            ticket.InsertTicket();
            var order = new Order(context);

            // Act
            user.Register(email, password);
            user.Login(email, password);
            var flights = flight.GetFlights().ToList();
            var tickets = ticket.GetByFlightId().ToList();
            order.AddTicketToOrder();

            // Assert
            Assert.That(tickets[0].FlightId, Is.EqualTo(flights[0].Id));

            transaction.Rollback();
        }
    }
}
