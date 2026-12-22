using ChaloStore.Inventory;
using FluentAssertions;
using Xunit;

namespace ChaloStore.UnitTests;

public sealed class PricingServiceTests
{
    private readonly PricingService _service = new();

    [Fact]
    public void ApplyPercentageDiscount_ZeroAmount_ShouldReturnZero()
    {
        var total = _service.ApplyPercentageDiscount(0m, 0.1m);
        total.Should().Be(0m);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(10, 90)]
    [InlineData(50, 50)]
    public void ApplyPercentageDiscount_AllowedRate_ShouldReducePrice(int rate, int expected)
    {
        var total = _service.ApplyPercentageDiscount(100m, rate / 100m);
        total.Should().Be(expected);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(51)]
    public void ApplyPercentageDiscount_InvalidRate_ShouldThrow(int rate)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.ApplyPercentageDiscount(100m, rate / 100m));
        error.ParamName.Should().Be("percentage");
    }

    [Fact]
    public void ApplyPercentageDiscount_NegativeAmount_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>("amount",
            () => _service.ApplyPercentageDiscount(-1m, 0m));
    }

    [Theory]
    [InlineData("A", 99, false)]
    [InlineData("A", 100, true)]
    [InlineData("VIP-001", 20, true)]
    [InlineData("vip-001", 20, false)]
    public void IsFreeShippingEligible_ShouldRespectThresholdAndPrefix(
        string sku, int total, bool expected)
    {
        _service.IsFreeShippingEligible(sku, total).Should().Be(expected);
    }
}
