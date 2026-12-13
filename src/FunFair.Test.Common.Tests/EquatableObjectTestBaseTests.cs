using System;
using System.Linq;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.Test.Common.Tests;

public sealed class EquatableObjectTestBaseTests : EquatableObjectTestBase<string>
{
    public EquatableObjectTestBaseTests()
        : base(zeroObject: string.Empty, value1: "Hello", new([.. "olleH".Reverse()])) { }

    protected override bool OperatorEquals(string? x, string? y)
    {
        return StringComparer.Ordinal.Equals(x: x, y: y);
    }

    protected override bool OperatorNotEquals(string? x, string? y)
    {
        return !StringComparer.Ordinal.Equals(x: x, y: y);
    }

    [Fact]
    public void Test()
    {
        Assert.Equal(expected: this.Value1, actual: this.Value1Alias);
    }

    public static TheoryData<string, Action<EquatableObjectTestBaseTests>> BaseCaseData()
    {
        return DispatcherCaseTables.EquatableObject<EquatableObjectTestBaseTests, string>().ToTheoryData();
    }

    [Theory]
    [MemberData(nameof(BaseCaseData))]
    public void CommonTests(string name, Action<EquatableObjectTestBaseTests> action)
    {
        Assert.NotEmpty(name);
        action(this);
    }
}
