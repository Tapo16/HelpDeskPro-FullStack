using HelpDeskPro.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
namespace HelpDeskPro.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string  email);

        Task<User?> GetUserByIdAsync(int userId);

        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<User> CreateUserAsync(User user);

        Task<bool> UpdateUserAsync(User user);

        Task<bool> DeactivateUserAsync(int userId);
    }
}