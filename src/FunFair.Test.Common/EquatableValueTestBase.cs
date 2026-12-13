using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using Xunit;

namespace FunFair.Test.Common;

public abstract class EquatableValueTestBase<TObject> : TestBase
    where TObject : struct, IEquatable<TObject>
{
    protected EquatableValueTestBase(TObject zeroObject, TObject value1, TObject equivalentToValue1)
    {
        this.ZeroObject = zeroObject;
        this.Value1 = value1;
        this.Value1Alias = value1;
        this.EquivalentToValue1 = equivalentToValue1;
        this.EquivalentToValue1AsObject = equivalentToValue1;
    }

    protected internal TObject ZeroObject { get; }

    protected internal TObject Value1 { get; }

    protected internal TObject Value1Alias { get; }

    protected internal TObject EquivalentToValue1 { get; }

    protected internal object EquivalentToValue1AsObject { get; }

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TypedEquals(in TObject x, in TObject y)
    {
        return DoTypedEquals(l: x, r: y);
    }

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool DoTypedEquals<T>(in T l, in T r)
        where T : struct, IEquatable<T>
    {
        return l.Equals(r);
    }

    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool UntypedEquals(in TObject x, object? y)
    {
        return x.Equals(y);
    }

    protected abstract bool OperatorEquals(in TObject x, in TObject y);

    protected abstract bool OperatorNotEquals(in TObject x, in TObject y);

    [DispatchedTest]
    public void GetHashCodeSameNoMatterHowManyTimesCalled()
    {
        int referenceHashCode = this.Value1.GetHashCode();

        IReadOnlyList<int> selection = this.GetHashCodes();

        Assert.All(collection: selection, action: hashCode =>
            Assert.Equal(expected: hashCode, actual: referenceHashCode)
        );
    }

    private int[] GetHashCodes()
    {
        int[] hashCodes = new int[100];

        for (int i = 0; i < hashCodes.Length; i++)
        {
            hashCodes[i] = this.Value1.GetHashCode();
        }

        return hashCodes;
    }

    [DispatchedTest]
    public void GetHashCodeValue1ObjectIsSameAsEquivalentToValue1Object()
    {
        Assert.Equal(this.Value1.GetHashCode(), this.EquivalentToValue1.GetHashCode());
    }

    [DispatchedTest]
    public void GetHashCodeValue1ObjectIsSameAsValue1AliasObject()
    {
        Assert.Equal(this.Value1.GetHashCode(), this.Value1Alias.GetHashCode());
    }

    [DispatchedTest]
    public void GetHashCodeValue1ObjectIsSameAsValue1Object()
    {
        Assert.Equal(this.Value1.GetHashCode(), this.Value1.GetHashCode());
    }

    [DispatchedTest]
    public void GetHashCodeZeroObjectIsSameAsZeroObject()
    {
        Assert.Equal(this.ZeroObject.GetHashCode(), this.ZeroObject.GetHashCode());
    }

    [DispatchedTest]
    public void OperatorEqualsValue1ObjectIsSameAsEquivalentToValue1Object()
    {
        Assert.True(this.OperatorEquals(x: this.Value1, y: this.EquivalentToValue1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorEqualsValue1ObjectIsSameAsValue1AliasObject()
    {
        Assert.True(this.OperatorEquals(x: this.Value1, y: this.Value1Alias), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorEqualsValue1ObjectIsSameAsValue1Object()
    {
        Assert.True(this.OperatorEquals(x: this.Value1, y: this.Value1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorEqualsZeroObjectIsSameAsZeroObject()
    {
        Assert.True(this.OperatorEquals(x: this.ZeroObject, y: this.ZeroObject), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorNotEqualsValue1ObjectIsSameAsEquivalentToValue1Object()
    {
        Assert.False(this.OperatorNotEquals(x: this.Value1, y: this.EquivalentToValue1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorNotEqualsValue1ObjectIsSameAsValue1AliasObject()
    {
        Assert.False(this.OperatorNotEquals(x: this.Value1, y: this.Value1Alias), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorNotEqualsValue1ObjectIsSameAsValue1Object()
    {
        Assert.False(this.OperatorNotEquals(x: this.Value1, y: this.Value1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void OperatorNotEqualsZeroObjectIsSameAsZeroObject()
    {
        Assert.False(this.OperatorNotEquals(x: this.ZeroObject, y: this.ZeroObject), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void TypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()
    {
        Assert.True(TypedEquals(x: this.Value1, y: this.EquivalentToValue1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void TypedEqualsValue1ObjectIsSameAsValue1AliasObject()
    {
        Assert.True(TypedEquals(x: this.Value1, y: this.Value1Alias), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void TypedEqualsValue1ObjectIsSameAsValue1Object()
    {
        Assert.True(TypedEquals(x: this.Value1, y: this.Value1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void TypedEqualsZeroObjectIsSameAsZeroObject()
    {
        Assert.True(TypedEquals(x: this.ZeroObject, y: this.ZeroObject), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1Object()
    {
        Assert.True(UntypedEquals(x: this.Value1, y: this.EquivalentToValue1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void UntypedEqualsValue1ObjectIsSameAsEquivalentToValue1ObjectAsObject()
    {
        Assert.True(UntypedEquals(x: this.Value1, y: this.EquivalentToValue1AsObject), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void UntypedEqualsValue1ObjectIsSameAsValue1AliasObject()
    {
        Assert.True(UntypedEquals(x: this.Value1, y: this.Value1Alias), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void UntypedEqualsValue1ObjectIsSameAsValue1Object()
    {
        Assert.True(UntypedEquals(x: this.Value1, y: this.Value1), userMessage: "Should Be Same");
    }

    [DispatchedTest]
    public void UntypedEqualsZeroObjectDifferentToAnotherTypeOfObject()
    {
        Assert.False(UntypedEquals(x: this.ZeroObject, Guid.NewGuid()), userMessage: "Should Be different");
    }

    [DispatchedTest]
    public void UntypedEqualsZeroObjectIsSameAsZeroObject()
    {
        Assert.True(UntypedEquals(x: this.ZeroObject, y: this.ZeroObject), userMessage: "Should Be Same");
    }
}
