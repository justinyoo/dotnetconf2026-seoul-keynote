#!/usr/bin/env dotnet
#:include ./pet-catalog.cs
#:property PublishAot=false

foreach (Pet pet in PetStore.All) {
    Console.WriteLine(PetRules.Describe(pet));
}

// > dotnet format petstore.cs
