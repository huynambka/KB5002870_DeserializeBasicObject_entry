using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.OData.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public class DefaultODataSerializerProvider : ODataSerializerProvider
{
	private readonly IServiceProvider _rootContainer;

	public DefaultODataSerializerProvider(IServiceProvider rootContainer)
	{
		if (rootContainer == null)
		{
			throw Error.ArgumentNull("rootContainer");
		}
		_rootContainer = rootContainer;
	}

	public override ODataEdmTypeSerializer GetEdmTypeSerializer(IEdmTypeReference edmType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		EdmTypeKind val = ExtensionMethods.TypeKind(edmType);
		switch (val - 1)
		{
		case 5:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataEnumSerializer>(_rootContainer);
		case 0:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataPrimitiveSerializer>(_rootContainer);
		case 3:
		{
			IEdmCollectionTypeReference val2 = EdmTypeSemantics.AsCollection(edmType);
			if (((IEdmTypeReference)val2).Definition.IsDeltaFeed())
			{
				return ServiceProviderServiceExtensions.GetRequiredService<ODataDeltaFeedSerializer>(_rootContainer);
			}
			if (EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val2)) || EdmTypeSemantics.IsComplex(ExtensionMethods.ElementType(val2)))
			{
				return ServiceProviderServiceExtensions.GetRequiredService<ODataResourceSetSerializer>(_rootContainer);
			}
			return ServiceProviderServiceExtensions.GetRequiredService<ODataCollectionSerializer>(_rootContainer);
		}
		case 1:
		case 2:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataResourceSerializer>(_rootContainer);
		default:
			return null;
		}
	}

	public override ODataSerializer GetODataPayloadSerializer(Type type, HttpRequestMessage request)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (type == typeof(ODataServiceDocument))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataServiceDocumentSerializer>(_rootContainer);
		}
		if (type == typeof(Uri) || type == typeof(ODataEntityReferenceLink))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataEntityReferenceLinkSerializer>(_rootContainer);
		}
		if (typeof(IEnumerable<Uri>).IsAssignableFrom(type) || type == typeof(ODataEntityReferenceLinks))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataEntityReferenceLinksSerializer>(_rootContainer);
		}
		if (type == typeof(ODataError) || type == typeof(HttpError))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataErrorSerializer>(_rootContainer);
		}
		if (typeof(IEdmModel).IsAssignableFrom(type))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataMetadataSerializer>(_rootContainer);
		}
		IEdmModel model = request.GetModel();
		ClrTypeCache typeMappingCache = model.GetTypeMappingCache();
		IEdmTypeReference edmType = typeMappingCache.GetEdmType(type, model);
		if (edmType != null)
		{
			if (((EdmTypeSemantics.IsPrimitive(edmType) || EdmTypeSemantics.IsEnum(edmType)) && ODataRawValueMediaTypeMapping.IsRawValueRequest(request)) || ODataCountMediaTypeMapping.IsCountRequest(request))
			{
				return ServiceProviderServiceExtensions.GetRequiredService<ODataRawValueSerializer>(_rootContainer);
			}
			return GetEdmTypeSerializer(edmType);
		}
		return null;
	}
}
