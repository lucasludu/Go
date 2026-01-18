using Domain.Entities;
using FluentAssertions;
using Xunit;

namespace UnitTests.Domain.Entities
{
    public class DriverTests
    {
        [Fact]
        public void Constructor_Should_CreateDriver_With_DefaultValues()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            var name = "Juan Perez";
            var email = "juan@test.com";
            var phone = "123456789";

            // Act
            var driver = new Driver(driverId, name, email, phone);

            // Assert
            driver.Id.Should().Be(driverId);
            driver.FullName.Should().Be(name);
            driver.Email.Should().Be(email);

            // Verificamos las Reglas de Negocio por defecto
            driver.IsActive.Should().BeTrue("el conductor debe nacer activo para loguearse");
            driver.IsApproved.Should().BeFalse("el conductor no debe estar aprobado hasta que se revisen sus docs");
            driver.IsAvailable.Should().BeFalse();

            // Verificamos que las listas NO sean nulas (evita NullReferenceException)
            driver.Vehicles.Should().NotBeNull();
            driver.Vehicles.Should().BeEmpty();
            driver.Documents.Should().NotBeNull();
        }

        [Fact]
        public void AddVehicle_Should_AddVehicleToCollection()
        {
            // Arrange
            var driver = new Driver(Guid.NewGuid(), "Juan", "juan@t.com", "123");
            var vehicle = new Vehicle(driver.Id, "Toyota", "Corolla", 2020, "ABC-123", "Red");

            // Act
            driver.AddVehicle(vehicle);

            // Assert
            driver.Vehicles.Should().HaveCount(1);
            driver.Vehicles.First().Should().Be(vehicle);
        }

        [Fact]
        public void UpdateProfile_Should_ChangeProperties_Correctly()
        {
            // Arrange
            var driver = new Driver(Guid.NewGuid(), "Juan", "juan@t.com", "123");
            var newName = "Juan Updated";
            var newPhone = "999999999";

            // Act
            driver.UpdateProfile(newName, driver.Email, newPhone);

            // Assert
            driver.FullName.Should().Be(newName);
            driver.PhoneNumber.Should().Be(newPhone);
            // El email no cambió, debería seguir igual
            driver.Email.Should().Be("juan@t.com");
        }

        [Fact]
        public void SetApprovalStatus_Should_ApproveDriver_WhenTrue()
        {
            // Arrange
            var driver = new Driver(Guid.NewGuid(), "Juan", "juan@t.com", "123");

            // Verificamos que empieza en false
            driver.IsApproved.Should().BeFalse();

            // Act
            // Usamos el método que sí tienes en tu clase Driver
            driver.SetApprovalStatus(true);

            // Assert
            driver.IsApproved.Should().BeTrue("el conductor debería estar aprobado después de llamar al método con true");
        }

        [Fact]
        public void SetApprovalStatus_Should_DisapproveDriver_WhenFalse()
        {
            // Arrange: Creamos un driver y lo aprobamos primero
            var driver = new Driver(Guid.NewGuid(), "Juan", "juan@t.com", "123");
            driver.SetApprovalStatus(true);
            driver.IsApproved.Should().BeTrue();

            // Act: Ahora lo desaprobamos (ej. se venció el registro)
            driver.SetApprovalStatus(false);

            // Assert
            driver.IsApproved.Should().BeFalse();
        }
    }
}
