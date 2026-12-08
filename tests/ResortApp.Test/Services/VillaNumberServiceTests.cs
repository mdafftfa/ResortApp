using ResortApp.Application.Services.Implementation;
using ResortApp.Domain.Entities;
using ResortApp.Test.Fakes;

namespace ResortApp.Test.Services;

public class VillaNumberServiceTests
{
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly VillaNumberService _service;

    public VillaNumberServiceTests() => _service = new VillaNumberService(_unitOfWork);

    [Fact]
    public void CreateVillaNumber_AddsAndSaves()
    {
        var number = NewNumber(101);

        _service.CreateVillaNumber(number);

        Assert.Contains(number, _unitOfWork.VillaNumbers.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateVillaNumber_Saves()
    {
        _service.UpdateVillaNumber(NewNumber(101));

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteVillaNumber_WhenFound_RemovesAndSaves()
    {
        var number = NewNumber(101);
        _unitOfWork.VillaNumbers.Items.Add(number);

        Assert.True(_service.DeleteVillaNumber(101));
        Assert.Empty(_unitOfWork.VillaNumbers.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteVillaNumber_WhenMissing_ReturnsFalse()
    {
        Assert.False(_service.DeleteVillaNumber(404));
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteVillaNumber_WhenRepositoryThrows_ReturnsFalse()
    {
        _unitOfWork.VillaNumbers.RemoveException = new InvalidOperationException();

        Assert.False(_service.DeleteVillaNumber(101));
    }

    [Fact]
    public void GetAllVillaNumbers_ReturnsAllNumbers()
    {
        _unitOfWork.VillaNumbers.Items.AddRange([NewNumber(101), NewNumber(102)]);

        Assert.Equal(2, _service.GetAllVillaNumbers().Count());
    }

    [Fact]
    public void GetVillaNumberById_ReturnsMatchingNumber()
    {
        var expected = NewNumber(102);
        _unitOfWork.VillaNumbers.Items.AddRange([NewNumber(101), expected]);

        Assert.Same(expected, _service.GetVillaNumberById(102));
    }

    [Fact]
    public void CheckVillaNumberExists_ReflectsRepository()
    {
        _unitOfWork.VillaNumbers.Items.Add(NewNumber(101));

        Assert.True(_service.CheckVillaNumberExists(101));
        Assert.False(_service.CheckVillaNumberExists(102));
    }

    private static VillaNumber NewNumber(int number) => new() { VillaNum = number, VillaId = 1 };
}
