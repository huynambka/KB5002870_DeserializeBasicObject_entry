using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataEntityReferenceLinkSerializer : ODataSerializer
{
	public ODataEntityReferenceLinkSerializer()
		: base((ODataPayloadKind)3)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		if (graph == null)
		{
			return;
		}
		ODataEntityReferenceLink val = (ODataEntityReferenceLink)((graph is ODataEntityReferenceLink) ? graph : null);
		if (val == null)
		{
			Uri uri = graph as Uri;
			if (uri == null)
			{
				throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
			}
			ODataEntityReferenceLink val2 = new ODataEntityReferenceLink();
			val2.Url = uri;
			val = val2;
		}
		messageWriter.WriteEntityReferenceLink(val);
	}
}
