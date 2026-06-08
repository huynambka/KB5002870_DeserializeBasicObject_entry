using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public sealed class ODataMessageWriter : IDisposable
{
	private readonly ODataMessage message;

	private readonly bool writingResponse;

	private readonly ODataMessageWriterSettings settings;

	private readonly IEdmModel model;

	private readonly IODataPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private readonly ODataMediaTypeResolver mediaTypeResolver;

	private bool writeMethodCalled;

	private bool isDisposed;

	private ODataOutputContext outputContext;

	private ODataPayloadKind writerPayloadKind = ODataPayloadKind.Unsupported;

	private ODataFormat format;

	private Encoding encoding;

	private string batchBoundary;

	private bool writeErrorCalled;

	private ODataMediaType mediaType;

	private ODataMessageInfo messageInfo;

	internal ODataMessageWriterSettings Settings => settings;

	public ODataMessageWriter(IODataRequestMessage requestMessage)
		: this(requestMessage, null)
	{
	}

	public ODataMessageWriter(IODataRequestMessage requestMessage, ODataMessageWriterSettings settings)
		: this(requestMessage, settings, null)
	{
	}

	public ODataMessageWriter(IODataRequestMessage requestMessage, ODataMessageWriterSettings settings, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(requestMessage, "requestMessage");
		container = GetContainer(requestMessage);
		this.settings = ODataMessageWriterSettings.CreateWriterSettings(container, settings);
		writingResponse = false;
		payloadUriConverter = requestMessage as IODataPayloadUriConverter;
		mediaTypeResolver = ODataMediaTypeResolver.GetMediaTypeResolver(container);
		this.model = model ?? GetModel(container);
		WriterValidationUtils.ValidateMessageWriterSettings(this.settings, writingResponse);
		message = new ODataRequestMessage(requestMessage, writing: true, this.settings.EnableMessageStreamDisposal, -1L);
		this.settings.ShouldIncludeAnnotation = AnnotationFilter.CreateInclueAllFilter().Matches;
	}

	public ODataMessageWriter(IODataResponseMessage responseMessage)
		: this(responseMessage, null)
	{
	}

	public ODataMessageWriter(IODataResponseMessage responseMessage, ODataMessageWriterSettings settings)
		: this(responseMessage, settings, null)
	{
	}

	public ODataMessageWriter(IODataResponseMessage responseMessage, ODataMessageWriterSettings settings, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(responseMessage, "responseMessage");
		container = GetContainer(responseMessage);
		this.settings = ODataMessageWriterSettings.CreateWriterSettings(container, settings);
		writingResponse = true;
		payloadUriConverter = responseMessage as IODataPayloadUriConverter;
		mediaTypeResolver = ODataMediaTypeResolver.GetMediaTypeResolver(container);
		this.model = model ?? GetModel(container);
		WriterValidationUtils.ValidateMessageWriterSettings(this.settings, writingResponse);
		message = new ODataResponseMessage(responseMessage, writing: true, this.settings.EnableMessageStreamDisposal, -1L);
		string annotationFilter = responseMessage.PreferenceAppliedHeader().AnnotationFilter;
		if (!string.IsNullOrEmpty(annotationFilter))
		{
			this.settings.ShouldIncludeAnnotation = ODataUtils.CreateAnnotationFilter(annotationFilter);
		}
	}

	public ODataAsynchronousWriter CreateODataAsynchronousWriter()
	{
		VerifyCanCreateODataAsyncWriter();
		return WriteToOutput(ODataPayloadKind.Asynchronous, (ODataOutputContext context) => context.CreateODataAsynchronousWriter());
	}

	public ODataWriter CreateODataResourceSetWriter()
	{
		return CreateODataResourceSetWriter(null, null);
	}

	public ODataWriter CreateODataResourceSetWriter(IEdmEntitySetBase entitySet)
	{
		return CreateODataResourceSetWriter(entitySet, null);
	}

	public ODataWriter CreateODataResourceSetWriter(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceSetWriter();
		return WriteToOutput(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataResourceSetWriter(entitySet, resourceType));
	}

	public Task<ODataAsynchronousWriter> CreateODataAsynchronousWriterAsync()
	{
		VerifyCanCreateODataAsyncWriter();
		return WriteToOutputAsync(ODataPayloadKind.Asynchronous, (ODataOutputContext context) => context.CreateODataAsynchronousWriterAsync());
	}

	public Task<ODataWriter> CreateODataResourceSetWriterAsync()
	{
		return CreateODataResourceSetWriterAsync(null, null);
	}

	public Task<ODataWriter> CreateODataResourceSetWriterAsync(IEdmEntitySetBase entitySet)
	{
		return CreateODataResourceSetWriterAsync(entitySet, null);
	}

	public Task<ODataWriter> CreateODataResourceSetWriterAsync(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		VerifyCanCreateODataResourceSetWriter();
		return WriteToOutputAsync(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataResourceSetWriterAsync(entitySet, (IEdmStructuredType)(object)entityType));
	}

	public ODataDeltaWriter CreateODataDeltaWriter(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		VerifyCanCreateODataDeltaWriter();
		return WriteToOutput(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataDeltaWriter(entitySet, entityType));
	}

	public Task<ODataDeltaWriter> CreateODataDeltaWriterAsync(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		VerifyCanCreateODataResourceSetWriter();
		return WriteToOutputAsync(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataDeltaWriterAsync(entitySet, entityType));
	}

	public ODataWriter CreateODataResourceWriter()
	{
		return CreateODataResourceWriter(null, null);
	}

	public ODataWriter CreateODataResourceWriter(IEdmNavigationSource navigationSource)
	{
		return CreateODataResourceWriter(navigationSource, null);
	}

	public ODataWriter CreateODataResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceWriter();
		return WriteToOutput(ODataPayloadKind.Resource, (ODataOutputContext context) => context.CreateODataResourceWriter(navigationSource, resourceType));
	}

	public Task<ODataWriter> CreateODataResourceWriterAsync()
	{
		return CreateODataResourceWriterAsync(null, null);
	}

	public Task<ODataWriter> CreateODataResourceWriterAsync(IEdmNavigationSource navigationSource)
	{
		return CreateODataResourceWriterAsync(navigationSource, null);
	}

	public Task<ODataWriter> CreateODataResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceWriter();
		return WriteToOutputAsync(ODataPayloadKind.Resource, (ODataOutputContext context) => context.CreateODataResourceWriterAsync(navigationSource, resourceType));
	}

	public ODataWriter CreateODataUriParameterResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceWriter();
		return WriteToOutput(ODataPayloadKind.Resource, (ODataOutputContext context) => context.CreateODataUriParameterResourceWriter(navigationSource, resourceType));
	}

	public Task<ODataWriter> CreateODataUriParameterResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceWriter();
		return WriteToOutputAsync(ODataPayloadKind.Resource, (ODataOutputContext context) => context.CreateODataUriParameterResourceWriterAsync(navigationSource, resourceType));
	}

	public ODataWriter CreateODataUriParameterResourceSetWriter(IEdmEntitySetBase entitySetBase, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceSetWriter();
		return WriteToOutput(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataUriParameterResourceSetWriter(entitySetBase, resourceType));
	}

	public Task<ODataWriter> CreateODataUriParameterResourceSetWriterAsync(IEdmEntitySetBase entitySetBase, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceSetWriter();
		return WriteToOutputAsync(ODataPayloadKind.ResourceSet, (ODataOutputContext context) => context.CreateODataUriParameterResourceSetWriterAsync(entitySetBase, resourceType));
	}

	public ODataCollectionWriter CreateODataCollectionWriter()
	{
		return CreateODataCollectionWriter(null);
	}

	public ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
	{
		VerifyCanCreateODataCollectionWriter(itemTypeReference);
		return WriteToOutput(ODataPayloadKind.Collection, (ODataOutputContext context) => context.CreateODataCollectionWriter(itemTypeReference));
	}

	public Task<ODataCollectionWriter> CreateODataCollectionWriterAsync()
	{
		return CreateODataCollectionWriterAsync(null);
	}

	public Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
	{
		VerifyCanCreateODataCollectionWriter(itemTypeReference);
		return WriteToOutputAsync(ODataPayloadKind.Collection, (ODataOutputContext context) => context.CreateODataCollectionWriterAsync(itemTypeReference));
	}

	public ODataBatchWriter CreateODataBatchWriter()
	{
		VerifyCanCreateODataBatchWriter();
		return WriteToOutput(ODataPayloadKind.Batch, (ODataOutputContext context) => context.CreateODataBatchWriter(batchBoundary));
	}

	public Task<ODataBatchWriter> CreateODataBatchWriterAsync()
	{
		VerifyCanCreateODataBatchWriter();
		return WriteToOutputAsync(ODataPayloadKind.Batch, (ODataOutputContext context) => context.CreateODataBatchWriterAsync(batchBoundary));
	}

	public ODataParameterWriter CreateODataParameterWriter(IEdmOperation operation)
	{
		VerifyCanCreateODataParameterWriter(operation);
		return WriteToOutput(ODataPayloadKind.Parameter, (ODataOutputContext context) => context.CreateODataParameterWriter(operation));
	}

	public Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmOperation operation)
	{
		VerifyCanCreateODataParameterWriter(operation);
		return WriteToOutputAsync(ODataPayloadKind.Parameter, (ODataOutputContext context) => context.CreateODataParameterWriterAsync(operation));
	}

	public void WriteServiceDocument(ODataServiceDocument serviceDocument)
	{
		VerifyCanWriteServiceDocument(serviceDocument);
		WriteToOutput(ODataPayloadKind.ServiceDocument, delegate(ODataOutputContext context)
		{
			context.WriteServiceDocument(serviceDocument);
		});
	}

	public Task WriteServiceDocumentAsync(ODataServiceDocument serviceDocument)
	{
		VerifyCanWriteServiceDocument(serviceDocument);
		return WriteToOutputAsync(ODataPayloadKind.ServiceDocument, (ODataOutputContext context) => context.WriteServiceDocumentAsync(serviceDocument));
	}

	public void WriteProperty(ODataProperty property)
	{
		VerifyCanWriteProperty(property);
		WriteToOutput(ODataPayloadKind.Property, delegate(ODataOutputContext context)
		{
			context.WriteProperty(property);
		});
	}

	public Task WritePropertyAsync(ODataProperty property)
	{
		VerifyCanWriteProperty(property);
		return WriteToOutputAsync(ODataPayloadKind.Property, (ODataOutputContext context) => context.WritePropertyAsync(property));
	}

	public void WriteError(ODataError error, bool includeDebugInformation)
	{
		if (outputContext == null)
		{
			VerifyCanWriteTopLevelError(error);
			WriteToOutput(ODataPayloadKind.Error, delegate(ODataOutputContext context)
			{
				context.WriteError(error, includeDebugInformation);
			});
		}
		else
		{
			VerifyCanWriteInStreamError(error);
			outputContext.WriteInStreamError(error, includeDebugInformation);
		}
	}

	public Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
	{
		if (outputContext == null)
		{
			VerifyCanWriteTopLevelError(error);
			return WriteToOutputAsync(ODataPayloadKind.Error, (ODataOutputContext context) => context.WriteErrorAsync(error, includeDebugInformation));
		}
		VerifyCanWriteInStreamError(error);
		return outputContext.WriteInStreamErrorAsync(error, includeDebugInformation);
	}

	public void WriteEntityReferenceLinks(ODataEntityReferenceLinks links)
	{
		VerifyCanWriteEntityReferenceLinks(links);
		WriteToOutput(ODataPayloadKind.EntityReferenceLinks, delegate(ODataOutputContext context)
		{
			context.WriteEntityReferenceLinks(links);
		});
	}

	public Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links)
	{
		VerifyCanWriteEntityReferenceLinks(links);
		return WriteToOutputAsync(ODataPayloadKind.EntityReferenceLinks, (ODataOutputContext context) => context.WriteEntityReferenceLinksAsync(links));
	}

	public void WriteEntityReferenceLink(ODataEntityReferenceLink link)
	{
		VerifyCanWriteEntityReferenceLink(link);
		WriteToOutput(ODataPayloadKind.EntityReferenceLink, delegate(ODataOutputContext context)
		{
			context.WriteEntityReferenceLink(link);
		});
	}

	public Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link)
	{
		VerifyCanWriteEntityReferenceLink(link);
		return WriteToOutputAsync(ODataPayloadKind.EntityReferenceLink, (ODataOutputContext context) => context.WriteEntityReferenceLinkAsync(link));
	}

	public void WriteValue(object value)
	{
		ODataPayloadKind payloadKind = VerifyCanWriteValue(value);
		WriteToOutput(payloadKind, delegate(ODataOutputContext context)
		{
			context.WriteValue(value);
		});
	}

	public Task WriteValueAsync(object value)
	{
		ODataPayloadKind payloadKind = VerifyCanWriteValue(value);
		return WriteToOutputAsync(payloadKind, (ODataOutputContext context) => context.WriteValueAsync(value));
	}

	public void WriteMetadataDocument()
	{
		VerifyCanWriteMetadataDocument();
		WriteToOutput(ODataPayloadKind.MetadataDocument, delegate(ODataOutputContext context)
		{
			context.WriteMetadataDocument();
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal ODataFormat SetHeaders(ODataPayloadKind payloadKind)
	{
		writerPayloadKind = payloadKind;
		EnsureODataVersion();
		EnsureODataFormatAndContentType();
		return format;
	}

	private static IServiceProvider GetContainer<T>(T message) where T : class
	{
		if (message is IContainerProvider containerProvider)
		{
			return containerProvider.Container;
		}
		return null;
	}

	private static IEdmModel GetModel(IServiceProvider container)
	{
		if (container != null)
		{
			return container.GetRequiredService<IEdmModel>();
		}
		return (IEdmModel)(object)EdmCoreModel.Instance;
	}

	private void SetOrVerifyHeaders(ODataPayloadKind payloadKind)
	{
		VerifyPayloadKind(payloadKind);
		if (writerPayloadKind == ODataPayloadKind.Unsupported)
		{
			SetHeaders(payloadKind);
		}
	}

	private void EnsureODataVersion()
	{
		if (!settings.Version.HasValue)
		{
			settings.Version = ODataUtilsInternal.GetODataVersion(message, ODataVersion.V4);
			if (string.IsNullOrEmpty(message.GetHeader("OData-Version")))
			{
				ODataUtilsInternal.SetODataVersion(message, settings);
			}
		}
		else
		{
			ODataUtilsInternal.SetODataVersion(message, settings);
		}
	}

	private void EnsureODataFormatAndContentType()
	{
		string text = null;
		if (!settings.UseFormat.HasValue)
		{
			text = message.GetHeader("Content-Type")?.Trim();
		}
		if (!string.IsNullOrEmpty(text))
		{
			format = MediaTypeUtils.GetFormatFromContentType(text, new ODataPayloadKind[1] { writerPayloadKind }, mediaTypeResolver, out mediaType, out encoding, out var _, out batchBoundary);
			if (settings.HasJsonPaddingFunction())
			{
				text = MediaTypeUtils.AlterContentTypeForJsonPadding(text);
				message.SetHeader("Content-Type", text);
			}
			return;
		}
		format = MediaTypeUtils.GetContentTypeFromSettings(settings, writerPayloadKind, mediaTypeResolver, out mediaType, out encoding);
		if (writerPayloadKind == ODataPayloadKind.Batch)
		{
			batchBoundary = ODataBatchWriterUtils.CreateBatchBoundary(writingResponse);
			text = ODataBatchWriterUtils.CreateMultipartMixedContentType(batchBoundary);
		}
		else
		{
			batchBoundary = null;
			text = HttpUtils.BuildContentType(mediaType, encoding);
		}
		if (settings.HasJsonPaddingFunction())
		{
			text = MediaTypeUtils.AlterContentTypeForJsonPadding(text);
		}
		message.SetHeader("Content-Type", text);
	}

	private void VerifyCanCreateODataAsyncWriter()
	{
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_AsyncInRequest);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataResourceSetWriter()
	{
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataDeltaWriter()
	{
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_DeltaInRequest);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataResourceWriter()
	{
		VerifyWriterNotDisposedAndNotUsed();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:LiteralsShouldBeSpelledCorrectly", Justification = "Names are correct. String can't be localized after string freeze.")]
	private void VerifyCanCreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
	{
		if (itemTypeReference != null && !EdmTypeSemantics.IsPrimitive(itemTypeReference) && !EdmTypeSemantics.IsComplex(itemTypeReference) && !EdmTypeSemantics.IsEnum(itemTypeReference) && !EdmTypeSemantics.IsTypeDefinition(itemTypeReference))
		{
			throw new ODataException(Strings.ODataMessageWriter_NonCollectionType(ExtensionMethods.FullName(itemTypeReference)));
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataBatchWriter()
	{
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataParameterWriter(IEdmOperation operation)
	{
		if (writingResponse)
		{
			throw new ODataException(Strings.ODataParameterWriter_CannotCreateParameterWriterOnResponseMessage);
		}
		if (operation != null && !model.IsUserModel())
		{
			throw new ODataException(Strings.ODataMessageWriter_CannotSpecifyOperationWithoutModel);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanWriteServiceDocument(ODataServiceDocument serviceDocument)
	{
		ExceptionUtils.CheckArgumentNotNull(serviceDocument, "serviceDocument");
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_ServiceDocumentInRequest);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanWriteProperty(ODataProperty property)
	{
		ExceptionUtils.CheckArgumentNotNull(property, "property");
		if (property.Value is ODataStreamReferenceValue)
		{
			throw new ODataException(Strings.ODataMessageWriter_CannotWriteStreamPropertyAsTopLevelProperty(property.Name));
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanWriteTopLevelError(ODataError error)
	{
		ExceptionUtils.CheckArgumentNotNull(error, "error");
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_ErrorPayloadInRequest);
		}
		VerifyWriterNotDisposedAndNotUsed();
		writeErrorCalled = true;
	}

	private void VerifyCanWriteInStreamError(ODataError error)
	{
		ExceptionUtils.CheckArgumentNotNull(error, "error");
		VerifyNotDisposed();
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_ErrorPayloadInRequest);
		}
		if (writeErrorCalled)
		{
			throw new ODataException(Strings.ODataMessageWriter_WriteErrorAlreadyCalled);
		}
		writeErrorCalled = true;
		writeMethodCalled = true;
	}

	private void VerifyCanWriteEntityReferenceLinks(ODataEntityReferenceLinks links)
	{
		ExceptionUtils.CheckArgumentNotNull(links, "ref");
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_EntityReferenceLinksInRequestNotAllowed);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyCanWriteEntityReferenceLink(ODataEntityReferenceLink link)
	{
		ExceptionUtils.CheckArgumentNotNull(link, "link");
		VerifyWriterNotDisposedAndNotUsed();
	}

	private ODataPayloadKind VerifyCanWriteValue(object value)
	{
		if (value == null)
		{
			throw new ODataException(Strings.ODataMessageWriter_CannotWriteNullInRawFormat);
		}
		VerifyWriterNotDisposedAndNotUsed();
		if (!(value is byte[]))
		{
			return ODataPayloadKind.Value;
		}
		return ODataPayloadKind.BinaryValue;
	}

	private void VerifyCanWriteMetadataDocument()
	{
		if (!writingResponse)
		{
			throw new ODataException(Strings.ODataMessageWriter_MetadataDocumentInRequest);
		}
		if (!model.IsUserModel())
		{
			throw new ODataException(Strings.ODataMessageWriter_CannotWriteMetadataWithoutModel);
		}
		VerifyWriterNotDisposedAndNotUsed();
	}

	private void VerifyWriterNotDisposedAndNotUsed()
	{
		VerifyNotDisposed();
		if (writeMethodCalled)
		{
			throw new ODataException(Strings.ODataMessageWriter_WriterAlreadyUsed);
		}
		writeMethodCalled = true;
	}

	private void VerifyNotDisposed()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	private void Dispose(bool disposing)
	{
		isDisposed = true;
		if (!disposing)
		{
			return;
		}
		try
		{
			if (outputContext != null)
			{
				outputContext.Dispose();
			}
		}
		finally
		{
			outputContext = null;
		}
	}

	private void VerifyPayloadKind(ODataPayloadKind payloadKindToWrite)
	{
		if (writerPayloadKind != ODataPayloadKind.Unsupported && writerPayloadKind != payloadKindToWrite)
		{
			throw new ODataException(Strings.ODataMessageWriter_IncompatiblePayloadKinds(writerPayloadKind, payloadKindToWrite));
		}
	}

	private ODataMessageInfo GetOrCreateMessageInfo(Stream messageStream, bool isAsync)
	{
		if (messageInfo == null)
		{
			if (container == null)
			{
				messageInfo = new ODataMessageInfo();
			}
			else
			{
				messageInfo = container.GetRequiredService<ODataMessageInfo>();
			}
			messageInfo.Encoding = encoding;
			messageInfo.IsResponse = writingResponse;
			messageInfo.IsAsync = isAsync;
			messageInfo.MediaType = mediaType;
			messageInfo.Model = model;
			messageInfo.PayloadUriConverter = payloadUriConverter;
			messageInfo.Container = container;
			messageInfo.MessageStream = messageStream;
		}
		return messageInfo;
	}

	private void WriteToOutput(ODataPayloadKind payloadKind, Action<ODataOutputContext> writeAction)
	{
		SetOrVerifyHeaders(payloadKind);
		outputContext = format.CreateOutputContext(GetOrCreateMessageInfo(message.GetStream(), isAsync: false), settings);
		writeAction(outputContext);
	}

	private TResult WriteToOutput<TResult>(ODataPayloadKind payloadKind, Func<ODataOutputContext, TResult> writeFunc)
	{
		SetOrVerifyHeaders(payloadKind);
		outputContext = format.CreateOutputContext(GetOrCreateMessageInfo(message.GetStream(), isAsync: false), settings);
		return writeFunc(outputContext);
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "The output context is disposed by Dispose on the writer.")]
	private Task WriteToOutputAsync(ODataPayloadKind payloadKind, Func<ODataOutputContext, Task> writeAsyncAction)
	{
		SetOrVerifyHeaders(payloadKind);
		return message.GetStreamAsync().FollowOnSuccessWithTask((Task<Stream> streamTask) => format.CreateOutputContextAsync(GetOrCreateMessageInfo(streamTask.Result, isAsync: true), settings)).FollowOnSuccessWithTask(delegate(Task<ODataOutputContext> createOutputContextTask)
		{
			outputContext = createOutputContextTask.Result;
			return writeAsyncAction(outputContext);
		});
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "The output context is disposed by Dispose on the writer.")]
	private Task<TResult> WriteToOutputAsync<TResult>(ODataPayloadKind payloadKind, Func<ODataOutputContext, Task<TResult>> writeFunc)
	{
		SetOrVerifyHeaders(payloadKind);
		return message.GetStreamAsync().FollowOnSuccessWithTask((Task<Stream> streamTask) => format.CreateOutputContextAsync(GetOrCreateMessageInfo(streamTask.Result, isAsync: true), settings)).FollowOnSuccessWithTask(delegate(Task<ODataOutputContext> createOutputContextTask)
		{
			outputContext = createOutputContextTask.Result;
			return writeFunc(outputContext);
		});
	}
}
