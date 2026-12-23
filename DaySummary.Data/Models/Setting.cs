// <copyright file="Setting.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Common;

namespace DaySummary.Data.Models
{
    public class Setting : AuditableEntry
    {
        public string Key { get; set; }

        public string Value { get; set; }
    }
}
