using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataMetadataSerializer : ODataSerializer
{
	public ODataMetadataSerializer()
		: base((ODataPayloadKind)9)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		messageWriter.WriteMetadataDocument();
	}
}
