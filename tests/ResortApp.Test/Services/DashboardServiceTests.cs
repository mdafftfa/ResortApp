using ResortApp.Application.Common.Utility;
using ResortApp.Application.Services.Implementation;
using ResortApp.Domain.Entities;
using ResortApp.Test.Fakes;
using ResortApp.Web.ViewModels;

namespace ResortApp.Test.Services;

public class DashboardServiceTests
{
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly DashboardService _service;

    public DashboardServiceTests() => _service = new DashboardService(_unitOfWork);

    [Fact]
    public async Task GetRevenueChartData_ExcludesPendingBookingsAndReturnsCurrentRevenue()
    {
        var now = DateTime.Now.Date;
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusApproved, now, 125),
            NewBooking(3, "customer-3", SD.StatusApproved, now.AddMonths(-1), 50),
            NewBooking(2, "customer-2", SD.StatusPending, now, 50)
        ]);

        var chart = await _service.GetRevenueChartData();

        Assert.Equal(175m, chart.TotalCount);
        Assert.Equal(125m, chart.CountInCurrentMonth);
        Assert.Equal(new[] { 150 }, chart.Series);
    }

    [Fact]
    public async Task GetBookingPieChartData_CategorizesNewAndReturningCustomers()
    {
        var now = DateTime.Now.Date;
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "returning-customer", SD.StatusApproved, now.AddDays(-1), 100),
            NewBooking(2, "returning-customer", SD.StatusApproved, now.AddDays(-2), 100),
            NewBooking(3, "new-customer", SD.StatusApproved, now.AddDays(-3), 100),
            NewBooking(5, "pending-customer", SD.StatusPending, now.AddDays(-4), 100),
            NewBooking(4, "old-customer", SD.StatusApproved, now.AddDays(-31), 100)
        ]);

        var chart = await _service.GetBookingPieChartData();

        Assert.Equal(new[] { "New Customer Bookings", "Returning Customer Bookings" }, chart.Labels);
        Assert.Equal(new decimal[] { 1, 2 }, chart.Series);
    }

    [Fact]
    public async Task GetRegisteredUserChartData_ReturnsTotalAndCurrentMonthUsers()
    {
        var now = DateTime.Now.Date;
        _unitOfWork.Users.Items.AddRange([
            new ApplicationUser { Id = "1", Name = "Recent", CreatedAt = now },
            new ApplicationUser { Id = "3", Name = "Previous month", CreatedAt = now.AddMonths(-1) },
            new ApplicationUser { Id = "2", Name = "Old", CreatedAt = now.AddMonths(-2) }
        ]);

        var chart = await _service.GetRegisteredUserChartData();

        Assert.Equal(3m, chart.TotalCount);
        Assert.Equal(1m, chart.CountInCurrentMonth);
        Assert.Equal(new[] { 0 }, chart.Series);
    }

    [Fact]
    public async Task GetTotalBookingRadialChartData_ReturnsNonPendingBookingCounts()
    {
        var now = DateTime.Now.Date;
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusApproved, now, 100),
            NewBooking(3, "customer-3", SD.StatusApproved, now.AddMonths(-1), 100),
            NewBooking(2, "customer-2", SD.StatusPending, now, 50)
        ]);

        var chart = await _service.GetTotalBookingRadialChartData();

        Assert.Equal(2m, chart.TotalCount);
        Assert.Equal(1m, chart.CountInCurrentMonth);
        Assert.Equal(new[] { 0 }, chart.Series);
    }

    [Fact]
    public async Task GetMemberAndBookingLineChartData_MergesBookingAndUserDatesInOrder()
    {
        var firstDate = DateTime.Now.Date.AddDays(-2);
        var secondDate = DateTime.Now.Date.AddDays(-1);
        _unitOfWork.Bookings.Items.AddRange([
            NewBooking(1, "customer-1", SD.StatusApproved, firstDate, 100),
            NewBooking(2, "customer-2", SD.StatusApproved, firstDate, 100)
        ]);
        _unitOfWork.Users.Items.AddRange([
            new ApplicationUser { Id = "1", Name = "First day user", CreatedAt = firstDate },
            new ApplicationUser { Id = "2", Name = "Second day user", CreatedAt = secondDate }
        ]);

        LineChartDto chart = await _service.GetMemberAndBookingLineChartData();

        Assert.Equal(new[] { firstDate.ToString("MM/dd/yyyy"), secondDate.ToString("MM/dd/yyyy") }, chart.Categories);
        Assert.Equal(new[] { "New Bookings", "New Members" }, chart.Series.Select(series => series.Name));
        Assert.Equal(new[] { 2, 0 }, chart.Series[0].Data);
        Assert.Equal(new[] { 1, 1 }, chart.Series[1].Data);
    }

    private static Booking NewBooking(
        int id,
        string userId,
        string status,
        DateTime bookingDate,
        double totalCost) => new()
    {
        Id = id,
        UserId = userId,
        Status = status,
        BookingDate = bookingDate,
        TotalCost = totalCost
    };
}
