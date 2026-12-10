using System;
using System.Collections.Generic;
using System.Linq;
using FunFair.Test.Common;
using Microsoft.CodeAnalysis;
using Xunit;

namespace FunFair.Test.Source.Generator.Tests;

public sealed class TestAssemblyCodeGeneratorTests : TestBase
{
    private const string ASSEMBLY_SETTINGS_HINT_NAME = "AssemblySettings.generated.cs";
    private const string OPT_OUT_PROPERTY = "build_property.FunFairTestDisableSourceGenerators";

    [Fact]
    public void SingleNamespace_GeneratesAssemblySettings()
    {
        GeneratorDriverRunResult result = GeneratorTestHelpers.RunGenerator(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            namespace Sample;

            public sealed class Example { }
            """
        );

        GeneratedSourceResult generated = Assert.Single(result.Results.Single().GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );

        string text = generated.SourceText.ToString();

        Assert.Contains("using System.Diagnostics.CodeAnalysis;", text, StringComparison.Ordinal);
        Assert.Contains("[assembly: ExcludeFromCodeCoverage]", text, StringComparison.Ordinal);
        Assert.Contains("PH2140", text, StringComparison.Ordinal);
        Assert.Contains("PH2071", text, StringComparison.Ordinal);
        Assert.Contains("PH2088", text, StringComparison.Ordinal);
        Assert.Contains("CA1873", text, StringComparison.Ordinal);
        Assert.Contains("CA2254", text, StringComparison.Ordinal);
    }

    [Fact]
    public void MultipleNamespacesInSameAssembly_GeneratesAssemblySettingsOnlyOnce()
    {
        GeneratorDriverRunResult result = GeneratorTestHelpers.RunGenerator(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            namespace Sample.First
            {
                public sealed class ExampleOne { }
            }

            namespace Sample.Second
            {
                public sealed class ExampleTwo { }
            }

            namespace Sample.Third
            {
                public sealed class ExampleThree { }
            }
            """
        );

        Assert.Single(result.Results.Single().GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );
    }

    [Fact]
    public void RecompilationWithSameDriver_GeneratesAssemblySettingsOnBothRuns()
    {
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            GeneratorTestHelpers.RerunGeneratorWithChangedSource(
                generator: new TestAssemblyCodeGenerator(),
                source: """
                namespace Sample;

                public sealed class Example { }
                """,
                changedSource: """
                namespace Sample;

                public sealed class Example
                {
                    public int Value { get; }
                }
                """
            );

        Assert.Single(first.Results.Single().GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );
        Assert.Single(second.Results.Single().GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );
    }

    [Fact]
    public void EditWithNewButEqualOptions_ReusesAssemblySettingsOutput()
    {
        (_, GeneratorDriverRunResult second) = RerunWithOptOutValues(firstValue: "false", secondValue: "false");

        GeneratorRunResult result = second.Results.Single();

        GeneratorTestHelpers.AssertAllOutputsReused(result.TrackedOutputSteps[WellKnownGeneratorOutputs.SourceOutput]);
        AssertGeneratesAssemblySettings(result);
    }

    [Fact]
    public void OptOutEnabledBetweenRuns_StopsGeneratingAssemblySettings()
    {
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RerunWithOptOutValues(
            firstValue: "false",
            secondValue: "true"
        );

        AssertGeneratesAssemblySettings(first.Results.Single());
        Assert.Empty(second.Results.Single().GeneratedSources);
    }

    [Fact]
    public void OptOutDisabledBetweenRuns_StartsGeneratingAssemblySettings()
    {
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RerunWithOptOutValues(
            firstValue: "true",
            secondValue: "false"
        );

        Assert.Empty(first.Results.Single().GeneratedSources);
        AssertGeneratesAssemblySettings(second.Results.Single());
    }

    private static (GeneratorDriverRunResult First, GeneratorDriverRunResult Second) RerunWithOptOutValues(
        string firstValue,
        string secondValue
    )
    {
        return GeneratorTestHelpers.RerunGeneratorWithNewOptions(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            namespace Sample;

            public sealed class Example { }
            """,
            addedSource: """
            namespace Sample;

            public sealed class Other { }
            """,
            globalOptions: CreateOptOutOptions(firstValue),
            changedGlobalOptions: CreateOptOutOptions(secondValue)
        );
    }

    private static Dictionary<string, string> CreateOptOutOptions(string value)
    {
        return new(StringComparer.Ordinal) { [OPT_OUT_PROPERTY] = value };
    }

    private static void AssertGeneratesAssemblySettings(in GeneratorRunResult result)
    {
        Assert.Single(result.GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );
    }

    [Fact]
    public void NoNamespaceDeclaration_GeneratesNothing()
    {
        GeneratorDriverRunResult result = GeneratorTestHelpers.RunGenerator(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            public sealed class Example { }
            """
        );

        Assert.Empty(result.Results.Single().GeneratedSources);
    }

    [Theory]
    [InlineData("true")]
    [InlineData("True")]
    // CA1822: see the comment on
    // ProtectedMemberSuppressionGeneratorTests.ClassWithProtectedMembers_GeneratesSuppressionForEach.
    public static void GeneratorsDisabledByBuildProperty_GeneratesNothing(string value)
    {
        GeneratorDriverRunResult result = GeneratorTestHelpers.RunGenerator(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            namespace Sample;

            public sealed class Example { }
            """,
            globalOptions: new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["build_property.FunFairTestDisableSourceGenerators"] = value,
            }
        );

        Assert.Empty(result.Results.Single().GeneratedSources);
    }

    [Theory]
    [InlineData("false")]
    // The package's build/ props make the property compiler-visible, so a consumer that never sets it passes "".
    [InlineData("")]
    // CA1822: see the comment on
    // ProtectedMemberSuppressionGeneratorTests.ClassWithProtectedMembers_GeneratesSuppressionForEach.
    public static void GeneratorsNotDisabledByBuildProperty_GeneratesAssemblySettings(string value)
    {
        GeneratorDriverRunResult result = GeneratorTestHelpers.RunGenerator(
            generator: new TestAssemblyCodeGenerator(),
            source: """
            namespace Sample;

            public sealed class Example { }
            """,
            globalOptions: new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["build_property.FunFairTestDisableSourceGenerators"] = value,
            }
        );

        Assert.Single(result.Results.Single().GeneratedSources, predicate: source =>
            StringComparer.Ordinal.Equals(x: source.HintName, y: ASSEMBLY_SETTINGS_HINT_NAME)
        );
    }
}
