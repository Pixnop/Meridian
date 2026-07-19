using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace Meridian;

/// <summary>Client-only entry point for the Meridian companion mod.</summary>
public sealed class MeridianModSystem : ModSystem
{
    /// <inheritdoc/>
    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    /// <inheritdoc/>
    public override void StartClientSide(ICoreClientAPI api)
    {
        base.StartClientSide(api);

        Mod.Logger.Notification("Meridian {0} loaded (client)", Mod.Info.Version);
    }
}
