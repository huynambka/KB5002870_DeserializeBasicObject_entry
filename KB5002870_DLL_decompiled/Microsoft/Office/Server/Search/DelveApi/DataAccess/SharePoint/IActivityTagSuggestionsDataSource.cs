using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface IActivityTagSuggestionsDataSource
{
	Task<IList<ActivityTagSuggestion>> GetActivityTagSuggestions(string queryText, int limit, string sources);
}
