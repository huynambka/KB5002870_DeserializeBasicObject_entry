using System;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class ODataSerializer : RESTfulODataSerializer
{
	internal override void Write(object value, ServerStub serverStub, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		ODataSerializeUtility.Write(value, serverStub, path, (ODataWriter)writer.UnderlyingODataWriter, query, proxyContext);
	}
}
