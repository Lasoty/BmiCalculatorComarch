using AutoFixture;
using AutoFixture.AutoMoq;
using BMICalculator.Services;
using Shouldly;

namespace BMICalculator.UnitTests.Services;

[TestFixture]
public class ImperialBmiCalculatorTests
{
    private IFixture _fixture = null!;
    private ImperialBmiCalculator _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization
        {
            ConfigureMembers = true
        });

        _sut = _fixture.Create<ImperialBmiCalculator>();
    }

    [Test]
    [TestCase(150, 65, 24.96)]
    [TestCase(180, 70, 25.82)]
    [TestCase(200, 72, 27.12)]
    [TestCase(120, 60, 23.43)]
    public void CalculateBmi_ValidValues_ReturnsExpected(double weight, double height, double expected)
    {
        // act
        var result = _sut.CalculateBmi(weight, height);

        // assert
        result.ShouldBe(expected);
    }

    [Test]
    public void CalculateBmi_WeightIsZero_ThrowsArgumentException()
    {
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(0, 65));
        ex.Message.ShouldBe("Weight is not a valid number");
    }

    [Test]
    public void CalculateBmi_WeightIsNegative_ThrowsArgumentException()
    {
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(-10, 65));
        ex.Message.ShouldBe("Weight is not a valid number");
    }

    [Test]
    public void CalculateBmi_HeightIsZero_ThrowsArgumentException()
    {
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(150, 0));
        ex.Message.ShouldBe("Height is not a valid number");
    }

    [Test]
    public void CalculateBmi_HeightIsNegative_ThrowsArgumentException()
    {
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(150, -65));
        ex.Message.ShouldBe("Height is not a valid number");
    }
}