using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.Core.Constants;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Services;

namespace TaskManagement.Tests.Unit.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<ILogger<UserService>> _loggerMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _loggerMock = new Mock<ILogger<UserService>>();
            _userService = new UserService(_userRepositoryMock.Object, _passwordHasherMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task CreateUserAsync_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var firstName = "John";
            var lastName = "Doe";
            var email = "john.doe@example.com";
            var password = "Password123!";
            var role = UserRole.Developer;
            var passwordHash = "hashedpassword";

            _userRepositoryMock.Setup(x => x.EmailExistsAsync(email))
                .ReturnsAsync(false);

            _passwordHasherMock.Setup(x => x.HashPassword(password))
                .Returns(passwordHash);

            _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _userService.CreateUserAsync(firstName, lastName, email, password, role);

            // Assert
            result.Should().NotBeNull();
            result.FirstName.Should().Be(firstName);
            result.LastName.Should().Be(lastName);
            result.Email.Should().Be(email);
            result.Role.Should().Be(role);

            _userRepositoryMock.Verify(x => x.EmailExistsAsync(email), Times.Once);
            _passwordHasherMock.Verify(x => x.HashPassword(password), Times.Once);
            _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task CreateUserAsync_WithExistingEmail_ShouldThrowBadRequestException()
        {
            // Arrange
            var email = "existing@example.com";
            _userRepositoryMock.Setup(x => x.EmailExistsAsync(email))
                .ReturnsAsync(true);

            // Act
            Func<Task> act = async () => await _userService.CreateUserAsync(
                "John", "Doe", email, "Password123!", UserRole.Developer);

            // Assert
            await act.Should().ThrowAsync<BadRequestException>()
                .WithMessage(ErrorMessages.EmailAlreadyExists);

            _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task GetUserByIdAsync_WithExistingUser_ShouldReturnUser()
        {
            // Arrange
            var userId = 1;
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);

            _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.GetUserByIdAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(user);
            _userRepositoryMock.Verify(x => x.GetByIdAsync(userId), Times.Once);
        }

        [Fact]
        public async Task DeleteUserAsync_WithExistingUser_ShouldDeleteUser()
        {
            // Arrange
            var userId = 1;
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);

            _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _userRepositoryMock.Setup(x => x.DeleteAsync(user))
                .Returns(Task.CompletedTask);

            // Act
            await _userService.DeleteUserAsync(userId);

            // Assert
            _userRepositoryMock.Verify(x => x.GetByIdAsync(userId), Times.Once);
            _userRepositoryMock.Verify(x => x.DeleteAsync(user), Times.Once);
        }

        [Fact]
        public async Task DeleteUserAsync_WithNonExistingUser_ShouldThrowNotFoundException()
        {
            // Arrange
            var userId = 999;
            _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act
            Func<Task> act = async () => await _userService.DeleteUserAsync(userId);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage(ErrorMessages.UserNotFound);

            _userRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUserPasswordAsync_WithCorrectCurrentPassword_ShouldUpdatePassword()
        {
            // Arrange
            var userId = 1;
            var currentPassword = "OldPassword123!";
            var newPassword = "NewPassword123!";
            var user = User.Create("John", "Doe", "john@example.com", "oldhash", UserRole.Developer);

            _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _passwordHasherMock.Setup(x => x.VerifyPassword(currentPassword, "oldhash"))
                .Returns(true);

            _passwordHasherMock.Setup(x => x.HashPassword(newPassword))
                .Returns("newhash");

            _userRepositoryMock.Setup(x => x.UpdateAsync(user))
                .Returns(Task.CompletedTask);

            // Act
            await _userService.UpdateUserPasswordAsync(userId, currentPassword, newPassword);

            // Assert
            _passwordHasherMock.Verify(x => x.VerifyPassword(currentPassword, "oldhash"), Times.Once);
            _passwordHasherMock.Verify(x => x.HashPassword(newPassword), Times.Once);
            _userRepositoryMock.Verify(x => x.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task UpdateUserPasswordAsync_WithIncorrectCurrentPassword_ShouldThrowBadRequestException()
        {
            // Arrange
            var userId = 1;
            var currentPassword = "WrongPassword";
            var newPassword = "NewPassword123!";
            var user = User.Create("John", "Doe", "john@example.com", "hash", UserRole.Developer);

            _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _passwordHasherMock.Setup(x => x.VerifyPassword(currentPassword, "hash"))
                .Returns(false);

            // Act
            Func<Task> act = async () => await _userService.UpdateUserPasswordAsync(userId, currentPassword, newPassword);

            // Assert
            await act.Should().ThrowAsync<BadRequestException>()
                .WithMessage(ErrorMessages.InvalidCurrentPassword);

            _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        }
    }
}