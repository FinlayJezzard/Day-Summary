// <copyright file="OtpRepository.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.Repositories.Auth.Interfaces;
using DaySummary.Data.DAL;
using DaySummary.Data.Models.Auth;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DaySummary.Application.Repositories.Auth
{
    public class OtpRepository : IOtpRepository
    {
        private readonly DaySummaryDb _db;

        public OtpRepository(DaySummaryDb db)
        {
            _db = db;
        }

        public IEnumerable<OtpCode> GetUnusedOtpCode(Guid userId)
        {
            return _db.OtpCodes.Where(o => o.UserId == userId && !o.IsUsed);
        }

        public void RemoveRange(params IEnumerable<OtpCode> codes)
        {
            _db.OtpCodes.RemoveRange(codes);
        }

        public Task AddAsync(OtpCode code)
        {
            _db.OtpCodes.Add(code);
            return _db.SaveChangesAsync();
        }

        public async Task<OtpCode?> GetLatestCodeAsync(Guid userId)
        {
            return await _db.OtpCodes
                .Where(o => o.UserId == userId && !o.IsUsed)
                .OrderByDescending(o => o.Id)
                .ToAsyncEnumerable()
                .FirstOrDefaultAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
