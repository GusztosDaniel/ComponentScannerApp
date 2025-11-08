using ComponentScannerApp.Services;

namespace ComponentScannerApp
{
    public partial class ComponentIdentifier
    {
        static ComponentIdentifier()
        {
            MLNetModelPath = MLModelPathResolver.GetModelPath("ComponentIdentifier.mlnet");
        }
    }
}