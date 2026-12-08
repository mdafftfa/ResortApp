using ResortApp.Application.Services.Implementation;
using ResortApp.Domain.Entities;
using ResortApp.Test.Fakes;

namespace ResortApp.Test.Services;

public class AmenityServiceTests
{
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly AmenityService _service;

    public AmenityServiceTests() => _service = new AmenityService(_unitOfWork);

    [Fact]
    public void CreateAmenity_AddsAndSaves()
    {
        var amenity = NewAmenity(1);

        _service.CreateAmenity(amenity);

        Assert.Contains(amenity, _unitOfWork.Amenities.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void CreateAmenity_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _service.CreateAmenity(null!));
    }

    [Fact]
    public void UpdateAmenity_Saves()
    {
        _service.UpdateAmenity(NewAmenity(1));

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateAmenity_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _service.UpdateAmenity(null!));
    }

    [Fact]
    public void DeleteAmenity_WhenFound_RemovesAndSaves()
    {
        var amenity = NewAmenity(1);
        _unitOfWork.Amenities.Items.Add(amenity);

        Assert.True(_service.DeleteAmenity(1));
        Assert.Empty(_unitOfWork.Amenities.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteAmenity_WhenMissing_ReturnsFalse()
    {
        Assert.False(_service.DeleteAmenity(404));
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteAmenity_WhenRepositoryThrows_ReturnsFalse()
    {
        _unitOfWork.Amenities.GetException = new InvalidOperationException();

        Assert.False(_service.DeleteAmenity(1));
    }

    [Fact]
    public void GetAllAmenities_ReturnsAllAmenities()
    {
        _unitOfWork.Amenities.Items.AddRange([NewAmenity(1), NewAmenity(2)]);

        Assert.Equal(2, _service.GetAllAmenities().Count());
    }

    [Fact]
    public void GetAmenityById_ReturnsMatchingAmenity()
    {
        var expected = NewAmenity(2);
        _unitOfWork.Amenities.Items.AddRange([NewAmenity(1), expected]);

        Assert.Same(expected, _service.GetAmenityById(2));
    }

    private static Amenity NewAmenity(int id) => new() { Id = id, Name = $"Amenity {id}", VillaId = 1 };
}
