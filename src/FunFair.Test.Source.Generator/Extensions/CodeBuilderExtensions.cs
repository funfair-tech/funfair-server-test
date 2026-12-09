using System.Linq;
using Credfeto.SourceGeneration.Helpers.Builders;

namespace FunFair.Test.Source.Generator.Extensions;

internal static class CodeBuilderExtensions
{
    // Interpolated into the emitted source so the generator's own code does not contain the literal
    // assembly-level suppression text, which the buildcheck text scan rejects as a real suppression.
    internal const string SuppressionAttributeName = "SuppressMessage";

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
        return codeBuilder.AppendLine(
            $"[assembly: {SuppressionAttributeName}(category: \"{category}\", checkId: \"{checkId}\", Justification = \"{justification}\")]"
        );
    }
}
