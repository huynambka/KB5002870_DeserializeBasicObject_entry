using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Main resource point for reader functionality")]
public sealed class ODataMessageReader : IDisposable
{
	private readonly ODataMessage message;

	private readonly bool readingResponse;

	private readonly ODataMessageReaderSettings settings;

	private readonly IEdmModel model;

	private readonly IODataPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private readonly EdmTypeResolver edmTypeResolver;

	private readonly ODataMediaTypeResolver mediaTypeResolver;

	private bool readMethodCalled;

	private bool isDisposed;

	private ODataInputContext inputContext;

	private ODataPayloadKind readerPayloadKind = ODataPayloadKind.Unsupported;

	private ODataFormat format;

	private ODataMediaType contentType;

	private Encoding encoding;

	private string batchBoundary;

	private ODataMessageInfo messageInfo;

	internal ODataMessageReaderSettings Settings => settings;

	public ODataMessageReader(IODataRequestMessage requestMessage)
		: this(requestMessage, null)
	{
	}

	public ODataMessageReader(IODataRequestMessage requestMessage, ODataMessageReaderSettings settings)
		: this(requestMessage, settings, null)
	{
	}

	public ODataMessageReader(IODataRequestMessage requestMessage, ODataMessageReaderSettings settings, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(requestMessage, "requestMessage");
		container = GetContainer(requestMessage);
		this.settings = ODataMessageReaderSettings.CreateReaderSettings(container, settings);
		ReaderValidationUtils.ValidateMessageReaderSettings(this.settings, readingResponse: false);
		readingResponse = false;
		message = new ODataRequestMessage(requestMessage, writing: false, this.settings.EnableMessageStreamDisposal, this.settings.MessageQuotas.MaxReceivedMessageSize);
		payloadUriConverter = requestMessage as IODataPayloadUriConverter;
		mediaTypeResolver = ODataMediaTypeResolver.GetMediaTypeResolver(container);
		ODataUtilsInternal.GetODataVersion(message, this.settings.MaxProtocolVersion);
		this.model = model ?? GetModel(container);
		edmTypeResolver = new EdmTypeReaderResolver(this.model, this.settings.ClientCustomTypeResolver);
	}

	public ODataMessageReader(IODataResponseMessage responseMessage)
		: this(responseMessage, null)
	{
	}

	public ODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings)
		: this(responseMessage, settings, null)
	{
	}

	public ODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(responseMessage, "responseMessage");
		container = GetContainer(responseMessage);
		this.settings = ODataMessageReaderSettings.CreateReaderSettings(container, settings);
		ReaderValidationUtils.ValidateMessageReaderSettings(this.settings, readingResponse: true);
		readingResponse = true;
		message = new ODataResponseMessage(responseMessage, writing: false, this.settings.EnableMessageStreamDisposal, this.settings.MessageQuotas.MaxReceivedMessageSize);
		payloadUriConverter = responseMessage as IODataPayloadUriConverter;
		mediaTypeResolver = ODataMediaTypeResolver.GetMediaTypeResolver(container);
		ODataUtilsInternal.GetODataVersion(message, this.settings.MaxProtocolVersion);
		this.model = model ?? GetModel(container);
		edmTypeResolver = new EdmTypeReaderResolver(this.model, this.settings.ClientCustomTypeResolver);
		string annotationFilter = responseMessage.PreferenceAppliedHeader().AnnotationFilter;
		if (this.settings.ShouldIncludeAnnotation == null && !string.IsNullOrEmpty(annotationFilter))
		{
			this.settings.ShouldIncludeAnnotation = ODataUtils.CreateAnnotationFilter(annotationFilter);
		}
	}

	public IEnumerable<ODataPayloadKindDetectionResult> DetectPayloadKind()
	{
		if (TryGetSinglePayloadKindResultFromContentType(out var payloadKindResults))
		{
			return payloadKindResults;
		}
		List<ODataPayloadKindDetectionResult> list = new List<ODataPayloadKindDetectionResult>();
		try
		{
			IEnumerable<IGrouping<ODataFormat, ODataPayloadKindDetectionResult>> enumerable = from kvp in payloadKindResults
				group kvp by kvp.Format;
			foreach (IGrouping<ODataFormat, ODataPayloadKindDetectionResult> item in enumerable)
			{
				ODataMessageInfo orCreateMessageInfo = GetOrCreateMessageInfo(message.GetStream(), isAsync: false);
				IEnumerable<ODataPayloadKind> enumerable2 = item.Key.DetectPayloadKind(orCreateMessageInfo, settings);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (ODataPayloadKind kind in enumerable2)
				{
					IEnumerable<ODataPayloadKindDetectionResult> source = payloadKindResults;
					Func<ODataPayloadKindDetectionResult, bool> predicate = (ODataPayloadKindDetectionResult pk) => pk.PayloadKind == kind;
					if (source.Any(predicate))
					{
						list.Add(new ODataPayloadKindDetectionResult(kind, item.Key));
					}
				}
			}
		}
		finally
		{
			message.UseBufferingReadStream = false;
			message.BufferingReadStream.StopBuffering();
		}
		list.Sort(ComparePayloadKindDetectionResult);
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Need to a return a task of an enumerable.")]
	public Task<IEnumerable<ODataPayloadKindDetectionResult>> DetectPayloadKindAsync()
	{
		if (TryGetSinglePayloadKindResultFromContentType(out var payloadKindResults))
		{
			return TaskUtils.GetCompletedTask(payloadKindResults);
		}
		List<ODataPayloadKindDetectionResult> detectedPayloadKinds = new List<ODataPayloadKindDetectionResult>();
		return Task.Factory.Iterate(GetPayloadKindDetectionTasks(payloadKindResults, detectedPayloadKinds)).FollowAlwaysWith(delegate
		{
			message.UseBufferingReadStream = false;
			message.BufferingReadStream.StopBuffering();
		}).FollowOnSuccessWith((Func<Task, IEnumerable<ODataPayloadKindDetectionResult>>)delegate
		{
			detectedPayloadKinds.Sort(ComparePayloadKindDetectionResult);
			return detectedPayloadKinds;
		});
	}

	public ODataAsynchronousReader CreateODataAsynchronousReader()
	{
		VerifyCanCreateODataAsynchronousReader();
		return ReadFromInput((ODataInputContext context) => context.CreateAsynchronousReader(), ODataPayloadKind.Asynchronous);
	}

	public Task<ODataAsynchronousReader> CreateODataAsynchronousReaderAsync()
	{
		VerifyCanCreateODataAsynchronousReader();
		return ReadFromInputAsync((ODataInputContext context) => context.CreateAsynchronousReaderAsync(), ODataPayloadKind.Asynchronous);
	}

	public ODataReader CreateODataResourceSetReader()
	{
		return CreateODataResourceSetReader(null, null);
	}

	public ODataReader CreateODataResourceSetReader(IEdmStructuredType expectedResourceType)
	{
		return CreateODataResourceSetReader(null, expectedResourceType);
	}

	public ODataReader CreateODataResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceSetReader(entitySet, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet)));
		Func<ODataInputContext, ODataReader> readFunc = (ODataInputContext context) => context.CreateResourceSetReader(entitySet, expectedResourceType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInput(readFunc, payloadKinds);
	}

	public Task<ODataReader> CreateODataResourceSetReaderAsync()
	{
		return CreateODataResourceSetReaderAsync(null, null);
	}

	public Task<ODataReader> CreateODataResourceSetReaderAsync(IEdmStructuredType expectedResourceType)
	{
		return CreateODataResourceSetReaderAsync(null, expectedResourceType);
	}

	public Task<ODataReader> CreateODataResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceSetReader(entitySet, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet)));
		Func<ODataInputContext, Task<ODataReader>> readFunc = (ODataInputContext context) => context.CreateResourceSetReaderAsync(entitySet, expectedResourceType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInputAsync(readFunc, payloadKinds);
	}

	public ODataDeltaReader CreateODataDeltaReader(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		VerifyCanCreateODataDeltaReader(entitySet, expectedBaseEntityType);
		expectedBaseEntityType = expectedBaseEntityType ?? edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet);
		Func<ODataInputContext, ODataDeltaReader> readFunc = (ODataInputContext context) => context.CreateDeltaReader(entitySet, expectedBaseEntityType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInput(readFunc, payloadKinds);
	}

	public Task<ODataDeltaReader> CreateODataDeltaReaderAsync(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		VerifyCanCreateODataResourceSetReader(entitySet, (IEdmStructuredType)(object)expectedBaseEntityType);
		expectedBaseEntityType = expectedBaseEntityType ?? edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet);
		Func<ODataInputContext, Task<ODataDeltaReader>> readFunc = (ODataInputContext context) => context.CreateDeltaReaderAsync(entitySet, expectedBaseEntityType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInputAsync(readFunc, payloadKinds);
	}

	public ODataReader CreateODataResourceReader()
	{
		return CreateODataResourceReader(null, null);
	}

	public ODataReader CreateODataResourceReader(IEdmStructuredType resourceType)
	{
		return CreateODataResourceReader(null, resourceType);
	}

	public ODataReader CreateODataResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceReader(navigationSource, resourceType);
		resourceType = (IEdmStructuredType)(((object)resourceType) ?? ((object)edmTypeResolver.GetElementType(navigationSource)));
		return ReadFromInput((ODataInputContext context) => context.CreateResourceReader(navigationSource, resourceType), ODataPayloadKind.Resource);
	}

	public Task<ODataReader> CreateODataResourceReaderAsync()
	{
		return CreateODataResourceReaderAsync(null, null);
	}

	public Task<ODataReader> CreateODataResourceReaderAsync(IEdmStructuredType resourceType)
	{
		return CreateODataResourceReaderAsync(null, resourceType);
	}

	public Task<ODataReader> CreateODataResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyCanCreateODataResourceReader(navigationSource, resourceType);
		resourceType = (IEdmStructuredType)(((object)resourceType) ?? ((object)edmTypeResolver.GetElementType(navigationSource)));
		return ReadFromInputAsync((ODataInputContext context) => context.CreateResourceReaderAsync(navigationSource, resourceType), ODataPayloadKind.Resource);
	}

	public ODataCollectionReader CreateODataCollectionReader()
	{
		return CreateODataCollectionReader(null);
	}

	public ODataCollectionReader CreateODataCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		VerifyCanCreateODataCollectionReader(expectedItemTypeReference);
		return ReadFromInput((ODataInputContext context) => context.CreateCollectionReader(expectedItemTypeReference), ODataPayloadKind.Collection);
	}

	public Task<ODataCollectionReader> CreateODataCollectionReaderAsync()
	{
		return CreateODataCollectionReaderAsync(null);
	}

	public Task<ODataCollectionReader> CreateODataCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
	{
		VerifyCanCreateODataCollectionReader(expectedItemTypeReference);
		return ReadFromInputAsync((ODataInputContext context) => context.CreateCollectionReaderAsync(expectedItemTypeReference), ODataPayloadKind.Collection);
	}

	public ODataBatchReader CreateODataBatchReader()
	{
		VerifyCanCreateODataBatchReader();
		return ReadFromInput((ODataInputContext context) => context.CreateBatchReader(batchBoundary), ODataPayloadKind.Batch);
	}

	public Task<ODataBatchReader> CreateODataBatchReaderAsync()
	{
		VerifyCanCreateODataBatchReader();
		return ReadFromInputAsync((ODataInputContext context) => context.CreateBatchReaderAsync(batchBoundary), ODataPayloadKind.Batch);
	}

	public ODataReader CreateODataUriParameterResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceReader(navigationSource, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType(navigationSource)));
		return ReadFromInput((ODataInputContext context) => context.CreateUriParameterResourceReader(navigationSource, expectedResourceType), ODataPayloadKind.Resource);
	}

	public Task<ODataReader> CreateODataUriParameterResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceReader(navigationSource, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType(navigationSource)));
		return ReadFromInputAsync((ODataInputContext context) => context.CreateUriParameterResourceReaderAsync(navigationSource, expectedResourceType), ODataPayloadKind.Resource);
	}

	public ODataReader CreateODataUriParameterResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceSetReader(entitySet, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet)));
		Func<ODataInputContext, ODataReader> readFunc = (ODataInputContext context) => context.CreateUriParameterResourceSetReader(entitySet, expectedResourceType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInput(readFunc, payloadKinds);
	}

	public Task<ODataReader> CreateODataUriParameterResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataResourceSetReader(entitySet, expectedResourceType);
		expectedResourceType = (IEdmStructuredType)(((object)expectedResourceType) ?? ((object)edmTypeResolver.GetElementType((IEdmNavigationSource)(object)entitySet)));
		Func<ODataInputContext, Task<ODataReader>> readFunc = (ODataInputContext context) => context.CreateUriParameterResourceSetReaderAsync(entitySet, expectedResourceType);
		ODataPayloadKind[] payloadKinds = new ODataPayloadKind[1];
		return ReadFromInputAsync(readFunc, payloadKinds);
	}

	public ODataParameterReader CreateODataParameterReader(IEdmOperation operation)
	{
		VerifyCanCreateODataParameterReader(operation);
		return ReadFromInput((ODataInputContext context) => context.CreateParameterReader(operation), ODataPayloadKind.Parameter);
	}

	public Task<ODataParameterReader> CreateODataParameterReaderAsync(IEdmOperation operation)
	{
		VerifyCanCreateODataParameterReader(operation);
		return ReadFromInputAsync((ODataInputContext context) => context.CreateParameterReaderAsync(operation), ODataPayloadKind.Parameter);
	}

	public ODataServiceDocument ReadServiceDocument()
	{
		VerifyCanReadServiceDocument();
		return ReadFromInput((ODataInputContext context) => context.ReadServiceDocument(), ODataPayloadKind.ServiceDocument);
	}

	public Task<ODataServiceDocument> ReadServiceDocumentAsync()
	{
		VerifyCanReadServiceDocument();
		return ReadFromInputAsync((ODataInputContext context) => context.ReadServiceDocumentAsync(), ODataPayloadKind.ServiceDocument);
	}

	public ODataProperty ReadProperty()
	{
		return ReadProperty((IEdmTypeReference)null);
	}

	public ODataProperty ReadProperty(IEdmTypeReference expectedPropertyTypeReference)
	{
		VerifyCanReadProperty(expectedPropertyTypeReference);
		return ReadFromInput((ODataInputContext context) => context.ReadProperty(null, expectedPropertyTypeReference), ODataPayloadKind.Property);
	}

	public ODataProperty ReadProperty(IEdmStructuralProperty property)
	{
		VerifyCanReadProperty(property);
		return ReadFromInput((ODataInputContext context) => context.ReadProperty(property, ((IEdmProperty)property).Type), ODataPayloadKind.Property);
	}

	public Task<ODataProperty> ReadPropertyAsync()
	{
		return ReadPropertyAsync((IEdmTypeReference)null);
	}

	public Task<ODataProperty> ReadPropertyAsync(IEdmTypeReference expectedPropertyTypeReference)
	{
		VerifyCanReadProperty(expectedPropertyTypeReference);
		return ReadFromInputAsync((ODataInputContext context) => context.ReadPropertyAsync(null, expectedPropertyTypeReference), ODataPayloadKind.Property);
	}

	public Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property)
	{
		VerifyCanReadProperty(property);
		return ReadFromInputAsync((ODataInputContext context) => context.ReadPropertyAsync(property, ((IEdmProperty)property).Type), ODataPayloadKind.Property);
	}

	public ODataError ReadError()
	{
		VerifyCanReadError();
		return ReadFromInput((ODataInputContext context) => context.ReadError(), ODataPayloadKind.Error);
	}

	public Task<ODataError> ReadErrorAsync()
	{
		VerifyCanReadError();
		return ReadFromInputAsync((ODataInputContext context) => context.ReadErrorAsync(), ODataPayloadKind.Error);
	}

	public ODataEntityReferenceLinks ReadEntityReferenceLinks()
	{
		VerifyCanReadEntityReferenceLinks();
		return ReadFromInput((ODataInputContext context) => context.ReadEntityReferenceLinks(), ODataPayloadKind.EntityReferenceLinks);
	}

	public Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync()
	{
		VerifyCanReadEntityReferenceLinks();
		return ReadFromInputAsync((ODataInputContext context) => context.ReadEntityReferenceLinksAsync(), ODataPayloadKind.EntityReferenceLinks);
	}

	public ODataEntityReferenceLink ReadEntityReferenceLink()
	{
		VerifyCanReadEntityReferenceLink();
		return ReadFromInput((ODataInputContext context) => context.ReadEntityReferenceLink(), ODataPayloadKind.EntityReferenceLink);
	}

	public Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync()
	{
		VerifyCanReadEntityReferenceLink();
		return ReadFromInputAsync((ODataInputContext context) => context.ReadEntityReferenceLinkAsync(), ODataPayloadKind.EntityReferenceLink);
	}

	public object ReadValue(IEdmTypeReference expectedTypeReference)
	{
		ODataPayloadKind[] payloadKinds = VerifyCanReadValue(expectedTypeReference);
		return ReadFromInput((ODataInputContext context) => context.ReadValue(expectedTypeReference.AsPrimitiveOrNull()), payloadKinds);
	}

	public Task<object> ReadValueAsync(IEdmTypeReference expectedTypeReference)
	{
		ODataPayloadKind[] payloadKinds = VerifyCanReadValue(expectedTypeReference);
		return ReadFromInputAsync((ODataInputContext context) => context.ReadValueAsync((IEdmPrimitiveTypeReference)expectedTypeReference), payloadKinds);
	}

	public IEdmModel ReadMetadataDocument()
	{
		VerifyCanReadMetadataDocument();
		return ReadFromInput((ODataInputContext context) => context.ReadMetadataDocument(null), ODataPayloadKind.MetadataDocument);
	}

	public IEdmModel ReadMetadataDocument(Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		VerifyCanReadMetadataDocument();
		return ReadFromInput((ODataInputContext context) => context.ReadMetadataDocument(getReferencedModelReaderFunc), ODataPayloadKind.MetadataDocument);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal ODataFormat GetFormat()
	{
		if (format == null)
		{
			throw new ODataException(Strings.ODataMessageReader_GetFormatCalledBeforeReadingStarted);
		}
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
			messageInfo.IsResponse = readingResponse;
			messageInfo.IsAsync = isAsync;
			messageInfo.MediaType = contentType;
			messageInfo.Model = model;
			messageInfo.PayloadUriConverter = payloadUriConverter;
			messageInfo.Container = container;
			messageInfo.MessageStream = messageStream;
			messageInfo.PayloadKind = readerPayloadKind;
		}
		return messageInfo;
	}

	private void ProcessContentType(params ODataPayloadKind[] payloadKinds)
	{
		string contentTypeHeader = GetContentTypeHeader(payloadKinds);
		format = MediaTypeUtils.GetFormatFromContentType(contentTypeHeader, payloadKinds, mediaTypeResolver, out contentType, out encoding, out readerPayloadKind, out batchBoundary);
	}

	private string GetContentTypeHeader(params ODataPayloadKind[] payloadKinds)
	{
		string text = message.GetHeader("Content-Type")?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			if (GetContentLengthHeader() != 0)
			{
				throw new ODataContentTypeException(Strings.ODataMessageReader_NoneOrEmptyContentTypeHeader);
			}
			text = (payloadKinds.Contains(ODataPayloadKind.Value) ? "text/plain" : ((!payloadKinds.Contains(ODataPayloadKind.BinaryValue)) ? "application/json" : "application/octet-stream"));
		}
		return text;
	}

	private int GetContentLengthHeader()
	{
		int result = 0;
		int.TryParse(message.GetHeader("Content-Length"), out result);
		return result;
	}

	private void VerifyCanCreateODataResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedBaseResourceType)
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!model.IsUserModel())
		{
			if (entitySet != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_EntitySetSpecifiedWithoutMetadata("entitySet"), "entitySet");
			}
			if (expectedBaseResourceType != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedBaseEntityType"), "expectedBaseEntityType");
			}
		}
	}

	private void VerifyCanCreateODataDeltaReader(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!readingResponse)
		{
			throw new ODataException(Strings.ODataMessageReader_DeltaInRequest);
		}
		if (!model.IsUserModel())
		{
			if (entitySet != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_EntitySetSpecifiedWithoutMetadata("entitySet"), "entitySet");
			}
			if (expectedBaseEntityType != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedBaseEntityType"), "expectedBaseEntityType");
			}
		}
	}

	private void VerifyCanCreateODataResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!model.IsUserModel())
		{
			if (navigationSource != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_EntitySetSpecifiedWithoutMetadata("navigationSource"), "navigationSource");
			}
			if (resourceType != null)
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("resourceType"), "resourceType");
			}
		}
	}

	private void VerifyCanCreateODataCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		VerifyReaderNotDisposedAndNotUsed();
		if (expectedItemTypeReference != null)
		{
			if (!model.IsUserModel())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedItemTypeReference"), "expectedItemTypeReference");
			}
			if (!expectedItemTypeReference.IsODataPrimitiveTypeKind() && (int)ExtensionMethods.TypeKind(expectedItemTypeReference) != 3 && (int)ExtensionMethods.TypeKind(expectedItemTypeReference) != 6)
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedCollectionTypeWrongKind(((object)ExtensionMethods.TypeKind(expectedItemTypeReference)).ToString()), "expectedItemTypeReference");
			}
		}
	}

	private void VerifyCanCreateODataAsynchronousReader()
	{
		VerifyReaderNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataBatchReader()
	{
		VerifyReaderNotDisposedAndNotUsed();
	}

	private void VerifyCanCreateODataParameterReader(IEdmOperation operation)
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (readingResponse)
		{
			throw new ODataException(Strings.ODataMessageReader_ParameterPayloadInResponse);
		}
		if (operation != null && !model.IsUserModel())
		{
			throw new ArgumentException(Strings.ODataMessageReader_OperationSpecifiedWithoutMetadata("operation"), "operation");
		}
	}

	private void VerifyCanReadServiceDocument()
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!readingResponse)
		{
			throw new ODataException(Strings.ODataMessageReader_ServiceDocumentInRequest);
		}
	}

	private void VerifyCanReadMetadataDocument()
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!readingResponse)
		{
			throw new ODataException(Strings.ODataMessageReader_MetadataDocumentInRequest);
		}
	}

	private void VerifyCanReadProperty(IEdmStructuralProperty property)
	{
		if (property != null)
		{
			VerifyCanReadProperty(((IEdmProperty)property).Type);
		}
	}

	private void VerifyCanReadProperty(IEdmTypeReference expectedPropertyTypeReference)
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (expectedPropertyTypeReference != null)
		{
			if (!model.IsUserModel())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedPropertyTypeReference"), "expectedPropertyTypeReference");
			}
			IEdmType definition = expectedPropertyTypeReference.Definition;
			IEdmCollectionType val = (IEdmCollectionType)(object)((definition is IEdmCollectionType) ? definition : null);
			if (val != null && val.ElementType.IsODataEntityTypeKind())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeEntityCollectionKind, "expectedPropertyTypeReference");
			}
			if (expectedPropertyTypeReference.IsODataEntityTypeKind())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeEntityKind, "expectedPropertyTypeReference");
			}
			if (EdmTypeSemantics.IsStream(expectedPropertyTypeReference))
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeStream, "expectedPropertyTypeReference");
			}
		}
	}

	private void VerifyCanReadError()
	{
		VerifyReaderNotDisposedAndNotUsed();
		if (!readingResponse)
		{
			throw new ODataException(Strings.ODataMessageReader_ErrorPayloadInRequest);
		}
	}

	private void VerifyCanReadEntityReferenceLinks()
	{
		VerifyReaderNotDisposedAndNotUsed();
	}

	private void VerifyCanReadEntityReferenceLink()
	{
		VerifyReaderNotDisposedAndNotUsed();
	}

	private ODataPayloadKind[] VerifyCanReadValue(IEdmTypeReference expectedTypeReference)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		VerifyReaderNotDisposedAndNotUsed();
		if (expectedTypeReference != null)
		{
			if (!expectedTypeReference.IsODataPrimitiveTypeKind() && !expectedTypeReference.IsODataTypeDefinitionTypeKind())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedValueTypeWrongKind(((object)ExtensionMethods.TypeKind(expectedTypeReference)).ToString()), "expectedTypeReference");
			}
			if (EdmTypeSemantics.IsBinary(expectedTypeReference))
			{
				return new ODataPayloadKind[1] { ODataPayloadKind.BinaryValue };
			}
			return new ODataPayloadKind[1] { ODataPayloadKind.Value };
		}
		return new ODataPayloadKind[2]
		{
			ODataPayloadKind.Value,
			ODataPayloadKind.BinaryValue
		};
	}

	private void VerifyReaderNotDisposedAndNotUsed()
	{
		VerifyNotDisposed();
		if (readMethodCalled)
		{
			throw new ODataException(Strings.ODataMessageReader_ReaderAlreadyUsed);
		}
		if (message.BufferingReadStream != null && message.BufferingReadStream.IsBuffering)
		{
			throw new ODataException(Strings.ODataMessageReader_PayloadKindDetectionRunning);
		}
		readMethodCalled = true;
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
			if (inputContext != null)
			{
				inputContext.Dispose();
			}
		}
		finally
		{
			inputContext = null;
		}
		if (settings.EnableMessageStreamDisposal && message.BufferingReadStream != null)
		{
			message.BufferingReadStream.Dispose();
		}
	}

	private T ReadFromInput<T>(Func<ODataInputContext, T> readFunc, params ODataPayloadKind[] payloadKinds) where T : class
	{
		ProcessContentType(payloadKinds);
		inputContext = format.CreateInputContext(GetOrCreateMessageInfo(message.GetStream(), isAsync: false), settings);
		return readFunc(inputContext);
	}

	private bool TryGetSinglePayloadKindResultFromContentType(out IEnumerable<ODataPayloadKindDetectionResult> payloadKindResults)
	{
		if (message.UseBufferingReadStream == true)
		{
			throw new ODataException(Strings.ODataMessageReader_DetectPayloadKindMultipleTimes);
		}
		string contentTypeHeader = GetContentTypeHeader();
		IList<ODataPayloadKindDetectionResult> payloadKindsForContentType = MediaTypeUtils.GetPayloadKindsForContentType(contentTypeHeader, mediaTypeResolver, out contentType, out encoding);
		payloadKindResults = payloadKindsForContentType.Where((ODataPayloadKindDetectionResult r) => ODataUtilsInternal.IsPayloadKindSupported(r.PayloadKind, !readingResponse));
		if (payloadKindResults.Count() > 1)
		{
			message.UseBufferingReadStream = true;
			return false;
		}
		return true;
	}

	private int ComparePayloadKindDetectionResult(ODataPayloadKindDetectionResult first, ODataPayloadKindDetectionResult second)
	{
		ODataPayloadKind payloadKind = first.PayloadKind;
		ODataPayloadKind payloadKind2 = second.PayloadKind;
		if (payloadKind == payloadKind2)
		{
			return 0;
		}
		if (first.PayloadKind >= second.PayloadKind)
		{
			return 1;
		}
		return -1;
	}

	private IEnumerable<Task> GetPayloadKindDetectionTasks(IEnumerable<ODataPayloadKindDetectionResult> payloadKindsFromContentType, List<ODataPayloadKindDetectionResult> detectionResults)
	{
		IEnumerable<IGrouping<ODataFormat, ODataPayloadKindDetectionResult>> payloadKindFromContentTypeGroups = from kvp in payloadKindsFromContentType
			group kvp by kvp.Format;
		foreach (IGrouping<ODataFormat, ODataPayloadKindDetectionResult> payloadKindGroup in payloadKindFromContentTypeGroups)
		{
			Task<Stream> streamAsync = message.GetStreamAsync();
			Func<Task<Stream>, Task<IEnumerable<ODataPayloadKind>>> operation = (Task<Stream> streamTask) => payloadKindGroup.Key.DetectPayloadKindAsync(GetOrCreateMessageInfo(streamTask.Result, isAsync: true), settings);
			yield return streamAsync.FollowOnSuccessWithTask(operation).FollowOnSuccessWith(delegate(Task<IEnumerable<ODataPayloadKind>> t)
			{
				IEnumerable<ODataPayloadKind> result = t.Result;
				if (result != null)
				{
					foreach (ODataPayloadKind kind in result)
					{
						IEnumerable<ODataPayloadKindDetectionResult> source = payloadKindsFromContentType;
						Func<ODataPayloadKindDetectionResult, bool> predicate = (ODataPayloadKindDetectionResult pk) => pk.PayloadKind == kind;
						if (source.Any(predicate))
						{
							detectionResults.Add(new ODataPayloadKindDetectionResult(kind, payloadKindGroup.Key));
						}
					}
				}
			});
		}
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Disposed by the caller.")]
	private Task<T> ReadFromInputAsync<T>(Func<ODataInputContext, Task<T>> readFunc, params ODataPayloadKind[] payloadKinds) where T : class
	{
		ProcessContentType(payloadKinds);
		return message.GetStreamAsync().FollowOnSuccessWithTask((Task<Stream> streamTask) => format.CreateInputContextAsync(GetOrCreateMessageInfo(streamTask.Result, isAsync: true), settings)).FollowOnSuccessWithTask(delegate(Task<ODataInputContext> createInputContextTask)
		{
			inputContext = createInputContextTask.Result;
			return readFunc(inputContext);
		});
	}
}
