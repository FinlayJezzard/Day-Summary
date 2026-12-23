// <copyright file="AuditableEntry.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

namespace DaySummary.Data.Models.Common
{
    public abstract class AuditableEntry : EntityBase
    {
        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public Guid DeviceId { get; set; }

        public long SyncVersion { get; set; }
    }
}
