using Lace.Core.Abstractions.Debugging.Logging;
using Lace.Platform.Crestron.Abstractions.Wiring;
using Lace.Platform.Crestron.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace Lace.Platform.Crestron
{
    internal class LaceBootstrap : IBootstrap
    {
        public ServiceProvider CreateDefault()
        {
            ServiceCollection serviceCollection = new ServiceCollection();

            // Logging
            serviceCollection.AddSingleton<ILogger, CrestronLogger>();
            serviceCollection.AddTransient(typeof(IContextLogger<>), typeof(CrestronContextLogger<>));

            //serviceCollection.AddSingleton<ControlSystem>(); TODO make a common control system interface


            return serviceCollection.
                BuildServiceProvider(
                new ServiceProviderOptions {
                    ValidateOnBuild = true,
                    ValidateScopes = true
                });
        }
    }
}
