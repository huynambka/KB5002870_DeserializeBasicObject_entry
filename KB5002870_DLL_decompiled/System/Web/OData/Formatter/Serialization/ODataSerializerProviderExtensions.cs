using System.Net.Http;

namespace System.Web.OData.Formatter.Serialization;

internal static class ODataSerializerProviderExtensions
{
	public static ODataEdmTypeSerializer GetEdmTypeSerializer(this ODataSerializerProvider serializerProvider, object instance, HttpRequestMessage request)
	{
		if (instance is IEdmObject edmObject)
		{
			return serializerProvider.GetEdmTypeSerializer(edmObject.GetEdmType());
		}
		return serializerProvider.GetODataPayloadSerializer(instance.GetType(), request) as ODataEdmTypeSerializer;
	}
}
