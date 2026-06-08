using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantInstanceInfoLookupException : SubstrateSearchException
{
	public TenantInstanceInfoLookupException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
