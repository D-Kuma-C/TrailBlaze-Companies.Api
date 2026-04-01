using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using company.API.Services;
using Xunit;

namespace company.Tests.UnitTests
{
    public class UnitTest
    {
        private readonly CompanyValidationService _sut = new();

        [Fact]
        public void ValidateEANShouldReturnSuccess()
        {
            var result = _sut.ValidateEAN("12345678");
            Assert.True(result.IsValid);
        }

        [Fact]
        public void ValidateEANWithLettersShouldReturnFailure()
        {
            var result = _sut.ValidateEAN("ABCD123");
            Assert.False(result.IsValid);
        }
        
        [Fact]
        public void ValidateEANWithTooShortDigitsShouldReturnFailure()
        {
            var result = _sut.ValidateEAN("123");
            Assert.False(result.IsValid);
        }

        [Fact]
        public void ValidateEANWithTooLongDigitsShouldReturnFailure()
        {
            var result = _sut.ValidateEAN("17847834548574574478474");
            Assert.False(result.IsValid);
        }

        [Fact]
        public void ValidateIBANShouldReturnSuccess()
        {
            var result = _sut.ValidateIBAN("DK1285968467473859");
            Assert.True(result.IsValid);
        }

        [Fact]
        public void ValidateIBANWithSpecialCharactersShouldReturnFailure()
        {
            var result = _sut.ValidateIBAN("DK14748596847358??");
            Assert.False(result.IsValid);
        }

        [Fact]
        public void ValidateIBANTooShortShouldReturnFailure()
        {
            var result = _sut.ValidateIBAN("123");
            Assert.False(result.IsValid);
        }

        [Fact]
        public void ValidateEANWithTooLongShouldReturnFailure()
        {
            var result = _sut.ValidateIBAN("DK758757675467568548567484357487684");
            Assert.False(result.IsValid);
        }
    }
}