using Dotnet8Api.Api.DTOs;
using System.Reflection;

namespace Dotnet8Api.Api.Services;

public interface IVersionService
{
    ApiVersionDto GetVersionInfo();
}

public class VersionService : IVersionService
{
    private readonly IWebHostEnvironment _environment;

    public VersionService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public ApiVersionDto GetVersionInfo()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version?.ToString() ?? "Unknown";
        var assemblyVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? version;

        // Get build date from assembly
        var buildDate = GetBuildDate(assembly);

        return new ApiVersionDto
        {
            Version = version,
            AssemblyVersion = assemblyVersion,
            BuildDate = buildDate,
            Environment = _environment.EnvironmentName,
            MachineName = Environment.MachineName,
            ProcessId = Environment.ProcessId.ToString()
        };
    }

    private static string GetBuildDate(Assembly assembly)
    {
        try
        {
            var location = assembly.Location;
            if (string.IsNullOrEmpty(location))
                return DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");

            var lastWriteTime = File.GetLastWriteTimeUtc(location);
            return lastWriteTime.ToString("yyyy-MM-dd HH:mm:ss UTC");
        }
        catch
        {
            return DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
        }
    }
}
