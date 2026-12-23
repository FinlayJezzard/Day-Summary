// <copyright file="IOtpRepository.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Data.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.Repositories.Auth.Interfaces
{
    public interface IOtpRepository
    {
        IEnumerable<OtpCode> GetUnusedOtpCode(Guid userId);
        void RemoveRange(params IEnumerable<OtpCode> codes);
        Task AddAsync(OtpCode code);
        Task<OtpCode?> GetLatestCodeAsync(Guid userId);
        Task SaveChangesAsync();
    }
}
