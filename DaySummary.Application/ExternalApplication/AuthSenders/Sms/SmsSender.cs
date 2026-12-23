// <copyright file="SmsSender.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces;
using System.Text.RegularExpressions;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Sms
{
    public class SmsSender(ISmsClient smsClient) : ISmsSender
    {
        private static readonly Regex PhoneRegex =
            new(@"^\+?[1-9]\d{6,14}$", RegexOptions.Compiled);

        private readonly ISmsClient _smsClient = smsClient; // your existing SMS provider wrapper

        public bool CanHandle(string identifier) => PhoneRegex.IsMatch(identifier);

        public Task SendAsync(string identifier, string code, CancellationToken ct = default)
            => _smsClient.SendAsync(identifier, $"Your code is {code}", ct);
    }
}
