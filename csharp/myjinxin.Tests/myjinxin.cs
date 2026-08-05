namespace myjinxin.Tests;

public class myjinxin
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void BasicTests()
    {
        var kata = new Kata();

        Assert.That(kata.Withdraw(40), Is.EqualTo(new int[] { 0, 0, 2 }));

        Assert.That(kata.Withdraw(250), Is.EqualTo(new int[] { 2, 1, 0 }));

        Assert.That(kata.Withdraw(260), Is.EqualTo(new int[] { 2, 0, 3 }));

        Assert.That(kata.Withdraw(230), Is.EqualTo(new int[] { 1, 1, 4 }));

        Assert.That(kata.Withdraw(60), Is.EqualTo(new int[] { 0, 0, 3 }));

        Assert.That(kata.Withdraw(3010), Is.EqualTo(new int[] { 29, 1, 3 }));

        Assert.That(kata.Withdraw(6180), Is.EqualTo(new int[] { 61, 0, 4 }));
    }
}
