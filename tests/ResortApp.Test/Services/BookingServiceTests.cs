using ResortApp.Application.Common.Utility;
using ResortApp.Application.Services.Implementation;
using ResortApp.Domain.Entities;
using ResortApp.Test.Fakes;

namespace ResortApp.Test.Services;

public class BookingServiceTests
{
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly BookingService _service;

    public BookingServiceTests() => _service = new BookingService(_unitOfWork);

    [Fact]
    public void CreateBooking_AddsAndSaves()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusPending);

        _service.CreateBooking(booking);

        Assert.Contains(booking, _unitOfWork.Bookings.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("customer-1", "")]
    [InlineData("", "Approved")]
    [InlineData("customer-1", "Approved")]
    public void GetAllBookings_AppliesOptionalFilters(string userId, string statuses)
    {
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusApproved),
            NewBooking(2, "customer-2", SD.StatusPending),
            NewBooking(3, "customer-1", SD.StatusPending)
        ]);

        var results = _service.GetAllBookings(userId, statuses).ToList();

        if (!string.IsNullOrEmpty(userId))
        {
            Assert.All(results, booking => Assert.Equal(userId, booking.UserId));
        }

        if (!string.IsNullOrEmpty(statuses))
        {
            Assert.All(results, booking => Assert.Equal(SD.StatusApproved, booking.Status));
        }

        if (userId == "" && statuses == "")
        {
            Assert.Equal(3, results.Count);
        }
    }

    [Fact]
    public void GetAllBookings_StatusFilterIsCaseInsensitive()
    {
        _unitOfWork.Bookings.Items.Add(NewBooking(1, "customer-1", SD.StatusApproved));

        Assert.Single(_service.GetAllBookings(statusFilterList: "approved"));
    }

    [Fact]
    public void GetAllBookings_AcceptsMultipleStatuses()
    {
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusApproved),
            NewBooking(2, "customer-1", SD.StatusPending),
            NewBooking(3, "customer-1", SD.StatusCancelled)
        ]);

        var results = _service.GetAllBookings(statusFilterList: "approved,cancelled");

        Assert.Equal(2, results.Count());
    }

    [Fact]
    public void GetBookingById_ReturnsMatchingBooking()
    {
        var expected = NewBooking(2, "customer-1", SD.StatusApproved);
        _unitOfWork.Bookings.Items.AddRange([NewBooking(1, "customer-1", SD.StatusPending), expected]);

        Assert.Same(expected, _service.GetBookingById(2));
    }

    [Fact]
    public void UpdateStatus_UpdatesStatusOnlyForOrdinaryTransition()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusApproved);
        booking.VillaNumber = 100;
        _unitOfWork.Bookings.Items.Add(booking);

        _service.UpdateStatus(booking.Id, SD.StatusCancelled);

        Assert.Equal(SD.StatusCancelled, booking.Status);
        Assert.Equal(100, booking.VillaNumber);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateStatus_WhenCheckingIn_AssignsVillaAndTimestamp()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusApproved);
        _unitOfWork.Bookings.Items.Add(booking);
        var before = DateTime.Now;

        _service.UpdateStatus(booking.Id, SD.StatusCheckedIn, 205);

        Assert.Equal(205, booking.VillaNumber);
        Assert.InRange(booking.ActualCheckInDate, before, DateTime.Now);
    }

    [Fact]
    public void UpdateStatus_WhenCompleted_RecordsCheckoutTimestamp()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusCheckedIn);
        _unitOfWork.Bookings.Items.Add(booking);
        var before = DateTime.Now;

        _service.UpdateStatus(booking.Id, SD.StatusCompleted);

        Assert.InRange(booking.ActualCheckOutDate, before, DateTime.Now);
    }

    [Fact]
    public void UpdateStatus_WhenBookingIsMissing_StillSaves()
    {
        _service.UpdateStatus(404, SD.StatusCancelled);

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateStripePaymentId_StoresSessionAndPaymentIntent()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusPending);
        _unitOfWork.Bookings.Items.Add(booking);

        _service.UpdateStripePaymentID(booking.Id, "cs_test_1", "pi_test_1", isPaymentSuccessful: true);

        Assert.Equal("cs_test_1", booking.StripeSessionId);
        Assert.Equal("pi_test_1", booking.StripePaymentIntentId);
        Assert.True(booking.IsPaymentSuccessful);
        Assert.NotEqual(default, booking.PaymentDate);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void UpdateStripePaymentId_WhenNotConfirmed_DoesNotMarkPaymentSuccessful()
    {
        var booking = NewBooking(1, "customer-1", SD.StatusPending);
        _unitOfWork.Bookings.Items.Add(booking);

        _service.UpdateStripePaymentID(booking.Id, "cs_test_1", "pi_test_1");

        Assert.Equal("cs_test_1", booking.StripeSessionId);
        Assert.Equal("pi_test_1", booking.StripePaymentIntentId);
        Assert.False(booking.IsPaymentSuccessful);
    }

    [Fact]
    public void UpdateStripePaymentId_WhenBookingIsMissing_StillSaves()
    {
        _service.UpdateStripePaymentID(404, "cs_test_1", "pi_test_1");

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void GetCheckedInVillaNumbers_ReturnsOnlyCheckedInRoomsForVilla()
    {
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusCheckedIn, 1, 101),
            NewBooking(2, "customer-2", SD.StatusApproved, 1, 102),
            NewBooking(3, "customer-3", SD.StatusCheckedIn, 2, 201)
        ]);

        Assert.Equal(new[] { 101 }, _service.GetCheckedInVillaNumbers(1));
    }

    private static Booking NewBooking(
        int id,
        string userId,
        string status,
        int villaId = 1,
        int villaNumber = 0) => new()
    {
        Id = id,
        UserId = userId,
        Status = status,
        VillaId = villaId,
        VillaNumber = villaNumber
    };
}
