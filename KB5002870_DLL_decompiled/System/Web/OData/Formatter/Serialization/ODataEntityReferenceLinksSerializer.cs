using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Serialization;

public class ODataEntityReferenceLinksSerializer : ODataSerializer
{
	public ODataEntityReferenceLinksSerializer()
		: base((ODataPayloadKind)4)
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
		ODataEntityReferenceLinks val = (ODataEntityReferenceLinks)((graph is ODataEntityReferenceLinks) ? graph : null);
		if (val == null)
		{
			if (!(graph is IEnumerable<Uri> source))
			{
				throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
			}
			ODataEntityReferenceLinks val2 = new ODataEntityReferenceLinks();
			val2.Links = source.Select(delegate(Uri uri)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				ODataEntityReferenceLink val3 = new ODataEntityReferenceLink();
				val3.Url = uri;
				return val3;
			});
			val = val2;
			if (writeContext.Request != null)
			{
				val.Count = writeContext.Request.ODataProperties().TotalCount;
			}
		}
		messageWriter.WriteEntityReferenceLinks(val);
	}
}
