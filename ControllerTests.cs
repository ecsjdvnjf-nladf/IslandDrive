using IslandDrive.Web.Controllers;
using IslandDrive.Web.Models;
using IslandDrive.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace IslandDrive.Tests.Unit;

// Controller tests. The services are mocked with Moq so only the controller is tested.
public class ControllerTests
{
    private static Vehicle CrV() => new() { Id = 31, Year = 2024, Make = "Honda", Model = "CR-V", Plate = "6781 JK" };

    // ---- VehicleController ----

    [Fact]
    public void Details_UnknownVehicle_ReturnsNotFound()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.Find(99)).Returns((Vehicle?)null);

        var result = new VehicleController(svc.Object).Details(99, null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Details_MissingSlug_Redirects301ToCanonicalUrl()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.Find(31)).Returns(CrV());

        var result = new VehicleController(svc.Object).Details(31, null);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.True(redirect.Permanent);                       // 301, not 302
        Assert.Equal("2024-honda-cr-v", redirect.RouteValues!["slug"]);
    }

    [Fact]
    public void Details_WrongSlug_Redirects301()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.Find(31)).Returns(CrV());

        var result = new VehicleController(svc.Object).Details(31, "something-else");

        Assert.True(Assert.IsType<RedirectToActionResult>(result).Permanent);
    }

    [Fact]
    public void Details_CorrectSlug_ShowsTheVehicle()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.Find(31)).Returns(CrV());

        var result = new VehicleController(svc.Object).Details(31, "2024-honda-cr-v");

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(31, Assert.IsType<Vehicle>(view.Model).Id);
    }

    [Fact]
    public void ByPlate_KnownPlate_RedirectsToDetails()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.FindByPlate("6781JK")).Returns(CrV());

        var result = new VehicleController(svc.Object).ByPlate("6781JK");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(31, redirect.RouteValues!["id"]);
        svc.Verify(s => s.FindByPlate("6781JK"), Times.Once);
    }

    [Fact]
    public void ByPlate_UnknownPlate_ReturnsNotFound()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.FindByPlate(It.IsAny<string>())).Returns((Vehicle?)null);

        Assert.IsType<NotFoundResult>(new VehicleController(svc.Object).ByPlate("0000ZZ"));
    }

    [Fact]
    public void ByCategory_PassesServiceResultsToTheView()
    {
        var svc = new Mock<IVehicleService>();
        svc.Setup(s => s.ByCategory("suv")).Returns(new[] { CrV() });

        var result = new VehicleController(svc.Object).ByCategory("suv");

        var model = Assert.IsType<List<Vehicle>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Single(model);
    }

    // ---- CalendarController ----

    [Fact]
    public async Task Calendar_MonthView_ListsBookingsOnTheirPickupAndReturnDays()
    {
        var bookings = new Mock<IBookingService>();
        bookings.Setup(b => b.All()).Returns(new[]
        {
            new Booking { Id = 1, VehicleId = 31, PickUp = new DateTime(2026, 12, 3, 10, 0, 0), Return = new DateTime(2026, 12, 7, 10, 0, 0) }
        });

        var result = await new CalendarController(bookings.Object).Index(2026, 12);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Month", view.ViewName);
        var model = Assert.IsType<MonthViewModel>(view.Model);
        Assert.Equal(31, model.Days.Count);                                   // December has 31 days
        Assert.Single(model.Days.Single(d => d.Date.Day == 3).Bookings);      // pickup day
        Assert.Empty(model.Days.Single(d => d.Date.Day == 5).Bookings);       // nothing on the 5th
        Assert.Single(model.Days.Single(d => d.Date.Day == 7).Bookings);      // return day
    }

    [Fact]
    public async Task Calendar_YearOnly_ShowsYearView()
    {
        var bookings = new Mock<IBookingService>();

        var result = await new CalendarController(bookings.Object).Index(2026, null);

        Assert.Equal("Year", Assert.IsType<ViewResult>(result).ViewName);
    }

    // ---- BookingController (no service yet so no Moq, TempData needed for the success case) ----

    [Fact]
    public void BookingPost_InvalidModel_RedisplaysTheForm()
    {
        var controller = new BookingController();
        controller.ModelState.AddModelError("Return", "Return must be after Pickup date and time.");
        var form = new BookingFormViewModel { VehicleId = 31 };

        var result = controller.Create(form);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(form, view.Model);
    }

    [Fact]
    public void BookingPost_ValidModel_SetsTempDataAndRedirects()
    {
        var controller = new BookingController
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };

        var result = controller.Create(new BookingFormViewModel { VehicleId = 31 });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.NotNull(controller.TempData["Message"]);
    }
}
