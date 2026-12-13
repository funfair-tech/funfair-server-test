using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using FluentValidation;
using static FunFair.Test.Common.DispatcherCaseData;

namespace FunFair.Test.Common;

// Single source of truth for each base class's AOT dispatcher case table (see FunFair.Test.Source.Generator's
// AotTestDispatcherAnalyzer, FTS003): every leaf class deriving from one of these bases delegates its own
// BaseCaseData() to the matching method here instead of hand-copying the nameof/lambda table. Each must stay an
// ordinary static generic method - not itself a [MemberData] provider - because xUnit v3's AOT test generator fails at
// runtime ("No data found") when the provider is declared on an open generic type; the leaf's own local, non-generic
// BaseCaseData() is the actual [MemberData] target and just forwards here. They live on this non-generic class rather
// than on the generic base classes themselves so that no base class declares a static member (CA1000).
public static class DispatcherCaseTables
{
    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051:Method is too long",
        Justification = "Flat data table of AOT test cases, not control-flow complexity"
    )]
    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071:Duplicate code",
        Justification = "Structurally mirrors EquatableValue by design - the object/struct dispatcher hierarchies "
            + "intentionally cover the same named test cases"
    )]
    public static (string Name, Action<TSelf> Action)[] EquatableObject<TSelf, TObject>()
        where TSelf : EquatableObjectTestBase<TObject>
        where TObject : class, IEquatable<TObject>
    {
        // Sorted alphabetically by test method name.
        return
        [
            Case<TSelf>(t => t.GetHashCodeSameNoMatterHowManyTimesCalled()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.GetHashCodeZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.OperatorEqualsNullObjectDifferentToZeroObject()),
            Case<TSelf>(t => t.OperatorEqualsNullObjectSameAsNullObject()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.OperatorEqualsZeroObjectDifferentToNullObject()),
            Case<TSelf>(t => t.OperatorEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.OperatorNotEqualsNullObjectDifferentToZeroObject()),
            Case<TSelf>(t => t.OperatorNotEqualsNullObjectSameAsNullObject()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.OperatorNotEqualsZeroObjectDifferentToNullObject()),
            Case<TSelf>(t => t.OperatorNotEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.TypedEqualsZeroObjectDifferentToNullObject()),
            Case<TSelf>(t => t.TypedEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1ObjectAsObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.UntypedEqualsZeroObjectDifferentToAnotherTypeOfObject()),
            Case<TSelf>(t => t.UntypedEqualsZeroObjectDifferentToNullObject()),
            Case<TSelf>(t => t.UntypedEqualsZeroObjectIsSameAsZeroObject()),
        ];
    }

    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051:Method is too long",
        Justification = "Flat data table of AOT test cases, not control-flow complexity"
    )]
    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071:Duplicate code",
        Justification = "Structurally mirrors ComparableValue by design - the object/struct dispatcher hierarchies "
            + "intentionally cover the same named test cases"
    )]
    public static (string Name, Action<TSelf> Action)[] ComparableObject<TSelf, TObject>()
        where TSelf : ComparableObjectTestBase<TObject>
        where TObject : class, IEquatable<TObject>, IComparable<TObject>, IComparable
    {
        // The inherited equatable cases first, then this class's own; not sorted - kept in the established table order.
        return
        [
            .. EquatableObject<TSelf, TObject>(),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToNullObjectIsNotGreaterThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanNullObjectIsNotGreaterThanValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanNullObjectIsNotGreaterThanValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToNullObjectIsNotGreaterThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsGreaterThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsGreaterThanOrEquivalentToNullObject()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsGreaterThanOrEquivalentToItself()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsNotGreaterThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue2IsGreaterThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue2IsGreaterThanOrEquivalentToNullObject()),
            Case<TSelf>(t => t.OperatorGreaterThanValue1IsGreaterThanNullObject()),
            Case<TSelf>(t => t.OperatorGreaterThanValue1IsNotGreaterThanValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanValue1IsNotGreaterThanValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanValue2IsGreaterThanValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanValue2IsGreaterThanNullObject()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToNullObjectIsLessThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorLessThanNullObjectIsLessThanValue1()),
            Case<TSelf>(t => t.OperatorLessThanNullObjectIsLessThanValue2()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToNullObjectIsLessThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsNotLessThanOrEquivalentToNullObject()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToItself()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue2IsNotLessThanOrEquivalentToNullObject()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue2IsNotLessThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorLessThanValue1IsNotLessThanNullObject()),
            Case<TSelf>(t => t.OperatorLessThanValue1IsLessThanValue2()),
            Case<TSelf>(t => t.OperatorLessThanValue1IsNotLessThanValue1()),
            Case<TSelf>(t => t.OperatorLessThanValue2IsNotLessThanNullObject()),
            Case<TSelf>(t => t.OperatorLessThanValue2IsNotLessThanValue1()),
            Case<TSelf>(t => t.TypedCompareToValue1EqualToEquivalentToValue1()),
            Case<TSelf>(t => t.TypedCompareToValue1GreaterThanNullObject()),
            Case<TSelf>(t => t.TypedCompareToValue1LessThanValue2()),
            Case<TSelf>(t => t.TypedCompareToValue2GreaterThanValue1()),
            Case<TSelf>(t => t.UntypedCompareToValue1EqualsUnTypedValue1Alias()),
            Case<TSelf>(t => t.UntypedCompareToValue1EqualToEquivalentToValue1()),
            Case<TSelf>(t => t.UntypedCompareToValue1GreaterThanToNullObject()),
            Case<TSelf>(t => t.UntypedCompareToValue1LessThanValue2()),
            Case<TSelf>(t => t.UntypedCompareToValue1ToOtherTypedObjectThrowsArgumentException()),
            Case<TSelf>(t => t.UntypedCompareToValue2GreaterThanUnTypedValue1Alias()),
            Case<TSelf>(t => t.UntypedCompareToValue2GreaterThanValue1()),
        ];
    }

    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051:Method is too long",
        Justification = "Flat data table of AOT test cases, not control-flow complexity"
    )]
    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071:Duplicate code",
        Justification = "Structurally mirrors EquatableObject by design - the object/struct dispatcher hierarchies "
            + "intentionally cover the same named test cases"
    )]
    public static (string Name, Action<TSelf> Action)[] EquatableValue<TSelf, TObject>()
        where TSelf : EquatableValueTestBase<TObject>
        where TObject : struct, IEquatable<TObject>
    {
        // Sorted alphabetically by test method name.
        return
        [
            Case<TSelf>(t => t.GetHashCodeSameNoMatterHowManyTimesCalled()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.GetHashCodeValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.GetHashCodeZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.OperatorEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.OperatorEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.OperatorNotEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.OperatorNotEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.TypedEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.TypedEqualsZeroObjectIsSameAsZeroObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1ObjectAsObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsValue1AliasObject()),
            Case<TSelf>(t => t.UntypedEqualsValue1ObjectIsSameAsValue1Object()),
            Case<TSelf>(t => t.UntypedEqualsZeroObjectDifferentToAnotherTypeOfObject()),
            Case<TSelf>(t => t.UntypedEqualsZeroObjectIsSameAsZeroObject()),
        ];
    }

    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051:Method is too long",
        Justification = "Flat data table of AOT test cases, not control-flow complexity"
    )]
    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071:Duplicate code",
        Justification = "Structurally mirrors ComparableObject by design - the object/struct dispatcher hierarchies "
            + "intentionally cover the same named test cases"
    )]
    public static (string Name, Action<TSelf> Action)[] ComparableValue<TSelf, TObject>()
        where TSelf : ComparableValueTestBase<TObject>
        where TObject : struct, IEquatable<TObject>, IComparable<TObject>, IComparable
    {
        // The inherited equatable cases first, then this class's own; not sorted - kept in the established table order.
        return
        [
            .. EquatableValue<TSelf, TObject>(),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsGreaterThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsGreaterThanOrEquivalentToItself()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue1IsNotGreaterThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanOrEqualToValue2IsGreaterThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanValue1IsNotGreaterThanValue1()),
            Case<TSelf>(t => t.OperatorGreaterThanValue1IsNotGreaterThanValue2()),
            Case<TSelf>(t => t.OperatorGreaterThanValue2IsGreaterThanValue1()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToValue2()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue1IsLessThanOrEquivalentToItself()),
            Case<TSelf>(t => t.OperatorLessThanOrEqualToValue2IsNotLessThanOrEquivalentToValue1()),
            Case<TSelf>(t => t.OperatorLessThanValue1IsLessThanValue2()),
            Case<TSelf>(t => t.OperatorLessThanValue1IsNotLessThanValue1()),
            Case<TSelf>(t => t.OperatorLessThanValue2IsNotLessThanValue1()),
            Case<TSelf>(t => t.TypedCompareToValue1EqualToEquivalentToValue1()),
            Case<TSelf>(t => t.TypedCompareToValue1LessThanValue2()),
            Case<TSelf>(t => t.TypedCompareToValue2GreaterThanValue1()),
            Case<TSelf>(t => t.UntypedCompareToValue1EqualsUnTypedValue1Alias()),
            Case<TSelf>(t => t.UntypedCompareToValue1EqualToEquivalentToValue1()),
            Case<TSelf>(t => t.UntypedCompareToValue1LessThanValue2()),
            Case<TSelf>(t => t.UntypedCompareToValue1ToOtherTypedObjectThrowsArgumentException()),
            Case<TSelf>(t => t.UntypedCompareToValue2GreaterThanUnTypedValue1Alias()),
            Case<TSelf>(t => t.UntypedCompareToValue2GreaterThanValue1()),
        ];
    }

    public static (string Name, Action<TSelf> Action)[] JsonConverterObject<
        TSelf,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TConverter,
        TObject
    >()
        where TSelf : JsonConverterObjectTestBase<TConverter, TObject>
        where TConverter : JsonConverter<TObject>, new()
        where TObject : class
    {
        // Sorted alphabetically by test method name.
        return
        [
            Case<TSelf>(t => t.RoundTrip()),
            Case<TSelf>(t => t.Serializes()),
            Case<TSelf>(t => t.ShouldNotDeserialize()),
        ];
    }

    public static (string Name, Action<TSelf> Action)[] JsonConverterValue<
        TSelf,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TConverter,
        TObject
    >()
        where TSelf : JsonConverterValueTestBase<TConverter, TObject>
        where TConverter : JsonConverter<TObject>, new()
        where TObject : struct
    {
        // Sorted alphabetically by test method name.
        return
        [
            Case<TSelf>(t => t.RoundTrip()),
            Case<TSelf>(t => t.Serializes()),
            Case<TSelf>(t => t.ShouldNotDeserialize()),
        ];
    }

    public static (string Name, Action<TSelf> Action)[] Validator<
        TSelf,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TValidator,
        TObject
    >()
        where TSelf : ValidatorTestBase<TValidator, TObject>
        where TValidator : AbstractValidator<TObject>, new()
    {
        // Single case, so no ordering applies.
        return [Case<TSelf>(t => t.EverythingValid())];
    }
}
