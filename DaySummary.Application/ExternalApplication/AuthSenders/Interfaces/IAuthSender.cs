// <copyright file="IAuthSender.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Interfaces
{
    public interface IAuthSender
    {
        bool CanHandle(string identifier);
        Task SendAsync(string identifier, string code, CancellationToken ct = default);
    }
}
