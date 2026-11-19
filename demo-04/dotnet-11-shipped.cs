#:package Humanizer@*

using Humanizer;

var shipped = new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc);
Console.WriteLine($".NET 11 shipped {shipped.Humanize()}");

// > dotnet run app.cs    first run: restore + build
// > dotnet run app.cs    rerun: served from the cache
