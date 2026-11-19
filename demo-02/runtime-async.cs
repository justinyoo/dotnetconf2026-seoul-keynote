#:property Features=runtime-async=off

await LoadPetsAsync();

static async Task LoadPetsAsync()
{
    await Task.Yield();
    Console.WriteLine(Environment.StackTrace);
}