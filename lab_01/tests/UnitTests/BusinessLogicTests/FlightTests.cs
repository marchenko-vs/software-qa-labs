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
    public class FlightTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetUniquePoints()
        {
            // Arrange
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.ReadAll())
                .Returns(GetAllFlightsStub());
            var flight = new Flight(mock.Object);
            List<string> result = new List<string>() { "Moscow", "Novosibirsk", "Rostov", "Sochi" };

            // Act
            List<string> points = flight.GetUniquePoints().ToList<string>();

            // Assert
            Assert.That(points, Is.Not.Empty);
            Assert.That(points, Is.EqualTo(result));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAllFlights()
        {
            // Arrange
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.ReadAll())
                .Returns(GetAllFlightsStub());
            var flight = new Flight(mock.Object);

            // Act
            List<Flight> flights = flight.GetAllFlights().ToList<Flight>();

            // Assert
            Assert.That(flights, Is.Not.Empty);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetFlightsByParameters()
        {
            // Arrange
            string departurePoint = "Moscow", arrivalPoint = "Rostov";
            DateTime departureDateTime = new DateTime(23, 9, 29);
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.ReadWithFilters(departurePoint, arrivalPoint, departureDateTime))
                .Returns(GetFlightsStub(departurePoint, arrivalPoint, departureDateTime));
            var Flight = new Flight(mock.Object) { DeparturePoint = departurePoint,
                                                   ArrivalPoint = arrivalPoint,
                                                   DepartureDateTime = departureDateTime };

            // Act
            List<Flight> flights = Flight.GetFlights().ToList<Flight>();

            // Assert
            Assert.That(flights, Is.Not.Empty);
            foreach (var item in flights)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(item.DeparturePoint, Is.EqualTo(departurePoint));
                    Assert.That(item.ArrivalPoint, Is.EqualTo(arrivalPoint));
                    Assert.That(item.DepartureDateTime, Is.EqualTo(departureDateTime));
                });
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestInsertFlight()
        {
            // Arrange
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.Create(new Flight())).Callback(InsertStub);
            var flight = new Flight(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => flight.InsertFlight());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestDeleteFlight()
        {
            // Arrange
            int id = 5;
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.Delete(id)).Callback(DeleteStub);
            var flight = new Flight(mock.Object);

            // Act and Assert
            Assert.DoesNotThrow(() => flight.DeleteFlight());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("FlightSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetFlightById()
        {
            // Arrange
            int flightId = 5;
            var mock = new Mock<IFlightRepository<Flight>>();
            mock.Setup(repo => repo.Read(flightId)).Returns(GetFlightByIdStub(flightId));
            var flight = new Flight(mock.Object) { Id = flightId };

            // Act
            var newFlight = flight.GetById();

            // Assert
            Assert.That(newFlight.Id, Is.EqualTo(flightId));
        }

        private static void InsertStub() { }

        private static void DeleteStub() { }

        private static Flight GetFlightByIdStub(int FlightId) =>
            new Flight() { Id = FlightId };

        private static List<Flight> GetAllFlightsStub() =>
            new() { new Flight() { Id = 1, DeparturePoint = "Moscow", ArrivalPoint = "Sochi" },
                    new Flight() { Id = 2, DeparturePoint = "Sochi", ArrivalPoint = "Novosibirsk" },
                    new Flight() { Id = 3, DeparturePoint = "Moscow", ArrivalPoint = "Rostov"}, };

        private static List<Flight> GetFlightsStub(string departurePoint,
                                                   string arrivalPoint,
                                                   DateTime departureDateTime) =>
            new() { new Flight() { Id = 1, DeparturePoint = departurePoint,
                                           ArrivalPoint = arrivalPoint,
                                           DepartureDateTime = departureDateTime },
                    new Flight() { Id = 2, DeparturePoint = departurePoint,
                                           ArrivalPoint = arrivalPoint,
                                           DepartureDateTime = departureDateTime },
                    new Flight() { Id = 3, DeparturePoint = departurePoint,
                                           ArrivalPoint = arrivalPoint,
                                           DepartureDateTime = departureDateTime }, };
    }
}
