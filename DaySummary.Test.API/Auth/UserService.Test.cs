// <copyright file="UserService.Test.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.Repositories.Auth.Interfaces;
using DaySummary.Data.Models.Auth;
using DaySummary.Domain.Auth;
using Moq;

namespace DaySummary.Test.API.Auth
{
    internal class UserService
    {
        private Mock<IUserRepository> repoMock = null!;
        private Application.API.Auth.UserService sut = null!;

        [SetUp]
        public void SetUp()
        {
            this.repoMock = new Mock<IUserRepository>();
            this.sut = new Application.API.Auth.UserService(this.repoMock.Object);
        }

        [Test]
        public async Task GetByIdentifier_ReturnsUserFromRepository()
        {
            Guid userId = Guid.NewGuid();

            RequestOtpDto emailRequest = new RequestOtpDto { Identifier = "user@example.com" };

            this.repoMock.Setup(r => r.GetByIdentifierAsync("user@example.com"))
                     .ReturnsAsync(new AppUser { Id = userId, Email = "user@example.com" });

            var emailResult = await this.sut.GetByEmailOrPhoneAsync(emailRequest);

            Assert.That(emailResult?.Id, Is.EqualTo(userId));

            RequestOtpDto phoneRequest = new RequestOtpDto { Identifier = "" };

            this.repoMock.Setup(r => r.GetByIdentifierAsync(""))
                     .ReturnsAsync(new AppUser { Id = userId, PhoneNumber = "" });

            var phoneResult = await sut.GetByEmailOrPhoneAsync(phoneRequest);

            Assert.That(phoneResult?.Id, Is.EqualTo(userId));
        }

        [Test]
        public async Task GetOrCreateAsync_ReturnsUserFromRepository()
        {
            AppUser appUser = new();

            this.repoMock.Setup(r => r.AddAsync(appUser))
                     .Returns(Task.CompletedTask);

            RequestOtpDto emailRequest = new RequestOtpDto { Identifier = "user@example.com" };

            var emailResult = await this.sut.GetOrCreateAsync(emailRequest);

            Assert.Null(emailResult?.PhoneNumber);
            Assert.NotNull(emailResult?.Email);
            Assert.That(emailResult?.Email, Is.EqualTo("user@example.com"));

            RequestOtpDto phoneRequest = new RequestOtpDto { Identifier = "" };

            var phoneResult = await this.sut.GetOrCreateAsync(phoneRequest);

            Assert.Null(phoneResult?.Email);
            Assert.NotNull(phoneResult?.PhoneNumber);
            Assert.That(phoneResult?.PhoneNumber, Is.EqualTo(""));
        }
    }
}