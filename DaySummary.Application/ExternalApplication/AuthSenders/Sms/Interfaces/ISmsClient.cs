// <copyright file="ISmsClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces
{
    public interface ISmsClient
    {
        Task SendAsync(string number, string message, CancellationToken ct = default);
    }
}
