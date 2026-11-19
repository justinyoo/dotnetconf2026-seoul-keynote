#:property Features=runtime-async=on

await LoadPetsAsync();

static async Task LoadPetsAsync()
{
    await Task.Yield();
    Console.WriteLine(Environment.StackTrace);
}