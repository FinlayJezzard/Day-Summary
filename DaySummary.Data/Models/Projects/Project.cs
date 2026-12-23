// <copyright file="Project.cs" company="YourCompany">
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
    public class Project : AuditableEntry
    {
        public required string Name { get; set; }

        public required string Description { get; set; }

        public required string Colour { get; set; }

        public bool IsArchived { get; set; }

        public virtual ICollection<Task> Tasks { get; set; }

        public virtual ICollection<Step> Steps { get; set; }

        public virtual ICollection<TimeEntry> TimeEntries { get; set; }
    }
}
