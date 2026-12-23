// <copyright file="Program.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.API.Configs;
using DaySummary.Application.API.Auth;
using DaySummary.Application.API.Auth.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders;
using DaySummary.Application.ExternalApplication.AuthSenders.Emails;
using DaySummary.Application.ExternalApplication.AuthSenders.Emails.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders.Sms;
using DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces;
using DaySummary.Application.Repositories.Auth;
using DaySummary.Application.Repositories.Auth.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

namespace DaySummary.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String("VGVzdERldlN0cmluZw==")),
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            if (context.Request.Cookies.TryGetValue("access_token", out string? token))
                            {
                                context.Token = token;
                            }

                            return Task.CompletedTask;
                        },
                    };
                });

            builder.Services.AddAuthorization();

            builder.AddDaySummaryDbContext();
            builder.AddDaySummaryLogging();

            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("otp", opt =>
                {
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.PermitLimit = 5;
                });
            });

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IOtpRepository, OtpRepository>();
#if Release
            builder.Services.AddSingleton<ISmsClient, SmsClient>();
            builder.Services.AddSingleton<IEmailClient, SmtpEmailClient>();
#else
            builder.Services.AddSingleton<ISmsClient, FileDropSmsClient>();
            builder.Services.AddSingleton<IEmailClient, FileDropEmailClient>();
#endif
            builder.Services.AddSingleton<IAuthSender, SmsSender>();
            builder.Services.AddSingleton<IAuthSender, EmailSender>();
            builder.Services.AddSingleton<IAuthSender, SmsSender>();
            builder.Services.AddSingleton<IAuthSenderResolver, AuthSenderResolver>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IOtpService, OtpService>();

            string[] allowedOrigins = ["http://localhost:53828"];

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ReactApp", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseCors("ReactApp");

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
