using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataErrorSerializer : ODataSerializer
{
	public ODataErrorSerializer()
		: base((ODataPayloadKind)10)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (graph == null)
		{
			throw Error.ArgumentNull("graph");
		}
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		ODataError val = (ODataError)((graph is ODataError) ? graph : null);
		if (val == null)
		{
			HttpError val2 = (HttpError)((graph is HttpError) ? graph : null);
			if (val2 == null)
			{
				string message = Error.Format(SRResources.ErrorTypeMustBeODataErrorOrHttpError, graph.GetType().FullName);
				throw new SerializationException(message);
			}
			val = val2.CreateODataError();
		}
		bool flag = val.InnerError != null;
		messageWriter.WriteError(val, flag);
	}
}
