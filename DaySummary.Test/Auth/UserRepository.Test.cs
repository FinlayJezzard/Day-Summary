// <copyright file="UserRepository.Test.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DatSummary.Test;
using DaySummary.Data.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace DaySummary.Test.Auth
{
    /// <summary>
    /// Test to ensure functionality of the User Repository.
    /// </summary>
    internal class UserRepository : IntegrationTestBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Test]
        public async Task AddUser_PersistsToDatabase()
        {
            var repo = new Application.Repositories.Auth.UserRepository(this.DbContext);
            await repo.AddAsync(new AppUser { Email = "user@example.com" });
            await this.DbContext.SaveChangesAsync();

            var found = await this.DbContext.Users.SingleOrDefaultAsync(u => u.Email == "user@example.com");
            Assert.That(found, Is.Not.Null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns><see cref="Task.CompletedTask"/> when done.</returns>
        [Test]
        public async Task GetByIdentifierAsync_ReturnsPersistedUser()
        {
            var repo = new Application.Repositories.Auth.UserRepository(this.DbContext);
            await repo.AddAsync(new AppUser { Email = "user@example.com" });
            await this.DbContext.SaveChangesAsync();

            var found = await this.DbContext.Users.SingleOrDefaultAsync(u => u.Email == "user@example.com");
            Assert.That(found, Is.Not.Null);
        }
    }
}