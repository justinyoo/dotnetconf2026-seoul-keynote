#!/usr/bin/env dotnet

#:property OutputType=Library
#:property PublishAot=false

public record Cat(string Name);
public record Dog(string Name);
public record Bird(string Name);
public union Pet(Cat, Dog, Bird);

public static class PetRules
{
    public static string Describe(Pet pet) => pet switch
    {
        Dog dog   => $"{dog.Name} (Dog)",
        Cat cat   => $"{cat.Name} (Cat)",
        Bird bird => $"{bird.Name} (Bird)",
    };
}