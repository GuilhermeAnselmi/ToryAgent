using ToryAgent.Domain.Interfaces.Infra.Configuration;

namespace ToryAgent.Infrastructure.Configuration
{
    public class AppPaths : IAppPaths
    {
        public string BaseDirectory { get; }
        public string DatabaseDirectory { get; }
        public string DatabaseFilePath { get; }
        public string ScriptsDirectory { get; }

        public AppPaths()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            BaseDirectory = Path.Combine(localAppData, "ToryAgent");
            
            DatabaseDirectory = BaseDirectory;
            DatabaseFilePath = Path.Combine(DatabaseDirectory, "tory.db");
            ScriptsDirectory = Path.Combine(BaseDirectory, "Scripts");

            Directory.CreateDirectory(DatabaseDirectory);
            Directory.CreateDirectory(ScriptsDirectory);
        }
    }
}
