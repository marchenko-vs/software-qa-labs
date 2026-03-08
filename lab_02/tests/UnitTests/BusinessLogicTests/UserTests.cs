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
    public class UserTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestRegisterSuccess()
        {
            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadByEmail(email)).Returns(GetNonExistentUserByEmail());
            mock.Setup(repo => repo.Create(new User())).Callback(InsertStub);
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithPassword(password)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act
            user.Register(email, password);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(user.Email, Is.EqualTo(email));
                Assert.That(user.Password, Is.Not.EqualTo(password));
            });
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestRegisterFailure()
        {
            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadByEmail(email)).Returns(GetExistingUserByEmail(email));
            mock.Setup(repo => repo.Create(new User())).Callback(InsertStub);
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithPassword(password)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act and Assert
            Assert.Throws<ExistingUserException>(() => user.Register(email, password));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestLoginNotExists()
        {
            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadByEmail(email)).Returns(GetNonExistentUserByEmail());
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithPassword(password)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act and Assert
            Assert.Throws<NotExistingUserException>(() => user.Login(email, password));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestLoginIncorrectPassword()
        {
            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadByEmail(email)).Returns(GetExistingUserByEmail());
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithPassword(password)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act and Assert
            Assert.Throws<IncorrectPasswordException>(() => user.Login(email, password));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestChangeProfileLoggedOut()
        {
            // Arrange
            string email = "test@domain.com";
            string password = "qwerty123456";
            var singletonUser = SingletonUser.GetInstance(new User()
            { Email = email, Password = password });
            var mock = new Mock<IUserRepository<User>>();
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithPassword(password)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act and Assert
            Assert.That(() => user.ChangeProfile(new User()), Throws.Exception);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetCurrentUser()
        {
            // Arrange
            string email = "test@domain.com";
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadByEmail(email)).Returns(GetExistingUserByEmail(email));
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithEmail(email)
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act
            var newUser = user.GetCurrentUser(email);

            // Assert
            Assert.That(newUser.Email, Is.EqualTo(email));
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAllUsers()
        {
            // Arrange
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.ReadAll()).Returns(GetAllUsersStub());
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act
            List<User> users = user.GetAllUsers();

            // Assert
            Assert.That(users.Count, Is.Not.Zero);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestDeleteUser()
        {
            // Arrange
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.Delete(1)).Callback(DeleteStub);
            var user = new UserBuilder(mock.Object)
                .WithRole("client")
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act and Assert
            Assert.DoesNotThrow(() => user.DeleteUser());
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("UserSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetUserById()
        {
            // Arrange
            int userId = 1;
            var mock = new Mock<IUserRepository<User>>();
            mock.Setup(repo => repo.Read(userId)).Returns(GetUserByIdStub(userId));
            var user = new UserBuilder(mock.Object)
                .WithId(userId)
                .WithRole("client")
                .WithFirstName("FirstName")
                .WithLastName("LastName")
                .WithRegDate(DateTime.Today)
                .Build();

            // Act
            var newUser = user.GetById();

            // Assert
            Assert.That(user.Id, Is.EqualTo(newUser.Id));
        }

        private static User? GetNonExistentUserByEmail() => null;

        private static User? GetExistingUserByEmail() => new()
        { Email = "test@domain.com", Password = "fik23123k3k2k123k2k1llldsk123k21m2kk" };

        private static User GetUserByIdStub(int id) => new()
        { Id = id };

        private static User? VerifyStub() => null;

        private static User GetExistingUserByEmail(string email) => new()
        { Email = email };

        private static void InsertStub() { }

        private static void DeleteStub() { }

        private static List<User> GetAllUsersStub() =>
            new List<User>() { new User() { Email = "email1@domain.com", Password = "password1" },
                               new User() { Email = "email2@domain.com", Password = "password2" },
                               new User() { Email = "email3@domain.com", Password = "password3" },};
    }
}
