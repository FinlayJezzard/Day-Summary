// <copyright file="DatabaseConfigs.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.DAL;
using Microsoft.EntityFrameworkCore;

namespace DaySummary.Service.Configs
{
    /// <summary>
    /// Provides extension methods for configuring database services in the application.
    /// </summary>
    public static class DatabaseConfigs
    {
        /// <summary>
        /// Adds the DaySummaryDb context to the service collection with PostgreSQL configuration.
        /// </summary>
        /// <param name="builder">The web application builder.</param>
        /// <exception cref="InvalidOperationException">Thrown when the default connection string is not found.</exception>
        public static void AddDaySummaryDbContext(this HostApplicationBuilder builder)
        {
            IConfiguration configuration = builder.Configuration;

            builder.Services.AddDbContext<DaySummaryDb>(options =>
            {
#if PostGres
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultPostGresConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultPostGresConnection' not found."));
#elif SqlServer
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultSqlServerConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultSqlServerConnection' not found."));
#endif
            });
        }
    }
}
