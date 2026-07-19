using Vintagestory.API.Common;
using Xunit;

namespace Meridian.Pure.Tests;

public class MeridianModSystemTests
{
    [Theory]
    [InlineData(EnumAppSide.Client, true)]
    [InlineData(EnumAppSide.Server, false)]
    [InlineData(EnumAppSide.Universal, false)]
    public void ShouldLoad_OnlyLoadsOnTheClientSide(EnumAppSide side, bool expected)
    {
        var system = new MeridianModSystem();

        Assert.Equal(expected, system.ShouldLoad(side));
    }
}
