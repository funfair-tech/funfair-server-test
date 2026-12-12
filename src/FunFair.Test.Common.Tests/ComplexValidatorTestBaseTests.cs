using System.Linq;
using FluentValidation.Results;
using FunFair.Test.Common.Mocks;
using Xunit;
using Xunit.Sdk;

namespace FunFair.Test.Common.Tests;

public sealed class ComplexValidatorTestBaseTests : ComplexValidatorTestBase<TestSimpleValidator, ExampleObject>
{
    private const string OTHER_PROPERTY = "Other";

    public ComplexValidatorTestBaseTests(ITestOutputHelper output)
        : base(output) { }

    protected override ExampleObject CreateAValidObject()
    {
        return MockReferenceData.ExampleObject;
    }

    protected override TestSimpleValidator CreateValidator()
    {
        return new();
    }

    [Fact]
    public void EverythingValid()
    {
        this.TestEverythingValid();
    }

    [Fact]
    public void NameNullIsInvalid()
    {
        ValidationResult validationResult = this.Validate(
            new() { Name = null! },
            expectedErrorCount: 1,
            MakePropertyName(nameof(ExampleObject.Name))
        );

        AssertNamedPropertiesHaveErrors(result: validationResult, nameof(ExampleObject.Name));
        AssertNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name));
        AssertOnlyNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name));
    }

    [Fact]
    public void NameNullIsInvalid2()
    {
        ValidationResult validationResult = this.Validate(
            new() { Name = null! },
            expectedErrorCount: 1,
            MakePropertyName(nameof(ExampleObject.Name)),
            MakePropertyName(nameof(ExampleObject.Name))
        );

        AssertNamedPropertiesHaveErrors(result: validationResult, nameof(ExampleObject.Name));
        AssertNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name));
        AssertOnlyNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name));
    }

    [Fact]
    public void AssertOnlyNamedPropertyHasErrorsFailsWhenOtherPropertiesHaveErrors()
    {
        ValidationResult validationResult = CreateResult(nameof(ExampleObject.Name), OTHER_PROPERTY);

        FailException exception = Assert.Throws<FailException>(() =>
            AssertOnlyNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name))
        );

        Assert.Equal(
            expected: "Should only have had errors in Name, but found errors in Name,Other",
            actual: exception.Message
        );
    }

    [Fact]
    public void AssertNamedPropertyHasErrorsFailsWhenNamedPropertyHasNoErrors()
    {
        ValidationResult validationResult = CreateResult(OTHER_PROPERTY);

        FailException exception = Assert.Throws<FailException>(() =>
            AssertNamedPropertyHasErrors(result: validationResult, nameof(ExampleObject.Name))
        );

        Assert.Equal(expected: "Should have had errors in Name, but found errors in Other", actual: exception.Message);
    }

    [Fact]
    public void AssertNamedPropertiesHaveErrorsFailsWhenUnexpectedPropertyHasErrors()
    {
        ValidationResult validationResult = CreateResult(nameof(ExampleObject.Name), OTHER_PROPERTY);

        FailException exception = Assert.Throws<FailException>(() =>
            AssertNamedPropertiesHaveErrors(result: validationResult, nameof(ExampleObject.Name))
        );

        Assert.Equal(
            expected: "Should not have had errors outside Name, but found errors in Name, Other",
            actual: exception.Message
        );
    }

    [Fact]
    public void AssertNamedPropertiesHaveErrorsFailsWhenExpectedPropertyHasNoErrors()
    {
        ValidationResult validationResult = CreateResult(nameof(ExampleObject.Name));

        FailException exception = Assert.Throws<FailException>(() =>
            AssertNamedPropertiesHaveErrors(result: validationResult, nameof(ExampleObject.Name), OTHER_PROPERTY)
        );

        Assert.Equal(
            expected: "Should have had errors in Name, Other, but found errors in Name",
            actual: exception.Message
        );
    }

    private static ValidationResult CreateResult(params string[] propertiesInError)
    {
        return new([
            .. propertiesInError.Select(propertyName => new ValidationFailure(
                propertyName: propertyName,
                errorMessage: "Invalid"
            )),
        ]);
    }
}
