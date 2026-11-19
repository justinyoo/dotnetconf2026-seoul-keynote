#!/usr/bin/env dotnet

#:sdk Microsoft.NET.Sdk.Web

#:property PublishAot=false
#:property EnableDefaultRazorComponentItems=false

#:ref ./shared/pet-rules.cs

#:include ./pet-catalog.cs

string[] pets = PetStore.All.Select(PetRules.Describe).ToArray();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/pets", () => pets);

app.Run();