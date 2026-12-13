using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FunFair.Test.Infrastructure.Helpers;
using Xunit;

namespace FunFair.Test.Common;

public abstract class JsonConverterValueTestBase<
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TConverter,
    TObject
> : LoggingTestBase
    where TConverter : JsonConverter<TObject>, new()
    where TObject : struct
{
    private static readonly JsonSerializerOptions SharedOptions = JsonOptions.CreateDefault(new TConverter());

    private readonly JsonSerializerOptions _options;

    protected JsonConverterValueTestBase(ITestOutputHelper output)
        : base(output)
    {
        this._options = SharedOptions;
    }

    protected virtual string InvalidValue { get; } = Guid.NewGuid().ToString();

    protected abstract TObject CreateInstance();

    [DispatchedTest]
    public void RoundTrip()
    {
        TObject instance = this.CreateInstance();

        Model sourceModel = new() { Value = instance };

        string doc = JsonSerializer.Serialize(value: sourceModel, options: this._options);
        Assert.NotEmpty(doc);

        this.Output.WriteLine($"Serialized model as: {doc}");

        Model targetModel = JsonSerializer.Deserialize<Model>(json: doc, options: this._options);

        Assert.Equal(expected: sourceModel, actual: targetModel);
    }

    [DispatchedTest]
    public void Serializes()
    {
        TObject instance = this.CreateInstance();

        Model sourceModel = new() { Value = instance };

        string doc = JsonSerializer.Serialize(value: sourceModel, options: this._options);
        Assert.NotEmpty(doc);

        this.Output.WriteLine($"Serialized model as: {doc}");
    }

    [DispatchedTest]
    public void ShouldNotDeserialize()
    {
        string doc = JsonSerializer.Serialize(new { value = this.InvalidValue }, options: this._options);

        this.Output.WriteLine($"Serialized model as: {doc}");

        JsonException exception = Assert.Throws<JsonException>(testCode: () => this.DeserializeDoc(doc));
        UnusedVariable(exception);
    }

    private Model DeserializeDoc(string doc)
    {
        return JsonSerializer.Deserialize<Model>(json: doc, options: this._options);
    }

    private readonly struct Model
    {
        [SuppressMessage(
            category: "ReSharper",
            checkId: "UnusedAutoPropertyAccessor.Local",
            Justification = "For unit tests"
        )]
        public TObject Value { get; init; }
    }
}
