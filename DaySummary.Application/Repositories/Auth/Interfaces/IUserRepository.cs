// <copyright file="IUserRepository.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.Repositories.Auth.Interfaces
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByIdentifierAsync(string identifier);
        Task AddAsync(AppUser user);
        Task<AppUser?> GetByIdAsync(string userId);
    }
}
