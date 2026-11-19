#!/usr/bin/env dotnet

#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:include ./components/PetCard.razor

using Microsoft.AspNetCore.Http.HttpResults;
using PetsApp;

string[] pets = ["Bori (Dog)", "Nabi (Cat)", "Saebom (Bird)"];

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();

var app = builder.Build();

app.MapGet("/pets", () => pets);
app.MapGet("/", () => new RazorComponentResult<PetCard>(
    new Dictionary<string, object?> { ["Pets"] = pets }));

app.Run();