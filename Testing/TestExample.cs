namespace TUnit.Generated.Testing;

public class TestExample
{
    [Before(HookType.Test)]
    public void Before()
    {
        Console.WriteLine("Hello, Testing!");
    }

    [Test]
    public async Task Test()
    {
        var actual = Add(1, 5);
        var expected = 6;

        await Assert.That(actual).IsEqualTo(expected);
    }

    public int Add(int a, int b)
    {
        return a + b;
    }
}