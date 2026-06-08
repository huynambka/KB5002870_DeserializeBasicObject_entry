using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal interface IQueryExecutor
{
	IResponseParser GetResponseParser(SearchRequestConfig config);

	ResultTableCollection ExecuteQuery(SearchRequestConfig config);
}
