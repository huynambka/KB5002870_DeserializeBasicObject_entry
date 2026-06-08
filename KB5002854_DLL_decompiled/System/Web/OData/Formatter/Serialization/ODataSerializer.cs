using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public abstract class ODataSerializer
{
	public ODataPayloadKind ODataPayloadKind { get; private set; }

	protected ODataSerializer(ODataPayloadKind payloadKind)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ODataPayloadKindHelper.Validate(payloadKind, "payloadKind");
		ODataPayloadKind = payloadKind;
	}

	public virtual void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		throw Error.NotSupported(SRResources.WriteObjectNotSupported, GetType().Name);
	}
}
