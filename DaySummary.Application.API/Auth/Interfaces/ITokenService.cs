// <copyright file="ITokenService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Auth;

namespace DaySummary.Application.API.Auth.Interfaces
{
    public interface ITokenService
    {
        string CreateAccessToken(string userId, string email, string phoneNumber);

        (string raw, string hash) CreateRefreshToken();

        string HashToken(string raw);

        Task<RefreshToken> StoreRefreshTokenAsync(string userId, string hash);

        Task SaveChangesAsync();

        Task<RefreshToken?> GetRefreshToken(string hash);
    }
}