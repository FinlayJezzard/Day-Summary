// <copyright file="EmailOptions.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Domain.ExternalApplication.Email
{
    public class EmailOptions
    {
        public string Host { get; set; } = default!;

        public int Port { get; set; }

        public string Username { get; set; } = default!;

        public string Password { get; set; } = default!;

        public string FromAddress { get; set; } = default!;
    }
}
