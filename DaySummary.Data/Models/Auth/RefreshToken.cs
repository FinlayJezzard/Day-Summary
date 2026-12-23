// <copyright file="RefreshToken.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Data.Models.Auth
{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string TokenHash { get; set; } = default!;

        public string UserId { get; set; } = default!;

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string? ReplacedByTokenHash { get; set; }

        public bool IsActive => RevokedAt is null && ExpiresAt > DateTime.UtcNow;
    }
}
