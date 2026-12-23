// <copyright file="IntegrationTestBase.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary;
using DaySummary.Data.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DatSummary.Test
{
    [Category("Integration")]
    public abstract class IntegrationTestBase
    {
        protected DaySummaryDb DbContext { get; private set; } = null!;
        private IDbContextTransaction _transaction = null!;

        [SetUp]
        public async Task SetUp()
        {
            var options = new DbContextOptionsBuilder<DaySummaryDb>()
#if PostGres
                .UseNpgsql(DatabaseTestFixture.ConnectionString)
#elif SqlServer
                .UseSqlServer(DatabaseTestFixture.ConnectionString)
#endif
                .Options;

            DbContext = new DaySummaryDb(options);
            _transaction = await DbContext.Database.BeginTransactionAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await _transaction.RollbackAsync();
            await DbContext.DisposeAsync();
        }
    }
}
