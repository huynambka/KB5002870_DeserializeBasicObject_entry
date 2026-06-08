using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal interface INickNamesSearcher
{
	bool InitializeSearcher(Dictionary<NickNamesExposedProperties, string> exposedProperties, out string initErrorMessg);

	bool BootStrapSearcher(Guid searchServiceApplicationId, Guid tenantId, int lcid, out string errorMessage);

	NickNamesAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> minedResultCollection);
}
