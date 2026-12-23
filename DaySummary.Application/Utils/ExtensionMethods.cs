// <copyright file="ExtensionMethods.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.Utils
{
    public static class ExtensionMethods
    {
        public static Guid? ToGuidOrDefault(this string? str)
        {
            if (Guid.TryParse(str, out var guid))
            {
                return guid;
            }

            return null;
        }
    }
}
