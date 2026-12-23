// <copyright file="UserRepository.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.Repositories.Auth.Interfaces;
using DaySummary.Data.DAL;
using DaySummary.Data.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace DaySummary.Application.Repositories.Auth
{
    public class UserRepository : IUserRepository
    {
        private readonly DaySummaryDb _db;

        public UserRepository(DaySummaryDb db)
        {
            _db = db;
        }

        public Task AddAsync(AppUser user)
        {
            _db.Users.Add(user);
            return Task.CompletedTask;
        }

        public Task<AppUser?> GetByIdentifierAsync(string identifier) =>
            _db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == identifier.ToUpper() || u.PhoneNumber == identifier);

        public Task<AppUser?> GetByIdAsync(string userId)
        {
            Guid userGuid = new(userId);
            return _db.Users.SingleOrDefaultAsync(u => u.Id == userGuid);
        }
    }
}
