// <copyright file="TokenService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

//namespace DaySummary.Application.API.Auth
//{
//    public class TokenService : ITokenService
//    {
//        private readonly IConfiguration _config;

//        public TokenService(IConfiguration config) => _config = config;

//        public string CreatePendingToken(Guid userId)
//        {
//            var claims = new[]
//            {
//                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
//                new Claim("purpose", "otp-pending")
//            };
//            return BuildToken(claims, TimeSpan.FromMinutes(10));
//        }

//        public Guid? ValidatePendingToken(string token)
//        {
//            var principal = ValidateToken(token);
//            var purpose = principal?.FindFirst("purpose")?.Value;
//            if (purpose != "otp-pending")
//            {
//                return null;
//            }

//            return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToGuidOrDefault();
//        }

//        public string CreateAccessToken(Guid userId)
//        {
//            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
//            return BuildToken(claims, TimeSpan.FromHours(1));
//        }

//        private string BuildToken(IEnumerable<Claim> claims, TimeSpan lifetime)
//        {
//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(
//                issuer: _config["Jwt:Issuer"],
//                audience: _config["Jwt:Audience"],
//                claims: claims,
//                expires: DateTime.UtcNow.Add(lifetime),
//                signingCredentials: creds);

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }

//        private ClaimsPrincipal? ValidateToken(string token)
//        {
//            var handler = new JwtSecurityTokenHandler();
//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
//            try
//            {
//                return handler.ValidateToken(token, new TokenValidationParameters
//                {
//                    ValidateIssuerSigningKey = true,
//                    IssuerSigningKey = key,
//                    ValidateIssuer = true,
//                    ValidIssuer = _config["Jwt:Issuer"],
//                    ValidateAudience = true,
//                    ValidAudience = _config["Jwt:Audience"],
//                    ClockSkew = TimeSpan.FromSeconds(30)
//                }, out _);
//            }
//            catch
//            {
//                return null;
//            }
//        }
//    }
//}
// Services/TokenService.cs
using DaySummary.Application.API.Auth.Interfaces;
using DaySummary.Data.DAL;
using DaySummary.Data.Models.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace DaySummary.Application.API.Auth
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly DaySummaryDb _db;

        public TokenService(IConfiguration config, DaySummaryDb db)
        {
            _config = config;
            _db = db;
        }

        public string CreateAccessToken(string userId, string? email, string? phoneNumber)
        {
            if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(phoneNumber))
            {
                throw new Exception("Either email or phone number must be provided.");
            }

            List<Claim> claims = [
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ];

            if (!string.IsNullOrEmpty(email))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Email, email));
            }

            if (!string.IsNullOrEmpty(phoneNumber))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.PhoneNumber, phoneNumber));
            }

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_config["Jwt:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10), // short-lived
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Raw refresh token (sent to client) + its hash (stored in DB)
        public (string raw, string hash) CreateRefreshToken()
        {
            var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var hash = HashToken(raw);
            return (raw, hash);
        }

        public string HashToken(string raw)
        {
            var bytes = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
        }

        public async Task<RefreshToken> StoreRefreshTokenAsync(string userId, string hash)
        {
            var entity = new RefreshToken
            {
                UserId = userId,
                TokenHash = hash,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
            _db.RefreshTokens.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshToken(string hash)
        {
            return await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        }
    }
}