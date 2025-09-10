using AutoFixture;
using AutoFixture.AutoMoq;
using BMICalculator.Model.DTO;
using BMICalculator.Services;
using BMICalculator.Services.Enums;
using BMICalculator.Services.Interfaces;
using Moq;
using Shouldly;

namespace BMICalculator.UnitTests.Services;

[TestFixture]
public class BmiCalculatorFacadeTests
{
    private IFixture _fixture = null!;
    private Mock<IBmiCalculatorFactory> _factoryMock = null!;
    private Mock<IBmiDeterminator> _determinatorMock = null!;
    private Mock<IBmiCalculator> _calculatorMock = null!;
    private BmiCalculatorFacade _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization { ConfigureMembers = true });

        _factoryMock = _fixture.Freeze<Mock<IBmiCalculatorFactory>>();
        _determinatorMock = _fixture.Freeze<Mock<IBmiDeterminator>>();
        _calculatorMock = _fixture.Freeze<Mock<IBmiCalculator>>();

        // Domyślnie: dla każdego UnitSystem zwracamy ten sam kalkulator (w razie potrzeby testy nadpiszą zachowanie).
        _factoryMock.Setup(f => f.CreateCalculator(It.IsAny<UnitSystem>()))
            .Returns(_calculatorMock.Object);

        _sut = _fixture.Create<BmiCalculatorFacade>();
    }

    [TestCase(BmiClassification.Underweight, "You are underweight, you should put on some weight")]
    [TestCase(BmiClassification.Normal, "Your weight is normal, keep it up")]
    [TestCase(BmiClassification.Overweight, "You are a bit overweight")]
    [TestCase(BmiClassification.Obesity, "You should take care of your obesity")]
    [TestCase(BmiClassification.ExtremeObesity, "Your extreme obesity might cause health problems")]
    public void GetResult_ReturnsExpectedSummary_ForClassification(BmiClassification classification, string expectedSummary)
    {
        // arrange
        const double weight = 70, height = 170;          
        const double bmiCalculated = 24.22;              
        _calculatorMock.Setup(c => c.CalculateBmi(weight, height))
            .Returns(bmiCalculated);
        _determinatorMock.Setup(d => d.DetermineBmi(bmiCalculated))
            .Returns(classification);

        // act
        var result = _sut.GetResult(weight, height, UnitSystem.Metric);

        // assert
        result.ShouldNotBeNull();
        result.Bmi.ShouldBe(bmiCalculated);
        result.BmiClassification.ShouldBe(classification);
        result.Summary.ShouldBe(expectedSummary);
    }

    [Test]
    public void GetResult_UsesFactoryCalculator_AndPassesArguments()
    {
        // arrange
        const double weight = 90, height = 180;
        const double bmiCalculated = 27.78;

        var metricCalc = new Mock<IBmiCalculator>();
        metricCalc.Setup(c => c.CalculateBmi(weight, height)).Returns(bmiCalculated);

        _factoryMock.Setup(f => f.CreateCalculator(UnitSystem.Metric))
            .Returns(metricCalc.Object);

        _determinatorMock.Setup(d => d.DetermineBmi(bmiCalculated))
            .Returns(BmiClassification.Overweight);

        // act
        var result = _sut.GetResult(weight, height, UnitSystem.Metric);

        // assert
        result.Bmi.ShouldBe(bmiCalculated);
        result.BmiClassification.ShouldBe(BmiClassification.Overweight);
        result.Summary.ShouldBe("You are a bit overweight");

        _factoryMock.Verify(f => f.CreateCalculator(UnitSystem.Metric), Times.Once);
        metricCalc.Verify(c => c.CalculateBmi(weight, height), Times.Once);
        _determinatorMock.Verify(d => d.DetermineBmi(bmiCalculated), Times.Once);
    }

    [Test]
    public void GetResult_WhenClassificationUnknown_ThrowsNotImplementedInSummary()
    {
        // arrange
        const double weight = 70, height = 170, bmiCalculated = 21.0;
        _calculatorMock.Setup(c => c.CalculateBmi(weight, height)).Returns(bmiCalculated);

        var unknown = (BmiClassification)999;
        _determinatorMock.Setup(d => d.DetermineBmi(bmiCalculated)).Returns(unknown);

        // act + assert
        Should.Throw<NotImplementedException>(() => _sut.GetResult(weight, height, UnitSystem.Metric));
    }
}