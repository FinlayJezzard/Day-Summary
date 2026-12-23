// <copyright file="EmailSender.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Emails.Interfaces;
using System.Text.RegularExpressions;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Emails
{
    public class EmailSender(IEmailClient emailClient) : IEmailSender
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private readonly IEmailClient _emailClient = emailClient; // your existing email provider wrapper

        public bool CanHandle(string identifier) => EmailRegex.IsMatch(identifier);

        public Task SendAsync(string identifier, string code, CancellationToken ct = default)
            => _emailClient.SendAsync(identifier, "Your code", $"Your code is {code}", ct);
    }
}
