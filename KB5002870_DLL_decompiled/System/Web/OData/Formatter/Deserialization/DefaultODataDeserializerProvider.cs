using System.Net.Http;
using System.Web.Http;
using System.Web.OData.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class DefaultODataDeserializerProvider : ODataDeserializerProvider
{
	private readonly IServiceProvider _rootContainer;

	public DefaultODataDeserializerProvider(IServiceProvider rootContainer)
	{
		if (rootContainer == null)
		{
			throw Error.ArgumentNull("rootContainer");
		}
		_rootContainer = rootContainer;
	}

	public override ODataEdmTypeDeserializer GetEdmTypeDeserializer(IEdmTypeReference edmType)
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
		case 1:
		case 2:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataResourceDeserializer>(_rootContainer);
		case 5:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataEnumDeserializer>(_rootContainer);
		case 0:
			return ServiceProviderServiceExtensions.GetRequiredService<ODataPrimitiveDeserializer>(_rootContainer);
		case 3:
		{
			IEdmCollectionTypeReference val2 = EdmTypeSemantics.AsCollection(edmType);
			if (EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val2)) || EdmTypeSemantics.IsComplex(ExtensionMethods.ElementType(val2)))
			{
				return ServiceProviderServiceExtensions.GetRequiredService<ODataResourceSetDeserializer>(_rootContainer);
			}
			return ServiceProviderServiceExtensions.GetRequiredService<ODataCollectionDeserializer>(_rootContainer);
		}
		default:
			return null;
		}
	}

	public override ODataDeserializer GetODataDeserializer(Type type, HttpRequestMessage request)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (type == typeof(Uri))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataEntityReferenceLinkDeserializer>(_rootContainer);
		}
		if (type == typeof(ODataActionParameters) || type == typeof(ODataUntypedActionParameters))
		{
			return ServiceProviderServiceExtensions.GetRequiredService<ODataActionPayloadDeserializer>(_rootContainer);
		}
		IEdmModel model = request.GetModel();
		ClrTypeCache typeMappingCache = model.GetTypeMappingCache();
		IEdmTypeReference edmType = typeMappingCache.GetEdmType(type, model);
		if (edmType == null)
		{
			return null;
		}
		return GetEdmTypeDeserializer(edmType);
	}
}
