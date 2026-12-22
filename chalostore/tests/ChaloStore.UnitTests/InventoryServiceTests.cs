using ChaloStore.Inventory;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ChaloStore.UnitTests;

public class InventoryServiceTests
{
    private readonly IInventoryRepository _repo = Substitute.For<IInventoryRepository>();
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _service = new InventoryService(_repo);
    }

    [Fact]
    public void AddProduct_NullName_ShouldReturnValidationError()
    {
        var product = new ProductDto("A", null!, 1, 10m);
        var result = _service.AddProduct(product);
        result.Errors.Should().Contain("Nombre es obligatorio");
        _repo.DidNotReceive().Add(Arg.Any<ProductDto>());
    }

    [Fact]
    public void UpdateStock_Overflow_ShouldNotWrite()
    {
        _repo.FindById("A").Returns(new ProductDto("A", "Libro", int.MaxValue, 1m));
        var result = _service.UpdateStock("A", 1);
        result.Errors.Should().Contain("Stock fuera de rango");
        _repo.DidNotReceive().UpdateQuantity(Arg.Any<string>(), Arg.Any<int>());
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("A", 0)]
    public void UpdateStock_InvalidInput_ShouldNotQueryRepository(string id, int delta)
    {
        _service.UpdateStock(id, delta).Success.Should().BeFalse();
        _repo.ReceivedCalls().Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AddProduct_InvalidId_ShouldFail(string? id)
    {
        var dto = new ProductDto(id ?? string.Empty, "Laptop", 1, 1000m);

        var result = _service.AddProduct(dto);

        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("ID es obligatorio");
        _repo.DidNotReceive().Add(Arg.Any<ProductDto>());
    }

    [Fact]
    public void AddProduct_ValidData_ShouldPersist()
    {
        var dto = new ProductDto("SKU-001", "Laptop", 5, 1000m);

        var result = _service.AddProduct(dto);

        result.Success.Should().BeTrue();
        _repo.Received(1).Add(dto);
    }

    [Fact]
    public void UpdateStock_ShouldReserveQuantity()
    {
        _repo.FindById("SKU-001").Returns(new ProductDto("SKU-001", "Laptop", 5, 1000m));

        var result = _service.UpdateStock("SKU-001", -2);

        result.Success.Should().BeTrue();
        _repo.Received(1).UpdateQuantity("SKU-001", 3);
    }

    [Fact]
    public void UpdateStock_LastUnit_ShouldPersistZero()
    {
        const string id = "SKU-001";
        var item = new ProductDto(id, "Laptop", 1, 1000m);
        _repo.FindById(id).Returns(item);

        var result = _service.UpdateStock(id, -1);

        result.Success.Should().BeTrue();
        _repo.Received(1).UpdateQuantity(id, 0);
    }

    [Fact]
    public void UpdateStock_Overdraw_ShouldNotWrite()
    {
        const string id = "SKU-001";
        var item = new ProductDto(id, "Laptop", 1, 1000m);
        _repo.FindById(id).Returns(item);

        var result = _service.UpdateStock(id, -2);

        result.Success.Should().BeFalse();
        result.Errors.Should().Contain(
            "Stock resultante no puede ser negativo");
        _repo.DidNotReceive().UpdateQuantity(
            Arg.Any<string>(), Arg.Any<int>());
    }

    [Theory]
    [InlineData(-1, 1, "Cantidad no puede ser negativa")]
    [InlineData(1, -1, "Precio no puede ser negativo")]
    public void AddProduct_InvalidValues_ShouldNotPersist(
        int quantity, int price, string error)
    {
        var product = new ProductDto("A", "Libro", quantity, price);

        var result = _service.AddProduct(product);

        result.Success.Should().BeFalse();
        result.Errors.Should().Contain(error);
        _repo.DidNotReceive().Add(Arg.Any<ProductDto>());
    }
}
