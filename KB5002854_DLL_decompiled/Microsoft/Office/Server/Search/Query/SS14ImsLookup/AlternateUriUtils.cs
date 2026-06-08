using System;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

public static class AlternateUriUtils
{
	public static string BuildOutgoingUri(string incomingUri, Uri alternateUri)
	{
		UriBuilder uriBuilder = new UriBuilder(incomingUri);
		uriBuilder.Scheme = alternateUri.Scheme;
		uriBuilder.Host = alternateUri.Host;
		uriBuilder.Port = alternateUri.Port;
		return uriBuilder.Uri.AbsoluteUri.Trim();
	}
}
