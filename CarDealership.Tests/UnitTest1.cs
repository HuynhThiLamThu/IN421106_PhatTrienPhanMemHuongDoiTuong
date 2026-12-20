
using CarDealership.Domain.Strategies;
using Xunit;

namespace CarDealership.Tests
{
    public class DiscountStrategyTests
    {
        [Fact]
        public void PercentageDiscount_10Percent_ReturnsCorrectDiscount()
        {
            // Arrange
            var strategy = new PercentageDiscountStrategy(10);
            decimal originalPrice = 850000000m;

            // Act
            decimal discount = strategy.CalculateDiscount(originalPrice);

            // Assert
            Assert.Equal(85000000m, discount);
        }

        [Fact]
        public void NoDiscount_ReturnsZero()
        {
            // Arrange
            var strategy = new NoDiscountStrategy();

            // Act
            decimal discount = strategy.CalculateDiscount(850000000m);

            // Assert
            Assert.Equal(0m, discount);
        }
    }
}
