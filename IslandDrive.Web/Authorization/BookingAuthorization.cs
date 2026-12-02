using System.Security.Claims;
using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace IslandDrive.Web.Authorization;

public sealed class BookingRequirement : IAuthorizationRequirement
{
    public BookingRequirement(string action) => Action = action;
    public string Action { get; }
}

public sealed class BookingAuthorizationHandler : AuthorizationHandler<BookingRequirement, Booking>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, BookingRequirement requirement, Booking booking)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Task.CompletedTask;

        if (context.User.IsInRole("Admin") ||
            (requirement.Action == "view" && booking.CustomerId == userId) ||
            (requirement.Action == "checkin" && context.User.IsInRole("Agent") && booking.CheckoutAgentId == userId) ||
            (requirement.Action == "checkout" && context.User.IsInRole("Agent") && booking.CheckoutAgentId is null))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
