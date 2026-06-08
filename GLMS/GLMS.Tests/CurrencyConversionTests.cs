using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using GLMS.Services.Currency;
using Microsoft.Extensions.Logging.Abstractions;

namespace GLMS.Tests
{
    public class CurrencyConversionTests
    {
        [Theory]
        [InlineData(100, 18.50, 1850)]   // 100 USD × 18.50 = 1850 ZAR
        [InlineData(50.50, 18.75, 946.88)] // 50.50 × 18.75 = 946.875 → rounded to 946.88
        [InlineData(0, 18.50, 0)]         // Zero USD = Zero ZAR
        [InlineData(1.23, 19.45, 23.92)]  // 1.23 × 19.45 = 23.9235 → rounded to 23.92
        public void CurrencyConversion_MathIsCorrect(decimal usdAmount, decimal mockRate, decimal expectedZar)
        {
            // Arrange
            var strategy = new MockCurrencyStrategy(mockRate);

            // Act
            var result = strategy.ConvertToZAR(usdAmount).GetAwaiter().GetResult();

            // Assert
            Assert.Equal(expectedZar, result);
        }

        [Fact]
        public async Task CurrencyConversion_HandlesLargeNumbers()
        {
            // Arrange
            var strategy = new MockCurrencyStrategy(19.50m);
            var largeUsd = 1_000_000m;

            // Act
            var result = await strategy.ConvertToZAR(largeUsd);

            // Assert
            Assert.Equal(19_500_000m, result);
        }

        [Fact]
        public async Task CurrencyConversion_RoundsToTwoDecimals()
        {
            // Arrange
            var strategy = new MockCurrencyStrategy(19.456789m);
            var usdAmount = 100m;

            // Act
            var result = await strategy.ConvertToZAR(usdAmount);

            // Assert - Should have exactly 2 decimal places
            var decimalPlaces = BitConverter.GetBytes(decimal.GetBits(result)[3])[2];
            Assert.True(decimalPlaces <= 2, "Result should have at most 2 decimal places");
        }
    }

    // Mock strategy for testing (no actual API call)
    public class MockCurrencyStrategy : ICurrencyConversionStrategy
    {
        private readonly decimal _mockRate;

        public MockCurrencyStrategy(decimal mockRate)
        {
            _mockRate = mockRate;
        }

        public string StrategyName => "Mock";

        public Task<decimal> ConvertToZAR(decimal usdAmount)
        {
            return Task.FromResult(Math.Round(usdAmount * _mockRate, 2));
        }
    }
}
