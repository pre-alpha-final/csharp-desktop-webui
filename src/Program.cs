using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace ControlGallery;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var window = new Form
        {
            Text = "Control gallery",
            StartPosition = FormStartPosition.CenterScreen,
            AutoScaleMode = AutoScaleMode.Dpi,
            ShowIcon = false
        };

        window.MinimumSize = window.LogicalToDeviceUnits(new Size(380, 420));
        window.ClientSize = window.LogicalToDeviceUnits(new Size(1120, 808));
        var workArea = Screen.FromControl(window).WorkingArea;
        window.Size = new Size(Math.Min(window.Width, workArea.Width), Math.Min(window.Height, workArea.Height));

        var services = new ServiceCollection();
        services.AddWindowsFormsBlazorWebView();
        services.AddSingleton(new WindowTheme(window));
        using var provider = services.BuildServiceProvider();

        var view = new BlazorWebView
        {
            HostPage = "wwwroot/index.html",
            Services = provider,
            Dock = DockStyle.Fill
        };
        view.RootComponents.Add<Gallery>("#app");
        window.Controls.Add(view);
        Application.Run(window);
    }
}

internal sealed class WindowTheme(Form window)
{
    public void SetDark(bool dark)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041)) return;

        const int useImmersiveDarkMode = 20;
        int value = dark ? 1 : 0;
        DwmSetWindowAttribute(window.Handle, useImmersiveDarkMode, ref value, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
