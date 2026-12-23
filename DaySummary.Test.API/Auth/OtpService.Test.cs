// <copyright file="OtpService.Test.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.ExternalApplication.AuthSenders.Interfaces;
using DaySummary.Application.ExternalApplication.AuthSenders.Sms.Interfaces;
using DaySummary.Application.Repositories.Auth.Interfaces;
using Moq;

namespace DaySummary.Test.API.Auth
{
    internal class OtpService
    {
        private Mock<IOtpRepository> _repoMock = null!;
        private Mock<IAuthSenderResolver> _2FAResolver = null!;
        private Mock<ISmsSender> _smsMock = null!;
        private Application.API.Auth.OtpService _sut = null!;

        [SetUp]
        public void SetUp()
        {
            _repoMock = new Mock<IOtpRepository>();
            _2FAResolver = new Mock<IAuthSenderResolver>();
            _smsMock = new Mock<ISmsSender>();
            _sut = new Application.API.Auth.OtpService(_repoMock.Object, _2FAResolver.Object);
        }

        [Test]
        public async Task GetByIdentifier_ReturnsUserFromRepository()
        {
            //Guid userId = Guid.NewGuid();

            //_repoMock.Setup(r => r.GetByIdentifierAsync("user@example.com"))
            //         .ReturnsAsync(new AppUser { Id = userId, Email = "user@example.com" });

            //var emailResult = await _sut.GetByEmailOrPhoneAsync("user@example.com");

            //Assert.That(emailResult?.Id, Is.EqualTo(userId));

            //_repoMock.Setup(r => r.GetByIdentifierAsync(""))
            //         .ReturnsAsync(new AppUser { Id = userId, Email = "" });

            //var phoneResult = await _sut.GetByEmailOrPhoneAsync("");

            //Assert.That(phoneResult?.Id, Is.EqualTo(userId));
        }

        [Test]
        public async Task GetOrCreateAsync_ReturnsUserFromRepository()
        {
            //AppUser appUser = new();

            //_repoMock.Setup(r => r.AddAsync(appUser))
            //         .Returns(Task.CompletedTask);

            //var emailResult = await _sut.GetOrCreateAsync("user@example.com");

            //Assert.Null(emailResult?.PhoneNumber);
            //Assert.NotNull(emailResult?.Email);
            //Assert.That(emailResult?.Email, Is.EqualTo("user@example.com"));

            //var phoneResult = await _sut.GetOrCreateAsync("");

            //Assert.Null(phoneResult?.Email);
            //Assert.NotNull(phoneResult?.PhoneNumber);
            //Assert.That(phoneResult?.PhoneNumber, Is.EqualTo(""));
        }
    }
}