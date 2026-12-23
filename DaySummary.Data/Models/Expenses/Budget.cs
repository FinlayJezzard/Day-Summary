// <copyright file="Budget.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Expenses
{
    public class Budget : AuditableEntry
    {
        public Guid CategoryId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public long Limit { get; set; }

        public virtual ExpenseCategory Category { get; set; }
    }
}
