namespace Terminal.Features.Counter;

using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;
using Terminal.Features.Counter.Infrastructure;

public sealed class CounterModule : Module {
    protected override void Configure(IServiceCollection services) {
        services.AddSingleton<CountStore>();
        services.AddSingleton<CountWriter>();
    }
}
