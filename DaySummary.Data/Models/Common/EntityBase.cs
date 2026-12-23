// <copyright file="EntityBase.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

namespace DaySummary.Data.Models.Common
{
    public class EntityBase : ISoftDelete
    {
        public Guid Id { get; set; }

        public DateTime? DeletedAtUtc { get; set; }
    }
}
