public static class PetStore
{
    public static IReadOnlyList<Pet> All { get; } =
        [new Dog("Bori"), new Cat("Nabi"), new Bird("Saebom")];
}