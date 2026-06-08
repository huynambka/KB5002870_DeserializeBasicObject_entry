using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public abstract class ODataEdmTypeDeserializer : ODataDeserializer
{
	public ODataDeserializerProvider DeserializerProvider { get; private set; }

	protected ODataEdmTypeDeserializer(ODataPayloadKind payloadKind)
		: base(payloadKind)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected ODataEdmTypeDeserializer(ODataPayloadKind payloadKind, ODataDeserializerProvider deserializerProvider)
		: this(payloadKind)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (deserializerProvider == null)
		{
			throw Error.ArgumentNull("deserializerProvider");
		}
		DeserializerProvider = deserializerProvider;
	}

	public virtual object ReadInline(object item, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		throw Error.NotSupported(SRResources.DoesNotSupportReadInLine, GetType().Name);
	}
}
