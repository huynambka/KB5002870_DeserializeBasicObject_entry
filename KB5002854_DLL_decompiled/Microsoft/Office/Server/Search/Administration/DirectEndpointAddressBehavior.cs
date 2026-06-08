using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class DirectEndpointAddressBehavior : IDisposable
{
	private SearchServiceApplicationProxy proxy;

	public DirectEndpointAddressBehavior(SearchServiceApplicationProxy proxy, Uri directEndpointUri)
	{
		this.proxy = proxy;
		proxy.DirectEndpointUri = directEndpointUri;
	}

	void IDisposable.Dispose()
	{
		proxy.DirectEndpointUri = null;
	}
}
