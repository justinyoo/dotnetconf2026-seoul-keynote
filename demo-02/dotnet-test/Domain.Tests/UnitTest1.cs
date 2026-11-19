public class PetNameTests
{
    [Theory]
    [InlineData("  Bori  ", "Bori")]
    [InlineData("Mandu", "Mandu")]
    public void NormalizesPetName(string input, string expected)
    {
        Assert.Equal(expected, NormalizePetName(input));
    }

    private static string NormalizePetName(string name) => name.Trim();
}
