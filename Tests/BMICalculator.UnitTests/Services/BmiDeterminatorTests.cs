using BMICalculator.Model.DTO;
using BMICalculator.Services;
using Shouldly;

namespace BMICalculator.UnitTests.Services;

public class BmiDeterminatorTests
{
    private BmiDeterminator _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new BmiDeterminator();
    }

    // Test wartości brzegowych
    [TestCase(0.0, BmiClassification.Underweight)]     
    [TestCase(18.49, BmiClassification.Underweight)]   
    [TestCase(18.5, BmiClassification.Normal)]         
    [TestCase(24.88, BmiClassification.Normal)]        
    [TestCase(24.9, BmiClassification.Overweight)]     
    [TestCase(29.88, BmiClassification.Overweight)]    
    [TestCase(29.9, BmiClassification.Obesity)]        
    [TestCase(34.89, BmiClassification.Obesity)]       
    [TestCase(34.9, BmiClassification.Obesity)]        
    [TestCase(35.0, BmiClassification.ExtremeObesity)] 
    public void DetermineBmi_BoundaryValues_ClassifiedCorrectly(double bmi, BmiClassification expected)
    {
        // act
        var result = _sut.DetermineBmi(bmi);

        // assert
        result.ShouldBe(expected);
    }
}