using Bunit;
using DigimonBattler.Web.Pages;

namespace DigimonBattler.Web.Tests;

public class HomeTests : BunitContext
{
    [Fact]
    public void Home_Opens_AsksForTheAttribute()
    {
        // Act
        var page = Render<Home>();

        // Assert
        Assert.Contains("CHOOSE ATTRIBUTE", page.Find(".screen").TextContent);
    }
}
