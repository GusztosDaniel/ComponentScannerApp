namespace ComponentScannerApp.Services
{
    public static class MLModelPathResolver
    {
        public static string GetModelPath(string modelFileName)
        {
            var packagePath = Path.Combine(AppContext.BaseDirectory, modelFileName);
            if (File.Exists(packagePath))
                return packagePath;

            return Path.Combine(AppContext.BaseDirectory, "Resources", "Raw", modelFileName);
        }
    }
}