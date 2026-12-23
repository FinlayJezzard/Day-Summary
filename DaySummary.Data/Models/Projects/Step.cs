// <copyright file="Step.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Projects
{
    public class Step : AuditableEntry
    {
        public Guid StepId { get; set; }

        public Guid TaskId { get; set; }

        public required string Name { get; set; }

        public required string Description { get; set; }

        public int Order { get; set; }

        public bool IsCompleted { get; set; }

        public virtual Task Task { get; set; }
    }
}
