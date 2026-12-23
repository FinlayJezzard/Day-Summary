// <copyright file="UserService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.API.Auth.Interfaces;
using DaySummary.Application.Repositories.Auth.Interfaces;
using DaySummary.Data.DAL;
using DaySummary.Data.Models.Auth;
using DaySummary.Domain.Auth;

namespace DaySummary.Application.API.Auth
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AppUser?> GetByEmailOrPhoneAsync(RequestOtpDto identifier)
        {
            string normalized = Normalize(identifier.Identifier);

            return await _userRepository.GetByIdentifierAsync(normalized);
        }

        public async Task<AppUser> GetOrCreateAsync(RequestOtpDto requestOtp)
        {
            if (string.IsNullOrEmpty(requestOtp.Identifier))
            {
                throw new ArgumentException("Identifier must be provided.");
            }

            var existing = await GetByEmailOrPhoneAsync(requestOtp);
            if (existing is not null)
            {
                return existing;
            }

            bool isEmail = !string.IsNullOrEmpty(requestOtp.Identifier);

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = isEmail ? Normalize(requestOtp.Identifier) : null,
                NormalizedEmail = isEmail ? Normalize(requestOtp.Identifier).ToUpper() : null,
                UserName = isEmail ? Normalize(requestOtp.Identifier) : Normalize(requestOtp.Identifier),
                NormalizedUserName = isEmail ? Normalize(requestOtp.Identifier).ToUpper() : Normalize(requestOtp.Identifier),
                PhoneNumber = isEmail ? null : Normalize(requestOtp.Identifier),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            return user;
        }

        public async Task<AppUser?> FindAsync(string userId)
        {
            return await this._userRepository.GetByIdAsync(userId);
        }

        private static string Normalize(string identifier)
        {
            string trimmed = identifier.Trim();
            return trimmed.Contains('@')
                ? trimmed.ToLowerInvariant()
                : NormalizePhone(trimmed);
        }

        private static string NormalizePhone(string phone)
        {
            // strip formatting characters; adjust to match how you store numbers
            string digitsOnly = new(phone.Where(char.IsDigit).ToArray());
            return phone.StartsWith("+") ? $"+{digitsOnly}" : digitsOnly;
        }
    }
}
