using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataServiceDocumentSerializer : ODataSerializer
{
	public ODataServiceDocumentSerializer()
		: base((ODataPayloadKind)8)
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
		ODataServiceDocument val = (ODataServiceDocument)((graph is ODataServiceDocument) ? graph : null);
		if (val == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, type.Name));
		}
		messageWriter.WriteServiceDocument(val);
	}
}
