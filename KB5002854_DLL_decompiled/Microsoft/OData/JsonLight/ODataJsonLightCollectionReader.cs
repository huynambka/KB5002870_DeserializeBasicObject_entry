using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightCollectionReader : ODataCollectionReaderCoreAsync
{
	private readonly ODataJsonLightInputContext jsonLightInputContext;

	private readonly ODataJsonLightCollectionDeserializer jsonLightCollectionDeserializer;

	internal ODataJsonLightCollectionReader(ODataJsonLightInputContext jsonLightInputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
		: base(jsonLightInputContext, expectedItemTypeReference, listener)
	{
		this.jsonLightInputContext = jsonLightInputContext;
		jsonLightCollectionDeserializer = new ODataJsonLightCollectionDeserializer(jsonLightInputContext);
	}

	protected override bool ReadAtStartImplementation()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		jsonLightCollectionDeserializer.ReadPayloadStart(ODataPayloadKind.Collection, propertyAndAnnotationCollector, base.IsReadingNestedPayload, allowEmptyPayload: false);
		return ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtStartImplementationAsync()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		return jsonLightCollectionDeserializer.ReadPayloadStartAsync(ODataPayloadKind.Collection, propertyAndAnnotationCollector, base.IsReadingNestedPayload, allowEmptyPayload: false).FollowOnSuccessWith((Task t) => ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector));
	}

	protected override bool ReadAtCollectionStartImplementation()
	{
		return ReadAtCollectionStartImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtCollectionStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtCollectionStartImplementationSynchronously);
	}

	protected override bool ReadAtValueImplementation()
	{
		return ReadAtValueImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtValueImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtValueImplementationSynchronously);
	}

	protected override bool ReadAtCollectionEndImplementation()
	{
		return ReadAtCollectionEndImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtCollectionEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtCollectionEndImplementationSynchronously);
	}

	private bool ReadAtStartImplementationSynchronously(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		base.ExpectedItemTypeReference = ReaderValidationUtils.ValidateCollectionContextUriAndGetPayloadItemTypeReference(jsonLightCollectionDeserializer.ContextUriParseResult, base.ExpectedItemTypeReference);
		IEdmTypeReference actualItemTypeReference;
		ODataCollectionStart item = jsonLightCollectionDeserializer.ReadCollectionStart(propertyAndAnnotationCollector, base.IsReadingNestedPayload, base.ExpectedItemTypeReference, out actualItemTypeReference);
		if (actualItemTypeReference != null)
		{
			base.ExpectedItemTypeReference = actualItemTypeReference;
		}
		jsonLightCollectionDeserializer.JsonReader.ReadStartArray();
		EnterScope(ODataCollectionReaderState.CollectionStart, item);
		return true;
	}

	private bool ReadAtCollectionStartImplementationSynchronously()
	{
		if (jsonLightCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
		{
			ReplaceScope(ODataCollectionReaderState.CollectionEnd, Item);
		}
		else
		{
			object item = jsonLightCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
			EnterScope(ODataCollectionReaderState.Value, item);
		}
		return true;
	}

	private bool ReadAtValueImplementationSynchronously()
	{
		if (jsonLightCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
		{
			PopScope(ODataCollectionReaderState.Value);
			ReplaceScope(ODataCollectionReaderState.CollectionEnd, Item);
		}
		else
		{
			object item = jsonLightCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
			ReplaceScope(ODataCollectionReaderState.Value, item);
		}
		return true;
	}

	private bool ReadAtCollectionEndImplementationSynchronously()
	{
		PopScope(ODataCollectionReaderState.CollectionEnd);
		jsonLightCollectionDeserializer.ReadCollectionEnd(base.IsReadingNestedPayload);
		jsonLightCollectionDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
		ReplaceScope(ODataCollectionReaderState.Completed, null);
		return false;
	}
}
