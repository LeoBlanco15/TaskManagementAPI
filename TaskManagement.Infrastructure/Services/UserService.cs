using Microsoft.Extensions.Logging;
using TaskManagement.Core.Constants;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<User> CreateUserAsync(string firstName, string lastName, string email, string password, UserRole role)
        {
            _logger.LogInformation("Creating user with email: {Email}", email);

            if (await _userRepository.EmailExistsAsync(email))
            {
                _logger.LogWarning("Email already exists: {Email}", email);
                throw new BadRequestException(ErrorMessages.EmailAlreadyExists);
            }

            var passwordHash = _passwordHasher.HashPassword(password);
            var user = User.Create(firstName, lastName, email, passwordHash, role);

            await _userRepository.AddAsync(user);
            _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);

            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            _logger.LogInformation("Fetching user with ID: {UserId}", id);
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            _logger.LogInformation("Fetching user with email: {Email}", email);
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            _logger.LogInformation("Fetching all users");
            return await _userRepository.GetAllAsync();
        }

        public async Task UpdateUserProfileAsync(int userId, string firstName, string lastName)
        {
            _logger.LogInformation("Updating profile for user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            user.UpdateProfile(firstName, lastName);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User profile updated successfully: {UserId}", userId);
        }

        public async Task UpdateUserEmailAsync(int userId, string email)
        {
            _logger.LogInformation("Updating email for user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            if (await _userRepository.EmailExistsAsync(email))
            {
                _logger.LogWarning("Email already exists: {Email}", email);
                throw new BadRequestException(ErrorMessages.EmailAlreadyExists);
            }

            user.UpdateEmail(email);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User email updated successfully: {UserId}", userId);
        }

        public async Task UpdateUserPasswordAsync(int userId, string currentPassword, string newPassword)
        {
            _logger.LogInformation("Updating password for user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            if (!_passwordHasher.VerifyPassword(currentPassword, user.PasswordHash))
            {
                _logger.LogWarning("Invalid current password for user: {UserId}", userId);
                throw new BadRequestException(ErrorMessages.InvalidCurrentPassword);
            }

            var newPasswordHash = _passwordHasher.HashPassword(newPassword);
            user.UpdatePassword(newPasswordHash);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User password updated successfully: {UserId}", userId);
        }

        public async Task ChangeUserRoleAsync(int userId, UserRole newRole)
        {
            _logger.LogInformation("Changing role for user ID: {UserId} to {NewRole}", userId, newRole);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            user.ChangeRole(newRole);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User role changed successfully: {UserId}", userId);
        }

        public async Task ActivateUserAsync(int userId)
        {
            _logger.LogInformation("Activating user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            user.Activate();
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User activated successfully: {UserId}", userId);
        }

        public async Task DeactivateUserAsync(int userId)
        {
            _logger.LogInformation("Deactivating user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            user.Deactivate();
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User deactivated successfully: {UserId}", userId);
        }

        public async Task DeleteUserAsync(int userId)
        {
            _logger.LogInformation("Deleting user ID: {UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            await _userRepository.DeleteAsync(user);
            _logger.LogInformation("User deleted successfully: {UserId}", userId);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }
    }
}