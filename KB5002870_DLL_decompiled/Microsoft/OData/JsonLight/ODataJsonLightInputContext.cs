using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightInputContext : ODataInputContext
{
	private readonly JsonLightMetadataLevel metadataLevel;

	private TextReader textReader;

	private BufferingJsonReader jsonReader;

	public JsonLightMetadataLevel MetadataLevel => metadataLevel;

	public BufferingJsonReader JsonReader => jsonReader;

	public ODataJsonLightInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
		: this(CreateTextReader(messageInfo.MessageStream, messageInfo.Encoding), messageInfo, messageReaderSettings)
	{
	}

	internal ODataJsonLightInputContext(TextReader textReader, ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
		: base(ODataFormat.Json, messageInfo, messageReaderSettings)
	{
		try
		{
			this.textReader = textReader;
			IJsonReader innerReader = CreateJsonReader(base.Container, this.textReader, messageInfo.MediaType.HasIeee754CompatibleSetToTrue());
			if (messageInfo.MediaType.HasStreamingSetToTrue())
			{
				jsonReader = new BufferingJsonReader(innerReader, "error", messageReaderSettings.MessageQuotas.MaxNestingDepth);
			}
			else
			{
				jsonReader = new ReorderingJsonReader(innerReader, messageReaderSettings.MessageQuotas.MaxNestingDepth);
			}
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e) && this.textReader != null)
			{
				this.textReader.Dispose();
			}
			throw;
		}
		metadataLevel = JsonLightMetadataLevel.Create(messageInfo.MediaType, null, base.Model, base.ReadingResponse);
	}

	public override ODataReader CreateResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, expectedResourceType);
		return CreateResourceSetReaderImplementation(entitySet, expectedResourceType, readingParameter: false);
	}

	public override Task<ODataReader> CreateResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, expectedResourceType);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResourceSetReaderImplementation(entitySet, expectedResourceType, readingParameter: false));
	}

	public override ODataReader CreateResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader(navigationSource, expectedResourceType);
		return CreateResourceReaderImplementation(navigationSource, expectedResourceType);
	}

	public override Task<ODataReader> CreateResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader(navigationSource, expectedResourceType);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResourceReaderImplementation(navigationSource, expectedResourceType));
	}

	public override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		VerifyCanCreateCollectionReader(expectedItemTypeReference);
		return CreateCollectionReaderImplementation(expectedItemTypeReference);
	}

	public override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
	{
		VerifyCanCreateCollectionReader(expectedItemTypeReference);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateCollectionReaderImplementation(expectedItemTypeReference));
	}

	public override ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
	{
		VerifyCanReadProperty();
		ODataJsonLightPropertyAndValueDeserializer oDataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(this);
		return oDataJsonLightPropertyAndValueDeserializer.ReadTopLevelProperty(expectedPropertyTypeReference);
	}

	public override Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
	{
		VerifyCanReadProperty();
		ODataJsonLightPropertyAndValueDeserializer oDataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(this);
		return oDataJsonLightPropertyAndValueDeserializer.ReadTopLevelPropertyAsync(expectedPropertyTypeReference);
	}

	public override ODataError ReadError()
	{
		ODataJsonLightErrorDeserializer oDataJsonLightErrorDeserializer = new ODataJsonLightErrorDeserializer(this);
		return oDataJsonLightErrorDeserializer.ReadTopLevelError();
	}

	public override Task<ODataError> ReadErrorAsync()
	{
		ODataJsonLightErrorDeserializer oDataJsonLightErrorDeserializer = new ODataJsonLightErrorDeserializer(this);
		return oDataJsonLightErrorDeserializer.ReadTopLevelErrorAsync();
	}

	public override ODataReader CreateUriParameterResourceSetReader(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, expectedResourceType);
		return CreateResourceSetReaderImplementation(entitySet, expectedResourceType, readingParameter: true);
	}

	public override Task<ODataReader> CreateUriParameterResourceSetReaderAsync(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, expectedResourceType);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResourceSetReaderImplementation(entitySet, expectedResourceType, readingParameter: true));
	}

	public override ODataReader CreateUriParameterResourceReader(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		return CreateResourceReader(navigationSource, expectedResourceType);
	}

	public override Task<ODataReader> CreateUriParameterResourceReaderAsync(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType)
	{
		return CreateResourceReaderAsync(navigationSource, expectedResourceType);
	}

	public override ODataParameterReader CreateParameterReader(IEdmOperation operation)
	{
		VerifyCanCreateParameterReader(operation);
		return CreateParameterReaderImplementation(operation);
	}

	public override Task<ODataParameterReader> CreateParameterReaderAsync(IEdmOperation operation)
	{
		VerifyCanCreateParameterReader(operation);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateParameterReaderImplementation(operation));
	}

	public IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
	{
		VerifyCanDetectPayloadKind();
		ODataJsonLightPayloadKindDetectionDeserializer oDataJsonLightPayloadKindDetectionDeserializer = new ODataJsonLightPayloadKindDetectionDeserializer(this);
		return oDataJsonLightPayloadKindDetectionDeserializer.DetectPayloadKind(detectionInfo);
	}

	public Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataPayloadKindDetectionInfo detectionInfo)
	{
		VerifyCanDetectPayloadKind();
		ODataJsonLightPayloadKindDetectionDeserializer oDataJsonLightPayloadKindDetectionDeserializer = new ODataJsonLightPayloadKindDetectionDeserializer(this);
		return oDataJsonLightPayloadKindDetectionDeserializer.DetectPayloadKindAsync(detectionInfo);
	}

	internal override ODataDeltaReader CreateDeltaReader(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, (IEdmStructuredType)(object)expectedBaseEntityType);
		return CreateDeltaReaderImplementation(entitySet, expectedBaseEntityType);
	}

	internal override Task<ODataDeltaReader> CreateDeltaReaderAsync(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		VerifyCanCreateODataReader((IEdmNavigationSource)(object)entitySet, (IEdmStructuredType)(object)expectedBaseEntityType);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateDeltaReaderImplementation(entitySet, expectedBaseEntityType));
	}

	internal override ODataServiceDocument ReadServiceDocument()
	{
		ODataJsonLightServiceDocumentDeserializer oDataJsonLightServiceDocumentDeserializer = new ODataJsonLightServiceDocumentDeserializer(this);
		return oDataJsonLightServiceDocumentDeserializer.ReadServiceDocument();
	}

	internal override Task<ODataServiceDocument> ReadServiceDocumentAsync()
	{
		ODataJsonLightServiceDocumentDeserializer oDataJsonLightServiceDocumentDeserializer = new ODataJsonLightServiceDocumentDeserializer(this);
		return oDataJsonLightServiceDocumentDeserializer.ReadServiceDocumentAsync();
	}

	internal override ODataEntityReferenceLinks ReadEntityReferenceLinks()
	{
		ODataJsonLightEntityReferenceLinkDeserializer oDataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
		return oDataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinks();
	}

	internal override Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync()
	{
		ODataJsonLightEntityReferenceLinkDeserializer oDataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
		return oDataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinksAsync();
	}

	internal override ODataEntityReferenceLink ReadEntityReferenceLink()
	{
		VerifyCanReadEntityReferenceLink();
		ODataJsonLightEntityReferenceLinkDeserializer oDataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
		return oDataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLink();
	}

	internal override Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync()
	{
		VerifyCanReadEntityReferenceLink();
		ODataJsonLightEntityReferenceLinkDeserializer oDataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
		return oDataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinkAsync();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			try
			{
				if (textReader != null)
				{
					textReader.Dispose();
				}
			}
			finally
			{
				textReader = null;
				jsonReader = null;
			}
		}
		base.Dispose(disposing);
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private static TextReader CreateTextReader(Stream messageStream, Encoding encoding)
	{
		try
		{
			return new StreamReader(messageStream, encoding);
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				messageStream?.Dispose();
			}
			throw;
		}
	}

	private static IJsonReader CreateJsonReader(IServiceProvider container, TextReader textReader, bool isIeee754Compatible)
	{
		if (container == null)
		{
			return new JsonReader(textReader, isIeee754Compatible);
		}
		IJsonReaderFactory requiredService = container.GetRequiredService<IJsonReaderFactory>();
		return requiredService.CreateJsonReader(textReader, isIeee754Compatible);
	}

	private void VerifyCanCreateParameterReader(IEdmOperation operation)
	{
		VerifyUserModel();
		if (operation == null)
		{
			throw new ArgumentNullException("operation", Strings.ODataJsonLightInputContext_OperationCannotBeNullForCreateParameterReader("operation"));
		}
	}

	private void VerifyCanCreateODataReader(IEdmNavigationSource navigationSource, IEdmStructuredType structuredType)
	{
		if (!base.ReadingResponse)
		{
			VerifyUserModel();
			if (navigationSource == null && structuredType != null && ((IEdmType)(object)structuredType).IsODataEntityTypeKind())
			{
				throw new ODataException(Strings.ODataJsonLightInputContext_NoEntitySetForRequest);
			}
		}
		IEdmEntityType elementType = base.EdmTypeResolver.GetElementType(navigationSource);
		if (navigationSource != null && structuredType != null && !EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)structuredType, (IEdmType)(object)elementType))
		{
			throw new ODataException(Strings.ODataJsonLightInputContext_EntityTypeMustBeCompatibleWithEntitySetBaseType(ExtensionMethods.FullTypeName((IEdmType)(object)structuredType), ExtensionMethods.FullName((IEdmSchemaElement)(object)elementType), navigationSource.FullNavigationSourceName()));
		}
	}

	private void VerifyCanCreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
	{
		if (!base.ReadingResponse)
		{
			VerifyUserModel();
			if (expectedItemTypeReference == null)
			{
				throw new ODataException(Strings.ODataJsonLightInputContext_ItemTypeRequiredForCollectionReaderInRequests);
			}
		}
	}

	private void VerifyCanReadEntityReferenceLink()
	{
		if (!base.ReadingResponse)
		{
			VerifyUserModel();
		}
	}

	private void VerifyCanReadProperty()
	{
		if (!base.ReadingResponse)
		{
			VerifyUserModel();
		}
	}

	private void VerifyCanDetectPayloadKind()
	{
		if (!base.ReadingResponse)
		{
			throw new ODataException(Strings.ODataJsonLightInputContext_PayloadKindDetectionForRequest);
		}
	}

	private void VerifyUserModel()
	{
		if (!base.Model.IsUserModel())
		{
			throw new ODataException(Strings.ODataJsonLightInputContext_ModelRequiredForReading);
		}
	}

	private ODataReader CreateResourceSetReaderImplementation(IEdmEntitySetBase entitySet, IEdmStructuredType expectedResourceType, bool readingParameter)
	{
		return new ODataJsonLightReader(this, (IEdmNavigationSource)(object)entitySet, expectedResourceType, readingResourceSet: true, readingParameter);
	}

	private ODataDeltaReader CreateDeltaReaderImplementation(IEdmEntitySetBase entitySet, IEdmEntityType expectedBaseEntityType)
	{
		return new ODataJsonLightDeltaReader(this, (IEdmNavigationSource)(object)entitySet, expectedBaseEntityType);
	}

	private ODataReader CreateResourceReaderImplementation(IEdmNavigationSource navigationSource, IEdmStructuredType expectedBaseResourceType)
	{
		return new ODataJsonLightReader(this, navigationSource, expectedBaseResourceType, readingResourceSet: false);
	}

	private ODataCollectionReader CreateCollectionReaderImplementation(IEdmTypeReference expectedItemTypeReference)
	{
		return new ODataJsonLightCollectionReader(this, expectedItemTypeReference, null);
	}

	private ODataParameterReader CreateParameterReaderImplementation(IEdmOperation operation)
	{
		return new ODataJsonLightParameterReader(this, operation);
	}
}
