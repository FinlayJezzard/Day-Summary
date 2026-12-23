// <copyright file="SyncQueue.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Sync
{
    public class SyncQueue : AuditableEntry
    {
        public string EntityTableName { get; set; }

        public Guid EntityId { get; set; }

        public string Operation { get; set; }

        public DateTime QueuedAt { get; set; }

        public int RetryCount { get; set; }
    }
}
