using System.Reflection;
using System.Runtime.CompilerServices;
using DynamicDave.Umbraco.ContentHealth.Indexing;
using DynamicDave.Umbraco.ContentHealth.Status;
using Umbraco.Cms.Core.Services.Navigation;
using Content = Umbraco.Cms.Core.Models.Content;

namespace DynamicDave.Umbraco.ContentHealth.Tests;

// The runtime bindings are not checked by the compiler. These tests bind them against the real Umbraco classes of the
// version the tests are built against, without running Umbraco: the instances are never initialized.
public class UmbracoBindingTests
{
    private static T Uninitialized<T>() => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

    [Fact]
    public void Target_state_source_binds_to_the_document_publish_status_service()
    {
        var exception = Record.Exception(() => new UmbracoTargetStateSource(null!, null!, Uninitialized<DocumentPublishStatusService>()));

        Assert.Null(exception);
    }

    [Fact]
    public void Publish_status_reload_binds_to_the_document_publish_status_service()
    {
        var reload = InterfaceMethod.Bind<Func<Guid, CancellationToken, Task>>(
            Uninitialized<DocumentPublishStatusService>(),
            typeof(IDocumentPublishStatusManagementService),
            nameof(IDocumentPublishStatusManagementService.AddOrUpdateStatusWithDescendantsAsync));

        Assert.NotNull(reload);
    }

    [Fact]
    public void Published_state_binds_to_the_content_class()
    {
        var content = Uninitialized<Content>();

        // Only the binding is under test: reading the uninitialized instance may fail, but not on a missing member.
        Assert.IsNotType<MissingMemberException>(Record.Exception(() => PublishedState.IsPublished(content, null)));
        Assert.IsNotType<MissingMemberException>(Unwrap(Record.Exception(() => PublishedState.IsPublished(content, "en-US"))));
    }

    private static Exception? Unwrap(Exception? exception)
        => exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
}
