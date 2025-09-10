using AutoFixture;
using AutoFixture.AutoMoq;
using BMICalculator.Services;
using Shouldly;

namespace BMICalculator.UnitTests.Services;

[TestFixture]
public class MetricBmiCalculatorTests
{
    private IFixture _fixture = null!;
    private MetricBmiCalculator _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization
        {
            ConfigureMembers = true
        });

        _sut = _fixture.Create<MetricBmiCalculator>();
    }

    [Test]
    [TestCase(70, 170, 24.22)]
    [TestCase(65, 165, 23.88)]
    public void CalculateBmi_ValidValues_ReturnsCorrectResult(double weight, double height, double expected)
    {
        // act
        var result = _sut.CalculateBmi(weight, height);

        // assert
        result.ShouldBe(expected);
    }


    [TestCase(90, 180, 27.78)]
    [TestCase(50, 160, 19.53)]
    [TestCase(100, 200, 25.00)]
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
        // act
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(0, 170));

        // assert
        ex.Message.ShouldBe("Weight is not a valid number");
    }

    [Test]
    public void CalculateBmi_WeightIsNegative_ThrowsArgumentException()
    {
        // act
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(-5, 170));

        // assert
        ex.Message.ShouldBe("Weight is not a valid number");
    }

    [Test]
    public void CalculateBmi_HeightIsZero_ThrowsArgumentException()
    {
        // act
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(70, 0));

        // assert
        ex.Message.ShouldBe("Height is not a valid number");
    }

    [Test]
    public void CalculateBmi_HeightIsNegative_ThrowsArgumentException()
    {
        // act
        var ex = Should.Throw<ArgumentException>(() => _sut.CalculateBmi(70, -160));

        // assert
        ex.Message.ShouldBe("Height is not a valid number");
    }
}