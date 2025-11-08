using ComponentScannerApp.Services;

namespace ComponentScannerApp
{
    public partial class ProblemIdentifier
    {
        static ProblemIdentifier()
        {
            MLNetModelPath = MLModelPathResolver.GetModelPath("ProblemIdentifier.mlnet");
        }
    }
}