// <copyright file="SmsOptions.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Domain.ExternalApplication.Sms
{
    public class SmsOptions
    {
        public string SMSAccountIdentification { get; set; }

        public string SMSAccountPassword { get; set; }

        public string SMSAccountFrom { get; set; }
    }
}
