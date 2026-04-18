using Domain.ValueObject;
using FluentAssertions;
using NUnit.Framework;

namespace IndieFilmPlatform.Tests.Domain;

[TestFixture]
public class YearTests
{
    [Test]
    public void Constructor_WithValidYear_ShouldCreate()
    {
        var year = new Year(2025);
        year.Value.Should().Be(2025);
    }

    [TestCase(1887)]
    [TestCase(1900)]
    [TestCase(2100)]
    public void Constructor_WithInvalidYear_ShouldThrow(int invalidYear)
    {
        TestDelegate act = () => new Year(invalidYear);
        Assert.That(act, Throws.ArgumentException);
    }
}