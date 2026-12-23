// <copyright file="IEmailClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Emails.Interfaces
{
    public interface IEmailClient
    {
        Task SendAsync(string toAddress, string subject, string body, CancellationToken ct = default);
    }
}
