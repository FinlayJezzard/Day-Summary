// <copyright file="TimeEntry.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;
using DaySummary.Data.Models.Projects;

namespace DaySummary.Data.Models.TimeTracking
{
    public class TimeEntry : AuditableEntry
    {
        public Guid ProjectId { get; set; }

        public Guid? TaskId { get; set; }

        public DateTime StartUtc { get; set; }

        public DateTime EndUtc { get; set; }

        public long DurationInSeconds { get; set; }

        public string Notes { get; set; }

        public bool IsBillable { get; set; }

        public virtual Project Project { get; set; }

        public virtual Projects.Task? Task { get; set; }
    }
}
