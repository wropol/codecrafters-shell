using Microsoft.Extensions.DependencyInjection;
using codecrafters.shell;

class Program
{
    static void Main()
    {
        IServiceCollection services = new ServiceCollection();
        ConfigureServices(services);
        IServiceProvider serviceProvider = services.BuildServiceProvider();
        var service = serviceProvider.GetService<IShellService>();
        service?.Run();
        Console.WriteLine("Good bye");
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddTransient<IUserInterface, ConsoleUserInterface>();
        services.AddTransient<ICommandFactory, CommandFactory>();
        services.AddTransient<IShellService, ShellService>();
    }
}
