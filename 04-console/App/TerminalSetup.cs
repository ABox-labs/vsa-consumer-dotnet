namespace Terminal;

using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;

public static class TerminalSetup {
    public static void Install(IServiceCollection services) => new VsaKernel().Install(services, typeof(TerminalSetup).Assembly);
}
