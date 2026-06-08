using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightParameterReader : ODataParameterReaderCoreAsync
{
	private readonly ODataJsonLightInputContext jsonLightInputContext;

	private readonly ODataJsonLightParameterDeserializer jsonLightParameterDeserializer;

	private PropertyAndAnnotationCollector propertyAndAnnotationCollector;

	internal ODataJsonLightParameterReader(ODataJsonLightInputContext jsonLightInputContext, IEdmOperation operation)
		: base(jsonLightInputContext, operation)
	{
		this.jsonLightInputContext = jsonLightInputContext;
		jsonLightParameterDeserializer = new ODataJsonLightParameterDeserializer(this, jsonLightInputContext);
	}

	protected override bool ReadAtStartImplementation()
	{
		propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		jsonLightParameterDeserializer.ReadPayloadStart(ODataPayloadKind.Parameter, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: true);
		return ReadAtStartImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtStartImplementationAsync()
	{
		propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		return jsonLightParameterDeserializer.ReadPayloadStartAsync(ODataPayloadKind.Parameter, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: true).FollowOnSuccessWith((Task t) => ReadAtStartImplementationSynchronously());
	}

	protected override bool ReadNextParameterImplementation()
	{
		return ReadNextParameterImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadNextParameterImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadNextParameterImplementationSynchronously);
	}

	protected override ODataReader CreateResourceReader(IEdmStructuredType expectedResourceType)
	{
		return CreateResourceReaderSynchronously(expectedResourceType);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<ODataReader> CreateResourceReaderAsync(IEdmStructuredType expectedResourceType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResourceReaderSynchronously(expectedResourceType));
	}

	protected override ODataReader CreateResourceSetReader(IEdmStructuredType expectedResourceType)
	{
		return CreateResourceSetReaderSynchronously(expectedResourceType);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<ODataReader> CreateResourceSetReaderAsync(IEdmStructuredType expectedResourceType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResourceSetReaderSynchronously(expectedResourceType));
	}

	protected override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		return CreateCollectionReaderSynchronously(expectedItemTypeReference);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateCollectionReaderSynchronously(expectedItemTypeReference));
	}

	private bool ReadAtStartImplementationSynchronously()
	{
		if (jsonLightInputContext.JsonReader.NodeType == JsonNodeType.EndOfInput)
		{
			PopScope(ODataParameterReaderState.Start);
			EnterScope(ODataParameterReaderState.Completed, null, null);
			return false;
		}
		return jsonLightParameterDeserializer.ReadNextParameter(propertyAndAnnotationCollector);
	}

	private bool ReadNextParameterImplementationSynchronously()
	{
		PopScope(State);
		return jsonLightParameterDeserializer.ReadNextParameter(propertyAndAnnotationCollector);
	}

	private ODataReader CreateResourceReaderSynchronously(IEdmStructuredType expectedResourceType)
	{
		return new ODataJsonLightReader(jsonLightInputContext, null, expectedResourceType, readingResourceSet: false, readingParameter: true, readingDelta: false, this);
	}

	private ODataReader CreateResourceSetReaderSynchronously(IEdmStructuredType expectedResourceType)
	{
		return new ODataJsonLightReader(jsonLightInputContext, null, expectedResourceType, readingResourceSet: true, readingParameter: true, readingDelta: false, this);
	}

	private ODataCollectionReader CreateCollectionReaderSynchronously(IEdmTypeReference expectedItemTypeReference)
	{
		return new ODataJsonLightCollectionReader(jsonLightInputContext, expectedItemTypeReference, this);
	}
}
