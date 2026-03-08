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
    public class PlaneTests
    {
        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetAllPlanes()
        {
            // Arrange
            var mock = new Mock<IPlaneRepository<Plane>>();
            mock.Setup(repo => repo.ReadAll()).Returns(GetAllPlanesStub());
            var plane = new Plane(mock.Object);

            // Act
            List<Plane> planes = plane.GetAllPlanes().ToList<Plane>();

            // Assert
            Assert.That(planes.Count, Is.Not.Zero);
        }

        [Test, RandomOrder]
        [AllureTag("Regular")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Vladyslav Marchenko")]
        [AllureSuite("PlaneSuite")]
        [AllureSubSuite("Assert")]
        public void TestGetPlaneById()
        {
            // Arrange
            int flightId = 1;
            var mock = new Mock<IPlaneRepository<Plane>>();
            mock.Setup(repo => repo.Read(flightId)).Returns(GetPlaneByIdStub(flightId));
            var plane = new Plane(mock.Object) { Id = flightId };

            // Act
            var newPlane = plane.GetPlaneById();

            // Assert
            Assert.That(plane.Id, Is.EqualTo(newPlane.Id));
        }

        private static Plane GetPlaneByIdStub(int flightId) => new()
        { Id = flightId };

        private static List<Plane> GetAllPlanesStub() =>
            new List<Plane>() { new Plane() { Manufacturer = "manufacturer1", Model = "model1" },
                                new Plane() { Manufacturer = "manufacturer2", Model = "model2" },
                                new Plane() { Manufacturer = "manufacturer3", Model = "model3" },};
    }
}
