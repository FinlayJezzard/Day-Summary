// <copyright file="LoggingConfigs.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

namespace DaySummary.Service.Configs
{
    /// <summary>
    /// Provides extension methods for configuring logging services in the application.
    /// </summary>
    public static class LoggingServices
    {
        /// <summary>
        /// Adds logging services to the service collection based on the application's configuration.
        /// </summary>
        /// <param name="builder">The host application builder.</param>
        public static void AddDaySummaryLogging(this HostApplicationBuilder builder)
        {
            IConfiguration configuration = builder.Configuration;

            // foreach (Provider)
            // {

            // }
        }
    }
}
