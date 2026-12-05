using HelpDeskPro.Core.DTOs.User;
using HelpDeskPro.Core.Entities;
using HelpDeskPro.Core.Interfaces;
using HelpDeskPro.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Infrastructure.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepo;

        private readonly IPasswordHasher<User> _passwordHasher;

        private readonly IJwtTokenService _jwtTokenService;

        public UserService(IUserRepository userRepo, IPasswordHasher<User> passwordHasher, IJwtTokenService jwtTokenService)
          {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }


        public async Task<UserResponseDto> RegisterUserAsync(RegisterUserRequest req)
        {
            try
            {
                var existingUser = await _userRepo.GetUserByEmailAsync(req.Email);

                if (existingUser != null)
                {
                    throw new InvalidOperationException(
                        "Email address is already registered.");
                }

                // Create user
                var user = new User
                {
                    FullName = req.FullName,
                    Email = req.Email.Trim().ToLowerInvariant(),
                    RoleId = 3, // Employee
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                // Hash password
                user.PasswordHash =
                    _passwordHasher.HashPassword(user, req.Password);

                // Save user
                var createdUser =
                    await _userRepo.CreateUserAsync(user);

                return new UserResponseDto
                {
                    UserId = createdUser.UserId,
                    FullName = createdUser.FullName,
                    Email = createdUser.Email,
                    RoleName = "Employee",
                    IsActive = createdUser.IsActive,
                    CreatedAt = createdUser.CreatedAt
                };
            }
            catch(InvalidOperationException)
            {
                throw;
            }
            catch(Exception ex)
            {
                throw new Exception("An error occured while registering the user",ex);
            }
        }


        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepo.GetAllUsersAsync();

                return users.Select(user => new UserResponseDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    RoleName = user.Role.RoleName,
                    CreatedAt = user.CreatedAt,
                    IsActive = user.IsActive 
                });
            }
            catch(Exception ex)
            {
                throw new Exception("An error occured while get all the users",ex);
            }
        }


        public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
        {
            try
            {
                var user = await _userRepo.GetUserByIdAsync(userId);

                if (user == null)
                    return null;

                return new UserResponseDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    RoleName = user.Role.RoleName,
                    CreatedAt = user.CreatedAt,
                    IsActive = user.IsActive
                };
            }
            catch(Exception ex)
            {
                throw new Exception("An error occured while fetch the specific data",ex);
            }
        }

        // =====================================
        // UPDATE USER
        // =====================================
        public async Task<bool> UpdateUserAsync(
            int userId,
            UpdateUserRequest req)
        {
            try
            {
                var user = await _userRepo.GetUserByIdAsync(userId);

                if (user == null)
                    return false;

                req.Email = req.Email.Trim().ToLowerInvariant();
                req.FullName = req.FullName.Trim();

                var existingUser =
                    await _userRepo.GetUserByEmailAsync(req.Email);

                if (existingUser != null &&
                    existingUser.UserId != userId)
                {
                    throw new InvalidOperationException("Email address is alreaddy registered");
                }

                //assigned them to userrepo
                user.FullName = req.FullName;
                user.Email = req.Email;


                return await _userRepo.UpdateUserAsync(user);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "An error occurred while updating the user.", ex);
            }
        }

        // =====================================
        // DEACTIVATE USER
        // =====================================
        public async Task<bool> DeactivateUserAsync(int userId)
        {
            try
            {
                return await _userRepo.DeactivateUserAsync(userId);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "An error occurred while deactivating the user.", ex);
            }
        }

        public async Task<LoginResponseDto> LoginUserAsync(LoginRequest req)
        {
            try
            {
                //find user by email
                var user = await _userRepo.GetUserByEmailAsync(req.Email.Trim().ToLowerInvariant());
                

                if(user == null || !user.IsActive)
                {
                    throw new InvalidOperationException("Invalid email or password");
                }

                var passwordresult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
                if(passwordresult == PasswordVerificationResult.Failed)
                {
                    throw new InvalidOperationException("Invalid email or password.");
                }

                // Generate JWT token
                var token = _jwtTokenService.GenerateToken(user);

                // 4. Return user information
                return new LoginResponseDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    RoleName = user.Role.RoleName,
                    Token = token
                };
            }
            catch(InvalidOperationException)
            {
                throw;
            }
            catch(Exception ex)
            {
                throw new Exception("An error occurred while logging in.", ex);

            }
        }




    }
}
