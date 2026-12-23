// <copyright file="AuthSenderResolver.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.ExternalApplication.AuthSenders
{
    public class AuthSenderResolver : IAuthSenderResolver
    {
        private readonly IEnumerable<IAuthSender> _senders;

        public AuthSenderResolver(IEnumerable<IAuthSender> senders) => _senders = senders;

        public IAuthSender Resolve(string identifier)
        {
            var sender = _senders.FirstOrDefault(s => s.CanHandle(identifier));
            if (sender is null)
                throw new NotSupportedException($"No sender registered for identifier '{identifier}'.");
            return sender;
        }
    }
}
