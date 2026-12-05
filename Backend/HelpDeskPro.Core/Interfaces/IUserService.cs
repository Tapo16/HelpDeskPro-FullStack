using HelpDeskPro.Core.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterUserAsync(RegisterUserRequest request);
        //Get All Users
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
        // Get user by ID
        Task<UserResponseDto?> GetUserByIdAsync(int userId);
        // Update user
        Task<bool> UpdateUserAsync(
            int userId,
            UpdateUserRequest request);
        // Deactivate user
        Task<bool> DeactivateUserAsync(int userId);

        Task<LoginResponseDto> LoginUserAsync(LoginRequest req);



    }
}