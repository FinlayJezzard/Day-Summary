// <copyright file="DaySummaryDesignTimeFactory.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DaySummary.Data.DAL
{
    /// <summary>
    /// Represents a design-time factory for creating instances of the <see cref="DaySummaryDb"/> context.
    /// </summary>
    public class DaySummaryDesignTimeFactory : IDesignTimeDbContextFactory<DaySummaryDb>
    {
        private readonly IConfiguration configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="DaySummaryDesignTimeFactory"/> class.
        /// </summary>
        public DaySummaryDesignTimeFactory()
        {
            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
#if Test
                .SetBasePath(Path.Combine(new DirectoryInfo(System.IO.Directory.GetCurrentDirectory()).Parent!.FullName, "DaySummary.Test"))
#elif Service
                .SetBasePath(Path.Combine(new DirectoryInfo(System.IO.Directory.GetCurrentDirectory()).Parent!.FullName, "DaySummary.Service"))
#else
                .SetBasePath(Path.Combine(new DirectoryInfo(System.IO.Directory.GetCurrentDirectory()).Parent!.FullName, "DaySummary.API"))
#endif
                .AddJsonFile("appsettings.json");

#if DEBUG || DEBUG_POSTGRES || DEBUG_SQLSERVER
            configBuilder.AddJsonFile("appsettings.Development.json");
            configBuilder.AddUserSecrets<DaySummaryDesignTimeFactory>();
#else
            configBuilder.AddJsonFile("appsettings.Production.json");
#endif
            this.configuration = configBuilder.Build();
        }

        /// <inheritdoc/>
        public DaySummaryDb CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<DaySummaryDb> optionsBuilder = new ();
#if PostGres
            optionsBuilder.UseNpgsql(
                this.configuration.GetConnectionString("DefaultPostGresConnection"),
                psg => psg.MigrationsAssembly("DaySummary.Data.Migrations.PostGres"));
#elif SqlServer
            optionsBuilder.UseSqlServer(
                this.configuration.GetConnectionString("DefaultSqlServerConnection"),
                psg => psg.MigrationsAssembly("DaySummary.Data.Migrations.SqlServer"));
#endif
            return new DaySummaryDb(optionsBuilder.Options);
        }
    }
}
