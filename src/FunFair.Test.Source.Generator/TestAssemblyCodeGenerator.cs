using System;
using Credfeto.SourceGeneration.Helpers.Builders;
using FunFair.Test.Source.Generator.Extensions;
using FunFair.Test.Source.Generator.Helpers;
using FunFair.Test.Source.Generator.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FunFair.Test.Source.Generator;

[Generator(LanguageNames.CSharp)]
public sealed class TestAssemblyCodeGenerator : IIncrementalGenerator
{
    private static readonly NamespaceError IgnoreResult = new();

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterSourceOutput(ExtractNamespaces(context), action: GenerateVersionInformation);
    }

    // The generator instance outlives a single compilation in IDE and build-server hosts, so the pipeline must be
    // stateless: each stage yields value-equal data derived only from the current compilation, and generating once
    // per assembly falls out of reducing every namespace declaration to a single flag. The options provider compares
    // by reference and hosts hand over a new one for every edit, so only its opt-out flag may reach the output.
    private static IncrementalValueProvider<NamespaceError> ExtractNamespaces(
        in IncrementalGeneratorInitializationContext context
    )
    {
        IncrementalValueProvider<bool> sourceGeneratorsDisabled = context.AnalyzerConfigOptionsProvider.Select(
            static (provider, _) => provider.AreSourceGeneratorsDisabled()
        );

        IncrementalValueProvider<bool> hasNamespace = context
            .SyntaxProvider.CreateSyntaxProvider(
                predicate: static (syntaxNode, _) =>
                    syntaxNode is NamespaceDeclarationSyntax or FileScopedNamespaceDeclarationSyntax,
                transform: static (_, _) => true
            )
            .Collect()
            .Select(static (namespaces, _) => !namespaces.IsEmpty);

        IncrementalValueProvider<string?> assemblyName = context.CompilationProvider.Select(
            static (compilation, _) => compilation.AssemblyName
        );

        return assemblyName
            .Combine(hasNamespace)
            .Combine(sourceGeneratorsDisabled)
            .Select(
                static (item, _) =>
                    item.Left.Right && !item.Right
                        ? new NamespaceError(new NamespaceGeneration(item.Left.Left))
                        : IgnoreResult
            );
    }

    private static void ReportException(Location location, in SourceProductionContext context, Exception exception)
    {
        context.ReportDiagnostic(
            diagnostic: Diagnostic.Create(CreateUnhandledExceptionDiagnostic(exception), location: location)
        );
    }

    private static DiagnosticDescriptor CreateUnhandledExceptionDiagnostic(Exception exception)
    {
        return new(
            id: "VER001",
            title: "Unhandled Exception",
            exception.Message + ' ' + exception.StackTrace,
            category: RuntimeVersionInformation.ToolName,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );
    }

    private static void GenerateVersionInformation(
        SourceProductionContext sourceProductionContext,
        NamespaceError namespaceError
    )
    {
        if (namespaceError.ErrorInfo is not null)
        {
            ErrorInfo ei = namespaceError.ErrorInfo.Value;
            ReportException(location: ei.Location, context: sourceProductionContext, exception: ei.Exception);

            return;
        }

        if (namespaceError.NamespaceInfo is null)
        {
            return;
        }

        GenerateAssemblySettings(sourceProductionContext);
    }

    private static void GenerateAssemblySettings(in SourceProductionContext sourceProductionContext)
    {
        CodeBuilder source = new CodeBuilder()
            .AppendNamespaces("System.Diagnostics.CodeAnalysis")
            .AppendBlankLine()
            .AppendLine("[assembly: ExcludeFromCodeCoverage]")
            .AppendBlankLine()
            .AppendSuppression(
                category: "Philips.CodeAnalysis.MaintainabilityAnalyzers",
                checkId: "PH2140: Avoid ExcludeFromCodeCoverage",
                justification: "This is a unit test assembly - no need for coverage of the test code itself"
            )
            .AppendSuppression(
                category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
                checkId: "PH2071: Duplicate code",
                justification: "This is a unit test assembly - Highly likely there will be duplicate code"
            )
            .AppendSuppression(
                category: "Philips.CodeAnalysis.MaintainabilityAnalyzers",
                checkId: "PH2088: Filename too long",
                justification: "This is a unit test assembly - Highly likely there will be duplicate code"
            )
            .AppendSuppression(
                category: "Microsoft.Performance",
                checkId: "CA1873: Evaluation of this argument may be expensive and unnecessary if logging is disabled",
                justification: "This is a unit test assembly - not so worried about performance"
            )
            .AppendSuppression(
                category: "Microsoft.Performance",
                checkId: "CA2254: Use a fixed template in logging",
                justification: "This is a unit test assembly - Although nice to have a fixed template, its not needed here"
            );

        sourceProductionContext.AddSource(hintName: "AssemblySettings.generated.cs", sourceText: source.Text);
    }
}
