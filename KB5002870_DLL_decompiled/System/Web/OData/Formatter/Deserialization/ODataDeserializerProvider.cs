using System.Net.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public abstract class ODataDeserializerProvider
{
	public abstract ODataEdmTypeDeserializer GetEdmTypeDeserializer(IEdmTypeReference edmType);

	public abstract ODataDeserializer GetODataDeserializer(Type type, HttpRequestMessage request);
}
