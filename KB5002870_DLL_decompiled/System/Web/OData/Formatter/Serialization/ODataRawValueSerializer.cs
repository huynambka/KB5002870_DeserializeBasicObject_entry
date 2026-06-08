using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataRawValueSerializer : ODataSerializer
{
	public ODataRawValueSerializer()
		: base((ODataPayloadKind)5)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		if (graph == null)
		{
			throw Error.ArgumentNull("graph");
		}
		if (graph.GetType().IsEnum)
		{
			messageWriter.WriteValue((object)graph.ToString());
		}
		else
		{
			messageWriter.WriteValue(ODataPrimitiveSerializer.ConvertUnsupportedPrimitives(graph));
		}
	}
}
