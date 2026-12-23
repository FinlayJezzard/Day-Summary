// <copyright file="ExtentsionMethods.Test.cs" company="YourCompany">
// Copyright (c) Finlay Jezzard. All rights reserved.
// </copyright>
//
// Author: Finlay Jezzard
// Created: 2026-10-12
// Description: <what this file does>

using DaySummary.Application.Utils;

namespace DaySummary.Test.Utils
{
    internal class ExtentsionMethods
    {
        [Test]
        public void ToGuidOrDefault_ReturnsNull_WhenStringIsNull()
        {
            var result = ((string?)null).ToGuidOrDefault();
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ToGuidOrDefault_ReturnsNull_WhenStringIsEmpty()
        {
            var result = string.Empty.ToGuidOrDefault();
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ToGuidOrDefault_ReturnsNull_WhenStringIsNotValidGuid()
        {
            var result = "test".ToGuidOrDefault();
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ToGuidOrDefault_ReturnsGuid_WhenStringIsAValidGuid()
        {
            Guid guid = new();
            var result = guid.ToString().ToGuidOrDefault();
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.EqualTo(guid));
        }
    }
}
