using System.ComponentModel.DataAnnotations;
using IslandDrive.Web.Models;

namespace IslandDrive.Tests.Unit;

// Tests for [MinimumAge]. The dates are worked out from today because the attribute uses DateTime.Today.
public class MinimumAgeTests
{
    private static ValidationResult? Run(object? value)
    {
        var attr = new MinimumAge(21);
        // GetValidationResult calls the protected IsValid
        return attr.GetValidationResult(value, new ValidationContext(new object()));
    }

    [Fact]
    public void Turns21Today_IsAccepted()
    {
        var dob = DateTime.Today.AddYears(-21);
        Assert.Equal(ValidationResult.Success, Run(dob));
    }

    [Fact]
    public void Turns21Tomorrow_IsRejected()
    {
        var dob = DateTime.Today.AddYears(-21).AddDays(1);
        var result = Run(dob);
        Assert.NotNull(result);
        Assert.Contains("21", result!.ErrorMessage);
    }

    [Fact]
    public void Age40_IsAccepted()
    {
        Assert.Equal(ValidationResult.Success, Run(DateTime.Today.AddYears(-40)));
    }

    [Fact]
    public void Age18_IsRejected()
    {
        Assert.NotNull(Run(DateTime.Today.AddYears(-18)));
    }

    [Fact]
    public void NullValue_IsLeftToRequired()
    {
        // null is left for [Required] to catch
        Assert.Equal(ValidationResult.Success, Run(null));
    }

    [Fact]
    public void NonDateValue_IsRejected()
    {
        Assert.NotNull(Run("not a date"));
    }
}
