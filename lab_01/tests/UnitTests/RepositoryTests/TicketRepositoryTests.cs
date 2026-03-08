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
    public class TicketRepositoryTests
    {
        private readonly string _connectionString = "server=localhost;database=TestDb;" +
            "Integrated Security=true; Trusted_Connection=true;TrustServerCertificate=true;";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("TicketRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestException()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            ITicketRepository<Ticket> repo = new TicketRepository(context);
            var ticket = new TicketMother(context).NormalTicket();

            // Act
            repo.Create(ticket);

            // Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }
    }
}
