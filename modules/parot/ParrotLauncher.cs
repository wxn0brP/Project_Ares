using System.Diagnostics;

namespace Ares;

public sealed class ParrotLauncher
{
    public void Init(string plusParams, string configJson)
    {
        Process.Start(
            new ProcessStartInfo
            {
                FileName = "curl",
                Arguments = "parrot.live",
                UseShellExecute = true,
            }
        );
    }
}
