// <copyright file="WebHookController.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using Microsoft.AspNetCore.Mvc;

namespace DaySummary.API.Controllers
{
    public class WebHookController : Controller
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
