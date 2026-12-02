using System.Diagnostics;

namespace Ares;

public sealed class UpdateRestarter
{
    public void Init(string plusParams, string configJson)
    {
        if (!File.Exists("Ares_lib2.dll"))
        {
            MessageBox.Show("Update Error!");
            return;
        }

        if (File.Exists("Ares_lib.dll"))
        {
            File.Delete("Ares_lib.dll");
        }

        File.Move("Ares_lib2.dll", "Ares_lib.dll");
        Process.Start("Ares_Launcher.exe", plusParams);
    }
}
