public class ApiTests
{
    [Fact]
    public async Task SlowRequest()
    {
        if (Environment.GetEnvironmentVariable("DEMO_MODE") == "timeout")
            await Task.Delay(TimeSpan.FromSeconds(15), TestContext.Current.CancellationToken);

        Assert.True(true);
    }

    [Fact]
    public void BrokenRequest()
    {
        if (Environment.GetEnvironmentVariable("DEMO_MODE") == "fail")
            Assert.Fail("Intentional failure for the demo");
    }
}
