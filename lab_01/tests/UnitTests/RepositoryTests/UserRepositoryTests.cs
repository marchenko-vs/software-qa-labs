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
    public class UserRepositoryTests
    {
        private readonly string _connectionString = "server=localhost;database=TestDb;" +
            "Integrated Security=true; Trusted_Connection=true;TrustServerCertificate=true;";

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadByEmail()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user);
            repo.Save();
            var createdUser = repo.ReadByEmail("test@domain.com");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(createdUser.Id, Is.Not.Zero);
                Assert.That(createdUser.Email, Is.EqualTo(user.Email));
                Assert.That(createdUser.Password, Is.EqualTo(user.Password));
                Assert.That(createdUser.Role, Is.EqualTo(user.Role));
                Assert.That(createdUser.FirstName, Is.EqualTo(user.FirstName));
                Assert.That(createdUser.LastName, Is.EqualTo(user.LastName));
            });

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutRole()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test@gmail.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole(null!)
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            repo.Create(user);

            // Act and Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutEmail()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail(null!)
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            repo.Create(user);

            // Act and Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateWithoutPassword()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test@gmail.com")
                                        .WithPassword(null!)
                                        .WithRole("клиент")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            repo.Create(user);

            // Act and Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestRead()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test1@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user);
            repo.Save();
            var tmpUser = repo.ReadByEmail("test1@domain.com");
            var createdUser = repo.Read(tmpUser.Id);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(createdUser.Id, Is.Not.Zero);
                Assert.That(createdUser.Email, Is.EqualTo(user.Email));
                Assert.That(createdUser.Password, Is.EqualTo(user.Password));
                Assert.That(createdUser.Role, Is.EqualTo(user.Role));
                Assert.That(createdUser.FirstName, Is.EqualTo(user.FirstName));
                Assert.That(createdUser.LastName, Is.EqualTo(user.LastName));
            });

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestReadAll()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);

            var user1 = new UserBuilder(repo).WithEmail("test1@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();
            var user2 = new UserBuilder(repo).WithEmail("test2@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();
            var user3 = new UserBuilder(repo).WithEmail("test3@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user1);
            repo.Create(user2);
            repo.Create(user3);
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
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestCreateExistingUser()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);

            var user1 = new UserBuilder(repo).WithEmail("test@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();
            var user2 = new UserBuilder(repo).WithEmail("test@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user1);
            repo.Create(user2);

            // Assert
            Assert.That(() => repo.Save(), Throws.Exception);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestDelete()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user);
            repo.Save();
            var createdUser = repo.ReadByEmail("test@domain.com");
            repo.Delete(createdUser.Id);
            repo.Save();
            var nullUser = repo.ReadByEmail("test@domain.com");

            // Assert
            Assert.That(nullUser, Is.Null);

            transaction.Rollback();
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserRepositorySuite")]
        [AllureSubSuite("Assert")]
        public void TestUpdate()
        {
            var options = new DbContextOptionsBuilder<BlitzFlugContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new BlitzFlugContext(options);
            using var transaction = context.Database.BeginTransaction();

            // Arrange
            IUserRepository<User> repo = new UserRepository(context);
            var user = new UserBuilder(repo).WithEmail("test@domain.com")
                                        .WithPassword("askodkasd1mwd1okwmk1o1")
                                        .WithRole("client")
                                        .WithFirstName("Name")
                                        .WithLastName("Last name").Build();

            // Act
            repo.Create(user);
            repo.Save();
            var createdUser = repo.ReadByEmail("test@domain.com");
            createdUser.FirstName = "Updated name";
            repo.Update(createdUser);
            repo.Save();
            var updatedUser = repo.ReadByEmail("test@domain.com");

            // Assert
            Assert.That(updatedUser.FirstName, Is.EqualTo(createdUser.FirstName));

            transaction.Rollback();
        }
    }
}
