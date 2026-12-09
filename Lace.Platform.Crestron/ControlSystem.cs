using Crestron.SimplSharpPro;
using Lace.Core.Abstractions.Debugging.Logging;
using Lace.Core.Debugging.Logging;
using Lace.Platform.Crestron.Abstractions.Wiring;
using Microsoft.Extensions.DependencyInjection;

namespace Lace.Platform.Crestron
{
    internal class ControlSystem : CrestronControlSystem
    {
        public ControlSystem() : base()
        {
            
        }

        public override void InitializeSystem()
        {
            IBootstrap bootstrap = new LaceBootstrap();

            ServiceProvider provider = bootstrap.CreateDefault();

            provider.GetRequiredService<ILogger>().Log(LogLevel.Info, "Test pass!");
            provider.GetRequiredService<IContextLogger<ControlSystem>>().Log(LogLevel.Info, "Test pass!");
        }
    }
}
