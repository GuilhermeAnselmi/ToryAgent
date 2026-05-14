namespace ToryAgent.Domain.Interfaces.Infra.Configuration
{
    public interface IAppPaths
    {
        string BaseDirectory { get; }
        string DatabaseDirectory { get; }
        string DatabaseFilePath { get; }
        string ScriptsDirectory { get; }
    }
}
