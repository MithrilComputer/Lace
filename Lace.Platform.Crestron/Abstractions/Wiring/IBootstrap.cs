using Microsoft.Extensions.DependencyInjection;

namespace Lace.Platform.Crestron.Abstractions.Wiring
{
    internal interface IBootstrap
    {
        ServiceProvider CreateDefault();
    }
}
