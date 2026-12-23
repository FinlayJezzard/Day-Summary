// <copyright file="IUserService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Auth;
using DaySummary.Domain.Auth;

namespace DaySummary.Application.API.Auth.Interfaces
{
    public interface IUserService
    {
        Task<AppUser?> GetByEmailOrPhoneAsync(RequestOtpDto identifier);
        Task<AppUser> GetOrCreateAsync(RequestOtpDto identifier);
        Task<AppUser?> FindAsync(string identifier);
    }
}
