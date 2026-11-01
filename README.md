# Hello world — WinUI 3

A minimal C# app using .NET 10 LTS and Windows App SDK 2.6.4 (Stable), displaying centered "Hello world" text.

## Run

Requires Windows x64 with the .NET 10 SDK installed.

```sh
dotnet run -p:Platform=x64
```

To build without opening the window:

```sh
dotnet build -p:Platform=x64
```

The app runs without an MSIX package and includes the .NET and Windows App SDK runtimes, so users do not need to install them separately.

## Publish the executable

```sh
dotnet publish HolaMundo.csproj -c Release -p:Platform=x64 -o dist/win-x64
```

The project defines the runtime, self-contained deployment, and trimming settings.

The executable is generated at `dist/win-x64/HolaMundo.exe`. To distribute it, copy the entire `dist/win-x64` folder.
