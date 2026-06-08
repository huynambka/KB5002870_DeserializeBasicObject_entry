namespace Microsoft.Office.Server.Search.Query;

internal interface ISearchResultsCache
{
	bool IsValid { get; }

	object Get(string key);

	void Put(string key, object value);
}
