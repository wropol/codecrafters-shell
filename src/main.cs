using Codecrafters.Shell;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main()
    {
        IServiceCollection services = new ServiceCollection();
        ConfigureServices(services);
        IServiceProvider serviceProvider = services.BuildServiceProvider();
        var service = serviceProvider.GetService<IShellService>();
        service?.Run();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddTransient<IUserInterface, ConsoleUserInterface>();
        services.AddTransient<ICommandFactory, CommandFactory>();
        services.AddTransient<IShellService, ShellService>();

        services.AddTransient<BaseCommand, EchoCommand>();
        services.AddTransient<BaseCommand, TypeCommand>();
        services.AddTransient<BaseCommand, PwdCommand>();
        services.AddTransient<BaseCommand, ExitCommand>();
        services.AddTransient<BaseCommand, ExternalCommand>();
    }
}
