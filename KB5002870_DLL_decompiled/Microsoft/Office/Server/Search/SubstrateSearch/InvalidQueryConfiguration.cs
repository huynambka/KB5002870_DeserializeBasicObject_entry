namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class InvalidQueryConfiguration : SubstrateSearchException
{
	public InvalidQueryConfiguration(string message)
		: base(message)
	{
	}
}
