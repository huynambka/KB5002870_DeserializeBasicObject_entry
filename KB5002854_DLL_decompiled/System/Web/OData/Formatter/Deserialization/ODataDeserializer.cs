using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public abstract class ODataDeserializer
{
	public ODataPayloadKind ODataPayloadKind { get; private set; }

	protected ODataDeserializer(ODataPayloadKind payloadKind)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ODataPayloadKind = payloadKind;
	}

	public virtual object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		throw Error.NotSupported(SRResources.DeserializerDoesNotSupportRead, GetType().Name);
	}
}
