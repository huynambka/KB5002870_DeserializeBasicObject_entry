namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class NullPersonalRelevanceContextException : SubstrateSearchException
{
	public NullPersonalRelevanceContextException(string message)
		: base(message)
	{
	}
}
