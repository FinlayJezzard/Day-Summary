// <copyright file="FileDropEmailClient.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Emails.Interfaces;
using System.Diagnostics;

namespace DaySummary.Application.ExternalApplication.AuthSenders.Emails
{
    public class FileDropEmailClient : IEmailClient
    {
        private static readonly SemaphoreSlim Gate = new(1, 1);
        private readonly string _path;

        public FileDropEmailClient(string path = "App_Data/outbox/emails.txt") => _path = path;

        public async Task SendAsync(string toAddress, string subject, string body, CancellationToken ct = default)
        {
            Debugger.Log(level: 1, category: "Email", message: body);
            var entry =
                $"=== EMAIL {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} ==={Environment.NewLine}" +
                $"To: {toAddress}{Environment.NewLine}" +
                $"Subject: {subject}{Environment.NewLine}" +
                $"{Environment.NewLine}{body}{Environment.NewLine}{Environment.NewLine}";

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
