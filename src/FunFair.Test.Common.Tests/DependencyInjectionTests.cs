using System.Threading.Tasks;
using FunFair.Test.Common.Mocks;
using FunFair.Test.Common.Mocks.Converters.Binders;
using FunFair.Test.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Sdk;

namespace FunFair.Test.Common.Tests;

public sealed class DependencyInjectionTests : DependencyInjectionTestsBase
{
    public DependencyInjectionTests(ITestOutputHelper output)
        : base(output: output, dependencyInjectionRegistration: Configure) { }

    private static IServiceCollection Configure(IServiceCollection serviceCollection)
    {
        return serviceCollection
            .AddMockedService<ITestInterface>()
            .AddMockedService<ITestInterface2>(NoChanges)
            .AddSingleton<IModelBinder, ModelBinder>();
    }

    private static void NoChanges(ITestInterface2 item)
    {
        // Used to force compiler to use the different overload
    }

    [Fact]
    public void ModelBinderIsRegistered()
    {
        this.RequireService<IModelBinder>();
    }

    [Fact]
    public void TestIsRegisteredAsCastleCoreProxy()
    {
        ITestInterface test = this.GetService<ITestInterface>();

        string fullName = test.GetType().FullName ?? string.Empty;
        this.Output.WriteLine(fullName);

        Assert.True(IsProxyObject(fullName), userMessage: "Should be proxy object");
    }

    [Fact]
    public void Test2IsRegisteredAsCastleCoreProxy()
    {
        ITestInterface2 test = this.GetService<ITestInterface2>();

        string fullName = test.GetType().FullName ?? string.Empty;
        this.Output.WriteLine(fullName);

        Assert.True(IsProxyObject(fullName), userMessage: "Should be proxy object");
    }

    [Fact]
    public void RealIsNotRegisteredAsCastleCoreProxy()
    {
        IModelBinder test = this.GetService<IModelBinder>();

        string fullName = test.GetType().FullName ?? string.Empty;
        this.Output.WriteLine(fullName);

        Assert.False(IsProxyObject(fullName), userMessage: "Should not be proxy object");
    }

    [Fact]
    public void RequireServiceFailsForCastleCoreProxy()
    {
        string fullName = this.GetService<ITestInterface>().GetType().FullName ?? string.Empty;

        FailException exception = Assert.Throws<FailException>(this.RequireService<ITestInterface>);

        Assert.Equal(
            expected: $"{typeof(ITestInterface).FullName} must not be a proxy object - found: {fullName}",
            actual: exception.Message
        );
    }

    [Fact]
    public Task ModelBinderIsRegisteredAsync()
    {
        return this.RequireServiceAsync<IModelBinder>();
    }

    [Fact]
    public void ModelBinderIsRegisteredInCollection()
    {
        this.RequireServiceInCollectionFor<IModelBinder, ModelBinder>();
    }

    [Fact]
    public Task ModelBinderIsRegisteredInCollectionAsync()
    {
        return this.RequireServiceInCollectionForAsync<IModelBinder, ModelBinder>();
    }
}
