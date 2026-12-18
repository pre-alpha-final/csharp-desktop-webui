using System.Runtime.InteropServices;

namespace ControlGallery;

public partial class Gallery
{
    private static readonly Dictionary<string, string> Greetings = new()
    {
        ["English (US)"] = "Hello, world!", ["Deutsch"] = "Hallo, Welt!",
        ["Español"] = "¡Hola, mundo!", ["Français"] = "Bonjour, le monde !",
        ["Polski"] = "Witaj, świecie!", ["日本語"] = "こんにちは、世界！"
    };
    private static readonly string[] Languages = [.. Greetings.Keys];
    private static readonly string[] Sizes = ["Small", "Medium", "Large"];
    private static readonly string[] Alignments = ["Left", "Center", "Right"];
    private static readonly Dictionary<string, string> Colors = new()
    {
        ["Violet"] = "#6751e8", ["Blue"] = "#2563eb", ["Teal"] = "var(--teal)",
        ["Orange"] = "#cc540b", ["Rose"] = "#d73468", ["Slate"] = "#485a72"
    };
    private static readonly Dictionary<string, string> Alerts = new()
    {
        ["Success"] = "Changes saved successfully.", ["Warning"] = "You have unsaved changes.",
        ["Error"] = "Unable to save changes."
    };

    private enum Design { Standard, Sketchy, Matrix }
    private static readonly Design[] Designs = Enum.GetValues<Design>();

    // Keep each theme's color and shape when switching between previews.
    private sealed class ThemeSettings(Design design)
    {
        public string Accent { get; set; } = design switch
        {
            Design.Matrix => "Teal",
            Design.Sketchy => "Blue",
            _ => "Violet"
        };
        public int Radius { get; set; } = design == Design.Matrix ? 2 : 8;
    }

    private readonly Dictionary<Design, ThemeSettings> settings =
        Designs.ToDictionary(item => item, item => new ThemeSettings(item));
    private Design design = Design.Standard;
    private ThemeSettings Appearance => settings[design];

    private bool dark, compact, animate, reveal, bold, italic, underline, liked, running;
    private string name = "", password = "", message = "", language = "", size = "", alignment = "";
    private string status = "", toastType = "";
    private string? toast;
    private int quantity, progress, resetVersion;
    private CancellationTokenSource? runTimer, toastTimer;

    protected override void OnInitialized() => Reset();

    private void Reset()
    {
        Stop(ref runTimer);
        Stop(ref toastTimer);
        resetVersion++;
        toast = null;
        compact = reveal = italic = underline = liked = running = false;
        animate = bold = true;
        name = "Alex Morgan";
        password = "sample1234";
        message = "";
        language = Languages[0];
        size = Sizes[1];
        alignment = Alignments[0];
        quantity = 3;
        settings[design] = new ThemeSettings(design);
        progress = 64;
        status = "Success";
    }

    private static string Pressed(bool value) => value ? "true" : "false";

    private void SetDark(bool useDark)
    {
        dark = useDark;
        WindowTheme.SetDark(dark);
    }

    private Task Copy()
    {
        try
        {
            Clipboard.SetText(string.IsNullOrWhiteSpace(message) ? Greetings[language] : message);
            return ShowToast("Copied to clipboard.", "Success");
        }
        catch (ExternalException)
        {
            return ShowToast("Clipboard is busy. Try again.", "Error");
        }
    }

    private async Task ToggleRun()
    {
        Stop(ref runTimer);
        running = !running;
        if (!running) return;

        if (progress == 100) progress = 0;
        runTimer = new();
        var token = runTimer.Token;
        try
        {
            while (progress < 100)
            {
                await Task.Delay(100, token);
                token.ThrowIfCancellationRequested();
                progress++;
                StateHasChanged();
            }
            running = false;
            await ShowToast("Run complete.", "Success");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }

    private async Task ShowToast(string text, string type)
    {
        Stop(ref toastTimer);
        toast = text;
        toastType = type;
        StateHasChanged();
        toastTimer = new();
        var token = toastTimer.Token;
        try
        {
            await Task.Delay(2800, token);
            if (!token.IsCancellationRequested) toast = null;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }

    private static void Stop(ref CancellationTokenSource? timer)
    {
        timer?.Cancel();
        timer?.Dispose();
        timer = null;
    }

    public void Dispose()
    {
        Stop(ref runTimer);
        Stop(ref toastTimer);
    }
}
