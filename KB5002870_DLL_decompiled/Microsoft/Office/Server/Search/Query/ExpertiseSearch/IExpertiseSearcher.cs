using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

public interface IExpertiseSearcher
{
	bool InitializeSearcher(Dictionary<ExpertiseExposedProperties, string> exposedProperties, out string initErrorMessg);

	ExpertiseAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> minedResultCollection, out string execErrorMessg);
}
