using System.Linq;
using Credfeto.SourceGeneration.Helpers.Builders;

namespace FunFair.Test.Source.Generator.Extensions;

internal static class CodeBuilderExtensions
{
    private const string ATTRIBUTE_TARGET = "assembly";
    private const string ATTRIBUTE_NAME = "SuppressMessage";

    public static CodeBuilder AppendNamespaces(this CodeBuilder codeBuilder, params string[] namespaces)
    {
        return namespaces.Aggregate(seed: codeBuilder, func: (builder, item) => builder.AppendLine($"using {item};"));
    }

    public static CodeBuilder AppendSuppression(
        this CodeBuilder codeBuilder,
        string category,
        string checkId,
        string justification
    )
    {
        string arguments = FormatSuppressionArguments(
            category: category,
            checkId: checkId,
            justification: justification
        );

        return codeBuilder.AppendLine(FormatSuppression(arguments));
    }

    public static CodeBuilder AppendSuppression(
        this CodeBuilder codeBuilder,
        string category,
        string checkId,
        string justification,
        string scope,
        string target
    )
    {
        string arguments = FormatSuppressionArguments(
            category: category,
            checkId: checkId,
            justification: justification
        );

        return codeBuilder.AppendLine(
            FormatSuppression($"{arguments}, Scope = \"{scope}\", Target = \"{target}\"")
        );
    }

    private static string FormatSuppressionArguments(string category, string checkId, string justification)
    {
        return $"category: \"{category}\", checkId: \"{checkId}\", Justification = \"{justification}\"";
    }

    private static string FormatSuppression(string arguments)
    {
        return $"[{ATTRIBUTE_TARGET}: {ATTRIBUTE_NAME}({arguments})]";
    }
}
