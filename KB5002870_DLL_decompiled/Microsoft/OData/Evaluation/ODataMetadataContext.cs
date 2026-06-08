using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.Evaluation;

internal sealed class ODataMetadataContext : IODataMetadataContext
{
	private readonly IEdmModel model;

	private readonly EdmTypeResolver edmTypeResolver;

	private readonly Dictionary<IEdmType, IEdmOperation[]> bindableOperationsCache;

	private readonly bool isResponse;

	private readonly Func<IEdmStructuredType, bool> operationsBoundToStructuredTypeMustBeContainerQualified;

	private readonly Uri metadataDocumentUri;

	private readonly ODataUri odataUri;

	private Uri serviceBaseUri;

	private JsonLightMetadataLevel metadataLevel;

	public IEdmModel Model => model;

	public Uri ServiceBaseUri => serviceBaseUri ?? (serviceBaseUri = new Uri(MetadataDocumentUri, "./"));

	public Uri MetadataDocumentUri
	{
		get
		{
			if (metadataDocumentUri == null)
			{
				throw new ODataException(Strings.ODataJsonLightResourceMetadataContext_MetadataAnnotationMustBeInPayload("odata.context"));
			}
			return metadataDocumentUri;
		}
	}

	public ODataUri ODataUri => odataUri;

	public ODataMetadataContext(bool isResponse, IEdmModel model, Uri metadataDocumentUri, ODataUri odataUri)
		: this(isResponse, null, EdmTypeWriterResolver.Instance, model, metadataDocumentUri, odataUri)
	{
	}

	public ODataMetadataContext(bool isResponse, Func<IEdmStructuredType, bool> operationsBoundToStructuredTypeMustBeContainerQualified, EdmTypeResolver edmTypeResolver, IEdmModel model, Uri metadataDocumentUri, ODataUri odataUri)
	{
		this.isResponse = isResponse;
		this.operationsBoundToStructuredTypeMustBeContainerQualified = operationsBoundToStructuredTypeMustBeContainerQualified ?? new Func<IEdmStructuredType, bool>(EdmLibraryExtensions.OperationsBoundToStructuredTypeMustBeContainerQualified);
		this.edmTypeResolver = edmTypeResolver;
		this.model = model;
		this.metadataDocumentUri = metadataDocumentUri;
		bindableOperationsCache = new Dictionary<IEdmType, IEdmOperation[]>(ReferenceEqualityComparer<IEdmType>.Instance);
		this.odataUri = odataUri;
	}

	public ODataMetadataContext(bool isResponse, Func<IEdmStructuredType, bool> operationsBoundToEntityTypeMustBeContainerQualified, EdmTypeResolver edmTypeResolver, IEdmModel model, Uri metadataDocumentUri, ODataUri odataUri, JsonLightMetadataLevel metadataLevel)
		: this(isResponse, operationsBoundToEntityTypeMustBeContainerQualified, edmTypeResolver, model, metadataDocumentUri, odataUri)
	{
		this.metadataLevel = metadataLevel;
	}

	public ODataResourceMetadataBuilder GetResourceMetadataBuilderForReader(IODataJsonLightReaderResourceState resourceState, bool useKeyAsSegment)
	{
		if (resourceState.MetadataBuilder == null)
		{
			ODataResource resource = resourceState.Resource;
			if (isResponse)
			{
				ODataTypeAnnotation typeAnnotation = resource.TypeAnnotation;
				IEdmStructuredType val = null;
				if (typeAnnotation != null)
				{
					if (typeAnnotation.Type != null)
					{
						IEdmType type = typeAnnotation.Type;
						val = (IEdmStructuredType)(object)((type is IEdmStructuredType) ? type : null);
					}
					else if (typeAnnotation.TypeName != null)
					{
						IEdmSchemaType obj = ExtensionMethods.FindType(model, typeAnnotation.TypeName);
						val = (IEdmStructuredType)(object)((obj is IEdmStructuredType) ? obj : null);
					}
				}
				if (val == null)
				{
					val = resourceState.ResourceType;
				}
				IEdmNavigationSource navigationSource = resourceState.NavigationSource;
				IEdmEntityType elementType = edmTypeResolver.GetElementType(navigationSource);
				IODataResourceTypeContext typeContext = ODataResourceTypeContext.Create(null, navigationSource, elementType, resourceState.ResourceTypeFromMetadata ?? resourceState.ResourceType, throwIfMissingTypeInfo: true);
				IODataResourceMetadataContext resourceMetadataContext = ODataResourceMetadataContext.Create(resource, typeContext, null, val, this, resourceState.SelectedProperties);
				ODataConventionalUriBuilder uriBuilder = new ODataConventionalUriBuilder(ServiceBaseUri, useKeyAsSegment ? ODataUrlKeyDelimiter.Slash : ODataUrlKeyDelimiter.Parentheses);
				if (((IEdmType)(object)val).IsODataEntityTypeKind())
				{
					resourceState.MetadataBuilder = new ODataConventionalEntityMetadataBuilder(resourceMetadataContext, this, uriBuilder);
				}
				else
				{
					resourceState.MetadataBuilder = new ODataConventionalResourceMetadataBuilder(resourceMetadataContext, this, uriBuilder);
				}
			}
			else
			{
				resourceState.MetadataBuilder = new NoOpResourceMetadataBuilder(resource);
			}
		}
		return resourceState.MetadataBuilder;
	}

	public IEdmOperation[] GetBindableOperationsForType(IEdmType bindingType)
	{
		if (!bindableOperationsCache.TryGetValue(bindingType, out var value))
		{
			value = MetadataUtils.CalculateBindableOperationsForType(bindingType, model, edmTypeResolver);
			bindableOperationsCache.Add(bindingType, value);
		}
		return value;
	}

	public bool OperationsBoundToStructuredTypeMustBeContainerQualified(IEdmStructuredType structuredType)
	{
		return operationsBoundToStructuredTypeMustBeContainerQualified(structuredType);
	}
}
