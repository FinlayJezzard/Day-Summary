// <copyright file="AppUser.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using Microsoft.AspNetCore.Identity;

namespace DaySummary.Data.Models.Auth
{
    public class AppUser : IdentityUser<Guid>
    {
        public DateTime CreatedAtUtc { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public virtual ICollection<OtpCode> OtpCodes { get; set; }
    }
}
