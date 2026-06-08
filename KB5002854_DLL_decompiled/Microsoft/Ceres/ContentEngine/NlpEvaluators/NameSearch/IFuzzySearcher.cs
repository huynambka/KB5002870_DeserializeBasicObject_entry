using System;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public interface IFuzzySearcher
{
	bool InitializeFuzzySearchSystem(CCANameSearch ccaNameSearcher, out string errMessage);

	bool BootstrapFuzzySearchSystem(CCANameSearch ccaNameSearcher, Guid tenantId, out string errMessage);

	CCAAnalysis ExecuteQuery(QueryWord query, CCANameSearch ccaNameSearcher, out List<MinedTerm> resultCollection);

	CCANameTriState VerifyIfNameTermExists(Guid tenantId, string queryTerm, double maxOccurrenceThreshold, out double occurrence, out HashSet<int> docIds);

	Dictionary<Guid, List<string>> FetchAllPeopleNames();
}
