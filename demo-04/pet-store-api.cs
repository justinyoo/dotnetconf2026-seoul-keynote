#!/usr/bin/env dotnet

#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

using Microsoft.AspNetCore.Http.HttpResults;

string[] pets = ["Bori (Dog)", "Nabi (Cat)", "Saebom (Bird)"];

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();

var app = builder.Build();

app.MapGet("/pets", () => pets);

app.Run();