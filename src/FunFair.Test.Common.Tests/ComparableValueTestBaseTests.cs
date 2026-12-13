using System;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.Test.Common.Tests;

public sealed class ComparableValueTestBaseTests : ComparableValueTestBase<int>
{
    public ComparableValueTestBaseTests()
        : base(zeroObject: 0, value1: 1, equivalentToValue1: 1, value2: 2) { }

    protected override bool OperatorEquals(in int x, in int y)
    {
        return x == y;
    }

    protected override bool OperatorNotEquals(in int x, in int y)
    {
        return x != y;
    }

    protected override bool OperatorGreaterThanOrEqualTo(in int l, in int r)
    {
        return l >= r;
    }

    protected override bool OperatorLessThanOrEqualTo(in int l, in int r)
    {
        return l <= r;
    }

    protected override bool OperatorGreaterThan(in int l, in int r)
    {
        return l > r;
    }

    protected override bool OperatorLessThan(in int l, in int r)
    {
        return l < r;
    }

    public static TheoryData<string, Action<ComparableValueTestBaseTests>> BaseCaseData()
    {
        return DispatcherCaseTables.ComparableValue<ComparableValueTestBaseTests, int>().ToTheoryData();
    }

    [Theory]
    [MemberData(nameof(BaseCaseData))]
    public void CommonTests(string name, Action<ComparableValueTestBaseTests> action)
    {
        Assert.NotEmpty(name);
        action(this);
    }
}
