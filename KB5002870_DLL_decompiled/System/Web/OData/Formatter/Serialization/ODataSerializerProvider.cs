using System.Net.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public abstract class ODataSerializerProvider
{
	public abstract ODataEdmTypeSerializer GetEdmTypeSerializer(IEdmTypeReference edmType);

	public abstract ODataSerializer GetODataPayloadSerializer(Type type, HttpRequestMessage request);
}
