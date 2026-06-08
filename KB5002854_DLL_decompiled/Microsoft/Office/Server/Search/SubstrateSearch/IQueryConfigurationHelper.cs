using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public interface IQueryConfigurationHelper
{
	QueryConfiguration GetQueryConfigurationInternal(SPSearchContext spSearchContext, bool callLocalSearchFarmsOnly = false);
}
