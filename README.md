# safari-on-windows

> Preview and test any website in **real WebKit (iOS Safari)** and **real Chromium (Android Chrome)** engines — straight from a Windows desktop, no Mac and no physical phone required.

<p align="center">
  <img src="docs/screenshot.png" alt="Safari on Windows — app screenshot" width="520">
</p>

<p align="center">
  <img alt="platform" src="https://img.shields.io/badge/platform-Windows-blue">
  <img alt="framework" src="https://img.shields.io/badge/.NET-WPF-512BD4">
  <img alt="engine" src="https://img.shields.io/badge/engine-WebKit%20%2B%20Chromium-success">
  <img alt="license" src="https://img.shields.io/badge/license-MIT-green">
</p>

---

## Why this exists

Chrome's device toolbar (the "iPhone" mode in DevTools) only changes the screen size and user-agent string — it still renders with **Chrome's Blink engine**. A real iPhone always uses Apple's **WebKit** engine, even inside Chrome or Firefox on iOS. That gap means a page can look perfect in Chrome's emulator and still break on a real iPhone.

This tool closes that gap. It drives **genuine WebKit and Chromium engines** via [Microsoft Playwright](https://playwright.dev/dotnet/), so the bugs that only appear on iOS Safari (animation quirks, `opacity` handling, form-control styling, viewport units) show up where you can actually see and fix them — on Windows.

## Features

- Enter any URL and open it in a real engine window.
- One-click device profiles for **iPhone, iPad, and Android** phones (correct viewport, device-scale-factor, user-agent, and touch emulation).
- **WebKit** engine for Apple devices, **Chromium** engine for Android devices.
- Engine binaries download automatically on first run — no manual setup.
- Clean, modern dark UI.

## Requirements

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or the version your project targets)
- Visual Studio 2022 / 2026 (or `dotnet` CLI)

## Setup

1. **Clone the repo**
   ```bash
   git clone https://github.com/Trusttobitcoin/safari-on-windows.git
   cd safari-on-windows
   ```

2. **Restore the Playwright package** (Visual Studio does this automatically on open; or via CLI):
   ```bash
   dotnet restore
   ```

3. **Build once** — this is required so Playwright generates its install helper:
   ```bash
   dotnet build
   ```

4. **Run it**
   ```bash
   dotnet run --project MobileTester
   ```
   or press **F5** in Visual Studio.

> On the very first launch the app downloads the WebKit / Chromium engine binaries (one-time, a minute or two). After that, launches are instant.

## How to use

1. Type the URL you want to test in the **URL** box.
2. Pick a device from the **Device** dropdown (iPhone/iPad → WebKit, Pixel/Galaxy → Chromium).
3. Click **Launch**.
4. A real engine browser window opens at that device's profile. Inspect, scroll, and reproduce iOS/Android-specific issues.

## How it works

The app uses Playwright's device registry to load each profile, then launches the matching engine:

```csharp
using var playwright = await Playwright.CreateAsync();

// WebKit for Apple devices, Chromium for Android
IBrowserType engine = isApple ? playwright.Webkit : playwright.Chromium;

await using var browser = await engine.LaunchAsync(new() { Headless = false });
var device  = playwright.Devices["iPhone 13"];      // viewport, UA, scale, touch
await using var context = await browser.NewContextAsync(device);
var page = await context.NewPageAsync();
await page.GotoAsync(url);
```

## A note on accuracy

Playwright's WebKit is built from upstream WebKit sources — extremely close to iOS Safari and ideal for catching CSS/JS rendering differences. For a final, shipping-critical check, one pass on a real device cloud (e.g. BrowserStack or Appetize) is still recommended, since a few platform-specific behaviors (certain codecs, PWA edge cases) can differ on actual Apple hardware.

## Tech stack

- **C# / WPF** — desktop UI
- **Microsoft.Playwright** — real browser engine automation
- **WebKit + Chromium** — the rendering engines

## License

Released under the [MIT License](LICENSE).
