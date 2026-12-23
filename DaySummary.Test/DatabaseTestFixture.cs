// <copyright file="DatabaseTestFixture.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.DAL;
using DotNet.Testcontainers.Containers;
using Microsoft.EntityFrameworkCore;

#if SqlServer
using Testcontainers.MsSql;
#elif PostGres
using Testcontainers.PostgreSql;
#endif

namespace DaySummary
{
    [SetUpFixture]
    public class DatabaseTestFixture
    {
        public static IDatabaseContainer Container { get; private set; } = null!;
        public static string ConnectionString => Container.GetConnectionString();

        [OneTimeSetUp]
        public async Task RunBeforeAnyTests()
        {
#if PostGres
            Container = new PostgreSqlBuilder(image: "postgres:16-alpine")
                .WithDatabase("DaySummaryDb")
                .WithUsername("postgres")
                .WithPassword("Password1()")
                .Build();
#elif SqlServer
            Container = new MsSqlBuilder(image: "mcr.microsoft.com/mssql/server:2022-latest")
                .WithDatabase("DaySummaryDb")
                .WithPassword("Password1()")
                .Build();
#endif

            await Container.StartAsync();

            var options = new DbContextOptionsBuilder<DaySummaryDb>()
#if PostGres
            .UseNpgsql(
                ConnectionString,
                psg => psg.MigrationsAssembly("DaySummary.Data.Migrations.PostGres"))
#elif SqlServer
            .UseSqlServer(
                ConnectionString,
                psg => psg.MigrationsAssembly("DaySummary.Data.Migrations.SqlServer"))
#endif
                .Options;

            await using var ctx = new DaySummaryDb(options);
            await ctx.Database.MigrateAsync();
        }

        [OneTimeTearDown]
        public async Task RunAfterAllTests()
        {
            await Container.DisposeAsync();
        }
    }
}
