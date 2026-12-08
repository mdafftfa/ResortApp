using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using ResortApp.Application.Services.Implementation;
using ResortApp.Application.Common.Utility;
using ResortApp.Domain.Entities;
using ResortApp.Test.Fakes;

namespace ResortApp.Test.Services;

public class VillaServiceTests : IDisposable
{
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly string _webRootPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly VillaService _service;

    public VillaServiceTests()
    {
        Directory.CreateDirectory(_webRootPath);
        _service = new VillaService(_unitOfWork, new FakeWebHostEnvironment(_webRootPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_webRootPath))
        {
            Directory.Delete(_webRootPath, recursive: true);
        }
    }

    [Fact]
    public void CreateVilla_AddsVillaAndSaves()
    {
        var villa = NewVilla(1);

        _service.CreateVilla(villa);

        Assert.Contains(villa, _unitOfWork.Villas.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void CreateVilla_SavesUploadedImageAndSetsWebPath()
    {
        var villa = NewVilla(1);
        villa.Image = CreateImage("villa.png", [1, 2, 3]);

        _service.CreateVilla(villa);

        Assert.StartsWith("/images/VillaImage/", villa.ImageUrl);
        Assert.True(File.Exists(GetImagePath(villa.ImageUrl!)));
        Assert.Equal(new byte[] { 1, 2, 3 }, File.ReadAllBytes(GetImagePath(villa.ImageUrl!)));
    }

    [Fact]
    public void UpdateVilla_SavesUpdatedVilla()
    {
        var villa = NewVilla(1);

        _service.UpdateVilla(villa);

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateVilla_ReplacesExistingImage()
    {
        var villa = NewVilla(1);
        var oldImagePath = Path.Combine(_webRootPath, "images", "VillaImage", "old.png");
        Directory.CreateDirectory(Path.GetDirectoryName(oldImagePath)!);
        File.WriteAllBytes(oldImagePath, [9]);
        villa.ImageUrl = "/images/VillaImage/old.png";
        villa.Image = CreateImage("new.png", [1, 2]);

        _service.UpdateVilla(villa);

        Assert.False(File.Exists(oldImagePath));
        Assert.True(File.Exists(GetImagePath(villa.ImageUrl!)));
        Assert.Equal(new byte[] { 1, 2 }, File.ReadAllBytes(GetImagePath(villa.ImageUrl!)));
    }

    [Fact]
    public void DeleteVilla_WhenFound_RemovesAndSaves()
    {
        var villa = NewVilla(1);
        _unitOfWork.Villas.Items.Add(villa);

        var result = _service.DeleteVilla(villa.Id);

        Assert.True(result);
        Assert.Empty(_unitOfWork.Villas.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteVilla_RemovesExistingImage()
    {
        var imagePath = Path.Combine(_webRootPath, "images", "VillaImage", "villa.png");
        Directory.CreateDirectory(Path.GetDirectoryName(imagePath)!);
        File.WriteAllBytes(imagePath, [1]);
        var villa = NewVilla(1);
        villa.ImageUrl = "/images/VillaImage/villa.png";
        _unitOfWork.Villas.Items.Add(villa);

        var result = _service.DeleteVilla(villa.Id);

        Assert.True(result);
        Assert.False(File.Exists(imagePath));
    }

    [Fact]
    public void DeleteVilla_WhenNotFound_ReturnsTrueWithoutSaving()
    {
        Assert.True(_service.DeleteVilla(99));
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public void DeleteVilla_WhenRepositoryThrows_ReturnsFalse()
    {
        _unitOfWork.Villas.GetException = new InvalidOperationException();

        Assert.False(_service.DeleteVilla(1));
    }

    [Fact]
    public void GetAllVillas_ReturnsAllVillas()
    {
        _unitOfWork.Villas.Items.AddRange([NewVilla(1), NewVilla(2)]);

        Assert.Equal(2, _service.GetAllVillas().Count());
    }

    [Fact]
    public void GetVillaById_ReturnsMatchingVilla()
    {
        var expected = NewVilla(2);
        _unitOfWork.Villas.Items.AddRange([NewVilla(1), expected]);

        Assert.Same(expected, _service.GetVillaById(2));
    }

    [Fact]
    public void GetVillasAvailabilityByDate_MarksVillaAvailableWhenRoomIsFree()
    {
        var villa = NewVilla(1);
        _unitOfWork.Villas.Items.Add(villa);
        _unitOfWork.VillaNumbers.Items.Add(new VillaNumber { VillaNum = 101, VillaId = villa.Id });

        var result = _service.GetVillasAvailabilityByDate(2, new DateOnly(2026, 8, 1)).Single();

        Assert.True(result.IsAvailable);
    }

    [Fact]
    public void GetVillasAvailabilityByDate_MarksVillaUnavailableWhenAllRoomsAreBooked()
    {
        var villa = NewVilla(1);
        _unitOfWork.Villas.Items.Add(villa);
        _unitOfWork.VillaNumbers.Items.Add(new VillaNumber { VillaNum = 101, VillaId = villa.Id });
        _unitOfWork.Bookings.Items.Add(NewBooking(1, villa.Id, SD.StatusApproved, new DateOnly(2026, 8, 1), new DateOnly(2026, 8, 3)));

        var result = _service.GetVillasAvailabilityByDate(2, new DateOnly(2026, 8, 1)).Single();

        Assert.False(result.IsAvailable);
    }

    [Fact]
    public void IsVillaAvailableByDate_ReturnsFalseWhenNoRoomsAreConfigured()
    {
        Assert.False(_service.IsVillaAvailableByDate(1, 2, new DateOnly(2026, 8, 1)));
    }

    [Fact]
    public void IsVillaAvailableByDate_ReturnsTrueWhenAtLeastOneRoomIsFree()
    {
        _unitOfWork.VillaNumbers.Items.Add(new VillaNumber { VillaNum = 101, VillaId = 1 });

        Assert.True(_service.IsVillaAvailableByDate(1, 2, new DateOnly(2026, 8, 1)));
    }

    [Fact]
    public void IsVillaAvailableByDate_ReturnsFalseWhenAllRoomsAreBooked()
    {
        var date = new DateOnly(2026, 8, 1);
        _unitOfWork.VillaNumbers.Items.Add(new VillaNumber { VillaNum = 101, VillaId = 1 });
        _unitOfWork.Bookings.Items.Add(NewBooking(1, 1, SD.StatusCheckedIn, date, date.AddDays(2)));

        Assert.False(_service.IsVillaAvailableByDate(1, 1, date));
    }

    private static Villa NewVilla(int id) => new() { Id = id, Name = $"Villa {id}" };
    private static IFormFile CreateImage(string fileName, byte[] contents)
    {
        var stream = new MemoryStream(contents);
        return new FormFile(stream, 0, stream.Length, "Image", fileName);
    }

    private string GetImagePath(string imageUrl) => Path.Combine(
        _webRootPath,
        imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

    private static Booking NewBooking(int id, int villaId, string status, DateOnly checkIn, DateOnly checkOut) => new()
    {
        Id = id,
        VillaId = villaId,
        Status = status,
        CheckInDate = checkIn,
        CheckOutDate = checkOut
    };

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "ResortApp.Test";
        public string WebRootPath { get; set; }
        public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string EnvironmentName { get; set; } = "Test";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;

        public FakeWebHostEnvironment(string webRootPath) => WebRootPath = webRootPath;
    }
}
