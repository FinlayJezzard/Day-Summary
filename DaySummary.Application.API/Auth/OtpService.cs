// <copyright file="OtpService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.API.Auth.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders.Interfaces;
using DaySummary.Application.Repositories.Auth.Interfaces;
using DaySummary.Data.Models.Auth;
using System.Security.Cryptography;
using System.Text;

namespace DaySummary.Application.API.Auth
{
    public class OtpService : IOtpService
    {
        private const int CodeLength = 6;
        private const int ExpiryMinutes = 5;
        private const int MaxAttempts = 5;

        private readonly IOtpRepository _otpRepository;
        private readonly IAuthSenderResolver _2FAResolver;

        public OtpService(IOtpRepository db, IAuthSenderResolver resolver)
        {
            _otpRepository = db;
            _2FAResolver = resolver;
        }

        public async Task<string> GenerateAndSendAsync(Guid userId, string identifier)
        {
            // Invalidate previous unused codes for this user
            var previous = _otpRepository.GetUnusedOtpCode(userId);
            _otpRepository.RemoveRange(previous);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var hash = HashCode(code, userId.ToString());

            await _otpRepository.AddAsync(new OtpCode
            {
                UserId = userId,
                CodeHash = hash,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(ExpiryMinutes),
                AttemptCount = 0,
                IsUsed = false,
                DeliveryChannel = "email",
                
            });

            IAuthSender authSender = _2FAResolver.Resolve(identifier);
            await authSender.SendAsync(identifier, $"Your code is {code}");

            return "sent";
        }

        public async Task<bool> VerifyAsync(Guid userId, string code)
        {
            OtpCode? otp = await _otpRepository.GetLatestCodeAsync(userId);

            if (otp is null || otp.ExpiresAtUtc < DateTime.UtcNow)
            {
                return false;
            }

            if (otp.AttemptCount >= MaxAttempts)
            {
                return false;
            }

            otp.AttemptCount++;
            var hash = HashCode(code, userId.ToString());

            if (hash != otp.CodeHash)
            {
                await _otpRepository.SaveChangesAsync();
                return false;
            }

            otp.IsUsed = true;
            await _otpRepository.SaveChangesAsync();
            return true;
        }

        private static string HashCode(string code, string userId)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes($"{code}:{userId}:{ConfigSalt}");
            return Convert.ToHexString(sha.ComputeHash(bytes));
        }

        private const string ConfigSalt = "put-a-real-secret-here-from-config";
    }
}
