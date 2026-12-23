// <copyright file="DaySummaryDb.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models;
using DaySummary.Data.Models.Attachments;
using DaySummary.Data.Models.Auth;
using DaySummary.Data.Models.Expenses;
using DaySummary.Data.Models.Projects;
using DaySummary.Data.Models.Sync;
using DaySummary.Data.Models.TimeTracking;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DaySummary.Data.DAL
{
    /// <summary>
    /// Represents the database context for the DaySummary application, providing access to the underlying database and managing entity sets for various models.
    /// </summary>
    public class DaySummaryDb : IdentityDbContext<AppUser, AppRole, Guid>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DaySummaryDb"/> class with the specified options.
        /// </summary>
        /// <param name="options">The options for the context.</param>
        public DaySummaryDb(DbContextOptions<DaySummaryDb> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<TimeEntry> TestEntities { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Budget> Budgets { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Attachment> Attachments { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Expense> Expenses { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Project> Projects { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Models.Projects.Task> Tasks { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<SyncQueue> SyncQueues { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<Setting> Settings { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<OtpCode> OtpCodes { get; set; }

        /// <summary>
        /// Gets or sets the collection of settings in the database context.
        /// </summary>
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        /// <summary>
        /// Configures the model for the context by applying entity and relationship mappings using the specified model
        /// builder.
        /// </summary>
        /// <remarks>Override this method to customize the model configuration for the context. Call the
        /// base implementation to ensure default configurations are applied.</remarks>
        /// <param name="modelBuilder">The builder used to construct the model for the context. Provides configuration for entity types,
        /// relationships, and database schema.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
