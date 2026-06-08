namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class NullSpSearchContextException : SubstrateSearchException
{
	public NullSpSearchContextException(string message)
		: base(message)
	{
	}
}
