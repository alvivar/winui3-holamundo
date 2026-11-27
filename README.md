# HolaMundo — WinUI 3 Desktop Showcase

An interactive Windows desktop app built with C#, .NET 10 LTS, and Windows App SDK 2.6.4. Use the navigation pane, search, or Home cards to explore seven sections:

| Section | Try it |
| --- | --- |
| Home | Switch themes and system backdrops, and watch live window metrics. |
| Buttons & Actions | Format a note with toggles and split buttons, and try a three-state selection. |
| Layouts & Panels | Arrange tiles in five panels, change container settings, and zoom a coordinate sheet. |
| Inputs & Forms | Build a workshop card with live input, scheduling, rating, and color controls. |
| Menus, Dialogs & Feedback | Review a draft with keyboard shortcuts, flyouts, dialogs, and progress indicators. |
| Collections & Tabs | Reorder tasks, filter assets, navigate a folder tree, and manage document tabs. |
| Desktop & Windowing | Switch native presenters, resize and position windows, open companions, and pick files or folders. |

For the original bare Hello World app, use the Git tag `v0.1-minimal-template`.

## Run and build

On Windows x64 with the .NET 10 SDK installed:

```sh
dotnet run -p:Platform=x64
```

To build without launching:

```sh
dotnet build -p:Platform=x64
dotnet build -c Release -p:Platform=x64
```

## Publish

```sh
dotnet publish HolaMundo.csproj -c Release -p:Platform=x64 -o dist/win-x64
```

The app runs unpackaged (no MSIX). The publish folder contains `HolaMundo.exe` and the self-contained .NET and Windows App SDK runtimes. Distribute the **entire** `dist/win-x64` folder, not just the executable.
