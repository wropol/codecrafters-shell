using Codecrafters.Shell.Singleton;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Codecrafters.Shell;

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
        var assembly = typeof(Program).Assembly;

        var types =
            from type in assembly.GetTypes()
            where (type.BaseType == typeof(BaseCommand) ||
                type.BaseType?.BaseType == typeof(BaseCommand)) &&
                !type.GetInterfaces().Any(i => i == typeof(IExternalCommand)) &&
                (type.Attributes & TypeAttributes.Abstract) != TypeAttributes.Abstract
            select type;

        foreach (var type in types)
            services.AddTransient(typeof(BaseCommand), type);

        services.AddTransient<BaseCommand, ExternalCommand>();

        var registrations =
            from type in assembly.GetTypes()
            from service in type.GetInterfaces()
            where (service.Namespace ?? string.Empty)
                .Equals(typeof(Program).Namespace ?? string.Empty) &&
                (type.Attributes & TypeAttributes.Abstract) != TypeAttributes.Abstract
            select new { service, implementation = type };

        foreach (var reg in registrations)
            services.AddTransient(reg.service, reg.implementation);

        services.AddSingleton<IHistoryService, HistoryService>();
        services.AddSingleton<IPathService, PathService>();
    }
}
