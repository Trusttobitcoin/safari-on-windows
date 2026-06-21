using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Playwright;

namespace MobileTester
{
    public partial class MainWindow : Window
    {
        // Each entry: display name -> (Playwright device descriptor name, engine)
        // iPhone/iPad use the "webkit" engine (real Safari engine).
        // Android phones use the "chromium" engine (real Chrome/Android engine).
        private static readonly List<DeviceEntry> Devices = new()
        {
            new("iPhone 16 (WebKit/Safari)",        "iPhone 15",        "webkit"),
            new("iPhone 15 (WebKit/Safari)",        "iPhone 15",        "webkit"),
            new("iPhone 14 (WebKit/Safari)",        "iPhone 14",        "webkit"),
            new("iPhone 13 (WebKit/Safari)",        "iPhone 13",        "webkit"),
            new("iPhone 13 Pro Max (WebKit)",       "iPhone 13 Pro Max","webkit"),
            new("iPhone SE (WebKit/Safari)",        "iPhone SE",        "webkit"),
            new("iPad Pro 11 (WebKit/Safari)",      "iPad Pro 11",      "webkit"),
            new("Pixel 7 (Chromium/Android)",       "Pixel 7",          "chromium"),
            new("Pixel 5 (Chromium/Android)",       "Pixel 5",          "chromium"),
            new("Galaxy S9+ (Chromium/Android)",    "Galaxy S9+",       "chromium"),
            new("Galaxy S24 (Chromium/Android)",    "Galaxy S9+",       "chromium"),
            new("Desktop Chrome",                   "Desktop Chrome",   "chromium"),
            new("Desktop Safari (WebKit)",          "Desktop Safari",   "webkit"),
        };

        public MainWindow()
        {
            InitializeComponent();
            foreach (var d in Devices)
                DeviceBox.Items.Add(d.Display);
            DeviceBox.SelectedIndex = 0;
        }

        private async void LaunchBtn_Click(object sender, RoutedEventArgs e)
        {
            string url = UrlBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Enter a URL first.");
                return;
            }
            if (!url.StartsWith("http://") && !url.StartsWith("https://") && !url.StartsWith("file:"))
                url = "https://" + url;

            var entry = Devices[DeviceBox.SelectedIndex];

            LaunchBtn.IsEnabled = false;
            try
            {
                await LaunchAsync(url, entry);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                SetStatus("");
            }
            finally
            {
                LaunchBtn.IsEnabled = true;
            }
        }

        private async Task LaunchAsync(string url, DeviceEntry entry)
        {
            SetStatus("Starting engine...");

            // Ensure browser binaries are installed (first run downloads them).
            // This is the C# equivalent of "playwright install".
            Microsoft.Playwright.Program.Main(new[] { "install", entry.Engine });

            using var playwright = await Playwright.CreateAsync();

            IBrowserType browserType = entry.Engine == "webkit"
                ? playwright.Webkit
                : playwright.Chromium;

            await using var browser = await browserType.LaunchAsync(new()
            {
                Headless = false   // open a visible window
            });

            // Pull the device profile (viewport, userAgent, scale factor, touch).
            var device = playwright.Devices[entry.DeviceDescriptor];

            await using var context = await browser.NewContextAsync(device);
            var page = await context.NewPageAsync();

            SetStatus($"Loading on {entry.Display}...");
            await page.GotoAsync(url, new() { Timeout = 60000, WaitUntil = WaitUntilState.Load });
            SetStatus($"Open: {entry.Display}. Close the browser window when done.");

            // Keep the window open until the user closes the browser/page.
            var tcs = new TaskCompletionSource();
            page.Close += (_, __) => tcs.TrySetResult();
            context.Close += (_, __) => tcs.TrySetResult();
            await tcs.Task;

            SetStatus("");
        }

        private void SetStatus(string msg) =>
            Dispatcher.Invoke(() => StatusText.Text = msg);

        private void TitleBar_Drag(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        private void Min_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState.Minimized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private record DeviceEntry(string Display, string DeviceDescriptor, string Engine);
    }
}