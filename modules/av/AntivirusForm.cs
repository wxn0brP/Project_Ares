namespace Ares;

public sealed partial class AntivirusForm : Form
{
    private AntivirusScanner? _scanner;
    private bool _continueScan = true;

    public void Init(string plusParams, string configJson)
    {
        MessageBox.Show(
            "Ten Anty Virus jest w fazie testów! Prosimy o nie sugerowanie nim w kwestii bezpieczeństwa komputera.",
            "Uwaga!",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );

        if (AntivirusScanner.IsAnotherAntivirusPresent())
        {
            MessageBox.Show(
                "Aktualny komputer lub system operacyjny nie jest wspierany przez moduł av! :("
            );
            return;
        }

        try
        {
            if (string.IsNullOrEmpty(plusParams))
            {
                throw new ArgumentException("uruchom av");
            }

            string[] args = plusParams.Split("/;/");
            if (args.Length == 0)
            {
                throw new ArgumentException("ilosc arg");
            }

            if (args[0] != "-f")
            {
                return;
            }

            string result;
            if (args.Length == 3)
            {
                result = StatusText(GetScanner().Scan(args[1], int.Parse(args[2])));
            }
            else
            {
                result = StatusText(GetScanner().Scan(args[1]));
            }

            MessageBox.Show("Plik: " + result);
        }
        catch
        {
            Application.Run(new AntivirusForm());
        }
    }

    public AntivirusForm()
    {
        InitializeComponent();
    }

    private AntivirusScanner GetScanner()
    {
        return _scanner ??= new AntivirusScanner(
            @"C:\Program Files\Windows Defender\MpCmdRun.exe"
        );
    }

    private static string StatusText(int code, bool includeDescription = true)
    {
        return code switch
        {
            0 => includeDescription ? "OK - Plik jest czysty!" : "OK",
            1 => includeDescription ? "WIRUS - Plik jest zagrożeniem!" : "WIRUS",
            2 => "Plik nie istnieje.",
            3 => "Błąd.",
            4 => "Timeout - przekroczono limit czasu.",
            5 => "Plik jest za duży.",
            _ => string.Empty,
        };
    }
}
