# Control Gallery

This is a Windows desktop reference app built with .NET 10, WinForms and Blazor Hybrid. The UI is HTML and CSS rendered in WebView2. Start with the next section when another project references this repo for its appearance.

## Reuse a theme in another project

Work in the **destination** repo and follow its instructions. Keep its framework, content, layout, bindings and behavior. When asked for one look, apply that theme and mode directly. Leave the gallery, picker, sample data, WinForms host and build output here unless requested. Copy from source using destination-relative paths so the new app works without this checkout.

### Quick start for Matrix dark

Copy `controls.css` and `matrix.css` from `src/wwwroot/` into the target's public `styles/` directory. Load the base first, then Matrix, then the target's layout rules. In Blazor, link the files globally in the host HTML. Put the classes and attribute on **one ancestor** of the controls. The following example also works as plain HTML.

```html
<link rel="stylesheet" href="styles/controls.css">
<link rel="stylesheet" href="styles/matrix.css">

<div class="control-theme dark" data-theme="Matrix">
  <section class="card">
    <h2>Connection</h2>
    <div class="stack">
      <label>Server
        <span class="field"><input type="text" value="localhost"></span>
      </label>
      <div class="actions">
        <button type="button" class="primary">Connect</button>
        <button type="button" class="outline">Cancel</button>
      </div>
    </div>
  </section>
</div>
```

Replace the example with real controls. For a full-window surface, give the wrapper `min-height: 100vh` and remove the host page's default body margin. Keep page widths, grid, padding and breakpoints in the destination's layout CSS. The shared styles are scoped to `.control-theme` and use native CSS nesting and `color-mix()`. Check for conflicting selectors such as Bootstrap's `.card` or `.row` inside the wrapper.

### Files and switches

All themes use `src/wwwroot/controls.css`. Add only the files for the requested designs. The values below are case-sensitive.

| `data-theme` | Additional files under `src/wwwroot/` | Default appearance |
| --- | --- | --- |
| `Standard` | None | Segoe UI, violet, 8 px corners |
| `Sketchy` | `sketchy.css` and the adjacent `fonts/` folder including both OFL licenses | Neucha, Cabin Sketch, blue, graph paper |
| `Matrix` | `matrix.css` | Cascadia Mono or Consolas, green, 2 px corners, scan lines and corner marks |

- Add `dark` to the wrapper for dark mode. Remove it for light mode. Change `data-theme` independently. Use `compact` for smaller spacing or `still` to disable motion. Respect reduced-motion preferences.
- Leave `data-accent` and inline styles off for the defaults. For a custom accent, override `--accent`, `--on-accent` and `--focus` together for contrast. Override `--radius` with a CSS length. The gallery's `data-accent` identifies the selected swatch for contrast handling. It does not set the color itself.
- For falling code in Blazor, copy `src/CodeRain.razor` into the target component namespace and render `<CodeRain />` as the first child of the Matrix wrapper. Render it only while Matrix is active. It needs no gallery services. For other stacks, use its markup as a template. Render an `aria-hidden="true"` div with class `rain` containing text spans with staggered negative animation delays and positive durations. The CSS supplies motion and masking.
- Reuse the markup patterns in `src/Gallery.razor`. Wrap inputs in `.field`, group buttons with `.actions`, use `.segments` with `aria-pressed` for exclusive choices, and put switches inside `.toggles`. The app supplies events, labels, values, keyboard behavior and state. For a styled range, update `--fill` to the current percentage.
- For custom widgets, use the wrapper's CSS variables. Use `--canvas`, `--panel`, `--input`, `--line` and `--edge` for surfaces and borders, `--text`, `--ink` and `--muted` for text, and `--accent`, `--on-accent` and `--focus` for interaction. Matrix headings use `--signal`. In a native UI without HTML, translate these values and the matching component rules into the target's styling system.
- Verify the result in the destination with real content. Check keyboard focus, active and disabled controls, narrow widths, contrast, local font loading and unaffected UI outside the wrapper. Compare with the corresponding gallery theme and mode.

## Work on this repo

- Keep application files and the solution in `src/`. Keep generated files under ignored `bin/` and `obj/` directories. Use framework-dependent Windows x64 publishing. Keep the root free of helper scripts and build output.
- `Program.cs` owns the native window, title bar and dependency injection. `Gallery.razor` and `Gallery.razor.cs` own markup and state. `Calendar.razor`, `Icon.razor` and `CodeRain.razor` contain the supporting components. Paths here are relative to `src/`.
- Keep reusable styles in `wwwroot/controls.css` or the matching theme file. Keep the demo layout and picker in `wwwroot/gallery.css`. Load styles through `wwwroot/index.html`. Preserve offline operation and the font licenses.
- Keep the CSS defaults in sync with `ThemeSettings` and `Colors`. Changing theme or mode should preserve entered values. Each theme remembers its own accent and radius for the session. Reset restores the active theme's defaults and leaves the theme and mode selected.
- Check `git status` before editing. Preserve existing work. Inspect each text file's line endings first, preserve them exactly and avoid mixed endings or normalization. Run `git diff --check` and review new files as well. Keep UI copy functional and avoid marketing text.

### Requirements for every new theme

**Every theme developed here must be reusable in other repositories.** A new theme is complete only when another app can reproduce its appearance without this checkout, the gallery layout, the picker or the .NET host.

1. Put theme-specific styles in a separate CSS file beside `controls.css`. Scope them to `.control-theme[data-theme="Name"]`. Supply working light and dark defaults in CSS without requiring inline values from C#.
2. Bundle required assets and licenses locally with relative paths. Keep optional effects independent of gallery services.
3. Update the **Files and switches** table with the exact theme name, files and defaults. Document any extra markup or optional effects needed to reproduce the look.
4. Copy only the documented files into a separate folder. Adapt the plain HTML example above to the new theme and verify both modes offline. Compare them with the gallery and check that controls outside the wrapper keep their original styling.

### Build and verify

Run from the repo root in PowerShell with the .NET 10 SDK. Published builds require the .NET 10 Desktop Runtime x64 and WebView2 Runtime.

```powershell
dotnet build src/ControlGallery.sln -c Release -warnaserror
dotnet run --project src/ControlGallery.csproj -c Release
```

To publish, close the running copy from the output folder first.

```powershell
dotnet publish src/ControlGallery.csproj -c Release -r win-x64 --self-contained false -p:DebugType=None -p:DebugSymbols=false -o src/bin/publish/framework-dependent
```

For shared UI changes, check every theme in light and dark mode, the native title bar, a narrow window and the initial layout at 125% scaling. Exercise the affected controls, switch themes and return, then check Reset. Test the portable example above without loading `gallery.css` or any gallery code. Report any checks you could not run.
