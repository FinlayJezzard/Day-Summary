// <copyright file="IOtpService.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

namespace DaySummary.Application.API.Auth.Interfaces
{
    public interface IOtpService
    {
        Task<string> GenerateAndSendAsync(Guid userId, string identifier);
        Task<bool> VerifyAsync(Guid userId, string code);
    }
}
