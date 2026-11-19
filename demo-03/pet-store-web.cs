#!/usr/bin/env dotnet

#:sdk Microsoft.NET.Sdk.Web
#:package IgniteUI.Blazor.Lite@1.*

#:property PublishAot=false
#:property OutputType=Exe

#:ref ./shared/pet-rules.cs

#:include ./pet-catalog.cs
#:include ./components/App.razor
#:include ./components/PetCard.razor

using PetsApp;

string[] pets = PetStore.All.Select(PetRules.Describe).ToArray();

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

builder.Services
       .AddRazorComponents()
       .AddInteractiveServerComponents();

builder.Services.AddIgniteUIBlazor();

var app = builder.Build();

app.UseAntiforgery();
app.MapStaticAssets();

app.MapGet("/pets", () => pets);

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();