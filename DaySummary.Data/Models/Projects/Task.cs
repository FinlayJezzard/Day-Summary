// <copyright file="Task.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;
using DaySummary.Data.Models.TimeTracking;

namespace DaySummary.Data.Models.Projects
{
    public class Task : AuditableEntry
    {
        public Guid ProjectId { get; set; }

        public required string Name { get; set; }

        public required string Description { get; set; }

        public int EstimatedHours { get; set; }

        public bool IsCompleted { get; set; }

        public virtual Project Project { get; set; }

        public virtual ICollection<Step> Steps { get; set; }

        public virtual ICollection<TimeEntry> TimeEntries { get; set; }
    }
}
