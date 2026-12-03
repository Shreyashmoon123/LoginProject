using Login.Application.DTOs.Auth;
using Login.Application.Interfaces.Repositories;
using Login.Application.Interfaces.Services;
using Login.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Login.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterResponseDto> RegisterAsync(
            RegisterRequestDto request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var existingUser = await _userRepository.GetByEmailAsync(email);

            if (existingUser != null)
            {
                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "Email is already registered."
                };
            }

            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password
            );

            await _userRepository.AddAsync(user);

            return new RegisterResponseDto
            {
                Success = true,
                Message = "Registration successful."
            };
        }

        public async Task<LoginResponseDto> LoginAsync(
            LoginRequestDto request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !user.IsActive)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            return new LoginResponseDto
            {
                Success = true,
                Message = "Login successful.",
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email
            };
        }
    }
}