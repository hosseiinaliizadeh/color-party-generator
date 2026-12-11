# Color Party Generator

A WinForms named-color palette and random full-screen color generator with RGB and HEX display.

## Overview

A playful color explorer and full-screen background color changer.

## Features

- Enter .NET named colors
- list colored items with name, RGB and HEX
- random RGB background every second
- nearest .NET named color for arbitrary RGB
- custom palette mode.

## Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

## Getting started

1. Clone or download this repository and extract it if needed.
2. Open `ColorPartyGenerator.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

## How to use

Enter a name such as Red or Goldenrod and add it, or enable Random. Click Start to begin the full-screen display. Close the window to stop.

## Notes and limitations

Random RGB values remain unrestricted; approximate names are labeled as nearest rather than exact. This app displays rapidly changing full-screen colors; avoid using it if you are sensitive to flashing or strong color changes.

## Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

## Project structure

- `ColorPartyGenerator.sln` — Visual Studio solution
- `ColorPartyGenerator/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

## License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.

## Color formats

Example: `Goldenrod | RGB(218, 165, 32) | #DAA520`. A random color has an exact name only when its RGB equals an opaque non-system .NET `KnownColor`; otherwise `Nearest: ...` identifies the closest named color by squared RGB distance. The displayed RGB and HEX always refer to the actual color, not the nearest named color. The original 1-second timer remains unchanged.
