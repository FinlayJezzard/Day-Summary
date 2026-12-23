// <copyright file="Expense.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models.Expenses
{
    public class Expense : AuditableEntry
    {
        public Guid CategoryId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public string Description { get; set; }

        public DateTime ExpenseDate { get; set; }

        public string ReceiptPath { get; set; }

        public string PaymentMethod { get; set; }

        public virtual ExpenseCategory Category { get; set; }
    }
}
