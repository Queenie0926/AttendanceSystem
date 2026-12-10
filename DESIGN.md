# Staffly Design

**Style: Neumorphism (Soft UI)** on the Staffly palette. Surfaces share the canvas colour and are told apart by soft light and dark shadows. Product context is in [PRODUCT.md](PRODUCT.md).

## Targets
- Screens: 1920×1080 at 100–150% Windows scaling. At 150% that is about 1280×720 logical pixels, less the taskbar.
- Main window: 1240×760, minimum 980×620.
- Themes: light, plus Windows High Contrast.
- Input: mouse and keyboard.

## Stack
WPF on .NET 9, no UI library. Styles are hand-written in `Theme/Tokens.xaml`, `Theme/Controls.xaml` and `Theme/Brand.xaml`. Views use code-behind. Follow that unless a change is agreed.

## Color (current)
Use the brush keys in `Theme/Tokens.xaml`; do not add hex values to views.

| Role | Keys | Base value |
|---|---|---|
| Canvas and surfaces | `CanvasBrush`, `SurfaceBrush`, `SurfaceMutedBrush`, `InputBrush` | `#F3ECE4` (both) |
| Borders | `BorderBrush`, `BorderStrongBrush` | `#EFE7DD`, `#DDD0C0` |
| Text | `TextPrimaryBrush`, `TextSecondaryBrush`, `TextMutedBrush` | `#450E15`, `#6B4A45`, `#735750` |
| Primary action | `PrimaryBrush` and hover, pressed, soft | `#BC2D29` |
| Accent (active nav, focus, highlights; not text on light) | `AccentBrush`, `AccentStrongBrush`, `AccentSoftBrush` | `#FFA102` |
| Sidebar | `Sidebar*Brush` | `#450E15` |
| Status, each with a soft fill | `Success*`, `Warn*`, `Danger*`, `Neutral*` | |

Status is always shown with a text label, never by color alone.

## Type (current)
- `FontFamilyDisplay`: Segoe UI Variable Display. `FontFamilyBase`: Segoe UI Variable Text. Both fall back to Segoe UI.
- Sizes: label 11, small 12, body 13, section 15, page title 26.
- At most 4 text styles per screen.

## Shape and spacing
- Corner radius: control 12, well 16, card 20, badge 11, sidebar 24.
- Control height: 40.
- Spacing scale for new work: 4, 8, 12, 16, 24, 32. Existing XAML also uses other values (for example 10, 14, 19, 28, 36).
- Shadows: draw them with `Helpers/SoftBorder.cs`. Raised (elevation 7-8) for cards and the sidebar, raised (2-5) for buttons, badges and avatars, inset for inputs, tables, tracks and pressed or active states. `DropShadowEffect` is only for popups and menus.
- Leave about 24 px around raised cards. Inside a `ScrollViewer`, put that room on the content margin, or the shadows are clipped.
- Shadow pairs: `Shadow*`, `ShellShadow*` (sidebar), `PrimaryShadow*` (red fills). `EdgeBrush` is the hairline.

## Components
Reuse the styles in `Theme/Controls.xaml` before adding new ones: primary, secondary, subtle, icon and row-action buttons; text, password, search, combo and date inputs; data grid; badges, count chips, avatars; segmented tabs; cards; page title, subtitle, section and field label text.

## High Contrast
`Theme/HighContrast.xaml` maps every brush to a Windows system color, and `Helpers/ThemeManager.cs` merges it while High Contrast is on.
- Reference brushes with `DynamicResource`.
- A new brush in `Theme/Tokens.xaml` needs a matching entry in `Theme/HighContrast.xaml`.
- Set brushes from code with `SetResourceReference`, not `FindResource`.

## Known gaps
- High Contrast has been checked only with simulated colors, not a real Windows contrast theme.
- Popup and menu drop shadow colors are still hex values (`Theme/Controls.xaml`).
- Soft edges on inputs and cards are below 3:1 contrast; text, focus rings and primary actions carry the contrast.
- Keyboard use, screen reader output and 150% scaling still need a manual pass in the running app.

## Identity
Keep the product name, logo assets, tagline and terminology listed in PRODUCT.md.
