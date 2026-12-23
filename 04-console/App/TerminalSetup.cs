namespace Terminal;

using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;

public static class TerminalSetup {
    public static IServiceCollection AddTerminal(this IServiceCollection services) => services.AddVsa(typeof(TerminalSetup).Assembly);
}
