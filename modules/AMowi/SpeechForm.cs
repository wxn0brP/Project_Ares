using System.Speech.Synthesis;

namespace Ares;

public sealed partial class SpeechForm : Form
{
    private readonly SpeechSynthesizer _synthesizer = new();
    private int _phraseIndex;

    private static readonly string[] Phrases =
    [
        "Szarap",
        "Towarzysz ma zawsze racje",
        "I Prawidłowo",
        "Witajcie Drodzy Aresowicze!",
        "Dobre Aresowe",
        "Gdzie dwoch się bije tam towarzysz korzysta",
        "No to idziemy Aresować",
        "Towarzysz OPCJE!",
        "Co było a nie jest nie pisze się w rejestr",
        "Zawsze mogło być gorzej",
        "Gdzie bluescreenów 6 tam dysk umarł taka smutna wieść",
        "1 bluescreen to nie koniec świata",
        "Dawaj aresa bo nie zdzierżę z tym lindołsem",
        "Oficjalna strona Projektu Ares to projektares.tk",
        "Jak Mówił Poeta Aresa się kupuje a nie piraci z neta",
    ];

    public void Init(string plusParams, string configJson)
    {
        Application.Run(this);
    }

    public SpeechForm()
    {
        InitializeComponent();
    }

    public void Say(string text)
    {
        Task.Run(() =>
        {
            try
            {
                _synthesizer.SetOutputToDefaultAudioDevice();
                _synthesizer.Speak(text);
            }
            catch
            {
                // Speech synthesis is optional and may be unavailable in a VM.
            }
        });
    }

    private void OnSpeakClick(object? sender, EventArgs args)
    {
        string text = _inputBox.Text;
        if (!string.IsNullOrWhiteSpace(text))
        {
            Say(text);
            return;
        }

        Say(Phrases[_phraseIndex]);
        _phraseIndex = (_phraseIndex + 1) % Phrases.Length;
    }
}
