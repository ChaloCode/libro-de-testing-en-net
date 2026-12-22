namespace ChaloStore.Inventory;

public sealed class PricingService
{
    public decimal ApplyPercentageDiscount(decimal amount, decimal percentage)
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (percentage < 0m || percentage > 0.5m)
            throw new ArgumentOutOfRangeException(nameof(percentage));

        return amount * (1m - percentage);
    }

    public bool IsFreeShippingEligible(string sku, decimal total) =>
        total >= 100m || sku.StartsWith("VIP", StringComparison.Ordinal);
}
