using ChaloStore.Orders;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ChaloStore.UnitTests;

public sealed class CheckoutServiceTests
{
    [Fact]
    public async Task ProcessAsync_NoStock_ShouldStopBeforeReservation()
    {
        var inventory = Substitute.For<IInventoryGateway>();
        var mail = Substitute.For<IEmailService>();
        var events = Substitute.For<IEventBus>();
        var service = new CheckoutService(inventory, mail, events);
        var product = new Product { Id = 1, Sku = "A" };
        var order = new Order { ProductId = 1, CustomerEmail = "ana@example.com" };
        inventory.HasStockAsync("A", 1).Returns(false);

        var act = () => service.ProcessAsync(order, product);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No stock available");
        await inventory.DidNotReceiveWithAnyArgs().ReserveAsync(default!, default);
        mail.ReceivedCalls().Should().BeEmpty();
        events.ReceivedCalls().Should().BeEmpty();
    }
}
