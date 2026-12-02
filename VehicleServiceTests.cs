using IslandDrive.Web.Models;
using IslandDrive.Web.Services;
using Moq;

namespace IslandDrive.Tests.Unit;

// VehicleService tests with a mocked IBookingService.
// Vehicles in the service: 31 (Honda CR-V, SUV) and 32 (Mercedes CLA250, Luxury).
public class VehicleServiceTests
{
    private static VehicleService Build(params Booking[] bookings)
    {
        var bookingService = new Mock<IBookingService>();
        bookingService.Setup(b => b.All()).Returns(bookings);
        return new VehicleService(bookingService.Object);
    }

    [Fact]
    public void Find_KnownId_ReturnsVehicle()
    {
        Assert.Equal("CR-V", Build().Find(31)!.Model);
    }

    [Fact]
    public void Find_UnknownId_ReturnsNull()
    {
        Assert.Null(Build().Find(999));
    }

    [Fact]
    public void FindByPlate_IgnoresCase()
    {
        Assert.Equal(31, Build().FindByPlate("6781 jk")!.Id);
    }

    [Fact]
    public void ByCategory_IgnoresCase()
    {
        var result = Build().ByCategory("suv").ToList();
        Assert.Single(result);
        Assert.Equal(31, result[0].Id);
    }

    [Fact]
    public void AvailableToday_ExcludesVehicleBookedRightNow()
    {
        var now = DateTime.Now;
        var service = Build(new Booking { Id = 1, VehicleId = 31, PickUp = now.AddHours(-1), Return = now.AddHours(1) });

        var ids = service.AvailableToday(5).Select(v => v.Id).ToList();

        Assert.DoesNotContain(31, ids);
        Assert.Contains(32, ids);
    }

    [Fact]
    public void AvailableToday_IgnoresBookingThatAlreadyEnded()
    {
        var now = DateTime.Now;
        var service = Build(new Booking { Id = 1, VehicleId = 31, PickUp = now.AddDays(-5), Return = now.AddDays(-2) });

        Assert.Contains(31, service.AvailableToday(5).Select(v => v.Id));
    }

    [Fact]
    public void AvailableToday_RespectsCount()
    {
        Assert.Single(Build().AvailableToday(1));
    }
}
