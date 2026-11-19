#!/usr/bin/env dotnet

#:property PublishAot=false

#:ref ./shared/pet-rules.cs

#:include ./pet-catalog.cs

foreach (Pet pet in PetStore.All) {
    Console.WriteLine(PetRules.Describe(pet));
}

// > dotnet format petstore.cs
