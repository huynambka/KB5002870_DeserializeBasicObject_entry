using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public sealed class CCAPeopleQuerySuggestions : CCANameSearch
{
	private static string componentName = typeof(CCAPeopleQuerySuggestions).Name;

	public override CCANameSearchType CCANameSearchType => (CCANameSearchType)3;

	public override CCAPostProcessingType CCAPostProcessing => CCAPostProcessingType.QuerySuggestions;

	public CCAPeopleQuerySuggestions(IEvaluationService service, IOperatorDecorator decorator)
		: base(service, decorator)
	{
	}

	protected override CCAAnalysis GenerateAlternateNames(QueryWord query, out List<MinedTerm> minedResultCollection)
	{
		_ = DateTime.MinValue;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100))
		{
			_ = DateTime.UtcNow;
		}
		return base.GenerateAlternateNames(query, out minedResultCollection);
	}
}
