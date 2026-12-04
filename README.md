# CircularProgressBar.Maui

[![Release](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/release.yml/badge.svg)](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/release.yml)
[![CI](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/ci.yml/badge.svg)](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/ci.yml)
[![CodeQL](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/codeql.yml/badge.svg)](https://github.com/visviva/CircularProgressBar.Maui/actions/workflows/codeql.yml)
[![NuGet](https://img.shields.io/nuget/v/CircularProgressBar.Maui.svg)](https://www.nuget.org/packages/CircularProgressBar.Maui)

A customizable double-ring circular progress control for .NET MAUI. It supports independent inner
and outer progress values and colors, configurable ring geometry, disabled-state opacity, and
clipped content in the center of the rings.

<img width="473" height="770" alt="image" src="https://github.com/user-attachments/assets/71714c0e-e9a5-4d7f-b64d-11f01dc34f9e" />


## Features

- Independent inner and outer progress values, track colors, and progress colors
- Configurable thickness, spacing, and start angle
- Disabled-state opacity controlled through the standard `IsEnabled` property
- Arbitrary XAML content centered and clipped to the available inner diameter
- Bindable properties suitable for MVVM applications
- Android, iOS, Mac Catalyst, and Windows support

## Installation

Install the package from NuGet:

```shell
dotnet add package CircularProgressBar.Maui
```

No handler registration is required in `MauiProgram.cs`.

## Usage

Add the control namespace to a XAML page and configure the two progress values from `0` to `1`:

```xml
<ContentPage
  xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
  xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
  xmlns:cpb="clr-namespace:CircularProgressBar.Maui;assembly=CircularProgressBar.Maui"
>
  <cpb:CircularProgressBar
    InnerProgress="0.75"
    OuterProgress="0.35"
    RingThickness="30"
    RingSpacing="20"
    StartAngle="90"
    InnerTrackColor="#2F4F4F"
    InnerProgressColor="#00BFFF"
    OuterTrackColor="#483D8B"
    OuterProgressColor="#FFA500"
    DisabledOpacity="0.2"
  >
    <VerticalStackLayout HorizontalOptions="Center" VerticalOptions="Center">
      <Label Text="Inner Content" FontSize="20" />
      <Label Text="75%" FontSize="28" HorizontalTextAlignment="Center" />
    </VerticalStackLayout>
  </cpb:CircularProgressBar>
</ContentPage>
```

All configurable values are bindable:

```xml
<cpb:CircularProgressBar
  InnerProgress="{Binding InnerProgress}"
  OuterProgress="{Binding OuterProgress}"
  InnerTrackColor="{Binding InnerTrackColor}"
  InnerProgressColor="{Binding InnerProgressColor}"
  OuterTrackColor="{Binding OuterTrackColor}"
  OuterProgressColor="{Binding OuterProgressColor}"
  IsEnabled="{Binding IsProgressEnabled}"
  ContentDiameter="{Binding ContentDiameter, Mode=OneWayToSource}"
/>
```

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `InnerProgress` | `float` | `0` | Inner-ring progress, clamped from `0` to `1`. |
| `OuterProgress` | `float` | `0` | Outer-ring progress, clamped from `0` to `1`. |
| `RingThickness` | `float` | `8` | Stroke thickness of both rings. |
| `RingSpacing` | `float` | `4` | Space between the inner and outer rings. |
| `StartAngle` | `float` | `90` | Progress start angle in degrees. |
| `InnerTrackColor` | `Color` | `DarkSlateGrey` | Inner ring background/track color. |
| `InnerProgressColor` | `Color` | `DeepSkyBlue` | Inner ring progress color. |
| `OuterTrackColor` | `Color` | `DarkSlateGrey` | Outer ring background/track color. |
| `OuterProgressColor` | `Color` | `DeepSkyBlue` | Outer ring progress color. |
| `TrackColor` | `Color` | `DarkSlateGrey` | Legacy shared track color; sets both ring track colors. |
| `ProgressColor` | `Color` | `DeepSkyBlue` | Legacy shared progress color; sets both ring progress colors. |
| `DisabledOpacity` | `float` | `0.38` | Ring opacity when `IsEnabled` is `false`. |
| `ContentDiameter` | `float` | Read-only | Diameter available to centered content after drawing. |


## Development

```shell
dotnet tool restore
dotnet restore CircularProgressBar.Maui.slnx
dotnet build CircularProgressBar.Maui.slnx
```

See [AGENTS.md](AGENTS.md) for repository conventions and contribution guidance.

## License

Licensed under the terms in [LICENSE.txt](LICENSE.txt).
