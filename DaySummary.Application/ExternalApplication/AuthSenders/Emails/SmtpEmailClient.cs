// <copyright file="SmtpEmailClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Emails.Interfaces;
using DaySummary.Domain.ExternalApplication.Email;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Emails
{
    public class SmtpEmailClient : IEmailClient
    {
        private readonly EmailOptions _options;
        private readonly ILogger<SmtpEmailClient> _logger;

        public SmtpEmailClient(IOptions<EmailOptions> options, ILogger<SmtpEmailClient> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public async Task SendAsync(string toAddress, string subject, string body, CancellationToken ct = default)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_options.FromAddress));
            message.To.Add(MailboxAddress.Parse(toAddress));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();

            try
            {
                await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls, ct);
                await client.AuthenticateAsync(_options.Username, _options.Password, ct);
                await client.SendAsync(new SendRequest(message), ct);
            }
            finally
            {
                await client.DisconnectAsync(true, ct);
            }
        }
    }
}
