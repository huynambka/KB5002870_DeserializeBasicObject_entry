using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataPrimitiveDeserializer : ODataEdmTypeDeserializer
{
	public ODataPrimitiveDeserializer()
		: base((ODataPayloadKind)2)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		IEdmTypeReference edmType = readContext.GetEdmType(type);
		ODataProperty item = messageReader.ReadProperty();
		return ReadInline(item, edmType, readContext);
	}

	public sealed override object ReadInline(object item, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		if (item == null)
		{
			return null;
		}
		ODataProperty val = (ODataProperty)((item is ODataProperty) ? item : null);
		if (val == null)
		{
			throw Error.Argument("item", SRResources.ArgumentMustBeOfType, typeof(ODataProperty).Name);
		}
		return ReadPrimitive(val, readContext);
	}

	public virtual object ReadPrimitive(ODataProperty primitiveProperty, ODataDeserializerContext readContext)
	{
		if (primitiveProperty == null)
		{
			throw Error.ArgumentNull("primitiveProperty");
		}
		return primitiveProperty.Value;
	}
}
