using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonFullMetadataLevel : JsonLightMetadataLevel
{
	private readonly IEdmModel model;

	private readonly Uri metadataDocumentUri;

	internal override ODataContextUrlLevel ContextUrlLevel => ODataContextUrlLevel.Full;

	private Uri NonNullMetadataDocumentUri
	{
		get
		{
			if (metadataDocumentUri == null)
			{
				throw new ODataException(Strings.ODataOutputContext_MetadataDocumentUriMissing);
			}
			return metadataDocumentUri;
		}
	}

	internal JsonFullMetadataLevel(Uri metadataDocumentUri, IEdmModel model)
	{
		this.metadataDocumentUri = metadataDocumentUri;
		this.model = model;
	}

	internal override JsonLightTypeNameOracle GetTypeNameOracle()
	{
		return new JsonFullMetadataTypeNameOracle();
	}

	internal override ODataResourceMetadataBuilder CreateResourceMetadataBuilder(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo, IEdmStructuredType actualResourceType, SelectedPropertiesNode selectedProperties, bool isResponse, bool keyAsSegment, ODataUri odataUri)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		IODataMetadataContext iODataMetadataContext = new ODataMetadataContext(isResponse, model, NonNullMetadataDocumentUri, odataUri);
		ODataConventionalUriBuilder uriBuilder = new ODataConventionalUriBuilder(iODataMetadataContext.ServiceBaseUri, keyAsSegment ? ODataUrlKeyDelimiter.Slash : ODataUrlKeyDelimiter.Parentheses);
		IODataResourceMetadataContext resourceMetadataContext = ODataResourceMetadataContext.Create(resource, typeContext, serializationInfo, actualResourceType, iODataMetadataContext, selectedProperties);
		if ((actualResourceType != null && (int)((IEdmType)actualResourceType).TypeKind == 2) || (actualResourceType == null && (int)typeContext.NavigationSourceKind != 0))
		{
			return new ODataConventionalEntityMetadataBuilder(resourceMetadataContext, iODataMetadataContext, uriBuilder);
		}
		return new ODataConventionalResourceMetadataBuilder(resourceMetadataContext, iODataMetadataContext, uriBuilder);
	}

	internal override void InjectMetadataBuilder(ODataResource resource, ODataResourceMetadataBuilder builder)
	{
		base.InjectMetadataBuilder(resource, builder);
		resource.NonComputedMediaResource?.SetMetadataBuilder(builder, null);
		if (resource.NonComputedProperties != null)
		{
			foreach (ODataProperty nonComputedProperty in resource.NonComputedProperties)
			{
				if (nonComputedProperty.ODataValue is ODataStreamReferenceValue oDataStreamReferenceValue)
				{
					oDataStreamReferenceValue.SetMetadataBuilder(builder, nonComputedProperty.Name);
				}
			}
		}
		IEnumerable<ODataOperation> enumerable = ODataUtilsInternal.ConcatEnumerables((IEnumerable<ODataOperation>)resource.NonComputedActions, (IEnumerable<ODataOperation>)resource.NonComputedFunctions);
		if (enumerable == null)
		{
			return;
		}
		foreach (ODataOperation item in enumerable)
		{
			item.SetMetadataBuilder(builder, NonNullMetadataDocumentUri);
		}
	}
}
