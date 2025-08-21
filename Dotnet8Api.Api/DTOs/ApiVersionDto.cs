namespace Dotnet8Api.Api.DTOs;

public class ApiVersionDto
{
    public string Version { get; set; } = string.Empty;
    public string AssemblyVersion { get; set; } = string.Empty;
    public string BuildDate { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string ProcessId { get; set; } = string.Empty;
}
