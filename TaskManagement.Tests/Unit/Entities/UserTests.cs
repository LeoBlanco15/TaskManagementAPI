using FluentAssertions;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Tests.Unit.Entities
{
    public class UserTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var firstName = "John";
            var lastName = "Doe";
            var email = "john.doe@example.com";
            var passwordHash = "hashedpassword123";
            var role = UserRole.Developer;

            // Act
            var user = User.Create(firstName, lastName, email, passwordHash, role);

            // Assert
            user.Should().NotBeNull();
            user.FirstName.Should().Be(firstName);
            user.LastName.Should().Be(lastName);
            user.Email.Should().Be(email);
            user.PasswordHash.Should().Be(passwordHash);
            user.Role.Should().Be(role);
            user.IsActive.Should().BeTrue();
        }

        [Theory]
        [InlineData("", "Doe", "john@example.com", "hash", UserRole.Developer)]
        [InlineData("John", "", "john@example.com", "hash", UserRole.Developer)]
        [InlineData("John", "Doe", "", "hash", UserRole.Developer)]
        [InlineData("John", "Doe", "john@example.com", "", UserRole.Developer)]
        public void Create_WithInvalidData_ShouldThrowArgumentException(
            string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            // Act
            Action act = () => User.Create(firstName, lastName, email, passwordHash, role);

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void UpdateProfile_WithValidData_ShouldUpdateUser()
        {
            // Arrange
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);
            var newFirstName = "Jane";
            var newLastName = "Smith";

            // Act
            user.UpdateProfile(newFirstName, newLastName);

            // Assert
            user.FirstName.Should().Be(newFirstName);
            user.LastName.Should().Be(newLastName);
        }

        [Fact]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);

            // Act
            user.Deactivate();

            // Assert
            user.IsActive.Should().BeFalse();
        }

        [Fact]
        public void Activate_ShouldSetIsActiveToTrue()
        {
            // Arrange
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);
            user.Deactivate();

            // Act
            user.Activate();

            // Assert
            user.IsActive.Should().BeTrue();
        }

        [Fact]
        public void GetFullName_ShouldReturnCombinedName()
        {
            // Arrange
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);

            // Act
            var fullName = user.GetFullName();

            // Assert
            fullName.Should().Be("John Doe");
        }
    }
}