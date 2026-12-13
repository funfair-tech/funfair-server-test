using System;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.Test.Common.Tests;

public sealed class EquatableValueTestBaseTests : EquatableValueTestBase<int>
{
    public EquatableValueTestBaseTests()
        : base(zeroObject: 0, value1: 42, equivalentToValue1: 42) { }

    protected override bool OperatorEquals(in int x, in int y)
    {
        return x == y;
    }

    protected override bool OperatorNotEquals(in int x, in int y)
    {
        return x != y;
    }

    public static TheoryData<string, Action<EquatableValueTestBaseTests>> BaseCaseData()
    {
        return DispatcherCaseTables.EquatableValue<EquatableValueTestBaseTests, int>().ToTheoryData();
    }

    [Theory]
    [MemberData(nameof(BaseCaseData))]
    public void CommonTests(string name, Action<EquatableValueTestBaseTests> action)
    {
        Assert.NotEmpty(name);
        action(this);
    }
}
