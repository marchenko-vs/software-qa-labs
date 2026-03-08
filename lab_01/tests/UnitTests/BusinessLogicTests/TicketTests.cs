using Allure.Commons;
using BlitzFlug.Models;
using BlitzFlug.Repositories;
using MathNet.Numerics.Random;
using Moq;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;

namespace UnitTests
{
    [TestFixture]
    [AllureNUnit]
    [AllureDisplayIgnored]
    public class TicketTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAvailableTicketsSuccess()
        {
            // Arrange
            int flightId = 10;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadByFlightId(flightId))
                .Returns(GetTicketsByFlightIdStub(flightId));
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act
            List<Ticket> tickets = ticket.GetAvailableTickets(flightId).ToList<Ticket>();

            // Assert
            Assert.That(tickets.Count, Is.Not.Zero);
            foreach (var item in  tickets) 
            { 
                Assert.That(flightId, Is.EqualTo(item.FlightId));
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAvailableTicketsFailure()
        {
            // Arrange
            int flightId = 10;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadByFlightId(flightId))
                .Throws(new Exception());
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act and Assert
            Assert.Throws<NoTicketsException>(() => ticket.GetAvailableTickets(flightId));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAvailableTickets()
        {
            // Arrange
            int flightId = 10;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadByFlightId(flightId))
                .Returns(GetTicketsByFlightIdStub(flightId));
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act
            List<Ticket> tickets = ticket.GetAvailableTickets(flightId).ToList<Ticket>();

            // Assert
            Assert.That(tickets.Count, Is.EqualTo(2));
            foreach (var item in tickets)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(flightId, Is.EqualTo(item.FlightId));
                    Assert.That(item.OrderId, Is.EqualTo(0));
                });
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAllTickets()
        {
            // Arrange
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadAll())
                .Returns(GetAllTicketsStub());
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act
            List<Ticket> tickets = ticket.GetAllTickets().ToList<Ticket>();

            // Assert
            Assert.That(tickets.Count, Is.Not.Zero);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetTicketsByFlightId()
        {
            // Arrange
            int flightId = 3;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadByFlightId(flightId))
                .Returns(GetTicketsByFlightIdStub(flightId));
            var ticket = new TicketMother(mock.Object).SpecialFlightId(flightId);

            // Act
            List<Ticket> tickets = ticket.GetByFlightId().ToList<Ticket>();

            // Assert
            Assert.That(tickets.Count, Is.Not.Zero);
            foreach (var item in tickets)
            {
                Assert.That(item.FlightId, Is.EqualTo(flightId));
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetTicketById()
        {
            // Arrange
            int ticketId = 10;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.Read(ticketId)).Returns(GetTicketByIdStub(ticketId));
            var ticket = new TicketMother(mock.Object).SpecialTicketId(ticketId);

            // Act
            var newTicket = ticket.GetTicketById();

            // Assert
            Assert.That(newTicket.Id, Is.EqualTo(ticket.Id));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetTicketsByClass()
        {
            // Arrange
            int flightId = 10;
            string className = "бизнес";
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.ReadByClass(flightId, className))
                .Returns(GetTicketsByClassStub(flightId, className));
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act
            List<Ticket> tickets = ticket.GetTicketsByClass(flightId, className).ToList<Ticket>();

            // Assert
            Assert.That(tickets.Count, Is.Not.Zero);
            foreach (var item in tickets)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(item.FlightId, Is.EqualTo(flightId));
                    Assert.That(item.Class, Is.EqualTo(className));
                });
            }
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestInsertTicket()
        {
            // Arrange
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.Create(new Ticket())).Callback(InsertStub);
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act and Assert
            Assert.DoesNotThrow(() => ticket.InsertTicket());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestUpdateTicket()
        {
            // Arrange
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.Update(new Ticket())).Callback(UpdateStub);
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act and Assert
            Assert.DoesNotThrow(() => ticket.UpdateTicket());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketSuite")]
        [AllureSubSuite("Assert")]
        public void TestDeleteTicket()
        {
            // Arrange
            int id = 5;
            var mock = new Mock<ITicketRepository<Ticket>>();
            mock.Setup(repo => repo.Delete(id)).Callback(DeleteStub);
            var ticket = new TicketMother(mock.Object).NormalTicket();

            // Act and Assert
            Assert.DoesNotThrow(() => ticket.DeleteTicket());
        }

        private static void InsertStub() { }

        private static void UpdateStub() { }

        private static void DeleteStub() { }

        private static Ticket GetTicketByIdStub(int ticketId) =>
            new Ticket() { Id = ticketId };

        private static List<Ticket> GetTicketsByClassStub(int flightId, string className) =>
            new() { new Ticket() { FlightId = flightId, Class = className },
                    new Ticket() { FlightId = flightId, Class = className },
                    new Ticket() { FlightId = flightId, Class = className },};

        private static List<Ticket> GetAllTicketsStub() =>
            new() { new Ticket() { FlightId = 5 },
                    new Ticket() { FlightId = 7 },
                    new Ticket() { FlightId = 9}, };

        private static List<Ticket> GetTicketsByFlightIdStub(int flightId) =>
            new() { new Ticket() { FlightId = flightId, OrderId = 0 },
                    new Ticket() { FlightId = flightId, OrderId = 2 },
                    new Ticket() { FlightId = flightId, OrderId = 0 }, };
    }
}
