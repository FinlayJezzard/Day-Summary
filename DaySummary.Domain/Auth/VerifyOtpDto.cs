// <copyright file="VerifyOtpDto.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Domain.Auth
{
    public class VerifyOtpDto : RequestOtpDto
    {
        public string Code { get; set; }
    }
}
