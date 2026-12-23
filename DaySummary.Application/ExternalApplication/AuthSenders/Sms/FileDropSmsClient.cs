// <copyright file="FileDropSmsClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces;
using System.Diagnostics;
using Twilio.TwiML.Messaging;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Sms
{
    public class FileDropSmsClient : ISmsClient
    {
        private static readonly SemaphoreSlim Gate = new(1, 1);
        private readonly string _path;

        public FileDropSmsClient(string path = "App_Data/outbox/sms.txt") => _path = path;

        public async Task SendAsync(string number, string message, CancellationToken ct = default)
        {
            Debugger.Log(level: 1, category: "SMS", message: message);
            var entry =
                $"=== SMS {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} ==={Environment.NewLine}" +
                $"To: {number}{Environment.NewLine}" +
                $"{message}{Environment.NewLine}{Environment.NewLine}";

            await Gate.WaitAsync(ct);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
                await File.AppendAllTextAsync(_path, entry, ct);
            }
            finally
            {
                Gate.Release();
            }
        }
    }
}
