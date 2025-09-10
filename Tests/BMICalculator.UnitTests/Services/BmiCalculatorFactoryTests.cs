using AutoFixture;
using AutoFixture.AutoMoq;
using BMICalculator.Services;
using BMICalculator.Services.Enums;
using BMICalculator.Services.Interfaces;
using Shouldly;

namespace BMICalculator.UnitTests.Services;

[TestFixture]
public class BmiCalculatorFactoryTests
{
    private IFixture _fixture = null!;
    private ImperialBmiCalculator _imperial = null!;
    private MetricBmiCalculator _metric = null!;
    private BmiCalculatorFactory _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization
        {
            ConfigureMembers = true
        });

        _imperial = _fixture.Create<ImperialBmiCalculator>();
        _metric = _fixture.Create<MetricBmiCalculator>();

        _sut = new BmiCalculatorFactory(_imperial, _metric);
    }

    [Test]
    public void CreateCalculator_Metric_ReturnsMetricCalculatorInstance()
    {
        // act
        var result = _sut.CreateCalculator(UnitSystem.Metric);

        // assert
        result.ShouldNotBeNull();
        result.ShouldBeSameAs(_metric);           
        result.ShouldBeAssignableTo<IBmiCalculator>();
    }

    [Test]
    public void CreateCalculator_Imperial_ReturnsImperialCalculatorInstance()
    {
        // act
        var result = _sut.CreateCalculator(UnitSystem.Imperial);

        // assert
        result.ShouldNotBeNull();
        result.ShouldBeSameAs(_imperial);         
        result.ShouldBeAssignableTo<IBmiCalculator>();
    }

    [Test]
    public void CreateCalculator_UnknownEnumValue_ReturnsNull()
    {
        // arrange
        var unknown = (UnitSystem)999;

        // act
        var result = _sut.CreateCalculator(unknown);

        // assert
        result.ShouldBeNull();
    }
}