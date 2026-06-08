using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public abstract class ODataOutputContext : IDisposable
{
	private readonly ODataFormat format;

	private readonly ODataMessageWriterSettings messageWriterSettings;

	private readonly bool writingResponse;

	private readonly bool synchronous;

	private readonly IEdmModel model;

	private readonly IODataPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private readonly EdmTypeResolver edmTypeResolver;

	private readonly ODataPayloadValueConverter payloadValueConverter;

	private readonly IWriterValidator writerValidator;

	private readonly ODataSimplifiedOptions odataSimplifiedOptions;

	public ODataMessageWriterSettings MessageWriterSettings => messageWriterSettings;

	public bool WritingResponse => writingResponse;

	public bool Synchronous => synchronous;

	public IEdmModel Model => model;

	public IODataPayloadUriConverter PayloadUriConverter => payloadUriConverter;

	internal IServiceProvider Container => container;

	internal EdmTypeResolver EdmTypeResolver => edmTypeResolver;

	internal ODataPayloadValueConverter PayloadValueConverter => payloadValueConverter;

	internal IWriterValidator WriterValidator => writerValidator;

	internal ODataSimplifiedOptions ODataSimplifiedOptions => odataSimplifiedOptions;

	internal virtual ODataContextUrlLevel ContextUrlLevel => ODataContextUrlLevel.OnDemand;

	protected ODataOutputContext(ODataFormat format, ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(format, "format");
		ExceptionUtils.CheckArgumentNotNull(messageWriterSettings, "messageWriterSettings");
		this.format = format;
		this.messageWriterSettings = messageWriterSettings;
		writingResponse = messageInfo.IsResponse;
		synchronous = !messageInfo.IsAsync;
		model = (IEdmModel)(((object)messageInfo.Model) ?? ((object)EdmCoreModel.Instance));
		payloadUriConverter = messageInfo.PayloadUriConverter;
		container = messageInfo.Container;
		edmTypeResolver = EdmTypeWriterResolver.Instance;
		payloadValueConverter = ODataPayloadValueConverter.GetPayloadValueConverter(container);
		writerValidator = messageWriterSettings.Validator;
		odataSimplifiedOptions = ODataSimplifiedOptions.GetODataSimplifiedOptions(container);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual ODataWriter CreateODataResourceSetWriter(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual Task<ODataWriter> CreateODataResourceSetWriterAsync(IEdmEntitySetBase entitySet, IEdmStructuredType entityType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual ODataWriter CreateODataResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual Task<ODataWriter> CreateODataResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
	}

	public virtual Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
	}

	public virtual ODataWriter CreateODataUriParameterResourceWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual Task<ODataWriter> CreateODataUriParameterResourceWriterAsync(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Resource);
	}

	public virtual ODataWriter CreateODataUriParameterResourceSetWriter(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual Task<ODataWriter> CreateODataUriParameterResourceSetWriterAsync(IEdmEntitySetBase entitySet, IEdmStructuredType resourceType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	public virtual ODataParameterWriter CreateODataParameterWriter(IEdmOperation operation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	public virtual Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmOperation operation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	public virtual void WriteProperty(ODataProperty property)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
	}

	public virtual Task WritePropertyAsync(ODataProperty property)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
	}

	public virtual void WriteError(ODataError error, bool includeDebugInformation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	public virtual Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	internal virtual void WriteInStreamError(ODataError error, bool includeDebugInformation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	internal virtual Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
	}

	internal virtual ODataAsynchronousWriter CreateODataAsynchronousWriter()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Asynchronous);
	}

	internal virtual Task<ODataAsynchronousWriter> CreateODataAsynchronousWriterAsync()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Asynchronous);
	}

	internal virtual ODataDeltaWriter CreateODataDeltaWriter(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	internal virtual Task<ODataDeltaWriter> CreateODataDeltaWriterAsync(IEdmEntitySetBase entitySet, IEdmEntityType entityType)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ResourceSet);
	}

	internal virtual ODataBatchWriter CreateODataBatchWriter(string batchBoundary)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
	}

	internal virtual Task<ODataBatchWriter> CreateODataBatchWriterAsync(string batchBoundary)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
	}

	internal virtual void WriteServiceDocument(ODataServiceDocument serviceDocument)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
	}

	internal virtual Task WriteServiceDocumentAsync(ODataServiceDocument serviceDocument)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
	}

	internal virtual void WriteEntityReferenceLinks(ODataEntityReferenceLinks links)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
	}

	internal virtual Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
	}

	internal virtual void WriteEntityReferenceLink(ODataEntityReferenceLink link)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
	}

	internal virtual Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
	}

	internal virtual void WriteValue(object value)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
	}

	internal virtual Task WriteValueAsync(object value)
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
	}

	internal virtual void WriteMetadataDocument()
	{
		throw CreatePayloadKindNotSupportedException(ODataPayloadKind.MetadataDocument);
	}

	internal ODataContextUriBuilder CreateContextUriBuilder()
	{
		return ODataContextUriBuilder.Create(messageWriterSettings.MetadataDocumentUri, writingResponse && ContextUrlLevel != ODataContextUrlLevel.None);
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

	protected virtual void Dispose(bool disposing)
	{
	}

	private ODataException CreatePayloadKindNotSupportedException(ODataPayloadKind payloadKind)
	{
		return new ODataException(Strings.ODataOutputContext_UnsupportedPayloadKindForFormat(format.ToString(), payloadKind.ToString()));
	}
}
