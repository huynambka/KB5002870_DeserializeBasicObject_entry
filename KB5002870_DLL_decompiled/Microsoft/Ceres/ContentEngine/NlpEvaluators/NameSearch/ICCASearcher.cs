using System;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public interface ICCASearcher
{
	bool InitializeSearcher(Dictionary<CCAExposedProperties, string> exposedProperties, out string initErrorMessg);

	bool BootStrapSearcher(Guid tenantId, out string errorMessage);

	CCAAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> minedResultCollection);

	CCANameTriState VerifyIfNameTermExists(Guid tenantId, string queryTerm, double maxOccurrenceThreshold, out double occurrence, out HashSet<int> docIds);

	Dictionary<Guid, List<string>> FetchAllPeopleNames();
}
