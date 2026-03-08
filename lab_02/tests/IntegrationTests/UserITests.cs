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
    public class UserITests
    {
        private readonly string _connectionString = "server=localhost,1433;database=TestDb;" +
            "Integrated Security=false;Trusted_Connection=false;TrustServerCertificate=true;" +
            "User Id=sa;Password=pass1234PASS";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserIntegrationSuite")]
        [AllureSubSuite("Assert")]
        public void TestRegAndChangeProfile()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            string newPassword = "123456qwerty";
            var user = new User(context);

            // Act
            user.Register(email, password);
            var createdUser = user.GetCurrentUser(email);
            var hashedOldPassword = createdUser.Password;
            user.Update(new User()
            {
                Id = createdUser.Id,
                Password = newPassword
            });
            var updatedUser = user.GetCurrentUser(email);
            var hashedNewPassword = updatedUser.Password;

            // Assert
            Assert.That(hashedOldPassword, Is.Not.EqualTo(hashedNewPassword));

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserIntegrationSuite")]
        [AllureSubSuite("Assert")]
        public void TestRegAndLogin()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var user = new User(context);

            // Act
            user.Register(email, password);

            // Assert
            Assert.DoesNotThrow(() => user.Login(email, password));

            transaction.Rollback();
        }
    }
}
