// <copyright file="OtpCode.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

namespace DaySummary.Data.Models.Auth
{
    public class OtpCode
    {
        public Guid Id { get; set; }

        required public Guid UserId { get; set; }

        required public string CodeHash { get; set; }

        required public DateTime ExpiresAtUtc { get; set; }

        public int AttemptCount { get; set; } = 0;

        required public bool IsUsed { get; set; }

        required public string DeliveryChannel { get; set; }

        public virtual AppUser User { get; set; }
    }
}
