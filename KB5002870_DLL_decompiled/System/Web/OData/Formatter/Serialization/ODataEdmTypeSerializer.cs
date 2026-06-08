using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public abstract class ODataEdmTypeSerializer : ODataSerializer
{
	public ODataSerializerProvider SerializerProvider { get; private set; }

	protected ODataEdmTypeSerializer(ODataPayloadKind payloadKind)
		: base(payloadKind)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected ODataEdmTypeSerializer(ODataPayloadKind payloadKind, ODataSerializerProvider serializerProvider)
		: this(payloadKind)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (serializerProvider == null)
		{
			throw Error.ArgumentNull("serializerProvider");
		}
		SerializerProvider = serializerProvider;
	}

	public virtual void WriteObjectInline(object graph, IEdmTypeReference expectedType, ODataWriter writer, ODataSerializerContext writeContext)
	{
		throw Error.NotSupported(SRResources.WriteObjectInlineNotSupported, GetType().Name);
	}

	public virtual ODataValue CreateODataValue(object graph, IEdmTypeReference expectedType, ODataSerializerContext writeContext)
	{
		throw Error.NotSupported(SRResources.CreateODataValueNotSupported, GetType().Name);
	}

	internal virtual ODataProperty CreateProperty(object graph, IEdmTypeReference expectedType, string elementName, ODataSerializerContext writeContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataProperty val = new ODataProperty();
		val.Name = elementName;
		val.Value = CreateODataValue(graph, expectedType, writeContext);
		return val;
	}
}
