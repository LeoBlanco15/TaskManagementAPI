using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Interfaces
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(string firstName, string lastName, string email, string password, UserRole role);
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task UpdateUserProfileAsync(int userId, string firstName, string lastName);
        Task UpdateUserEmailAsync(int userId, string email);
        Task UpdateUserPasswordAsync(int userId, string currentPassword, string newPassword);
        Task ChangeUserRoleAsync(int userId, UserRole newRole);
        Task ActivateUserAsync(int userId);
        Task DeactivateUserAsync(int userId);
        Task DeleteUserAsync(int userId);
        Task<bool> EmailExistsAsync(string email);
    }
}