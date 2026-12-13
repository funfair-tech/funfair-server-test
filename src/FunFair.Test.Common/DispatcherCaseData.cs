using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FunFair.Test.Shared;
using Xunit;

namespace FunFair.Test.Common;

// Converts the flat (name, action) case list built by a DispatcherCaseTables method into the
// TheoryData<string, Action<TSelf>> shape [MemberData] requires. Kept as a single, tiny conversion point so every
// DispatcherCaseTables method can stay a plain array/collection-expression - composing with a parent's cases via
// "[.. DispatcherCaseTables.Parent<TSelf, TObject>(), Case<TSelf>(t => t.X()), ...]" - rather than a chain of
// TheoryData.Add(...) calls.
public static class DispatcherCaseData
{
    // Builds one (name, action) entry from a single-method-call lambda, capturing the called method's name from
    // the argument's own source text via CallerArgumentExpression - a compile-time-only mechanism, not runtime
    // reflection or expression-tree compilation, so this stays safe under AOT test discovery (see
    // DispatcherCaseTables for why the case tables must stay plain static data). Avoids repeating the method name
    // in both a nameof(...) and the lambda body.
    public static (string Name, Action<TSelf> Action) Case<TSelf>(
        Action<TSelf> action,
        [CallerArgumentExpression(nameof(action))] string expressionText = ""
    )
    {
        if (!DispatcherCaseName.TryGetCaseName(expressionText: expressionText, out string name))
        {
            throw new ArgumentException(
                message: "The action must be a lambda that calls the method the case is named after.",
                paramName: nameof(expressionText)
            );
        }

        return (name, action);
    }

    public static TheoryData<string, Action<TSelf>> ToTheoryData<TSelf>(
        this IEnumerable<(string Name, Action<TSelf> Action)> cases
    )
    {
        TheoryData<string, Action<TSelf>> data = [];

        foreach ((string name, Action<TSelf> action) in cases)
        {
            data.Add(name, action);
        }

        return data;
    }
}
