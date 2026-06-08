using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightOutputContext : ODataOutputContext
{
	private readonly JsonLightMetadataLevel metadataLevel;

	private IODataOutputInStreamErrorListener outputInStreamErrorListener;

	private Stream messageOutputStream;

	private AsyncBufferedStream asynchronousOutputStream;

	private TextWriter textWriter;

	private IJsonWriter jsonWriter;

	private JsonLightTypeNameOracle typeNameOracle;

	private PropertyCacheHandler propertyCacheHandler;

	public IJsonWriter JsonWriter => jsonWriter;

	public JsonLightTypeNameOracle TypeNameOracle
	{
		get
		{
			if (typeNameOracle == null)
			{
				typeNameOracle = MetadataLevel.GetTypeNameOracle();
			}
			return typeNameOracle;
		}
	}

	public JsonLightMetadataLevel MetadataLevel => metadataLevel;

	public PropertyCacheHandler PropertyCacheHandler => propertyCacheHandler;

	internal override ODataContextUrlLevel ContextUrlLevel => metadataLevel.ContextUrlLevel;

	public ODataJsonLightOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
		: base(ODataFormat.Json, messageInfo, messageWriterSettings)
	{
		try
		{
			messageOutputStream = messageInfo.MessageStream;
			Stream stream;
			if (base.Synchronous)
			{
				stream = messageOutputStream;
			}
			else
			{
				asynchronousOutputStream = new AsyncBufferedStream(messageOutputStream);
				stream = asynchronousOutputStream;
			}
			textWriter = new StreamWriter(stream, messageInfo.Encoding);
			jsonWriter = CreateJsonWriter(base.Container, textWriter, messageInfo.MediaType.HasIeee754CompatibleSetToTrue());
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				messageOutputStream.Dispose();
			}
			throw;
		}
		Uri metadataDocumentUri = messageWriterSettings.MetadataDocumentUri;
		metadataLevel = JsonLightMetadataLevel.Create(messageInfo.MediaType, metadataDocumentUri, base.Model, base.WritingResponse);
		propertyCacheHandler = new PropertyCacheHandler();
	}

	internal ODataJsonLightOutputContext(TextWriter textWriter, ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
		: base(ODataFormat.Json, messageInfo, messageWriterSettings)
	{
		this.textWriter = textWriter;
		jsonWriter = CreateJsonWriter(messageInfo.Container, textWriter, isIeee754Compatible: true);
		metadataLevel = new JsonMinimalMetadataLevel();
		propertyCacheHandler = new PropertyCacheHandler();
	}

	public override ODataWriter CreateODataResourceSetWriter(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		return CreateODataResourceSetWriterImplementation(entitySet, resourceType, writingParameter: false);
	}

	public override Task<ODataWriter> CreateODataResourceSetWriterAsync(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataResourceSetWriterImplementation(entitySet, resourceType, writingParameter: false));
	}

	public override ODataWriter CreateODataResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		return CreateODataResourceWriterImplementation(navigationSource, resourceType);
	}

	public override Task<ODataWriter> CreateODataResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataResourceWriterImplementation(navigationSource, resourceType));
	}

	public override ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
	{
		return CreateODataCollectionWriterImplementation(itemTypeReference);
	}

	public override Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataCollectionWriterImplementation(itemTypeReference));
	}

	public override ODataWriter CreateODataUriParameterResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		return CreateODataResourceWriter(navigationSource, resourceType);
	}

	public override Task<ODataWriter> CreateODataUriParameterResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		return CreateODataResourceWriterAsync(navigationSource, resourceType);
	}

	public override ODataWriter CreateODataUriParameterResourceSetWriter(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		return CreateODataResourceSetWriterImplementation(entitySet, resourceType, writingParameter: true);
	}

	public override Task<ODataWriter> CreateODataUriParameterResourceSetWriterAsync(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataResourceSetWriterImplementation(entitySet, resourceType, writingParameter: true));
	}

	public override ODataParameterWriter CreateODataParameterWriter(IEdmOperation operation)
	{
		return CreateODataParameterWriterImplementation(operation);
	}

	public override Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmOperation operation)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataParameterWriterImplementation(operation));
	}

	public override void WriteProperty(ODataProperty property)
	{
		WritePropertyImplementation(property);
		Flush();
	}

	public override Task WritePropertyAsync(ODataProperty property)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WritePropertyImplementation(property);
			return FlushAsync();
		});
	}

	public override void WriteError(ODataError error, bool includeDebugInformation)
	{
		WriteErrorImplementation(error, includeDebugInformation);
		Flush();
	}

	public override Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteErrorImplementation(error, includeDebugInformation);
			return FlushAsync();
		});
	}

	public void VerifyNotDisposed()
	{
		if (messageOutputStream == null)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	public void Flush()
	{
		jsonWriter.Flush();
	}

	public Task FlushAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			jsonWriter.Flush();
			return asynchronousOutputStream.FlushAsync();
		}).FollowOnSuccessWithTask((Task asyncBufferedStreamFlushTask) => messageOutputStream.FlushAsync());
	}

	internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
	{
		WriteInStreamErrorImplementation(error, includeDebugInformation);
		Flush();
	}

	internal override Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteInStreamErrorImplementation(error, includeDebugInformation);
			return FlushAsync();
		});
	}

	internal override ODataDeltaWriter CreateODataDeltaWriter(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		return CreateODataDeltaWriterImplementation(entitySet, entityType);
	}

	internal override Task<ODataDeltaWriter> CreateODataDeltaWriterAsync(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateODataDeltaWriterImplementation(entitySet, entityType));
	}

	internal override void WriteServiceDocument(ODataServiceDocument serviceDocument)
	{
		WriteServiceDocumentImplementation(serviceDocument);
		Flush();
	}

	internal override Task WriteServiceDocumentAsync(ODataServiceDocument serviceDocument)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteServiceDocumentImplementation(serviceDocument);
			return FlushAsync();
		});
	}

	internal override void WriteEntityReferenceLinks(ODataEntityReferenceLinks links)
	{
		WriteEntityReferenceLinksImplementation(links);
		Flush();
	}

	internal override Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteEntityReferenceLinksImplementation(links);
			return FlushAsync();
		});
	}

	internal override void WriteEntityReferenceLink(ODataEntityReferenceLink link)
	{
		WriteEntityReferenceLinkImplementation(link);
		Flush();
	}

	internal override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link)
	{
		return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
		{
			WriteEntityReferenceLinkImplementation(link);
			return FlushAsync();
		});
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "textWriter", Justification = "We don't dispose the jsonWriter or textWriter, instead we dispose the underlying stream directly.")]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (messageOutputStream != null)
			{
				jsonWriter.Flush();
				if (asynchronousOutputStream != null)
				{
					asynchronousOutputStream.FlushSync();
					asynchronousOutputStream.Dispose();
				}
				messageOutputStream.Dispose();
			}
		}
		finally
		{
			messageOutputStream = null;
			asynchronousOutputStream = null;
			textWriter = null;
			jsonWriter = null;
		}
		base.Dispose(disposing);
	}

	private static IJsonWriter CreateJsonWriter(IServiceProvider container, TextWriter textWriter, bool isIeee754Compatible)
	{
		if (container == null)
		{
			return new JsonWriter(textWriter, isIeee754Compatible);
		}
		IJsonWriterFactory requiredService = container.GetRequiredService<IJsonWriterFactory>();
		return requiredService.CreateJsonWriter(textWriter, isIeee754Compatible);
	}

	private ODataWriter CreateODataResourceSetWriterImplementation(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType, bool writingParameter)
	{
		return (ODataWriter)(outputInStreamErrorListener = new ODataJsonLightWriter(this, (IEdmNavigationSource)(object)entitySet, resourceType, writingResourceSet: true, writingParameter));
	}

	private ODataDeltaWriter CreateODataDeltaWriterImplementation(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		return (ODataDeltaWriter)(outputInStreamErrorListener = new ODataJsonLightDeltaWriter(this, (IEdmNavigationSource)(object)entitySet, entityType));
	}

	private ODataWriter CreateODataResourceWriterImplementation(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		return (ODataWriter)(outputInStreamErrorListener = new ODataJsonLightWriter(this, navigationSource, resourceType, writingResourceSet: false));
	}

	private ODataCollectionWriter CreateODataCollectionWriterImplementation(IEdmTypeReference itemTypeReference)
	{
		return (ODataCollectionWriter)(outputInStreamErrorListener = new ODataJsonLightCollectionWriter(this, itemTypeReference));
	}

	private ODataParameterWriter CreateODataParameterWriterImplementation(IEdmOperation operation)
	{
		return (ODataParameterWriter)(outputInStreamErrorListener = new ODataJsonLightParameterWriter(this, operation));
	}

	private void WriteInStreamErrorImplementation(ODataError error, bool includeDebugInformation)
	{
		if (outputInStreamErrorListener != null)
		{
			outputInStreamErrorListener.OnInStreamError();
		}
		JsonLightInstanceAnnotationWriter jsonLightInstanceAnnotationWriter = new JsonLightInstanceAnnotationWriter(new ODataJsonLightValueSerializer(this), TypeNameOracle);
		ODataJsonWriterUtils.WriteError(JsonWriter, jsonLightInstanceAnnotationWriter.WriteInstanceAnnotationsForError, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth, writingJsonLight: true);
	}

	private void WritePropertyImplementation(ODataProperty property)
	{
		ODataJsonLightPropertySerializer oDataJsonLightPropertySerializer = new ODataJsonLightPropertySerializer(this, initContextUriBuilder: true);
		oDataJsonLightPropertySerializer.WriteTopLevelProperty(property);
	}

	private void WriteServiceDocumentImplementation(ODataServiceDocument serviceDocument)
	{
		ODataJsonLightServiceDocumentSerializer oDataJsonLightServiceDocumentSerializer = new ODataJsonLightServiceDocumentSerializer(this);
		oDataJsonLightServiceDocumentSerializer.WriteServiceDocument(serviceDocument);
	}

	private void WriteErrorImplementation(ODataError error, bool includeDebugInformation)
	{
		ODataJsonLightSerializer oDataJsonLightSerializer = new ODataJsonLightSerializer(this);
		oDataJsonLightSerializer.WriteTopLevelError(error, includeDebugInformation);
	}

	private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks links)
	{
		ODataJsonLightEntityReferenceLinkSerializer oDataJsonLightEntityReferenceLinkSerializer = new ODataJsonLightEntityReferenceLinkSerializer(this);
		oDataJsonLightEntityReferenceLinkSerializer.WriteEntityReferenceLinks(links);
	}

	private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink link)
	{
		ODataJsonLightEntityReferenceLinkSerializer oDataJsonLightEntityReferenceLinkSerializer = new ODataJsonLightEntityReferenceLinkSerializer(this);
		oDataJsonLightEntityReferenceLinkSerializer.WriteEntityReferenceLink(link);
	}
}
