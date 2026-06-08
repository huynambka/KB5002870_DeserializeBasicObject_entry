using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class QueryConfigurationHelper : IQueryConfigurationHelper
{
	public QueryConfiguration GetQueryConfigurationInternal(SPSearchContext spSearchContext, bool callLocalSearchFarmsOnly = false)
	{
		return SearchExecutor.GetQueryConfigurationInternal(spSearchContext);
	}
}
