using System;
using System.Linq;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Helpers;
using Xunit;

namespace FunFair.Test.Common.Tests;

public sealed class ComparableObjectTests : ComparableObjectTestBase<string>
{
    public ComparableObjectTests()
        : base(zeroObject: string.Empty, value1: "Hello", new([.. "olleH".Reverse()]), value2: "World") { }

    protected override bool OperatorEquals(string? x, string? y)
    {
        return ReferenceObjectHelpers.AreEqual(left: x, right: y, eq: StringComparer.Ordinal.Equals);
    }

    protected override bool OperatorNotEquals(string? x, string? y)
    {
        return !ReferenceObjectHelpers.AreEqual(left: x, right: y, eq: StringComparer.Ordinal.Equals);
    }

    protected override bool OperatorGreaterThanOrEqualTo(string? l, string? r)
    {
        return ReferenceObjectHelpers.Compare(left: l, right: r, cmp: StringComparer.Ordinal.Compare) >= 0;
    }

    protected override bool OperatorLessThanOrEqualTo(string? l, string? r)
    {
        return ReferenceObjectHelpers.Compare(left: l, right: r, cmp: StringComparer.Ordinal.Compare) <= 0;
    }

    protected override bool OperatorGreaterThan(string? l, string? r)
    {
        return ReferenceObjectHelpers.Compare(left: l, right: r, cmp: StringComparer.Ordinal.Compare) > 0;
    }

    protected override bool OperatorLessThan(string? l, string? r)
    {
        return ReferenceObjectHelpers.Compare(left: l, right: r, cmp: StringComparer.Ordinal.Compare) < 0;
    }

    public static TheoryData<string, Action<ComparableObjectTests>> BaseCaseData()
    {
        return DispatcherCaseTables.ComparableObject<ComparableObjectTests, string>().ToTheoryData();
    }

    [Theory]
    [MemberData(nameof(BaseCaseData))]
    public void CommonTests(string name, Action<ComparableObjectTests> action)
    {
        Assert.NotEmpty(name);
        action(this);
    }
}
