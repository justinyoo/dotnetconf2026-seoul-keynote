Pet pet = new Dog("Bori");
string name = pet switch
{
    Cat cat   => cat.Name,
    Dog dog   => dog.Name,
    // Bird bird => bird.Name,
    // Shark shark => shark.Name,
};
Console.WriteLine($"{pet.Value?.GetType().Name}: {name}");

public record Cat(string Name);
public record Dog(string Name);
public record Bird(string Name);
public record Shark(string Name);

public union Pet(Cat, Dog, Bird);
