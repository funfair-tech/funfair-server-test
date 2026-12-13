using System;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Helpers;
using FunFair.Test.Infrastructure.Tests.Mocks;
using Xunit;

namespace FunFair.Test.Infrastructure.Tests.Helpers;

public sealed class ReferenceObjectHelperTests : TestBase
{
    private static readonly MockGenericModel<int> One = new(value: 1);

    // A distinct instance equal in value to One: AreEqual and Compare short-circuit on reference equality, so the
    // value-equality tests need two separate objects to reach the eq/cmp delegates.
    private static readonly MockGenericModel<int> OtherOne = new(value: 1);

    private static readonly MockGenericModel<int> Two = new(value: 2);

    private readonly Func<MockGenericModel<int>, MockGenericModel<int>, int> _compare = (left, right) =>
        left.Value.CompareTo(right.Value);

    private readonly Func<MockGenericModel<int>, MockGenericModel<int>, bool> _equals = (left, right) =>
        left.Equals(right);

    [Fact]
    public void ObjectsAreEqualIfTheirNonReferencePartsAreEquals()
    {
        Assert.True(
            ReferenceObjectHelpers.AreEqual(left: One, right: OtherOne, eq: (l, r) => l.Value.Equals(r.Value)),
            userMessage: "Should be same"
        );
    }

    [Fact]
    public void ObjectsAreEqualIfTheyAreSameReference()
    {
        Assert.True(
            ReferenceObjectHelpers.AreEqual(left: One, right: One, eq: this._equals),
            userMessage: "Should be same"
        );
    }

    [Fact]
    public void ObjectsAreNotEqualIfLeftIsNull()
    {
        MockGenericModel<int>? left = null;

        Assert.False(
            ReferenceObjectHelpers.AreEqual(left: left, right: One, eq: this._equals),
            userMessage: "Should be different"
        );
    }

    [Fact]
    public void ObjectsAreNotEqualIfRightIsNull()
    {
        MockGenericModel<int>? right = null;

        Assert.False(
            ReferenceObjectHelpers.AreEqual(left: One, right: right, eq: this._equals),
            userMessage: "Should be different"
        );
    }

    [Fact]
    public void ObjectsAreNotEqualIfTheirNonReferencePartsAreNotEquals()
    {
        Assert.False(
            ReferenceObjectHelpers.AreEqual(left: One, right: Two, eq: this._equals),
            userMessage: "Should be different"
        );
    }

    [Fact]
    public void ObjectsAreNotSameIfLeftIsNull()
    {
        MockGenericModel<int>? left = null;

        Assert.Equal(expected: -1, ReferenceObjectHelpers.Compare(left: left, right: One, cmp: this._compare));
    }

    [Fact]
    public void ObjectsAreNotSameIfLeftNonReferenceIsBigger()
    {
        Assert.Equal(expected: 1, ReferenceObjectHelpers.Compare(left: Two, right: One, cmp: this._compare));
    }

    [Fact]
    public void ObjectsAreNotSameIfLeftNonReferenceIsLess()
    {
        Assert.Equal(expected: -1, ReferenceObjectHelpers.Compare(left: One, right: Two, cmp: this._compare));
    }

    [Fact]
    public void ObjectsAreNotSameIfRightIsNull()
    {
        MockGenericModel<int>? right = null;

        Assert.Equal(expected: 1, ReferenceObjectHelpers.Compare(left: One, right: right, cmp: this._compare));
    }

    [Fact]
    public void ObjectsAreSameIfTheirNonReferencePartsAreEquals()
    {
        Assert.Equal(expected: 0, ReferenceObjectHelpers.Compare(left: One, right: OtherOne, cmp: this._compare));
    }

    [Fact]
    public void ObjectsAreSameIfTheyAreSameReference()
    {
        Assert.Equal(expected: 0, ReferenceObjectHelpers.Compare(left: One, right: One, cmp: this._compare));
    }
}
