using ResortApp.Application.Common.Utility;
using ResortApp.Domain.Entities;

namespace ResortApp.Test.Utility;

public class AvailabilityTests
{
    [Fact]
    public void VillaRoomsAvailableCount_ReturnsAllRoomsWhenNoBookingsOverlap()
    {
        var rooms = new List<VillaNumber>
        {
            new() { VillaNum = 101, VillaId = 1 },
            new() { VillaNum = 102, VillaId = 1 },
            new() { VillaNum = 201, VillaId = 2 }
        };

        var available = SD.VillaRoomsAvailable_Count(
            1, rooms, new DateOnly(2026, 8, 1), 2, []);

        Assert.Equal(2, available);
    }

    [Fact]
    public void VillaRoomsAvailableCount_DeductsEachOverlappingBookingOnlyOnce()
    {
        var rooms = new List<VillaNumber>
        {
            new() { VillaNum = 101, VillaId = 1 },
            new() { VillaNum = 102, VillaId = 1 }
        };
        var bookings = new List<Booking>
        {
            NewBooking(1, 1, new DateOnly(2026, 8, 1), new DateOnly(2026, 8, 4))
        };

        var available = SD.VillaRoomsAvailable_Count(
            1, rooms, new DateOnly(2026, 8, 1), 3, bookings);

        Assert.Equal(1, available);
    }

    [Fact]
    public void VillaRoomsAvailableCount_ReturnsZeroWhenOneNightHasNoRooms()
    {
        var rooms = new List<VillaNumber>
        {
            new() { VillaNum = 101, VillaId = 1 },
            new() { VillaNum = 102, VillaId = 1 }
        };
        var bookings = new List<Booking>
        {
            NewBooking(1, 1, new DateOnly(2026, 8, 1), new DateOnly(2026, 8, 3)),
            NewBooking(2, 1, new DateOnly(2026, 8, 2), new DateOnly(2026, 8, 3))
        };

        var available = SD.VillaRoomsAvailable_Count(
            1, rooms, new DateOnly(2026, 8, 1), 2, bookings);

        Assert.Equal(0, available);
    }

    [Fact]
    public void VillaRoomsAvailableCount_ExcludesBookingsOutsideVillaAndRequestedDates()
    {
        var rooms = new List<VillaNumber> { new() { VillaNum = 101, VillaId = 1 } };
        var bookings = new List<Booking>
        {
            NewBooking(1, 2, new DateOnly(2026, 8, 1), new DateOnly(2026, 8, 3)),
            NewBooking(2, 1, new DateOnly(2026, 7, 29), new DateOnly(2026, 8, 1)),
            NewBooking(3, 1, new DateOnly(2026, 8, 3), new DateOnly(2026, 8, 5))
        };

        var available = SD.VillaRoomsAvailable_Count(
            1, rooms, new DateOnly(2026, 8, 1), 2, bookings);

        Assert.Equal(1, available);
    }

    [Fact]
    public void GetRadialChartDataModel_UsesDefaultRatioWhenPreviousCountIsZero()
    {
        var chart = SD.GetRadialChartDataModel(12, 4, 0);

        Assert.Equal(12, chart.TotalCount);
        Assert.Equal(4, chart.CountInCurrentMonth);
        Assert.True(chart.HasRatioIncreased);
        Assert.Equal(new[] { 100 }, chart.Series);
    }

    [Theory]
    [InlineData(150, 100, 50, true, 100)]
    [InlineData(50, 100, -50, false, -50)]
    [InlineData(100, 100, 0, false, 0)]
    public void GetRadialChartDataModel_CalculatesRatio(
        int current,
        int previous,
        int expectedRatio,
        bool expectedIncrease,
        int total)
    {
        var chart = SD.GetRadialChartDataModel(total, current, previous);

        Assert.Equal(total, chart.TotalCount);
        Assert.Equal(current, chart.CountInCurrentMonth);
        Assert.Equal(expectedIncrease, chart.HasRatioIncreased);
        Assert.Equal(new[] { expectedRatio }, chart.Series);
    }

    private static Booking NewBooking(int id, int villaId, DateOnly checkIn, DateOnly checkOut) => new()
    {
        Id = id,
        VillaId = villaId,
        CheckInDate = checkIn,
        CheckOutDate = checkOut
    };
}
