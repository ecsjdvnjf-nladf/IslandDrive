using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IslandDrive.Tests.Integration;

// Integration tests using WebApplicationFactory<Program> (see ProgramPartial.cs).
// Once EF Core is added, make a factory that swaps the DbContext for a test database.
public class PipelineTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PipelineTests(WebApplicationFactory<Program> factory) => _factory = factory;

    // don't follow redirects so we can check the 301 itself
    private HttpClient NoRedirectClient() =>
        _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task PlateWithTwoDigits_Returns404_BecauseOfTheRegexConstraint()
    {
        var response = await NoRedirectClient().GetAsync("/vehicles/plate/12AB");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ValidPlate_RedirectsToTheVehicleDetailsPage()
    {
        var response = await NoRedirectClient().GetAsync("/vehicles/plate/6781JK");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/vehicles/31", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task VehicleWithoutSlug_Gets301ToTheCanonicalUrl()
    {
        var response = await NoRedirectClient().GetAsync("/vehicles/31");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.EndsWith("/vehicles/31/2024-honda-cr-v", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task CalendarMonth13_Returns404()
    {
        var response = await NoRedirectClient().GetAsync("/calendar/2026/13");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CalendarDecember2026_Returns200()
    {
        var response = await NoRedirectClient().GetAsync("/calendar/2026/12");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CategoryPage_IsServedForLettersOnlyCategory()
    {
        var response = await NoRedirectClient().GetAsync("/vehicles/category/suv");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SiteCss_IsServedAsTextCss()
    {
        var response = await NoRedirectClient().GetAsync("/css/site.css");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/css", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task HomePage_LinksToSiteCss()
    {
        var html = await NoRedirectClient().GetStringAsync("/");
        Assert.Contains("/css/site.css", html);
    }
}
