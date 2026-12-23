// <copyright file="SmsClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces;
using DaySummary.Domain.ExternalApplication.Sms;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Sms
{
    public class SmsClient : ISmsClient
    {
        private readonly SmsOptions _options;
        private readonly ILogger<SmsClient> _logger;

        public SmsClient(IOptions<SmsOptions> options, ILogger<SmsClient> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public Task SendAsync(string number, string message, CancellationToken ct = default)
        {
            var accountSid = _options.SMSAccountIdentification;
            // Your Auth Token from twilio.com/console
            var authToken = _options.SMSAccountPassword;

            TwilioClient.Init(accountSid, authToken);

            return MessageResource.CreateAsync(
              to: new PhoneNumber(number),
              from: new PhoneNumber(_options.SMSAccountFrom),
              body: message);
        }
    }
}
