Streamer wrapper for SampSharp
=====================

[![CI](https://github.com/ikkentim/SampSharp-streamer/actions/workflows/dotnet.yml/badge.svg)](https://github.com/ikkentim/SampSharp-streamer/actions/workflows/dotnet.yml)

A wrapper of the popular SA-MP [streamer plugin](https://github.com/samp-incognito/samp-streamer-plugin) for [SampSharp](https://github.com/ikkentim/SampSharp) 0.x.

## Requirements

- SampSharp 0.12.0 or later, on .NET 6 or .NET 10
- The streamer plugin 2.9.6, loaded by the server

## Packages

| Package | For game modes using |
|---|---|
| [SampSharp.Streamer](https://www.nuget.org/packages/SampSharp.Streamer) | SampSharp.GameMode |
| [SampSharp.Streamer.Entities](https://www.nuget.org/packages/SampSharp.Streamer.Entities) | SampSharp.Entities |

## SampSharp.GameMode

The extension is loaded automatically. Dynamic items are created with their classes, such as `DynamicObject` and `DynamicArea`. Functions of the streamer itself are on the `IStreamer` service:

```csharp
var streamer = Services.GetService<IStreamer>();
streamer.Update(player);
```

## SampSharp.Entities

Register the service and enable the events in your startup class:

```csharp
public void Configure(IServiceCollection services)
{
    services
        .AddTransient<IStreamerService, StreamerService>()
        .AddSystemsInAssembly();
}

public void Configure(IEcsBuilder builder)
{
    builder
        .EnableSampEvents()
        .EnableStreamerEvents();
}
```

Dynamic items are created with `IStreamerService`.

## License

SampSharp.Streamer is licensed under the [Apache License 2.0](https://github.com/ikkentim/SampSharp-streamer/blob/master/LICENSE).

The NuGet packages of versions 0.10.0-alpha1 and 0.10.0 erroneously declare the MIT license in their metadata.
