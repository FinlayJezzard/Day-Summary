// <copyright file="ExpenseCategory.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Expenses
{
    public class ExpenseCategory : EntityBase
    {
        public string Name { get; set; }

        public string Colour { get; set; }

        public byte[] Icon { get; set; }

        public virtual ICollection<Expense> Expenses { get; set; }

        public virtual ICollection<Budget> Budgets { get; set; }
    }
}
