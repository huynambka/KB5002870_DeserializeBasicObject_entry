using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public abstract class ODataInputContext : IDisposable
{
	private readonly ODataFormat format;

	private readonly ODataMessageReaderSettings messageReaderSettings;

	private readonly bool readingResponse;

	private readonly bool synchronous;

	private readonly IODataPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private readonly IEdmModel model;

	private readonly EdmTypeResolver edmTypeResolver;

	private readonly ODataPayloadValueConverter payloadValueConverter;

	private readonly ODataSimplifiedOptions odataSimplifiedOptions;

	private bool disposed;

	public ODataMessageReaderSettings MessageReaderSettings => messageReaderSettings;

	public bool ReadingResponse => readingResponse;

	public bool Synchronous => synchronous;

	public IEdmModel Model => model;

	public IODataPayloadUriConverter PayloadUriConverter => payloadUriConverter;

	internal IServiceProvider Container => container;

	internal EdmTypeResolver EdmTypeResolver => edmTypeResolver;

	internal ODataPayloadValueConverter PayloadValueConverter => payloadValueConverter;

	internal ODataSimplifiedOptions ODataSimplifiedOptions => odataSimplifiedOptions;

	protected ODataInputContext(ODataFormat format, ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(format, "format");
		ExceptionUtils.CheckArgumentNotNull(messageInfo, "messageInfo");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "messageReaderSettings");
		this.format = format;
		this.messageReaderSettings = messageReaderSettings;
		readingResponse = messageInfo.IsResponse;
		synchronous = !messageInfo.IsAsync;
		model = (IEdmModel)(((object)messageInfo.Model) ?? ((object)EdmCoreModel.Instance));
		payloadUriConverter = messageInfo.PayloadUriConverter;
		container = messageInfo.Container;
		edmTypeResolver = new EdmTypeReaderResolver(Model, MessageReaderSettings.ClientCustomTypeResolver);
		payloadValueConverter = ODataPayloadValueConverter.GetPayloadValueConverter(container);
		odataSimplifiedOptions = ODataSimplifiedOptions.GetODataSimplifiedOptions(container);
	}

	public void Dispose()
	{
		if (!disposed)
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
			disposed = true;
		}
	}

	public virtual ODataReader CreateResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual Task<ODataReader> CreateResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual ODataReader CreateResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual Task<ODataReader> CreateResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
	}

	public virtual Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
	}

	public virtual ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
	}

	public virtual Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
	}

	public virtual ODataError ReadError()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	public virtual Task<ODataError> ReadErrorAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	public virtual ODataReader CreateUriParameterResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
	}

	public virtual Task<ODataReader> CreateUriParameterResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
	}

	public virtual ODataReader CreateUriParameterResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual Task<ODataReader> CreateUriParameterResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual ODataParameterReader CreateParameterReader(IEdmOperation operation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
	}

	public virtual Task<ODataParameterReader> CreateParameterReaderAsync(IEdmOperation operation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
	}

	internal virtual ODataAsynchronousReader CreateAsynchronousReader()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Asynchronous);
	}

	internal virtual Task<ODataAsynchronousReader> CreateAsynchronousReaderAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Asynchronous);
	}

	internal virtual ODataDeltaReader CreateDeltaReader(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	internal virtual Task<ODataDeltaReader> CreateDeltaReaderAsync(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	internal virtual ODataBatchReader CreateBatchReader(string batchBoundary)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
	}

	internal virtual Task<ODataBatchReader> CreateBatchReaderAsync(string batchBoundary)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
	}

	internal virtual ODataServiceDocument ReadServiceDocument()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
	}

	internal virtual Task<ODataServiceDocument> ReadServiceDocumentAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
	}

	internal virtual IEdmModel ReadMetadataDocument(Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.MetadataDocument);
	}

	internal virtual ODataEntityReferenceLinks ReadEntityReferenceLinks()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
	}

	internal virtual Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
	}

	internal virtual ODataEntityReferenceLink ReadEntityReferenceLink()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
	}

	internal virtual Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
	}

	internal virtual object ReadValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
	}

	internal virtual Task<object> ReadValueAsync(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
	}

	internal void VerifyNotDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Needs to access this in debug only.")]
	internal void AssertSynchronous()
	{
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Needs to access this in debug only.")]
	internal void AssertAsynchronous()
	{
	}

	internal PropertyAndAnnotationCollector CreatePropertyAndAnnotationCollector()
	{
		return messageReaderSettings.Validator.CreatePropertyAndAnnotationCollector();
	}

	internal Uri ResolveUri(Uri baseUri, Uri payloadUri)
	{
		if (PayloadUriConverter != null)
		{
			return PayloadUriConverter.ConvertPayloadUri(baseUri, payloadUri);
		}
		return null;
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private ODataException CreatePayloadKindNotSupportedException(ODataPayloadKind payloadKind)
	{
		return new ODataException(Strings.ODataInputContext_UnsupportedPayloadKindForFormat(format.ToString(), payloadKind.ToString()));
	}
}
