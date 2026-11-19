public static class PetStore
{
    public static IReadOnlyList<Pet> All { get; } =
        [(Pet)new Dog("Bori"), (Pet)new Cat("Nabi"), (Pet)new Bird("Saebom")];
}