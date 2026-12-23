// <copyright file="AuthController.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.API.Auth.Interfaces;
using DaySummary.Data.Models.Auth;
using DaySummary.Domain.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DaySummary.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IOtpService otpService;
        private readonly IUserService userService;
        private readonly ITokenService tokenService;

        public AuthController(IOtpService otpService, IUserService userService, ITokenService tokenService)
        {
            this.otpService = otpService;
            this.userService = userService;
            this.tokenService = tokenService;
        }

        [AllowAnonymous]
        [HttpPost("request-otp")]
        [EnableRateLimiting("otp")]
        public async Task<IActionResult> RequestOtp(RequestOtpDto req)
        {
            AppUser user = await this.userService.GetOrCreateAsync(req);
            await this.otpService.GenerateAndSendAsync(user.Id, req.Identifier);
            return this.Ok();
        }

        [AllowAnonymous]
        [HttpPost("verify-otp")]
        [EnableRateLimiting("otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto req)
        {
            AppUser? user = await this.userService.GetByEmailOrPhoneAsync(req);
            if (user is null)
            {
                return this.BadRequest(new { error = "Invalid or expired code" });
            }

            bool ok = await this.otpService.VerifyAsync(user.Id, req.Code);
            if (!ok)
            {
                return this.BadRequest(new { error = "Invalid or expired code" });
            }

            var accessToken = this.tokenService.CreateAccessToken(user.Id.ToString(), user.Email, user.PhoneNumber);
            var (rawRefresh, refreshHash) = this.tokenService.CreateRefreshToken();
            await this.tokenService.StoreRefreshTokenAsync(user.Id.ToString(), refreshHash);

            this.Response.Cookies.Append("access_token", accessToken, this.AccessCookieOptions());
            this.Response.Cookies.Append("refresh_token", rawRefresh, this.RefreshCookieOptions());

            // Non-sensitive user info for the frontend's UI state — not a security check

            return this.Ok(new { user = new { user.Id, user.Email } });
        }

        [AllowAnonymous]
        [HttpPost("resend-otp")]
        [EnableRateLimiting("otp")]
        public async Task<IActionResult> ResendOtp(RequestOtpDto req)
        {
            AppUser? user = await this.userService.GetByEmailOrPhoneAsync(req);
            if (user is null)
            {
                return this.Ok(); // don't leak existence
            }

            await this.otpService.GenerateAndSendAsync(user.Id, req.Identifier);
            return this.Ok();
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (!this.Request.Cookies.TryGetValue("refresh_token", out var rawRefresh))
            {
                return this.Unauthorized();
            }

            var hash = this.tokenService.HashToken(rawRefresh);
            var stored = await this.tokenService.GetRefreshToken(hash);

            if (stored is null || !stored.IsActive)
            {
                return this.Unauthorized(); // covers expired, revoked, or unknown token
            }

            var user = await this.userService.FindAsync(stored.UserId);
            if (user is null)
            {
                return this.Unauthorized();
            }

            // Rotate: revoke the old refresh token, issue a new one
            stored.RevokedAt = DateTime.UtcNow;
            var (newRaw, newHash) = this.tokenService.CreateRefreshToken();
            stored.ReplacedByTokenHash = newHash;
            await this.tokenService.StoreRefreshTokenAsync(user.Id.ToString(), newHash);
            await this.tokenService.SaveChangesAsync();

            var newAccessToken = this.tokenService.CreateAccessToken(user.Id.ToString(), user.Email, user.PhoneNumber);
            this.Response.Cookies.Append("access_token", newAccessToken, this.AccessCookieOptions());
            this.Response.Cookies.Append("refresh_token", newRaw, this.RefreshCookieOptions());

            return this.Ok(new { user = new { user.Id, user.Email, user.FirstName, user.LastName } });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            if (this.Request.Cookies.TryGetValue("refresh_token", out var rawRefresh))
            {
                var hash = this.tokenService.HashToken(rawRefresh);
                var stored = await this.tokenService.GetRefreshToken(hash);
                if (stored is not null)
                {
                    stored.RevokedAt = DateTime.UtcNow;
                }

                await this.tokenService.SaveChangesAsync();
            }

            this.Response.Cookies.Delete("access_token");
            this.Response.Cookies.Delete("refresh_token", new CookieOptions { Path = "/api/auth/refresh" });
            return this.Ok();
        }

        private CookieOptions AccessCookieOptions() => new()
        {
            HttpOnly = true,
            Secure = true,              // requires HTTPS — use HTTPS in dev too
            SameSite = SameSiteMode.None, // "Lax" if same-site; "None" for cross-origin dev
            Expires = DateTime.UtcNow.AddMinutes(10),
            Path = "/",
        };

        private CookieOptions RefreshCookieOptions() => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddDays(7),
            Path = "/api/auth/refresh", // only ever sent to the refresh endpoint
        };
    }
}