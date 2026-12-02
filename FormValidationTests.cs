using System.ComponentModel.DataAnnotations;
using IslandDrive.Web.Models;

namespace IslandDrive.Tests.Unit;

// Tests for the booking form rules and the vehicle year rule. Validate() is called directly.
// Times are based on DateTime.Now and kept away from the 2 hour limit so the tests don't flip.
public class FormValidationTests
{
    private static List<ValidationResult> ValidateBooking(DateTime pickUp, DateTime returnTime)
    {
        var form = new BookingFormViewModel { PickUp = pickUp, Return = returnTime };
        return form.Validate(new ValidationContext(form)).ToList();
    }

    private static List<ValidationResult> ValidateYear(int year)
    {
        var form = new VehicleFormViewModel { Year = year };
        return form.Validate(new ValidationContext(form)).ToList();
    }

    // ---- Booking form ----

    [Fact]
    public void ValidBooking_HasNoErrors()
    {
        var pickUp = DateTime.Now.AddHours(5);
        Assert.Empty(ValidateBooking(pickUp, pickUp.AddDays(3)));
    }

    [Fact]
    public void ReturnBeforePickup_ErrorsOnReturn()
    {
        var pickUp = DateTime.Now.AddHours(5);
        var errors = ValidateBooking(pickUp, pickUp.AddHours(-1));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BookingFormViewModel.Return)));
    }

    [Fact]
    public void ReturnEqualToPickup_IsRejected()
    {
        var pickUp = DateTime.Now.AddHours(5);
        Assert.NotEmpty(ValidateBooking(pickUp, pickUp));
    }

    [Fact]
    public void ThirtyDayRental_IsAccepted()
    {
        var pickUp = DateTime.Now.AddHours(5);
        Assert.Empty(ValidateBooking(pickUp, pickUp.AddDays(30)));
    }

    [Fact]
    public void ThirtyDaysAndOneHour_CountsAs31Days_AndIsRejected()
    {
        // part of a day counts as a full day, so this is 31 days
        var pickUp = DateTime.Now.AddHours(5);
        var errors = ValidateBooking(pickUp, pickUp.AddDays(30).AddHours(1));
        Assert.Contains(errors, e => e.ErrorMessage!.Contains("between 1 and 30"));
    }

    [Fact]
    public void PickupInOneHour_IsRejected()
    {
        var pickUp = DateTime.Now.AddHours(1);
        var errors = ValidateBooking(pickUp, pickUp.AddDays(2));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BookingFormViewModel.PickUp)));
    }

    [Fact]
    public void PickupInThreeHours_IsAccepted()
    {
        var pickUp = DateTime.Now.AddHours(3);
        Assert.Empty(ValidateBooking(pickUp, pickUp.AddDays(2)));
    }

    // ---- Vehicle form: year must be 2010 to next year ----

    [Fact]
    public void Year2009_IsRejected() => Assert.NotEmpty(ValidateYear(2009));

    [Fact]
    public void Year2010_IsAccepted() => Assert.Empty(ValidateYear(2010));

    [Fact]
    public void NextYear_IsAccepted() => Assert.Empty(ValidateYear(DateTime.Now.Year + 1));

    [Fact]
    public void TwoYearsAhead_IsRejected() => Assert.NotEmpty(ValidateYear(DateTime.Now.Year + 2));
}
