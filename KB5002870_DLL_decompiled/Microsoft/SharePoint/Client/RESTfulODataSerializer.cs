using System;

namespace Microsoft.SharePoint.Client;

internal abstract class RESTfulODataSerializer
{
	internal abstract void Write(object value, ServerStub serverStub, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext);
}
